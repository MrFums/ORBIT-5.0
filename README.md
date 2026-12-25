<p align="center">
  <img src="branding/orbit-5.0-logo.webp" width="130" alt="ORBIT for SPT 5" />
</p>

<h1 align="center">ORBIT for SPT 5</h1>

> ⚠️ **This branch isn't properly tested yet.** It's the 4.1 and 5.0 versions put together in one source. Both build and the automated tests give the same results as before, but nobody has played a raid with either one, and Fika co-op hasn't been tried at all. If you just want to play, get the [release](https://github.com/MrFums/ORBIT-for-SPT-5/releases) instead.

ORBIT gives the bots something to do. PMCs go after quests, loot, rush spawns and bosses, camp extracts, hunt airdrops and leave when they've got what they came for. Scavs roam and loot. Ghost Mode puts bots that are far away from you into a much cheaper simulation, so the raid carries on around you without eating your fps.

This is [Chazut's ORBIT](https://github.com/Chazut/ORBIT) moved over to SPT 5.0. I look after this version, Chazut looks after the 4.1 one. If you find a bug on 5.0, please report it [here](https://github.com/MrFums/ORBIT-for-SPT-5/issues) and not to Chazut.

ORBIT for SPT 5, 1.0.0. What changed since the SPT 4.1 version is in the [changelog](CHANGELOG.md).

## Installing

You need the official [BigBrain](https://sp-mod.com/mod/902/bigbrain) 2.0.0 and [Pathing Fixes](https://github.com/MrFums/PathingFixes-SPT5). Extract all three zips into your SPT folder and start a raid.

SAIN is optional. Without it, bots fight with the game's own AI. If you do use it, turn SAIN's extraction off so the two don't fight over who leaves.

With Fika, everyone needs the same ORBIT version, and so does the headless. It's built in, so there's no separate addon. If you still have an old `Orbit.Fika.dll`, delete it. A co-op raid with two or more players hasn't been tested yet.

Don't run it with Questing Bots, Looting Bots, Phobos, or any other mod that limits or sleeps bots.

## Coming from 4.1

Your settings, presets and zones carry over. If you had a Customs, Interchange or Lighthouse map mod on 4.1, the zones you made for it are now used for the normal map, since that's the same layout. Have a quick look at your own zones in the zone editor before you play.

## Settings

There's a full [guide](https://github.com/MrFums/ORBIT-for-SPT-5/wiki) covering every feature and setting.

Everything is in the web page at `https://127.0.0.1:6969/orbit` while the server is running, or press F12 in game and click **Open web config UI**. Most changes apply next raid. The vanilla switches on the Factions page need a game restart.

To send bots somewhere, like a quest spot you're stuck on, open the zone editor, pick the map and double-click where you want them. Force is how hard it pulls, radius is how far away it reaches.

If you don't want ORBIT touching a faction at all, turn on its Vanilla switch on the Factions page.

## Reporting a bug

Turn Quiet logging off in F12, play until it happens again, then click **Create debug ZIP** and attach that file to the report. The map, the bot's name and roughly when it happened help a lot.

## Building it

The 4.1 and 5.0 versions come from the same source. Put your SPT folder's path in `spt-path.txt` (5.0) or `spt41-path.txt` (4.1) next to `build.ps1`, and run `.\build.ps1`. It builds both, or add `-Spt 4.1` or `-Spt 5.0` for just one. You need the .NET 10 SDK, and Fika has to be installed in that SPT folder. The zips end up in `dist`.

In the code, `#if SPT5` and `#if SPT41` mark what's different, and a file that's only for one version has it in its name, like `OrbitJson.Spt41.cs`. How to run the tests is in [TESTING.md](TESTING.md), and the 4.1 readme is [here](README-4.1.md).

## Credits

ORBIT is made by [Chazut](https://github.com/Chazut), who also wrote about [how it came about and how AI was used to write it](README-4.1.md#about-orbit). This port was made with AI as well.

It's built on [Phobos](https://sp-mod.com/user/72916/jankytheclown) by Janky, MIT licensed and used with their [permission](https://i.imgur.com/ifGx54S.png). Quest routing was inspired by [Questing Bots](https://sp-mod.com/mod/1109/questing-bots) by danW. ORBIT started out using [Looting Bots](https://sp-mod.com/mod/812/looting-bots) by Skwizzy and ArchangelWTF, and that part has since been rewritten from scratch. The area roaming sliders are by [Andrewgdewar](https://github.com/Andrewgdewar), BigBrain is by DrakiaXYZ, SAIN is by Solarint, ArchangelWTF and DrakiaXYZ, and the maps in the editor come from [tarkov.dev](https://tarkov.dev).

If you like ORBIT, [buy Chazut a coffee](https://ko-fi.com/chazut).

MIT license.
