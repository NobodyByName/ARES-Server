"""What earns a learning ARC something and what costs it something, for each decision. A recipe says how much each counts.

The kinds of rewards are those legged robots usually learn with: following an order of speed through a bell curve, and costs for
falling, effort, hard landings, jerky joints, sliding feet and touching the ground with the body (Hwangbo et al. 2019, "Learning agile
and dynamic motor skills for legged robots"; Rudin et al. 2021, "Learning to walk in minutes"). The sizes are ours.
"""

import torch

from field import BEGAN, FEET_UNIT, FELL, SPIN, UP, VELOCITY, VELOCITY_UNIT, feet_at, touches_at


class Rewards:
    """Of an ARC with so many feet. The steps of a recipe say what counts as hurried: a foot that is in the air for less than "air" seconds,
    or lands again less than "apart" seconds after it did before. Where its feet are at rest is told in centimetres from its body."""

    def __init__(self, names, seconds, feet, steps, rest):
        self._at, self._seconds, self._feet, self._touches, self._rest = names, seconds, feet, touches_at(feet), rest[:, :2] / 100
        self._least, self._apart = steps.get("air", 0.33), steps.get("apart", 1.2)
        self._air, self._since = None, None

    def steps(self, felt, states, goes):
        """Two rewards for each foot that lands. They say nothing about which foot, how high or when.

        The first one is for how much longer than the least it was in the air, up to twice that. The second one makes hurried steps cost
        something: when it landed sooner after it did before than a calm one, however long of that it stood.
        """
        stands = felt[:, self._touches] > 0
        if self._air is None:
            self._air, self._since = torch.zeros(stands.shape, device=felt.device), torch.full(stands.shape, torch.nan, device=felt.device)
        landed = stands & (self._air > 0)
        steps = torch.where(landed, (self._air - self._least).clamp(max=self._least), 0)
        # Nobody knows when it landed before the first time.
        calm = torch.where(landed & self._since.isfinite(), (self._since - self._apart).clamp(-self._apart / 2, 0), 0)
        began = (states == BEGAN).unsqueeze(1)
        self._air = torch.where(stands | began, 0, self._air + self._seconds)
        self._since = torch.where(began, torch.nan, torch.where(landed, 0, self._since) + self._seconds)
        return {"steps": steps.sum(1) * goes, "calm": calm.sum(1) * goes}

    def strayed(self, felt):
        """How far its feet are from where they are at rest, seen from its body and along the ground, in metres."""
        return (felt[:, feet_at(self._feet)].unflatten(1, (self._feet, 3))[:, :, :2] * (FEET_UNIT / 100) - self._rest).norm(dim=2).mean(1)

    def parts(self, reports, states, level, felt, actions, before):
        """Every kind of reward by its name, one value for each ARC, before it is weighted. Costs count from 0 on, with a minus."""
        def told(name):
            return reports[:, self._at[name]]

        wanted, along, aside = told("wanted"), told("along"), told("aside")
        goes = wanted > 0
        off = torch.where(goes, along - wanted, along)
        return {
            # 1 at the speed it was told, and a little for getting nearer to it from far off.
            "speed": torch.exp(-(off / 60).square()) * 0.75 + 0.25 * torch.where(goes, (along / wanted.clamp(min=1)).clamp(-1, 1), torch.exp(-along / 200)),
            # The share of the speed it was told that it has, so that the first slow steps already count.
            "pace": torch.where(goes, (along / wanted.clamp(min=1)).clamp(-1, 1), 0),
            **self.steps(felt, states, goes),
            # How full the strides are that end now: nothing for less than six tenths of a full one, and a quarter for eight tenths. Otherwise
            # many short ones would be worth nearly as much as one that is full.
            "stride": ((reports[:, self._at["firstStride"]:self._at["firstStride"] + self._feet] - 0.6).clamp(min=0) / 0.4).square().sum(1),
            "aside": -(aside / 100).square().clamp(max=9),
            "facing": told("facing"),
            # How far it is turned off what it should face, in radians. "facing" hardly tells the last 30 degrees apart; here each counts the same.
            "aim": -told("facing").clamp(-1, 1).acos(),
            "alive": torch.ones_like(wanted),
            "fell": -(states == FELL).float(),
            "work": -told("work") / 100,
            "pull": -told("pull"),
            "landing": -told("landing").clamp(max=10),
            "jerk": -(actions - before).square().mean(1),
            "extreme": -(actions.abs() - 0.8).clamp(min=0).square().mean(1),
            "slide": -told("slide") / 100,
            # Feet that swing higher than a metre over those that carry it, on level ground: elsewhere a ledge can need it.
            "lift": torch.where(level, -told("lift").clamp(max=4), 0),
            # Feet that come down faster than one that is dropped.
            "stomp": -told("stomp").clamp(max=100),
            # Legs that pull while their foot is in the air, the knees twice, instead of swinging by their weight.
            "swing": -told("swing"),
            "scrape": -told("scrape"),
            "tilt": -felt[:, UP][:, :2].square().sum(1),
            "sway": -felt[:, SPIN].square().sum(1),
            "rise": -(felt[:, VELOCITY][:, 2] * VELOCITY_UNIT / 100).square(),
            # Its middle nearer to its lowest foot than it stands.
            "crouch": -(1 - told("height")).clamp(min=0).square(),
            # Its middle nearer to or farther from its lowest foot than it stands: nobody walks on stilts.
            "height": -(1 - told("height")).square().clamp(max=1),
            # Standing on all feet, as they are at rest.
            "still": -torch.where(goes, 0.0, actions.square().mean(1)),
            # How many metres its feet are from where they are at rest, on average, while it stands: who only twists its body to face something
            # has to step until its legs are straight again. In metres and not squared, so that the last bit counts too.
            "stance": -torch.where(goes, 0.0, self.strayed(felt)),
        }

    def total(self, parts, weights):
        unknown = set(weights) - set(parts)
        if unknown:
            raise ValueError(f"The recipe rewards what there is not: {', '.join(sorted(unknown))}")
        return sum(parts[name] * weight for name, weight in weights.items())
