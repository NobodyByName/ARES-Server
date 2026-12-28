// Checks a pull request against the rules in CONTRIBUTING.md ("Pull requests") and looks at the results of its CI runs.
// With problems it turns the pull request into a draft and lists them in one comment. Whether the rules are met is
// reported as the commit status "pull request rules"; CI's own checks report the rest.
// .github/workflows/pull-requests.yml runs it with a token that can write, so it only reads the pull request through
// GitHub's API: it never runs anything from it, and nothing the author wrote ends up in the log or in the comment.
// Usage, with GITHUB_REPOSITORY=<owner/name> and GITHUB_TOKEN=<token>:
//   RUN_ID=<id> node tools/check-pull-request.mjs         writes number=<pull request of that workflow run> to GITHUB_OUTPUT
//   PR_NUMBER=<number> node tools/check-pull-request.mjs  checks that pull request as it is now
import { appendFileSync, readFileSync } from "node:fs";
import { pathToFileURL } from "node:url";

/** The rules leave pull requests opened before this alone, and results of runs started before it don't count. */
export const RULES_START = "2026-12-29T00:00:00Z";
export const MAX_OPEN = 10;
export const MAX_ADDED_LINES = 1000;
export const LIVE_TEST_LABEL = "needs live test";
/** A maintainer sets this label when the check is wrong about a pull request. */
export const WAIVED_LABEL = "rules waived";

/** The name to require in the branch protection. */
export const STATUS = "pull request rules";

// The workflows whose failures count, with the jobs the comment may name: a pull request can rename its own jobs.
const WORKFLOWS = [
    { file: "ci.yml", name: "CI", jobs: ["build", "inspect", "test"] },
    { file: "commits.yml", name: "Commit messages", jobs: ["check"] },
];
const FAILURES = new Set(["failure", "timed_out"]);
const RETRY_HINT = "If a failed check has nothing to do with your change, just mark the pull request as ready for review again: that runs all checks once more.";

const COMMENT_AUTHOR = "github-actions[bot]";
const OPEN_MARKER = "<!-- ares-pull-request-check: open -->";
const FIXED_MARKER = "<!-- ares-pull-request-check: fixed -->";
const MAX_ISSUES_LOOKED_UP = 10;

const template = readFileSync(new URL("../.github/pull_request_template.md", import.meta.url), "utf8");
const trimmedLines = text => text.split(/\r\n|\r|\n/).map(line => line.trim());
// People write "## Tests:" or "**fix**" too.
const plain = text => text.replace(/[*_]/g, "").replaceAll("’", "'").trim().replace(/[\s:#]+$/, "").toLowerCase();
const headingOf = line => /^#{1,6}\s/.test(line) ? plain(line.replace(/^#+/, "")) : undefined;
const boxOf = line => {
    const box = /^[-*+] \[([ x])\] (.*)$/i.exec(line);
    return box && { ticked: box[1] !== " ", label: plain(box[2]) };
};
/** The template's headings, each with the labels of its boxes. */
const choices = new Map();
for (const line of trimmedLines(template)) {
    if (headingOf(line)) choices.set(headingOf(line), []);
    else if (boxOf(line)) [...choices.values()].at(-1).push(boxOf(line).label);
}
// Also without the comment signs, so that a hint does not count as an answer when only those were removed.
const templateLines = new Set(trimmedLines(template).flatMap(line => [line, line.replace("<!--", "").replace("-->", "").trim()]));

/** Removes HTML comments. One that is never closed hides everything after it, as it does on GitHub. */
export function withoutComments(text) {
    let result = "";
    let position = 0;
    while (true) {
        const start = text.indexOf("<!--", position);
        if (start < 0) return result + text.slice(position);
        result += text.slice(position, start);
        const end = text.indexOf("-->", start + 4);
        if (end < 0) return result;
        position = end + 3;
    }
}

/**
 * What the author filled in: per section of the template, which of its boxes are ticked, whether there is anything of
 * their own (a ticked box they added counts) and whether that has a link.
 */
export function parseDescription(body) {
    const text = withoutComments(body ?? "");
    const sections = new Map([...choices.keys()].map(heading => [heading, { ticked: new Set(), answered: false, linked: false }]));
    let heading;
    for (const line of trimmedLines(text)) {
        if (choices.has(headingOf(line))) {
            heading = headingOf(line);
            continue;
        }
        const section = sections.get(heading);
        if (!section) continue;
        if (/https:\/\/\w/i.test(line)) section.linked = true;
        const box = boxOf(line);
        const choice = box && choices.get(heading).find(label => box.label.startsWith(label));
        if (choice) {
            if (box.ticked) section.ticked.add(choice);
        } else if (box ? box.ticked : !templateLines.has(line) && /[\p{L}\p{N}]/u.test(line)) {
            section.answered = true;
        }
    }
    const named = start => sections.get([...choices.keys()].find(name => name.startsWith(start)));
    return {
        text,
        what: named("what changes"),
        kind: named("kind"),
        gameplay: named("gameplay only"),
        extractor: named("extractor only"),
        tests: named("tests"),
        seen: named("seen in the game"),
        usedBy: named("used by"),
    };
}

// A picture or an uploaded file. A link to a clip elsewhere counts in "Seen in the game", whatever the site.
const showsPicture = text => /!\[[^\]\n]{0,300}\]\(https:\/\/|<(?:img|video)\s[^>\n]{0,300}src=.https:\/\/|https:\/\/github\.com\/user-attachments\/assets\/\w/i.test(text);

export const needsLiveTest = description => description.kind.ticked.has("gameplay") && description.seen.ticked.has("not yet");

function descriptionProblems({ text, what, kind, gameplay, extractor, tests, seen, usedBy }) {
    const problems = [];
    const has = name => kind.ticked.has(name);
    if (!what.answered) problems.push("**What changes** is empty. A few sentences are enough.");
    if (!kind.ticked.size) problems.push("**Kind**: please tick at least one box.");
    if (has("gameplay") && !gameplay.ticked.size) {
        problems.push("**Gameplay only**: please tick how you know that the official game does this.");
    }
    if (has("extractor") && !extractor.ticked.size) {
        problems.push("**Extractor only**: please run a full extraction on every map and tick the box once it ran without an error.");
    }
    if (has("extractor") && !extractor.answered) {
        problems.push("**Extractor only**: please write which tables or maps changed, or \"none\".");
    }
    if (!tests.answered) problems.push("**Tests** is empty. Please write what you ran and the result.");
    if (has("gameplay") || has("extractor") || has("fix")) {
        if (seen.ticked.size !== 1) {
            problems.push("**Seen in the game**: please tick one box. \"Not yet\" is completely fine.");
        } else if (seen.ticked.has("yes") && !seen.linked && !showsPicture(text)) {
            problems.push("**Seen in the game** says \"yes\", but there is no screenshot or clip. Please add one there, or tick \"not yet\".");
        }
        if (!usedBy.answered) {
            problems.push("**Used by** is empty. Please write what uses this code already, or which pull request will.");
        }
    }
    return problems;
}

const isTest = path => /(?:^|\/)tests\/|\.test\.mjs$/.test(path);
const isGenerated = path => /^docs\/content-map\/(?:README\.md|overview\.svg|categories\/)/.test(path);
// The two places in Structs where names of the game belong: the names code treats specially, and the replicated classes.
const holdsNames = path => /\/GameNames[^/]*\.cs$|^Structs\/src\/[^/]+\/Replication\//.test(path);

/**
 * Whether the lines added to a C# file are game data typed out: many asset paths or names in literals ("/Game/…",
 * "BP_…"), and next to no logic. The numbers come from comparing data-only pull requests with real features.
 */
export function isGameData(file) {
    if (!file.filename.endsWith(".cs") || holdsNames(file.filename)) return false;
    let code = 0;
    let names = 0;
    let logic = 0;
    for (const added of (file.patch ?? "").split("\n")) {
        const line = added.slice(1).trim();
        if (added[0] !== "+" || !line || line.startsWith("//") || /^[[\](){};,]+$|^(?:using|namespace) /.test(line)) continue;
        code++;
        if (/"(?:[^"]{0,200}\/Game\/|[A-Z]{1,4}_[A-Za-z0-9])/.test(line)) names++;
        if (/^(?:if|for|foreach|while|switch|return|throw|else)\b|=>|\bawait\b/.test(line)) logic++;
    }
    return names >= 5 && (names >= code * 0.04 || names >= 25) && logic < code * 0.05;
}

const linesOf = files => files.reduce((sum, file) => sum + file.additions, 0);
const counted = files => files.filter(file => !isTest(file.filename) && !isGenerated(file.filename));

/** The added lines that count for the size of a pull request: everything but tests and generated files. */
export const addedLines = files => linesOf(counted(files));

function changeProblems(files, hasIssue) {
    const problems = [];
    const added = addedLines(files);
    if (added > MAX_ADDED_LINES && !hasIssue) {
        problems.push(`It adds ${added} lines, not counting tests. Above about ${MAX_ADDED_LINES}, please agree on the approach in an issue first and link it in the description, or split the pull request.`);
    }
    if (linesOf(counted(files).filter(isGameData)) > added * 0.75) {
        problems.push("Most of the added code is game data typed out. ARES reads that from each operator's installation, so please extend ARES-GameDataExtract instead. If this is a mistake, say so in a comment.");
    }
    return problems;
}

/** The numbers of the issues or pull requests of this repository that a text mentions. */
export function mentionedNumbers(text, repository) {
    const short = [`https://github.com/${repository}/issues/`, `${repository}#`]
        .reduce((result, long) => result.replaceAll(long.toLowerCase(), " #"), text.toLowerCase());
    return [...new Set([...short.matchAll(/(?<![\w/&])#(\d{1,9})\b/g)].map(match => Number(match[1])))].slice(0, MAX_ISSUES_LOOKED_UP);
}

export function problemsOf({ description, files, hasIssue, otherOpen }) {
    const problems = [...descriptionProblems(description), ...changeProblems(files, hasIssue)];
    if (otherOpen >= MAX_OPEN) {
        problems.push(`You have more than ${MAX_OPEN} open pull requests. Please close some or turn them into drafts, then mark this one as ready for review again.`);
    }
    return problems;
}

export function openComment(problems, isDraft, repository) {
    return [
        OPEN_MARKER,
        isDraft
            ? "Thanks for the pull request! Something is left to do before a review, so it is a draft for now:"
            : "Thanks for the pull request! Something is left to do before a review. Please turn it into a draft until this is done:",
        "",
        ...problems.map(problem => `- ${problem}`),
        "",
        ...problems.some(problem => problem.includes("is empty")) ? ["Text inside a `<!-- hint -->` is invisible, so please write below it.", ""] : [],
        ...problems.some(problem => problem.includes(" failed: ")) ? [RETRY_HINT, ""] : [],
        "Edit the description or push a change, and this comment is updated. Once nothing is left, mark the pull request as ready for review. "
            + `The rules are in [CONTRIBUTING.md](https://github.com/${repository}/blob/main/CONTRIBUTING.md#pull-requests).`,
    ].join("\n");
}

export const fixedComment = [
    FIXED_MARKER,
    "Everything is done, thank you! If this pull request is still a draft, mark it as ready for review whenever you like. "
        + "All checks then run once more, with the inspections that drafts skip.",
].join("\n");

/** GitHub's API with the workflow's token. */
export function connect({ token, api = "https://api.github.com", graphql = "https://api.github.com/graphql" }) {
    async function request(method, url, body) {
        const response = await fetch(url, {
            method,
            headers: { authorization: `Bearer ${token}`, accept: "application/vnd.github+json", "x-github-api-version": "2022-11-28" },
            body: body && JSON.stringify(body),
        });
        if (!response.ok) {
            throw Object.assign(new Error(`${method} ${new URL(url).pathname} answered ${response.status}`), { status: response.status });
        }
        return response.status === 204 ? undefined : response.json();
    }
    return {
        get: path => request("GET", api + path),
        send: (method, path, body) => request(method, api + path, body),
        async all(path) {
            const items = [];
            for (let page = 1; ; page++) {
                const found = await request("GET", `${api}${path}?per_page=100&page=${page}`);
                items.push(...found);
                if (found.length < 100) return items;
            }
        },
        async mutate(query, variables) {
            const answer = await request("POST", graphql, { query, variables });
            if (answer.errors?.length) throw new Error(answer.errors[0].message);
        },
    };
}

async function isIssue(github, repository, number) {
    try {
        return !(await github.get(`/repos/${repository}/issues/${number}`)).pull_request;
    } catch (error) {
        if (error.status === 404 || error.status === 410) return false;
        throw error;
    }
}

async function mentionsIssue(github, repository, text) {
    for (const number of mentionedNumbers(text, repository)) {
        if (await isIssue(github, repository, number)) return true;
    }
    return false;
}

/** How many other pull requests of the same author are open and no drafts. More than the limit need not be exact. */
async function otherOpenPulls(github, repository, pull, log) {
    const query = encodeURIComponent(`repo:${repository} is:pr is:open draft:false author:${pull.user.login}`);
    try {
        const { items } = await github.get(`/search/issues?q=${query}&per_page=${MAX_OPEN + 1}`);
        return items.filter(item => item.number !== pull.number).length;
    } catch (error) {
        log(`::warning::Could not count the author's open pull requests: ${error.message}`); // the search has a low rate limit
        return 0;
    }
}

/** Turns the pull request into a draft; false when GitHub refuses that to the workflow's token. */
async function convertToDraft(github, pull, log) {
    try {
        await github.mutate("mutation($id: ID!) { convertPullRequestToDraft(input: { pullRequestId: $id }) { clientMutationId } }", { id: pull.node_id });
        return true;
    } catch (error) {
        log(`::warning::Could not turn the pull request into a draft: ${error.message}`);
        return false;
    }
}

async function syncLabel(github, issue, pull, wanted, log) {
    if (pull.labels.some(label => label.name === LIVE_TEST_LABEL) === wanted) return;
    try {
        if (wanted) await github.send("POST", `${issue}/labels`, { labels: [LIVE_TEST_LABEL] });
        else await github.send("DELETE", `${issue}/labels/${encodeURIComponent(LIVE_TEST_LABEL)}`);
    } catch (error) {
        log(`::warning::Could not change the label "${LIVE_TEST_LABEL}": ${error.message}`);
    }
}

/**
 * The open pull request to main that a workflow run belongs to, while the run's commit is still its newest. GitHub does
 * not say it for pull requests from forks, so it is looked up by the run's repository and branch.
 */
export async function findPull(github, repository, runId) {
    const run = await github.get(`/repos/${repository}/actions/runs/${runId}`);
    if (!run.head_repository) return undefined; // the fork was deleted
    const head = encodeURIComponent(`${run.head_repository.owner.login}:${run.head_branch}`);
    const pulls = await github.get(`/repos/${repository}/pulls?state=open&base=main&head=${head}`);
    return pulls.find(pull => pull.head.sha === run.head_sha && pull.head.repo?.id === run.head_repository.id)?.number;
}

/** When a pull request was last marked as ready for review, or undefined if it never was a draft. */
async function lastMarkedReady(github, issue) {
    return (await github.all(`${issue}/events`)).filter(event => event.event === "ready_for_review").map(event => event.created_at).sort().at(-1);
}

/**
 * What the newest run of each workflow says about the pull request's newest commit: the failures as problems, and
 * whether all of them passed. Runs from before it was last marked as ready don't count: that started new ones, and an
 * old failure must not turn it into a draft again.
 */
async function runResults(github, repository, pull, issue) {
    const readyAt = pull.draft ? undefined : await lastMarkedReady(github, issue);
    const since = readyAt > RULES_START ? readyAt : RULES_START;
    const failures = [];
    let passed = true;
    for (const { file, name, jobs } of WORKFLOWS) {
        const { workflow_runs: runs } = await github.get(
            `/repos/${repository}/actions/workflows/${file}/runs?head_sha=${pull.head.sha}&event=pull_request&per_page=100`);
        const newest = runs.filter(run => run.head_branch === pull.head.ref && run.head_repository?.id === pull.head.repo?.id)
            .sort((a, b) => b.run_number - a.run_number)[0];
        const finished = newest?.status === "completed" && newest.run_started_at >= since;
        passed &&= finished && newest.conclusion === "success";
        if (!finished || !FAILURES.has(newest.conclusion)) continue;
        const { jobs: ran } = await github.get(`/repos/${repository}/actions/runs/${newest.id}/jobs?per_page=100`);
        const failed = jobs.filter(job => ran.some(({ name, conclusion }) => name === job && FAILURES.has(conclusion)));
        const link = `[see the run](https://github.com/${repository}/actions/runs/${newest.id})`;
        failures.push(`**${name}** failed: ${[...failed.map(job => `\`${job}\``), link].join(", ")}.`);
    }
    return { failures, passed };
}

async function ruleProblems(github, repository, pull, issue, log) {
    const description = parseDescription(pull.body);
    await syncLabel(github, issue, pull, needsLiveTest(description), log);
    if (pull.labels.some(label => label.name === WAIVED_LABEL)) return [];
    const files = await github.all(`/repos/${repository}/pulls/${pull.number}/files`);
    return problemsOf({
        description,
        files,
        hasIssue: addedLines(files) > MAX_ADDED_LINES && await mentionsIssue(github, repository, description.text),
        otherOpen: await otherOpenPulls(github, repository, pull, log),
    });
}

/**
 * Checks one pull request as it is now, whatever started this: so nothing is lost when a newer run takes the place of a
 * waiting one.
 */
export async function check(github, repository, number, log = console.log) {
    const pull = await github.get(`/repos/${repository}/pulls/${number}`);
    if (pull.state !== "open") {
        log("The pull request is closed.");
        return;
    }
    async function report(state, description) {
        log(description);
        await github.send("POST", `/repos/${repository}/statuses/${pull.head.sha}`, {
            state, description, context: STATUS, target_url: `https://github.com/${repository}/blob/main/CONTRIBUTING.md#pull-requests`,
        });
    }
    if (pull.user.login === "dependabot[bot]") return report("success", "Nothing to check on a dependency update.");

    const issue = `/repos/${repository}/issues/${number}`;
    const comment = (await github.all(`${issue}/comments`)).find(({ user, body }) => user?.login === COMMENT_AUTHOR
        && (body.startsWith(OPEN_MARKER) || body.startsWith(FIXED_MARKER)));
    const wasOpen = comment?.body.startsWith(OPEN_MARKER) ?? false;
    if (pull.draft && !wasOpen) return report("success", "Drafts are checked once they are ready for review.");

    const isOld = pull.created_at < RULES_START;
    const broken = isOld ? [] : await ruleProblems(github, repository, pull, issue, log);
    const { failures, passed } = await runResults(github, repository, pull, issue);
    const problems = [...broken, ...failures];
    for (const problem of problems) log(problem);
    if (broken.length) await report("failure", "Something is left to do, see the comment in the pull request.");
    else await report("success", isOld ? "Opened before the rules." : "Everything is there.");

    let current = comment;
    async function write(body) {
        if (!current) current = await github.send("POST", `${issue}/comments`, { body });
        else if (current.body !== body) current = await github.send("PATCH", `/repos/${repository}/issues/comments/${current.id}`, { body });
    }
    if (problems.length) {
        // The comment comes first: a draft without one would look like the author's own choice to the next run.
        const refused = openComment(problems, false, repository);
        if (pull.draft || current?.body !== refused) await write(openComment(problems, true, repository));
        if (!pull.draft && !await convertToDraft(github, pull, log)) await write(refused);
    } else if (wasOpen && (passed || !comment.body.includes(RETRY_HINT))) {
        await write(fixedComment); // one about failed checks stays until their new runs have passed
    }
}

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
    const { RUN_ID, PR_NUMBER, GITHUB_REPOSITORY, GITHUB_TOKEN, GITHUB_OUTPUT, GITHUB_API_URL, GITHUB_GRAPHQL_URL } = process.env;
    if (!/^\d+$/.test(RUN_ID ?? PR_NUMBER ?? "") || !GITHUB_REPOSITORY || !GITHUB_TOKEN) {
        throw new Error("RUN_ID or PR_NUMBER, GITHUB_REPOSITORY and GITHUB_TOKEN are needed.");
    }
    const github = connect({ token: GITHUB_TOKEN, api: GITHUB_API_URL, graphql: GITHUB_GRAPHQL_URL });
    if (RUN_ID) {
        const number = await findPull(github, GITHUB_REPOSITORY, RUN_ID);
        console.log(number ? `Pull request #${number}` : "No open pull request to main has this run's commit as its newest.");
        if (number) appendFileSync(GITHUB_OUTPUT, `number=${number}\n`);
    } else {
        await check(github, GITHUB_REPOSITORY, Number(PR_NUMBER));
    }
}
