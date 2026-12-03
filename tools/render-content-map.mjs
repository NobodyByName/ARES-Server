import { readFileSync, writeFileSync, mkdirSync } from "node:fs";
import { dirname, join } from "node:path";
import { fileURLToPath } from "node:url";
import { createContext, runInContext } from "node:vm";

const directory = join(dirname(fileURLToPath(import.meta.url)), "../docs/content-map");
const context = createContext({});
runInContext(readFileSync(join(directory, "content.js"), "utf8"), context);
runInContext(readFileSync(join(directory, "map.js"), "utf8"), context);
const map = context.AresContentMap;
const { root, nodes, ids } = map.index(context.AresContent);
const problems = map.validate(nodes, ids);
if (problems.length) throw new Error(`Content map rules broken:\n${problems.join("\n")}`);
const outputs = new Map();
const check = process.argv.includes("--check");
const slug = node => node.name.toLowerCase().replace(/[^a-z0-9]+/g, "-").replace(/^-|-$/g, "");
const anchor = node => "content-" + node.key.replaceAll("/", "-");
const cell = value => String(value).replaceAll("|", "\\|").replaceAll("\n", " ");
const overview = (node, link) => map.svg(node, 1000, 650, { link });
const overviewNote = "Each small cell is one content piece, coloured by [status](" + "STATUS_LINK" + "). Group sizes are balanced for readability.\n";
const categoryOf = node => {
    let category = node;
    while (category.parent !== root) category = category.parent;
    return category;
};
const link = node => `${slug(categoryOf(node))}.md#${anchor(node)}`;
const details = piece => {
    const waiting = (piece.waitingOn || []).map(id => `[${cell(ids.get(id).name)}](${link(ids.get(id))})`);
    return [piece.note ? cell(piece.note) : "", waiting.length ? `Waiting on: ${waiting.join(", ")}.` : ""].filter(Boolean).join(" ");
};
const statusRules = [
    "## Statuses", "",
    "An entry is judged on what it does itself. Mechanics that many entries share (crafting, PvP, quests…) are entries of their own under Core mechanics, and an entry that only waits on them names them.", "",
    "| Status | Meaning |", "| --- | --- |",
    "| Not assessed | Nobody has checked it yet. |",
    "| Not implemented | Checked; nothing works yet. |",
    "| Present | The server knows and handles it, but it does nothing yet (an item can be held and carried, but not used). |",
    "| Working | Its main behaviour works; some of its own parts are missing. |",
    "| Almost complete | Everything it does itself works; what is left waits on other entries, which it names. |",
    "| Done | Nothing is left. |", "",
    "What an entry does itself, by kind:", "",
    "| Kind | Its own behaviour |", "| --- | --- |",
    "| Material, trinket, key, study item | Held, stacked, weighed, valued and sold, carried in raids, found in loot, brought home; a key also opens its door. |",
    "| Consumable, gadget, throwable | The above, plus its effect in a raid. |",
    "| Weapon | The above, plus drawing, firing, reloading and damage. |",
    "| Shield, augment | The above, plus equipping it and its protection or loadout frame. |",
    "| Blueprint | The above, plus learning it. |",
    "| Map | Loading in, moving, looting and extracting on it. |",
    "| ARC | Spawning, moving, noticing players, attacking, taking damage and dying. |",
    "| Mechanic | The behaviour it names. |", "",
];
outputs.set("overview.svg", overview(root, node => `categories/${slug(categoryOf(node))}.md`));
const index = ["# ARES content map", "", "[Back to ARES-Server](../../README.md) · [Current server support](support.md)", "", "![ARES content overview](overview.svg)", "", overviewNote.replace("STATUS_LINK", "#statuses"), "## Explore content", ""];
for (const category of root.children) {
    const file = slug(category);
    index.push(`- [${category.name}](categories/${file}.md)`);
    outputs.set(`categories/${file}.svg`, overview(category, node => `${file}.md#${anchor(node)}`));
    const lines = [`# ${category.name}`, "", "[All content](../README.md) · [Current server support](../support.md)", "", `![${category.name} content map](${file}.svg)`, "", overviewNote.replace("STATUS_LINK", "../README.md#statuses")];
    function section(node, depth) {
        if (node.children) {
            if (depth) lines.push(`<a id="${anchor(node)}"></a>`, "", `${"#".repeat(Math.min(depth + 1, 6))} ${node.name}`, "");
            const pieces = node.children.filter(child => !child.children);
            if (pieces.length) {
                lines.push("| Content | Status | Details |", "| --- | --- | --- |");
                for (const piece of pieces) lines.push(`| <a id="${anchor(piece)}"></a>${cell(piece.name)} | ${map.labels[piece.status]} | ${details(piece)} |`);
                lines.push("");
            }
            for (const child of node.children) if (child.children) section(child, depth + 1);
        }
    }
    section(category, 0);
    outputs.set(`categories/${file}.md`, lines.join("\n").trimEnd() + "\n");
}
index.push("", ...statusRules, "## Interactive view", "", "Open the [interactive view](https://nobodybyname.github.io/ARES-Server/content-map/), or open `index.html` in a browser from a checkout, to use zoomable groups, content selection and direct links to entries. All required scripts and styles are included; no server or external downloads are needed locally.", "", "## Updating the map", "", "Edit the labels, statuses, notes and `waitingOn` ids in `content.js` (an entry another one waits on carries an `id`), then run:", "", "```sh", "node tools/render-content-map.mjs", "node tools/render-content-map.mjs --check", "```", "", "The interactive view, README image and category pages use the same content tree.", "");
outputs.set("README.md", index.join("\n"));

for (const [file, text] of outputs) {
    const path = join(directory, file);
    if (check) {
        if (readFileSync(path, "utf8") !== text) throw new Error(`Outdated content map: ${file}`);
    } else {
        mkdirSync(dirname(path), { recursive: true });
        writeFileSync(path, text);
    }
}
console.log(`${check ? "Verified" : "Wrote"} ${outputs.size} content-map files (${root.count} content pieces).`);
