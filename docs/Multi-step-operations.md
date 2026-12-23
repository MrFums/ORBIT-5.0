# Multi-step operations

Some destinations need more than a walk to a point. ORBIT can activate power, operate a switch or reader, open a door, loot and then regroup or extract.

## Included operations

| Map | Operation | Main stages |
|---|---|---|
| Interchange | KIBA | Power, optional alarm disable, outer and inner access, loot. |
| Interchange | ULTRA Medical | Power, medical-room access, loot. |
| Interchange | Object 21WS | Power, card reader, loot. |
| Interchange | Saferoom loot | Power, optional alarm disable, urinal switch, 11SR reader, loot. |
| Interchange | Object 14 | Power, access to Saferoom, Object 14 lever, wait for its door, loot. |
| Interchange | Saferoom extraction | Access chain, loot, regroup inside, close where possible, extract. |
| Reserve | D-2 | Bunker power, gate button, wait for gate, extract. |
| Reserve | Bunker Hermetic Door | Lever activation, reach the active exit. |
| Customs | ZB-013 | Warehouse power, Factory-door access, extract. |
| Labs | Main elevator | Power, call, wait for the car, floor button, extract. |
| Labs | Med elevator | Power, call, wait for the car, floor button, extract. |
| Labs | Hangar gate | Console, extract. |
| Labs | Parking gate | Console, optional alarm disable, extract. |
| Labs | Water collector | Pump button, extract. |
| Labs | Lights off | Lights switch on the technical level. |

PlayerScavs can be enabled for the system, but **never select operations marked as requiring a key or keycard**. In this catalogue, the Reserve and Labs operations are the credential-free routes. Prepared extractions are for PMCs only and every loot room needs a key, so turning the Labs lights off is the only operation a PlayerScav can take today. Other eligibility rules still apply.

## Labs lights off

Once per Labs raid there is a **20% chance** that turning the lights off is offered as an objective. If a squad takes it, they walk to the switch on the technical level and the main lights go out. Emergency lights stay on, so bring night vision.

Change the chance under **Multi-step objectives > Labs blackout**. 0% turns it off. The `labs-lights` weight only decides how often a squad picks it once it is offered.

## Settings

The system, PMC gate and PlayerScav gate default ON. Every operation has a weight; **0 disables that operation's selection**. Personality settings define the chance for a loot main, a prepared extraction and optional alarm disabling.

Defaults are **600 s step timeout**, **90 s loot duration** and **45 s regroup timeout**. Customs has an additional prepared-extraction multiplier of **0.5** and nearby ordinary-exit distance of **50 m**. These influence selection; they do not change the exit's game rules.

## Keys and physical interaction

This is a simulated access capability for eligible bots. The operation invokes the native unlock/card-success path **without creating or consuming an inventory key/card**. It does not mean that every bot carries the key as loot.

Power and the sequence are still meaningful. The actor must reach the correct interaction position with physical reach and obstruction checks. A bot underneath ULTRA cannot use the reader through the floor. Protected powered doors are kept out of generic forced-unlock and Marked Rush paths.

## Technical deep dive

On Labs, a PMC squad with no ordinary exit takes one of the power operations even after a failed personality roll, as Reserve squads do. `MultiStepCatalog` resolves known scene IDs at raid initialization and builds steps of type **Switch, Access, Wait, Loot, Regroup or Extract**. If a required object is missing, the operation is unavailable and logged. The catalogue is not a general editor for arbitrary new access chains.

`OperationPlan` chooses an actor, assigns supporting squad positions and advances only when the current stage is satisfied. Routes can use connected intermediate approaches, floor-aware searches and bounded retry state. Access to a card reader uses its proxy interaction position rather than the door centre alone.

`OperationInteraction` tracks the actor and operation ownership through asynchronous native animations. It waits for the object to settle, limits retries and can restore only the door transition it still owns. A new human/native interaction supersedes old cleanup; ORBIT must not overwrite it. Native switch chains are allowed to complete.

Operation state is integrated with ordinary loot and extraction rather than faking success by removing the bot at the destination. Conditional exit status is rechecked. The built-in [Fika support](Fika.md) synchronizes the resulting supported switch and door interactions.

## Limitations

Custom map changes can move or replace these objects. Approach recovery helps, but does not guarantee every overhaul has identical scene IDs and navigation. A new Marked room is not a substitute for authoring a new powered operation. Train and item-gated exits outside supported handling remain separate limitations.

## Source references

These are the files behind this page.

- [Orbit/Systems/MultiStepCatalog.cs](../Orbit/Systems/MultiStepCatalog.cs)
- [Orbit/Systems/OperationPlan.cs](../Orbit/Systems/OperationPlan.cs)
- [Orbit/Systems/OperationInteraction.cs](../Orbit/Systems/OperationInteraction.cs)
- [Orbit/Navigation/OperationSwitchReach.cs](../Orbit/Navigation/OperationSwitchReach.cs)
- [Shared/MultiStepSettings.cs](../Shared/MultiStepSettings.cs)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
