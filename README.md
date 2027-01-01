# RPGFramework.Core

The centre of an RPG Framework game. Core switches between the game's modules, such as the title screen, the field and
battle, each in a scene of its own. It also owns what every module shares:

- the game's variables and the memory they live in;
- saves and settings;
- input routing and dialogue windows;
- transitions, system sounds and the update loop.

Requires Unity 6000.7 or newer, the Input System, Unity.Mathematics, RPGFramework.Audio, RPGFramework.DI,
RPGFramework.Hashing, RPGFramework.Localisation and RPGFramework.Core.SharedTypes. It works with any render
pipeline: its transitions are drawn with UI Toolkit, though the Subtractive Transition needs URP (below).

---

## Installation

Add these lines to the `dependencies` in your project's `Packages/manifest.json`: Core's own line, and one for every
framework package it uses, each at its release. Unity's Package Manager fetches a git package's dependencies only from a
registry, never from their repositories, so they must be listed too. If another package's list has already added a line,
it is the same line. The Input System, Unity.Mathematics and Burst come with Unity and need no line.

```json
"com.rpgframework.audio": "https://github.com/KandyMan1990/RPGFramework.Audio.git#v8.2.0",
"com.rpgframework.core": "https://github.com/KandyMan1990/RPGFramework.Core.git#v0.12.0",
"com.rpgframework.core.sharedtypes": "https://github.com/KandyMan1990/RPGFramework.Core.SharedTypes.git#v0.4.0",
"com.rpgframework.di": "https://github.com/KandyMan1990/RPGFramework.DI.git#v7.1.0",
"com.rpgframework.hashing": "https://github.com/KandyMan1990/RPGFramework.Hashing.git#v3.0.0",
"com.rpgframework.localisation": "https://github.com/KandyMan1990/RPGFramework.Localisation.git#v4.2.1"
```

---

## Modules

A module is a scene and its `IModule`, which a component in that scene binds. Each has a byte id. Your game supplies an
**`IModuleDatabase`**, giving each id its module's interface and the name of its scene, which must be in the build's scene
list. An id it has no module for is refused in the editor, and in a player takes its last case, as a router names only
ids the game has:

```csharp
public sealed class GameModuleDatabase : IModuleDatabase
{
    ModuleDefinition IModuleDatabase.GetModule(byte moduleId)
    {
        switch (moduleId)
        {
            case FieldConstants.MODULE_ID:
                return new ModuleDefinition(typeof(IFieldModule), "FieldModule");
            case MenuConstants.MODULE_ID:
#if !UNITY_EDITOR
            default:
#endif
                return new ModuleDefinition(typeof(IMenuModule), "MenuModule");
#if UNITY_EDITOR
            default:
                throw new ArgumentOutOfRangeException(nameof(moduleId), moduleId, null);
#endif
        }
    }
}
```

**A player build checks the modules first**: it is refused when a scene a module runs in is not in the build's scene
list (the build profile's own, where it has one), the database made through its parameterless constructor and asked for
every id.

Start the game from a component in your first scene:

```csharp
ICoreModule core = await CoreModuleFactory.Create(m_GlobalInstaller, SplashScreenModuleId);

await core.StartAsync();
```

`Create` builds the global container, binding your global installer's services and then Core's, and runs its
`Bootstrap`. `StartAsync` enters the first module.

**Modules are a stack.** The bottom one is where the game is — the title, a field — and a module can open over it, as
the menu does over the field: the field stays loaded, suspended, and carries on exactly as it was when the menu closes.
A module finishing tells Core what happened, as a byte its shared types define, and **your module router** decides
what follows:

```csharp
await core.RequestModuleChangeAsync(FieldOutcomes.OPEN_MENU);
```

The router answers with a `ModuleChange`, which Core carries out:

| Change | What happens |
| --- | --- |
| `Over` | the module on top is suspended (`OnSuspendAsync`), and the next one's scene loads beside it |
| `Close` | the module on top exits and its scene unloads; the one under it resumes (`OnResumeAsync`) |
| `Replace` | the module on top exits and its scene unloads; the next one's loads in its place |
| `Clear` | every module exits, top first, and the next one's scene loads alone |

Each loaded module gets a scene container built from its scene's `SceneInstallerMonoBehaviour`, falling back to the
global one, and is resolved from it; its `IDIResolver` is that container. A module finds its own objects through
**`IModuleScene`**, bound in its container, rather than searching every scene, since others can be loaded beside it, and
awaits its UI's root from `FindUIRootAsync` as it enters: a **Panel Renderer** has none until Unity builds it, later in
the frame the scene loads. A change says how the next module is entered — `ModuleEntries.NEW`, or `RETURN` to one a
battle replaced, which carries on from what it kept — and the module gets it in `OnEnterAsync`.

**Every change happens under a covered screen.** Core covers the screen before it touches a module, carries the change
out, and reveals the module on top, then tells it so with **`OnRevealed`**: that is where a module starts anything the
player should see from its beginning. Routed input reaches modules again as the reveal starts, so a module that should
take none while it plays — a menu — turns its own input on in `OnRevealed`, and one the player may act in as it appears
— a field, walked into as it fades in — turns it on as it enters. `OnRevealed` is not called when the module's own cover
took over the reveal. A module does not fade itself for a change. Changes run one at a time: one asked for during
another waits for it, and is routed from whichever module is then on top.

**A module binds its own types**, from a component in its scene that implements **`IModuleBindings`**, so it is built
fresh on every entry and goes with its scene. Core runs your scene installer first, then the module's bindings, each
only where nothing is bound yet: your scene installer binds what is your game's — a generated database, a config — and
binding one of a module's interfaces there replaces the module's own. **Every module scene needs both**, the
`SceneInstallerMonoBehaviour` with your installer, even one that binds nothing, and the module's component; a scene
missing either throws as the module loads in the editor, and a player build holding one is refused. A module of your own
implements `IModuleBindings` on a component in its scene, as the framework's do. **One with a UI says so on that
component**, and a build then refuses its scene without a Panel Renderer that is on and has Panel Settings, for which
the editor logs an error as the module enters:

```csharp
[RequireComponent(typeof(PanelRenderer))]
internal sealed class ShopModuleMonoBehaviour : MonoBehaviour, IModuleBindings
```

```csharp
async Task IModule.OnEnterAsync(byte entry)
{
    VisualElement root = await m_ModuleScene.FindUIRootAsync();
}
```

**Bind an `IModuleRouter` in your global installer.** RPGFramework.ModuleRouter's `DefaultModuleRouter` has the
framework's routes; a router of your own routes your own modules and hands the rest to it, through
`IDefaultModuleRouter` (see its README).

Modules talk through **stores**, small services that hold one thing for another module to read:

| Store | Holds |
| --- | --- |
| `ICurrentModuleStore` | the module the playthrough is in; saved, so a loaded game resumes there |
| `ISaveEnabledStore` | whether the game may be saved here |
| `IPartySelectStore` | whether the party may be changed here, and whether party select may leave it short |
| `ILocationNameStore` | where the player is, as a localisation key's hash |
| `IBattleMusicStore` | the track every battle plays, as its music asset's name hash; saved |
| `ISongVolumeStore` | the volume the songs play at, as the scripts last set it, under the player's music volume; saved |
| `IMoneyStore` | the party's money; changes it, holding it between none and the game's maximum |
| `IPartyStore` | who is in the party, in order, and each roster record's character, whether they have joined and whether party select keeps them where they are; adds to, removes from and sets the party, puts a record in a slot, has a character join or leave, and locks or unlocks one; and, in a game with several parties, who is in each of the others, which is being played, and whether the player may switch |
| `IChosenNameStore` | the names the player chose, by character: sets one, clears it, and says how many bytes one can take; read through a save's preview |
| `IHitPointStore` | each roster record's HP and its maximum, a member at 0 knocked out; Core's item effects read and write it, and a game whose maximum is worked out as it is asked binds its own |
| `IStatusStore` | which statuses each roster record's character has: gives one, takes it away, or clears them all; saved |
| `ILevelStore` | each roster record's experience and level, as they are kept; `IExperienceService` (*Experience and levels*, below) is what gives experience and raises a level; saved |
| `IInventoryStore` | the party's items, slot by slot, and how many of an item it has; adds and takes away items, swaps two slots and sorts them, and how many more of an item fit |
| `IEquipmentStore` | what each roster record wears, a piece per equipment slot; read and written as it is, nothing moved or worked out again |
| `IEquipmentInventoryStore` | the party's equipment not worn, slot by slot, as the items' inventory holds items; adds and takes away pieces, and how many more of a piece fit |
| `IItemSortOrder` | the order the inventory's sort puts the items in: by kind, then the item database's order, unless your game binds its own |
| `IPausedMusicStore` | the music a battle paused, for the module it returns to to resume |
| `IPlayTimeStore` | how long the playthrough has been played, in seconds, counted from leaving the title until back at it, each playthrough from no part of a second; `PauseCounting` and `ResumeCounting` hold it through a pause, which loses none |
| `ICountdownStore` | the countdown's seconds left, counted down beside the play time whenever above zero, and whether it is shown; saved |
| `ISettingsStore` | the player's language, music and sound effect volumes, message speeds and frame rate; in the settings file |

**Core binds** the input router, transitions, the save, settings and memory services, dialogue windows, the vibration
service and the stores above, after your global installer and each only where it bound nothing, so binding one of their interfaces yourself
replaces Core's. **Your global installer binds**:

- the module database, and a module router;
- your **variable map**, as `IVariableMap`, `IMemoryServiceArgs` and `ITempMemoryArgs`;
- a **Transition Config** (Create > RPG Framework > Transitions), as `ITransitionConfig`: the panel the transitions
  draw on — Core's **`TransitionPanelSettings`**, which sorts above its own — and the transitions used when none is
  named, such as Core's **`SubtractiveFade`**, and the two shaders Core's transitions draw with, set to Core's when the
  config is made; and a **Transition Database**, as `ITransitionDatabase`, holding every
  transition a router, a script or a module names;
- a **Dialogue Window UI Provider** (Create > RPG Framework > Dialogue);
- a **System Sound Config** (Create > RPG Framework > Audio), as `ISystemSoundConfig`: the sound for the cursor, a
  confirm, a cancel and an error, and for a new game, a load and a save, each picked by name or none;
- an **`ISfxPlayer`** (RPGFramework.Audio), which transitions and the system sounds play through;
- your **item effects**, as `IItemEffectDatabase`: the code behind each effect your item database names beyond Core's
  own `Heal`, `Revive` and `Camp` (*Items*); with none bound, only items with Core's effects can be used;
- your **dialogue commands**, as `IDialogueCommandDatabase`, if you have any (*Your own commands*);
- whatever your modules need globally.

---

## Variables

Everything a game remembers lives in **variables**, declared in a **Variable Map** asset (Create > RPG Framework >
Core > Variable Map) rather than in code:

- **Each variable has a bank** — Persistent, saved; Session, kept until the game closes; Temp, a script's scratch; or
  Settings, the player's own — **and a width**: `Bool`, `SByte`, `Byte`, `Short`, `UShort`, `Int`, `UInt`, `Long`,
  `ULong` or `Float`.
- **A variable can be an array** of a width, or a **record** of named fields, each with its own width and count. Records
  can be arrays too.
- **Every variable is a fixed size at a fixed place**, so a save is one block of memory, and a value can be read from a
  save without loading it. There are no strings: text the game shows is stored as a localisation key's hash.
- **The map places each variable itself**, filling gaps left by deleted ones, and never lets two overlap.
- **Every variable keeps a permanent id**, so renaming or moving one keeps its saved value.
- **Each variable has a default**, and a new game starts from them, as a first launch does for the settings.
- **Packages declare the variables their own code reads**, and the map adds any that are missing and refuses to build
  without them.

Core requires these:

| Variable | Bank | What it is |
| --- | --- | --- |
| `CurrentModule` | Persistent | the module the playthrough is in; its default is where a new game begins |
| `LoadedFromSave` | Session | whether the playthrough was loaded from a save |
| `SaveEnabled` | Session | whether saving is allowed; its default is your game's policy, saving anywhere or at save points |
| `AutosaveSlots` | Session | how many autosaves the game keeps, the oldest written over once there are that many; only its default is used, 3 in a new map, zero for no autosaves, up to 255 |
| `PartySelectEnabled` | Session | whether the party may be changed from the party menu; its default is your game's policy, anywhere or only where a script allows it |
| `PartyMayBeShort` | Session | whether party select may be left with a slot empty that a member out of the party could fill; only its default is used, your game's policy, false as added: the party is filled as far as its members allow |
| `PartySwitchEnabled` | Persistent | whether the player may switch to another party with the button your game maps for it; scripts set it as the party splits, and joining again clears it |
| `PlayTime` | Persistent | seconds played |
| `Countdown` | Persistent | the countdown's seconds left |
| `CountdownShown` | Persistent | whether the countdown is on screen |
| `CountdownX`, `CountdownY` | Persistent | where the countdown is shown, in the field and in battle alike |
| `LocationName` | Persistent | where the player is |
| `BattleMusic` | Persistent | the track every battle plays until a script sets another; its default is a new game's, zero none |
| `SongVolume` | Persistent | the volume the scripts last set the songs to, 0 to 1, under the player's; its default is a new game's |
| `Money` | Persistent | the party's money; its default is what a new game starts with, and what it is called is your game's text |
| `MoneyMaximum` | Session | the most money the party can hold; only its default is used, zero for no limit |
| `Inventory` | Persistent | the party's items, a record a slot in the player's order: `Item`, its name's hash, zero for an empty slot, and `Count`; your own fields beside them, and as many slots as your game has, 100 in a new map; its defaults are a new game's items |
| `EquipmentInventory` | Persistent | the party's equipment not worn, a record a slot, as `Inventory`: `Item`, a piece's name hash, zero for an empty slot, and `Count`; your own fields beside them, and as many slots as your game has, 100 in a new map; its defaults are a new game's equipment |
| `ItemCountMaximum` | Session | the most of one item, or of one piece of equipment, a slot holds; only its default is used, 100 in a new map, zero for no limit but the count's 65,535 |
| `Roster` | Persistent | a record for every playable character: `Character`, its name's hash, zero for a record no one wears, `Joined`, whether they are with the party now, `Locked`, whether party select keeps them where they are, `Hp` and `MaxHp`, `UInt`s, a member at 0 HP knocked out, and `Equipment`, a `ULong` per equipment slot, the piece worn's name hash, zero for nothing, as many as your game's slots, 3 in a new map, and `Statuses`, a `ULong` for each status they can have at once, its name's hash, zero for none, 8 in a new map, and `Experience`, a `UInt`, and `Level`, a `UShort`, which a game without levels leaves alone; your own fields beside them, and as many records as your game has |
| `Party` | Persistent | who is in the party, in order: each a `Roster` record's index, 255 for an empty slot; as many slots as your party has, its defaults a new game's party |
| `Leader` | Persistent | who leads, as their name's hash, whatever place in the party they are in; zero for nobody, and whoever is first then leads. Its default is a new game's |
| `Parties` | Persistent | the parties beside the one being played, a record a party: `Members`, as `Party` holds them, as many as `Party` has slots. **How many records there are is how many parties your game has**, 1 in a new map |
| `ActiveParty` | Persistent | the number of the party being played, 0 in a game with one |
| `ChosenNames` | Persistent | the names the player chose, a record each: `Character`, whose, as their name's hash, zero for a free record, and `Name`, UTF-8 text; a character with none goes by their own key. As many records as your game has characters to name, 8 in a new map, and `Name` as many bytes as a name can take, 27 in a new map: nine letters of three bytes, the size of most Japanese and Chinese ones |
| `MessageSpeedSlowest`, `MessageSpeedFastest` | Session | the characters a second dialogue types at with the player's message speed at 0 and at 1, in a straight line between; only their defaults are used, 22.5 and 52.5 as added, the slowest above zero and no faster than the fastest |
| `PressFinishesTyping` | Session | whether a press finishes a message's typing early, up to its next wait, where nothing has said otherwise; only its default is used, your game's policy, false as added: the text types at its speed and a press only turns the page once it has |
| `MessageWindowSeconds` | Session | the seconds a dialogue window takes to open, and to close, zero for at once; only its default is used, 0.25 as added, and not below zero |
| `PauseBlinkSeconds` | Session | the seconds a paused module's word stays lit, and then out, as it blinks; only its default is used, 0.3 as added, above zero |
| `NoticeSeconds` | Session | the seconds a notice, a line at the top of the screen such as *Received Potion*, stays up; only its default is used, 3 as added, above zero |
| `Language` | Settings | the language the player chose, as its name's hash; leave its default at zero, which asks on a first launch |
| `MusicVolume` | Settings | the player's music volume, 0 to 1, under which every song plays at its `SongVolume` |
| `SfxVolume` | Settings | the player's sound effects' volume, 0 to 1 |
| `BattleMessageSpeed` | Settings | how fast battle messages appear, 0 the slowest to 1 the fastest |
| `FieldMessageSpeed` | Settings | how fast the field's dialogue types, 0 to 1 across the range `MessageSpeedSlowest` to `MessageSpeedFastest` |
| `FrameRate` | Settings | the most frames a second the player has the game drawn at, 0 to follow their display, 65,535 for no limit; its default is what a first launch has, 0 as added. Used only on a desktop (*The display*, below) |
| `InputBindings` | Settings | the player's own bindings, set on Menu's Controls page: a record a binding, its id and the control it is bound to instead; its defaults are none |

**The party** is `Roster` and `Party`. A record holds everything your game keeps of a character — MP, attack,
whatever its menus and battles show — as fields you add beside Core's own, so a save keeps them and a save slot can show
them by name (`Roster[0].Attack`). HP is Core's, as every game has it and
Core's item effects change it, read through **`IHitPointStore`**: a member at 0 is knocked out. Core's store keeps the
maximum in `MaxHp`; a game that works it out from a level and equipment as it is asked binds its own store, and leaves
`MaxHp` unused. What ails them is in `Statuses` (*Statuses*, below), and how far they have grown in `Experience` and
`Level` (*Experience and levels*, below). A character is named by its name's hash: list your
characters in a **Character Database** (Create > RPG Framework > Core > Character Database, or the Game Data window's
Characters tab), one in the project, each with the key of the
name a player reads, a portrait and, in a game with levels, a class, and the Variable Map offers their names for each
record's `Character`. Its **Export** writes it to `Assets/StreamingAssets/Characters.bin`: Core reads the names and classes
once, as the game starts, and binds `ICharacterDatabase` over them. **The portraits are in memory only while something holds
them**, as Menu does while a menu is open. A module of your own that shows one resolves `ICharacterPortraitLoader`, awaits its
`LoadAsync` as it enters and calls `Release` as it leaves; until then `CharacterDefinition.Portrait` is null. Author a
record for every playable character in the map's defaults, mark who has joined, and set `Party` to a new game's
party; a character who leaves keeps their record, and leaves the party too. Code reads and changes it through
`IPartyStore`, as Field's party opcodes do. A character no record names, joining, takes the first record no one wears
(`Character` zero), so leave spare records for characters a game adds later. **A locked character** (`Locked`, set
in the map's defaults or by `IPartyStore.SetLocked`) stays in the party or out of it in party select, though they may
change places within it, and scripts still move them.

**The leader** is who the player walks as in the field, and need not be the first in the party. Name one in `Leader`, by its
default or with `IPartyStore.SetLeader`, and they lead from whatever place they are in, so the order is only the menus' and
a battle's. Name nobody, and whoever is first leads, so changing the order changes the leader; so it is too for a party
without the one named. One name serves every party of a game with several. `IPartyStore.GetRecordInSlot` counts the
order, and `GetRecordInLine` counts from the leader: 0 is the leader, and the rest follow in the party's order.

**Several parties**, for a game that splits its party and moves between the parts: give `Parties` a record for each. They
are numbered from 0. The one being played is always in `Party`, so a menu, a battle or a script that reads the party needs
no change; its own record in `Parties` is not read meanwhile. `IPartyStore.SetParty(1, …)` forms one, `PlayParty` exchanges
the one being played with another, `GetPartyOf` says which a character is in, -1 for none, and `RejoinParties` ends the
split. A character is in one party at most, and whoever has joined and is in none is the reserve every party shares.
Somebody in another party is out of the menus' reach, while money, items and equipment are everyone's. Where each party
stands is Field's, with the opcodes that do all this from a script.

Read and write Persistent, Session and Settings variables through **`IMemoryService`**, by bank and address. Temp
memory belongs to whatever runs a script, so each script has its own.

---

## Items

Your game's items are an **Item Database** (Create > RPG Framework > Core > Item Database), one in the project. It is
an editor asset, never part of a build: its inspector's **Export** writes it to
`Assets/StreamingAssets/Items.bin`, which a player reads, as the Game Data window's Items tab does (*The Game Data
window*). So a changed item or icon is a redeployed file, not a new build.

- **Kinds** come first, in order: each a name its items pick — `Recovery`, `Key`, `Ammunition`, whatever your game has —
  and the icon those items show. The framework knows no kind: a key item is an item of the kind you call `Key`.
- **Effects**: each a name the code answers to, the sound played when it changes something, picked by name or none,
  and what it reads from an item's two arguments: for each, a label and whether it is a number, a name, a yes or no,
  a status, or nothing. **Core has four of its own**, which **Add Core's Effects** declares, or corrects, keeping their sounds:
  `Heal` (an `Amount` and a `Percent` of the maximum HP, added together, up to it: 50 and 0 a fixed heal, 0 and 100 a
  full one; a member who is knocked out, or has a status that refuses healing, is not changed), `Cure` (a standing member rid of
  the status picked, or of every one), `Revive` (a knocked-out member up with a `Share` of their maximum
  `Of` the whole: 1 of 8, at least 1 HP, their statuses gone) and `Camp` (every member it is used on to their maximum, the
  knocked out too, and their statuses gone; only where saving is allowed, unless `Anywhere` is ticked). Your own effects
  take other names — `Battle`, `Ether`, whatever your items do.
- **Items**, in order: each a name, which scripts and the variable map write and a save holds as its hash; the keys of
  its name and its description as the player reads them (`Sheet/Key`); its kind, from a dropdown of the kinds; its
  **Price**, what one costs in a shop, and its **Sell Price**, what a shop gives for one, 0 for an item no shop sells or
  none takes; whether the menu and a battle can use it; its effect, from a dropdown of the effects, or none; whom it is
  used on — `None`, `One` member or `All` of them — and, for one, whether choosing whom starts on a member it would
  change; and its two arguments, shown as its effect declares them, such as a heal's amount. A name is stored as its
  hash.
- The inspector shows what stops the export — an item, kind or effect without a name or sharing one, an item of a
  kind or with an effect the database does not declare, an item the menu can use with no effect, a name argument
  left empty, a choice starting on a member for an item not used on one, a key not written `Sheet/Key` or one no
  localisation sheet holds (every database's export refuses that, as the menus read a key with nothing to fall back on; a project with no sheets at all, as one begun
  from the samples, is checked against the text installed in it), one of Core's
  effects declared otherwise than Core reads it, a heal of nothing or below zero, a revive whose `Of` is not above 0, a cure
  of a status your Status Database lacks — and whether the file holds the database as it is. **A player build writes it again where it does not**, an edited icon included,
  before it starts, and refuses the database while anything stops its export (*A player build*, below).
- **Icons are stored as their textures are imported**, read back so a texture need be neither readable nor
  uncompressed. Import them uncompressed to keep their pixels exact, and with Point filtering for pixel art, which the
  file keeps.

At run time, **`IItemDatabaseLoader`**, which Core binds, reads the file afresh for each caller: a menu or a battle
loads it as it opens and disposes of it as it closes, so nothing of it stays in memory between them. The
**`IItemDatabase`** it gives finds an item's **`ItemDefinition`** by its name's hash — its keys' and its kind's hashes,
its two prices, where it can be used, its effect's hash, its target and its two arguments, and its place and its
kind's in the database's order — names the sheets its keys are in, gives an effect's sound, and makes a kind's icon the
first time it is asked for. What else your game knows of an item — a weight, a model — is a database of your own, keyed
by the same hash.

**Using an item** runs Core's code for its four effects, and yours for the rest. For each of your own, write an
**`IItemEffect`** (`RPGFramework.Core.Items`) — here restoring MP, over a store of your own for your roster's MP, and
refused where the countdown is shown, through Core's `ICountdownStore`:

```csharp
internal sealed class EtherEffect : IItemEffect
{
    private readonly IMagicPointStore m_MagicPoints;
    private readonly ICountdownStore  m_Countdown;

    internal EtherEffect(IMagicPointStore magicPoints, ICountdownStore countdown)
    {
        m_MagicPoints = magicPoints;
        m_Countdown   = countdown;
    }

    // Whether it can be used now, beyond the database's UsableInMenu.
    bool IItemEffect.CanUse(ItemDefinition item) => !m_Countdown.IsShown;

    // Whether using it on this roster record would change anything.
    bool IItemEffect.Changes(ItemDefinition item, int record) => m_MagicPoints.GetMp(record) < m_MagicPoints.GetMaxMp(record);

    // What it really did, as the most a member can have may cut it short.
    EffectResult IItemEffect.Use(ItemDefinition item, int record)
    {
        long before   = m_MagicPoints.GetMp(record);
        long restored = before + item.FirstArgument;
        long mp       = math.min(restored, m_MagicPoints.GetMaxMp(record));

        m_MagicPoints.SetMp(record, (int)mp);

        return new EffectResult(mp - before);
    }
}
```

It reads its amount from `item.FirstArgument`, as its effect declares it. Bind an **`IItemEffectDatabase`** in your
global installer, whose `Effects` holds each effect under its name's hash (`Fnv1a64.Hash("Ether")`); Core's are
answered first, and in the editor a warning names one of Core's held there too. **`IItemUseService`**, which Core binds, holds the rules every module shares:
`CanUseInMenu` (usable in the menu, an effect bound for it, and its `CanUse`), `Changes`, and `Use(item, records)`,
which uses an item with no target once, on record -1, and otherwise on each record it would change, and **takes one
away only when it was used**, so nothing is spent on a member it would not help. Its `ItemUseResult` says whether it
was used, the first outcome an effect answered and the numbers its text shows. An item whose effect neither Core nor your game has code for is refused, and in
the editor the first time it is asked a warning names the effect's hash. Menu's Item menu uses items through it.

**What an effect answers** is an **`EffectResult`**: `default` where there is nothing more to say, as after most heals;
the numbers it really did, `new EffectResult(5)`, where a limit or chance makes them differ from the item's own; or
`EffectResult.FromOutcome(outcome)` to have the module using it leave, as an item that starts a battle does.

**An item can say something as it is used**, in a box Menu's Item menu waits on. Each is a key on the item, and an item
with none says nothing:

| Field | When it is shown | For example |
| --- | --- | --- |
| Used Text | it has been used | `{Name}'s maximum HP rose by {Amount}.` |
| No Effect Text | it would change nothing, and none is spent | `{Name} is already at the maximum.` |
| Refused Text | it is chosen where it cannot be used now | `A tent can only be pitched at a save point.` |

`{Name}` is the member it was used on, so only an item used on one member can show it, and never as it is refused, when
no one has been chosen. `{Amount}` and `{Amount 2}` are what the effect answered, or the item's own two numbers, where its
effect declares a number there. A spell has the first two.

**The party's items** are the `Inventory` variable, a slot each in the player's order, and the Variable Map offers the
item database's names for each slot's `Item` in a new game's defaults. Code reads and changes it through
**`IInventoryStore`**:

- **An item has one slot.** Adding puts the items onto the slot already holding that item, else into the first empty
  slot, up to `ItemCountMaximum`; with no slot empty, nothing is added. The Variable Map refuses a new game that starts
  with an item in two slots. **Taking away**, a negative count, empties the slot when
  none are left. A key item is an item like any other, counted in ones, and takes a slot too, so a game with many has
  more slots.
- **`GetRoom`** is how many more of an item fit: the room on its own slot, or the most a slot holds while one is empty.
- **Swapping** two slots moves each with your own fields beside it, an empty slot too.
- **Sorting** puts the items the database has first, in **`IItemSortOrder`**'s order — the kinds as the database
  lists them, and within a kind the items as it lists them — then items it does not have, as a removed content pack
  leaves them, then the empty slots. Bind your own `IItemSortOrder` in your global installer to sort by name, by count
  or however your game does, or pass one of your own to `Sort` for a sort of your own.

---

## Spells

Your game's spells are a **Spell Database** (Create > RPG Framework > Core > Spell Database), one in the project and
none for a game without magic. It is made as the item database is: an editor asset whose inspector's **Export** writes
it to `Assets/StreamingAssets/Spells.bin`, which a player reads.

- **Effects**, declared as an item database's are: each a name the code answers to, its sound, and what it reads from a
  spell's two arguments. An effect named the same in both databases is the same hash. **Core's `Heal`, `Cure` and `Revive`
  serve spells too**, reading what they read for an item, whoever casts them; **Add Core's Effects** declares them, or
  corrects them, keeping their sounds. `Camp` is an item's alone, so a spell effect of that name is your own.
- **Spells**, in order: each a name, which a save and your game's lists of who can cast what hold as its hash; the keys
  of its name and its description (`Sheet/Key`); its **Price** and its **Sell Price** in a shop, 0 for a spell no shop
  sells or takes (*Shops*), what casting it costs being your game's; whether the menu and a battle can cast it; its
  effect, from a dropdown of the effects, or none; whom it is cast on — `None`, `One` member or `All` of them, an
  `ItemTarget` as an item's is — and, for one, whether choosing whom starts on a member it would change; and its two
  arguments, shown as its effect declares them. Spells have no kinds and no icons.
- The inspector shows what stops the export — a spell or effect without a name or sharing one, a spell the menu can
  cast with no effect, an effect the database does not declare, a name argument left empty, a choice starting on a
  member for a spell not cast on one, a key not written `Sheet/Key`, one of Core's effects declared otherwise than Core
  reads it, a heal of nothing or below zero, a revive whose `Of` is not above 0, a cure of a status your Status Database
  lacks — and whether the file holds the database as it is. **A player build writes it again where it does not**, and refuses the database while anything
  stops its export.

At run time, **`ISpellDatabaseLoader`**, which Core binds, reads the file afresh for each caller, which keeps it only
while it needs it. The **`ISpellDatabase`** it gives finds a spell's **`SpellDefinition`** by its name's hash — its
keys' hashes, its two prices, where it can be cast, its effect's hash, its target, its two arguments and its place in
the database's order — names the sheets its keys are in and gives an effect's sound. What else your game knows of a
spell — what it does in battle, who can learn it — is a database of your own, keyed by the same hash. In the editor,
**`ISpellNames`** (`new SpellNames()`) lists the project's spells by name, for a picker of your own.

**What each member can cast is your game's**: bind an **`ISpellProvider`** (`RPGFramework.Core.Spells`) in your global
installer. It gives each member's list as places, by roster record — how many there are, the spell in each, the number
its row shows (what is left of a stock, or what a cast costs), whether the member can cast it now — and pays for a
cast, from the stock or in MP. A list kept by slot, spells learned and paid for in MP, and a list worked out from what
a member equips are all places. Core binds one with no places, so a game without magic binds nothing.

**Casting a spell** runs Core's code for its three effects, and yours for the rest. For each of your own, write an
**`ISpellEffect`**, which is told who casts it — here a heal growing with its caster's magic, over a store of your own:

```csharp
internal sealed class MendEffect : ISpellEffect
{
    private readonly IHitPointStore m_HitPoints;
    private readonly IMagicStore    m_Magic;

    internal MendEffect(IHitPointStore hitPoints, IMagicStore magic)
    {
        m_HitPoints = hitPoints;
        m_Magic     = magic;
    }

    bool ISpellEffect.CanCast(SpellDefinition spell) => true;

    bool ISpellEffect.Changes(SpellDefinition spell, int caster, int record)
    {
        int hitPoints = m_HitPoints.GetHitPoints(record);

        return hitPoints > 0 && hitPoints < m_HitPoints.GetMaxHitPoints(record);
    }

    EffectResult ISpellEffect.Cast(SpellDefinition spell, int caster, int record)
    {
        long before    = m_HitPoints.GetHitPoints(record);
        long healed    = before + spell.FirstArgument * m_Magic.GetMagic(caster);
        long hitPoints = math.min(healed, m_HitPoints.GetMaxHitPoints(record));

        m_HitPoints.SetHitPoints(record, (int)hitPoints);

        return new EffectResult(hitPoints - before);
    }
}
```

Bind an **`ISpellEffectDatabase`** whose `Effects` holds each under its name's hash; Core's are answered first, and in
the editor a warning names one of Core's held there too. One class can be an `IItemEffect` and an `ISpellEffect` both.
**`ISpellCastService`**, which Core binds, holds the rules every module shares: `CanCastInMenu(spell, caster, place)`
(castable in the menu, an effect bound for it, no status stopping the caster, its `CanCast`, and the provider's), `Changes`, and `Cast(spell, caster,
place, records)`, which casts a spell with no target once, on record -1, and otherwise on each record it would change,
and **has the caster pay once, only when it was cast**. Its `SpellCastResult` says whether it was cast, the first
outcome an effect answered and the numbers its text shows. A spell whose effect neither Core nor your game has code for is refused, and in the editor
the first time it is asked a warning names the effect's hash.

## Equipment

Your game's equipment is an **Equipment Database** (Create > RPG Framework > Core > Equipment Database), one in the
project and none for a game where nothing is worn. It is made as the item database is: an editor asset whose
inspector's **Export** writes it to `Assets/StreamingAssets/Equipment.bin`, which a player reads.

- **Kinds**, declared as an item database's are: each a name its pieces pick — `Sword`, `Armour`, `Accessory` — and the
  icon those pieces show. They are equipment's own: an item database's kinds are its items'.
- **Slots**, in order: the slots every member wears equipment in, slot `i` the `i`th a member wears. Each has a name —
  `Weapon`, `Armour`, `Accessory` — and the key of its name as the player reads it; the kinds it takes, each from a
  dropdown of the kinds; whether it may be left empty, so what it holds can be taken off; and the sound a piece going
  on in it plays, or none for Confirm.
- **Pieces**: each a name, which a save holds as its hash; the keys of its name and its description (`Sheet/Key`); its
  kind; its **Price** and **Sell Price**, as an item's; and who may wear it, each picked from the characters in the
  project's character databases, none meaning anyone. **Anything else that decides whether a member may wear a piece** —
  a level, a story flag, what else they wear — is your game's code, which narrows what the database allows and never
  widens it.
- The inspector shows what stops the export — a kind, slot or piece without a name or sharing one, a slot taking no
  kind or one the database does not declare, a piece of no kind or one not declared, a wearer no character database
  holds or one left empty, a key not written `Sheet/Key` — and whether the file holds the database as it is. **A player
  build writes it again where it does not**, an edited icon included, and refuses the database while anything stops
  its export.

At run time, **`IEquipmentDatabaseLoader`**, which Core binds, reads the file afresh for each caller, which keeps it
only while it needs it and then disposes of it, destroying the icons it made. The **`IEquipmentDatabase`** it gives
lists the **`Slots`** in order, each an `EquipSlotDefinition` — its name's and key's hashes, whether it `Takes` a kind,
whether it `CanBeEmpty`, and its `Sound` — and finds a piece's **`EquipmentDefinition`** by its name's hash: its keys'
hashes, its kind's, its two prices, and whether a character `CanBeWornBy` it, by the character's name hash. It names the
sheets its keys are in and gives a kind's icon. What a piece gives its wearer is your game's own, keyed by the same
hash. In the editor, **`IEquipmentNames`** (`new EquipmentNames()`) lists the project's pieces and slots by name, for a
picker of your own.

**What a member wears** is the roster's `Equipment` field, an element per slot in the database's order, so a save
holds it; the Variable Map offers the database's pieces for each element of a new game's defaults. Give it as many
elements as the database declares slots: an export refuses a database whose slots differ from the project's map, unless
it declares none. **Equipment not worn** is the `EquipmentInventory` variable, apart from the items, so the Item menu
never lists it; the Variable Map offers the pieces for a new game's too. Code reads and writes them through
**`IEquipmentStore`** — `GetEquipped(record, slot)` and `SetEquipped(record, slot, piece)`, which move nothing to or from
the equipment inventory — and **`IEquipmentInventoryStore`**, as `IInventoryStore` holds items, a piece kept to one slot
and limited by `ItemCountMaximum`; its **`GetRoom(piece)`** says how many more of a piece fit, the room on its own slot,
else the most a slot holds while one is empty, else none. A script writes `Roster[0].Equipment[1]` or
`EquipmentInventory` as it writes any variable.

**What a piece gives is your game's**: bind an **`IEquipmentProvider`** (`RPGFramework.Core.Equipment`) in your global
installer. Its `Refresh(record)` works out whatever a member's equipment decides from what they wear now, writing it to
your own fields; it runs after every change, and on a change being tried, which is put back, so it writes only
variables. Its `CanEquip(record, slot, piece)` refuses what the data allows but your game does not — a level not
reached, a story flag not set — and is asked only once the data allows it. Its `Rate(record)` is how strong the
member is, for Core's optimiser. Here pieces add to an attack, from a table of your own keyed by the piece's hash:

```csharp
internal sealed class GearProvider : IEquipmentProvider
{
    private readonly IEquipmentStore m_Equipment;
    private readonly IAttackStore    m_Attack;
    private readonly IGearTable      m_Gear;

    internal GearProvider(IEquipmentStore equipment, IAttackStore attack, IGearTable gear)
    {
        m_Equipment = equipment;
        m_Attack    = attack;
        m_Gear      = gear;
    }

    bool IEquipmentProvider.CanEquip(int record, int slot, ulong piece) => true;

    void IEquipmentProvider.Refresh(int record)
    {
        int attack = m_Attack.GetBaseAttack(record);

        for (int slot = 0; slot < m_Equipment.SlotCount; slot++)
        {
            attack += m_Gear.GetAttack(m_Equipment.GetEquipped(record, slot));
        }

        m_Attack.SetAttack(record, attack);
    }

    long IEquipmentProvider.Rate(int record) => m_Attack.GetAttack(record);
}
```

Core binds one that allows what the data does and gives nothing, so a game without equipment binds nothing.

**`IEquipService`**, which Core binds, holds the rules every module shares. A method that asks who may wear what is given
the `IEquipmentDatabase` its caller loaded:

- **`CanWear(equipment, record, slot, piece)`**: whether the piece suits the member, carried or not, as a shop asks of
  one it sells: the database has it, the slot takes its kind, its entry lets the member's character wear it, and your
  provider allows it.
- **`CanEquip(equipment, record, slot, piece)`**: whether they can put it on now: they can wear it, the equipment
  inventory holds one, and what comes off has room to go back — onto its own slot, else an empty one, the piece's own counted when it is the last. **`Equip`**
  does only what that allows: one comes out of the equipment inventory, what came off goes back, and the member is
  refreshed.
- **`CanRemove` and `Remove(equipment, record, slot)`**: a slot that may be empty, holding something with room to go
  back. **`CanRemoveAll` and `RemoveAll(equipment, record)`** take off whatever can come off, in slot order, and
  refresh once.
- **`Preview(record, slot, piece)`** shows a change before it is made: the slot written, 0 to empty it, the member
  refreshed, and the playthrough read as a save's preview is (`SavePreview`, so `Roster[0].Attack` reads the would-be
  number), then the Persistent and Session banks put back byte for byte. Nothing is checked and the equipment inventory
  is not touched.
- **What a script does**, whatever the slots allow the player:
  - **`TakeOffEverything(record)`** empties every slot, one that must hold something too, each piece back to the equipment
    inventory while it has room and left on where it has none.
  - **`CountWorn(piece)`** says how many are worn by everyone who has joined, in the party or not.
  - **`TakeAway(piece, count)`** takes some from the party for good, those carried first and then those worn, by the same
    people in the roster's order.

**`IEquipmentOptimiser`**'s `Optimise(equipment, record)` equips a member with what your game thinks best. Core's
works slot by slot, in order, trying what is worn, each piece the member could put on there, and nothing where the
slot may be emptied, and keeps what your provider's `Rate` scores highest, a tie keeping what is worn. Bind your own
for another measure of best — a leaning toward attack or magic, a set chosen whole — equipping through
`IEquipService` so the equipment inventory's rules hold.

---

## Shops

Your game's shops are a **Shop Database** (Create > RPG Framework > Core > Shop Database), one in the project and none
for a game where nothing is bought or sold. It is made as the item database is: an editor asset whose inspector's
**Export** writes every shop to one file, `Assets/StreamingAssets/Shops.bin`, which a player reads.

- **Trade Sound**, picked by name: what plays as something is bought or sold, in every shop, or none for Confirm.
- **Shops**: each a name, which whatever opens it gives; the key of its name as the player reads it (`Sheet/Key`); and
  its **wares**, in order, as many as you like.
- **A ware** is one item, piece of equipment or spell, or one of your game's own goods, picked from them all at once —
  `Items/Potion`, `Equipment/IronSword`, `Spells/Mend` — so an item and a piece may share a name. **What it costs is its
  own entry's Price**, the same in every shop unless your game changes it, and **one priced 0 is not offered**, as no shop
  sells it.
- **Shown When** names Bool variables that must all hold for a ware to be on sale: a chapter reached, a quest done, an
  ability learned. With none it is always on sale.
- The inspector shows what stops the export — a shop without a name or sharing one, a key not written `Sheet/Key`, a
  ware left empty, one the project does not have, one listed twice in a shop or one with no price, a Shown When
  naming anything but a single Bool of the variable map outside Temp — and whether the file holds the database as it is.
  **A player build writes it again where it does not**, and refuses the database while anything stops its export.

At run time, **`IShopDatabaseLoader`**, which Core binds, reads the file afresh for each caller, which lets it go once
it is done. The **`IShopDatabase`** it gives finds a **`ShopDefinition`** by its name's hash — its name key's hash and its
`Wares` — names the sheets the shops' names are in, and gives the trade sound. A **`ShopWare`** has its `Source`, the hash
of the name of the goods it is one of (`GoodsSources.Items`), its own name's hash among them, `Goods`, and the variables
it is `ShownWhen`, by name. In the editor, **`IShopNames`** (`new ShopNames()`) lists the project's shops by name, for a
picker of your own.

### Buying and selling

**`IShopService`** (`RPGFramework.Core.Shops`), which Core binds, holds the rules of a trade, whatever shows the shop:

- **`Providers`** is every kind of goods there is, the items, the equipment, then your game's, and
  **`GetProvider(source)`** gives a ware's, which your game must bind for any goods of its own a shop sells: in the
  editor, goods with none throw. Whatever opens a shop awaits the `LoadAsync` of those it needs, looks up each ware
  with `TryGetDefinition`, and calls `Unload` as it closes.
- What that answers is an **`IGoodsDefinition`** — the source, the name, the two keys, the kind and the two prices — the
  same of an `ItemDefinition`, an `EquipmentDefinition`, a `SpellDefinition` and your own.
- **`GetPrice(shop, goods)`** and **`GetSellPrice(shop, goods)`** are what one costs and fetches there now, 0 for goods no
  shop sells or takes.
- **`GetMostToBuy(shop, goods, record)`** is as many as the party's money pays for and there is room for, and
  **`GetMostToSell(shop, goods)`** all the party has, or 0 for goods the shop does not take. The record is the member
  goods are bought for, -1 for goods bought for no one, as items are.
- **`Buy(shop, goods, record, count)`** and **`Sell(shop, goods, count)`** trade, answering whether they did: asked for
  more than the most, they do nothing. Money past your game's maximum is lost. A piece being worn is not in the equipment
  inventory, so it cannot be sold.

**A shop's prices are your game's to change**: bind an **`IShopProvider`** in your global installer, given the shop, the
goods and what their entry says. A discount returns less, a price below 1 being taken as 1. Giving 0 for a sale makes
that shop refuse it, so an armourer can take weapons and nothing else. Core binds one that changes nothing.

### Selling spells, and goods of your own

Core sells the items and the equipment itself. **What it is to have a spell is your game's**, so a game selling them
writes an **`IGoodsProvider`**: what each is, how many more a member can take, and giving them. Here each member learns a
spell once, kept in a store of the game's own:

```csharp
internal sealed class LearnedSpellGoods : IGoodsProvider
{
    private readonly ISpellDatabaseLoader m_Loader;
    private readonly ILearnedSpellStore   m_Learned;

    private ISpellDatabase m_Spells;

    internal LearnedSpellGoods(ISpellDatabaseLoader loader, ILearnedSpellStore learned)
    {
        m_Loader  = loader;
        m_Learned = learned;
    }

    ulong IGoodsProvider.Source => GoodsSources.Spells;

    GoodsPurchase IGoodsProvider.Purchase => GoodsPurchase.Member;

    ulong[] IGoodsProvider.Sheets => m_Spells.Sheets;

    async Task IGoodsProvider.LoadAsync()
    {
        m_Spells = await m_Loader.LoadAsync();
    }

    void IGoodsProvider.Unload()
    {
        m_Spells = null;
    }

    bool IGoodsProvider.TryGetDefinition(ulong goods, out IGoodsDefinition definition)
    {
        bool found = m_Spells.TryGetDefinition(goods, out SpellDefinition spell);

        definition = spell;

        return found;
    }

    Sprite IGoodsProvider.GetKindIcon(ulong kind) => null;

    int IGoodsProvider.GetCount(ulong goods) => 0;

    int IGoodsProvider.GetRoom(ulong goods, int record) => m_Learned.CanLearn(record, goods) ? 1 : 0;

    void IGoodsProvider.Add(ulong goods, int record, int count)
    {
        m_Learned.Learn(record, goods);
    }

    ulong[] IGoodsProvider.GetCarried() => Array.Empty<ulong>();
}
```

- **`Purchase` is what the shop asks**: `HowMany`, as for items; `Member`, who it is for, choosing them buying one; or
  `MemberThenHowMany`, as for a stock of a spell, its `GetRoom` the room left in that member's.
- **Bind an `IGoodsProviderDatabase`** whose `Providers` holds each, in the order Sell lists them after the items and the
  equipment. Core binds one holding none. A ware whose goods have no provider is left out of its shop, and in the editor
  the first time it is asked for a warning says so; another warns of one under the name of Core's items or equipment,
  which Core's own answer.
- **`GetCarried` is what Sell lists**, asked before the provider is loaded, so goods the party has none of need not be.
  Number what is carried as you like: two of one name, one worth more for how it has grown, can be two numbers, each with
  a definition and a price of its own.

**A kind of goods that is all your own** — runes, a night at an inn — is a provider whose `Source` is the hash of a name
you choose, its definitions a class of yours implementing `IGoodsDefinition`. Beside it, in your game's editor code, an
**`IGoodsNames`** (`RPGFramework.Core.Editor`) lists the names for the wares' picker and what each costs, so the export
still refuses one with no price. Core finds it by type, so it needs a public parameterless constructor and nothing to
register it:

```csharp
internal sealed class RuneNames : IGoodsNames
{
    private readonly string[] m_Names;

    public RuneNames()
    {
        m_Names = new[] { "Fire", "Frost" };
    }

    string IGoodsNames.Source => "Runes";

    IReadOnlyList<string> IGoodsNames.Names => m_Names;

    uint IGoodsNames.GetPrice(string name) => name == "Frost" ? 800u : 600u;
}
```

---

## Statuses

What ails a character once a battle is over — poison, silence, petrification — is a **Status Database** (Create > RPG
Framework > Core > Status Database, or the Game Data window's Statuses tab), one in the project and none for a game without
them. It is made as the item database is: an editor asset whose **Export** writes it to
`Assets/StreamingAssets/Statuses.bin`. Core reads the file once, as the game starts, and keeps it, as a heal, a cast and a step
each ask about a status at once.

**Add the Usual Statuses** starts you off with `Poison`, `Blind`, `Silence`, `Petrify`, `Zombie` and `Berserk`, each an entry
to change or delete. A status has:

| Field | What it does |
| --- | --- |
| Name | what scripts, items and the Variable Map pick it by; a save holds its hash |
| Name Key | its name as the player reads it (`Statuses/Poison`), where a menu shows names |
| Icon | what a menu shows beside whoever has it |
| Ends With The Battle | nobody keeps it afterwards, so no script or new game can give it |
| Refuses Healing | Core's `Heal` does nothing for them; a revive and a camp still work |
| Stops Casting | every spell of theirs is refused in the menu |
| Walking | the HP it costs a party member every so many seconds of walking: an amount, a percentage of their maximum, or both added together, and a sound |

- **Being knocked out is not a status**, but 0 HP.
- **Walking never kills**: it stops at 1 HP, and only the party loses it, not whoever is out of it. Running is counted as
  the walk over the same ground, so it is no cheaper. An interval of 0, as every usual status has, costs nothing.
- **What a status does in a battle is your battle's**, which names it by the same hash: how long it lasts, how often it
  lands, what it does each turn. As a battle ends, yours gives `IStatusStore` the statuses that outlast it and no others:
  Ends With The Battle is checked as you author, and is not in the file for your code to read.
- The inspector shows what stops the export: a status without a name or sharing one, a name key no sheet holds, a walking
  loss below zero or that costs nothing, one on a status that ends with the battle, and more statuses outlasting a battle
  than your `Roster`'s `Statuses` has places for.

**Who has what** is read and changed through **`IStatusStore`** (`RPGFramework.Core.Store`), by roster record, or in the field
by a script (RPGFramework.Field's README):

```csharp
ulong poison = Fnv1a64.Hash("Poison");

m_Statuses.SetStatus(record, poison, true);

if (m_Statuses.HasStatus(record, poison))
{
    m_Statuses.ClearStatuses(record);
}
```

A character starts a new game with whatever their record's `Statuses` name in the Variable Map. **`IStatusDatabase`**, which Core
binds, gives your code each status's **`StatusDefinition`** and icon, and **`IStatusWalkService`** takes a walk your own module
has the party make, `Walk(seconds)`, as Field tells it of the player's. In the editor, **`IStatusNames`** (`new StatusNames()`)
lists the project's statuses for a picker of your own.

---

## Experience and levels

Core keeps each character's experience and level, in `Roster`'s `Experience` and `Level`, and works out when a level is
reached. What a level raises is your game's.

**How much each level takes is a character's class's**, in a **Class Database** (Create > RPG Framework > Core > Class
Database, or the Game Data window's Classes tab), one in the project and none for a game without levels. It is made as the
item database is: an editor asset whose **Export** writes it to `Assets/StreamingAssets/Classes.bin`, which Core reads once,
as the game starts. A class has a name, which a character's entry in the Character Database names it by, its last level, and
what each level takes, in one of three ways:

| Way | What you give | For |
| --- | --- | --- |
| Formula | what the second level takes, and how much more each one after it does than the one before | 100 and 0: every level takes 100 |
| Drawn | a curve from the first level to the last, whose shape alone counts, and all the experience the last takes | shaping it by eye |
| Typed | what each level takes from the second on, typed or pasted as a column of a spreadsheet | numbers you already have |

The inspector shows what each level takes as you change them, and the game reads those numbers alone, so every machine
agrees on them. A character with no class gains no levels.

**`IExperienceService`** (`RPGFramework.Core.Levels`) gives experience, as Menu's victory screens do and a quest's reward can:

```csharp
Growth growth = m_Experience.Give(record, 250);

if (growth.Levels > 0)
{
    // They gained a level, or several. growth.Texts holds the keys' hashes of what your IGrowthProvider said of it.
}

uint more = m_Experience.GetToNext(record);   // 0 at their last level
```

- **Each level is given in turn**, so nothing on the way is missed, and a level is never lost, even where a new version of
  your game makes it take more.
- **Experience given a little at a time comes to the same** as all of it at once, which is how it can be counted up on screen.
- **A character placed at a level with no experience**, in the Variable Map's defaults, counts as having just reached it.
- **Experience goes on counting at the last level**, where it raises nothing.

**What a level raises is your `IGrowthProvider`**, bound in your global installer. Core calls `OnLevelGained` once for each
level and never again for it, so a random gain written to a field there is kept. The Starter's raises the numbers a member's
equipment works out from their level, and teaches one character a spell:

```csharp
ulong[] IGrowthProvider.Sheets => new[] { Fnv1a64.Hash("Spells") };

ulong[] IGrowthProvider.OnLevelGained(int record, int level)
{
    m_Equipment.Refresh(record);

    if (level != EMBER_LEVEL || m_Party.GetCharacter(record) != m_Mage || !m_Learned.CanLearn(record, m_Ember))
    {
        return null;
    }

    m_Learned.Learn(record, m_Ember);

    return new[] { m_EmberLearnt };   // Fnv1a64.Hash("Spells/EmberLearnt"), "{Name} learnt {Text Spells/Ember}."
}
```

What it returns is said to the player, a key's hash for each thing, from the sheets it names. Its `AddPoints` and
`GetToNext` are for **points that are not experience** — ability points, a summon's — by the name your battles give them:
yours keeps them where it likes, for a member or, where the record is -1, for the whole party.

A game that works its levels out some other way binds its own **`ILevelProvider`**, and needs no Class Database.

---

## The codex

A journal, a quest log and a bestiary are one thing: entries in categories, each shown once something has happened.
Your game's are a **Codex Database** (Create > RPG Framework > Core > Codex Database, or the Game Data window's Codex
tab), one in the project and none for a game without them. Its **Export** writes it to one file,
`Assets/StreamingAssets/Codex.bin`, which a player reads. A project with none still writes the file, a codex holding
nothing, as every battle reads it for its bestiary (RPGFramework.Battle's README).

- **Categories**: each a name, which the screen showing the codex lists its entries by; an **Array**, a Persistent
  Byte array of the variable map holding each of its entries' states, an element an entry; and **State Names**, the
  keys (`Sheet/Key`) of what states 1, 2 and up are called where the screen shows them — a quest's Started, Done and
  Failed — or none, for a category whose states need no name. **Read In**, which may be left empty, is a second Persistent
  Byte array at least as long, holding the state each entry was in when its page was last read, so the screen can mark one
  just found, or one whose state has moved on since.
- **Entries**: each a name, which a field's script setting it gives; its **category**; a **title** (`Sheet/Key`); a
  **picture**, or none; **Listed From**, the state from which it is on its category's list, 1 unless something must
  happen first; and its **paragraphs**. A bestiary's habits shown once the enemy is beaten are a paragraph from 2.
- **A paragraph** is a text, a picture, a link to another entry, or any of them together, each part left empty where it
  has none: its **text**'s key; **Leads To**, the entry it is a link to, whose title it shows where it has no text of its
  own; **Picture**, a sprite shown above its text or alone; the states it shows in, **From** and **To**, left at 0 for
  every state from 1 and every state to the last; and **Shown When**, Bool variables that must all hold too, as a shop's
  ware has.
- **An entry's state is an element of its category's array, given as it is made**: the category's next, never one
  given before, so deleting an entry frees nothing a save may hold. The inspector shows it below the category, as
  `CodexBestiary[3]`; moving an entry to another category gives it that one's next. State 0 is the entry's before
  anything has happened; above it, a state is whatever a script last set, lower or higher. A field's scripts are
  compiled to the element, so moving an entry the scripts name leaves the fields to export again.
- The inspector shows what stops the export — a category or an entry without a name or sharing one; a category with no
  array, one the variable map lacks, one that is not a Persistent Byte array, or one another category keeps its
  states in; a Read In the map lacks, shorter than the array, of another kind, or that anything else of the codex is kept in; a state name left out below a later one; an entry in no category, or one the codex does not have; an
  element the array has no room for, or one two entries share; an entry listed from 0, or named as a category is; no
  title; a paragraph with nothing to show, leading to its own entry or to one the codex does not have, showing from a
  state past the one it shows to, or shown when anything but a single Bool outside Temp holds — and whether the file
  holds the database as it is. **A player build writes it again where it does not**, and refuses the database while
  anything stops its export. Deleting an array or a Bool from the Variable Map names the category or the paragraph
  reading it first, and deleting an entry the paragraphs that lead to it.

At run time, **`ICodexDatabaseLoader`**, which Core binds, reads the file afresh for each caller. The
**`ICodexDatabase`** it gives lists the `Entries` in the database's order, each a **`CodexEntryDefinition`** — its
`Entry`, the hash of its name, its `Category`, its `TitleKey`, its `Paragraphs`, `ListedFrom`, the first state that makes
it known, and whether a state `IsListed` — and gives an entry's **`CodexCategoryDefinition`** by its category's hash, whose `GetStateKey(state)` is a state's name key,
0 for none. A
**`CodexParagraph`** has its `TextKey`, 0 for a picture alone; `LeadsTo`, the name hash of the entry it is a link to, 0
for none; `Shows(state)`; and `ShownWhen`, the names of the Bool variables that must hold too. `Sheets` holds the
hash of every sheet's name the codex's keys are in.

`GetPicture(entry)` makes an entry's picture once, kept until the database is disposed of. `GetPicture(paragraph)` makes
a paragraph's, which may be as large as a page, so whatever shows an entry calls **`ReleasePictures(entry)`** as it stops
showing it — before it shows the next, as two entries may share a picture.

**`ICodexStateStore`**, which Core binds, reads an entry's state and raises it: `Read(entry)` and `Raise(entry, state)`,
which leaves a higher state as it is, so a battle may raise an enemy to met after the player has beaten it before. For a
category with a Read In, `IsUnread(entry)` is whether the entry is listed and its state is not the one it was last read in,
and `MarkRead(entry)` says it has been read as it is now; without one, nothing is ever unread.

```csharp
using (ICodexDatabase codex = await m_CodexLoader.LoadAsync())
{
    IReadOnlyList<CodexEntryDefinition> entries = codex.Entries;

    for (int i = 0; i < entries.Count; i++)
    {
        if (entries[i].Entry == m_Slime)
        {
            m_CodexStates.Raise(entries[i], 2);
        }
    }
}
```

In the editor, **`ICodexNames`** (`new CodexNames()`) lists the project's categories and entries by name, for a picker
of your own, and `TryGetPlace` gives where an entry keeps its state, as `CodexBestiary[3]`.

---

## Saving

**`ISaveDataService`** saves the Persistent bank:

- **Starting:** `BeginNewGame` begins a new game, every variable at its default, and `BeginSave` a playthrough from a save
  file whose preview says it can be loaded. A new game writes nothing, and has no current save, until the player saves.
- **Writing and managing saves:** `TryCommitSave` writes it, `TryDeleteSave` deletes one, and `GetListOfSaveFiles` lists
  every save, autosaves among them. The player's slots are `save000.sav` to `save255.sav`, and `TryGetUnusedSaveFileName`
  gives the first one free, or false when all 256 are used.
- **When the disk says no**: a save that cannot be written, on a full disk or over a file another program holds, is logged
  and `TryCommitSave` answers false, the old save and the current one as they were, so tell the player, as the Menu
  package's Save menu does. `TryDeleteSave` answers the same way. A save that cannot be read is previewed as damaged.
- **Autosaving:** `WriteAutosave` saves the playthrough to a file of the game's own, `autosave000.sav` and up, taking the
  first not written yet and then the oldest of the `AutosaveSlots` your game keeps, which every playthrough shares. It never touches the player's slots,
  and the save they are playing on stays the current one. It loads as any save does, and its preview says what it is,
  `IsAutosave`. A write that fails is logged and the older autosave kept, the game going on. Nothing
  autosaves by itself: a field's script does it with `AUTOSAVE`, and your own code calls `WriteAutosave`, **except while a
  tutorial plays**, from a menu's command or an item's effect say, as the save it plays on would be written in place of
  the player's.
- **Previews:** `ReadPreview` reads a save without loading it, so a save menu can show each slot's location, play time
  or any other saved value with the game in progress untouched. `SavePreview.Read` and `ReadNumber` take a value's
  name as scripts write it: `Money`, `Items[3]`, `Roster[0].Level`. `PreviewPlaythrough` reads the game in progress
  the same way, as a save made now would hold it, so a menu shows the playthrough's values as a save slot shows a
  save's. `ReadChosenName` takes a character and gives the name the player chose for them, null for none, and `HasStatus`
  says whether a roster record has a status.
- **Playing on another save for a while:** `IPlaythroughAsideService` puts the playthrough aside, its Persistent and
  Session variables, and begins a save file's bytes in its place; `PutBack` returns it as it was. The play time and the
  countdown are held between, the player's settings stay their own, and no file is written.
- **Files are checksummed and written safely**: a write that is cut short, or a power cut just after one, leaves the
  previous file or the new one whole.
- **A save records its layout**, so it still loads after the variable map has changed: a variable added since takes its
  default, a renamed or moved one keeps its value, and a deleted one is dropped.
- **A save that can't be loaded says why**: it is damaged, or was made by a newer version of the game.
- **Saves and settings are files** in the player's data folder, written through `System.IO`, so consoles, which save
  through their own platform services, aren't supported yet.

### Scenarios

**A scenario is a made-up save, kept as an asset** (Create > RPG Framework > Core > Scenario): the values it sets apart from
the Variable Map's defaults, every other persistent variable starting as a new game does. The debug room starts a playthrough
from one, and a tutorial of RPGFramework.Menu's plays on one.

- **Its inspector lists the map's persistent variables** in their own types, arrays and records opened out, with the
  Variable Map's own pickers: a field by name, a spawn point from that field's, a character by name for a roster record's.
- **It keeps only what differs from the map**, shown in bold, each with a reset, and by the variables' ids, so renaming or
  moving one keeps its value. The Variable Map's Delete lists the scenarios setting a variable.
- **For a tool of your own**, `IScenarioLibrary` (`new ScenarioLibrary()`), in Core's editor assembly, lists them by name,
  gives one as the save file it makes, and makes one from a save.
- **`IStreamingAssetLoader`** reads such a file, or any other in StreamingAssets, at run time, on every platform. Core binds it.

## Settings

The player's settings are the **Settings** bank's variables, kept in `settings.dat` beside the saves rather than in
them, since they belong to whoever is playing, not to a playthrough:

- **Core reads the file as the game starts**, before your global installer's `Bootstrap`. With no file, every setting
  starts at its default, which is a first launch; a new game or a load leaves them alone.
- **`ISettingsStore`** reads and writes Core's own, and **`ISettingsService.Commit`** writes the file, if any has changed
  since it was last read or written.
- **Core commits them as the game quits**, so a change made in a menu still open as the player closes the window is kept.
  A crash or a forced quit loses it.
- **A file that cannot be written** is logged, and the settings kept for the next commit to write. **One that cannot be
  read** starts every setting at its default, and is not written over until the player changes one.
- **Your own settings are variables too**: declare them in the Settings bank, read and write them through
  `IMemoryService`, and commit. Scripts cannot use settings.
- **The file records its layout**, as a save does, so settings survive a changed map: one moved or renamed keeps its
  value, and one added starts at its default. A damaged file starts every setting at its default, and one from a newer
  build keeps what this build knows.

### Screens of every shape

**What you author is laid out on 1920 by 1080 units, in the middle of whatever screen there is.** Core's Panel Settings
scale so that this always fits: a taller screen has room above and below it, a wider one at the sides.

- **A dialogue window, the countdown and the word Pause are placed in that frame**, the element named `Root` in Core's
  `Runtime/Dialogue/UXML/Root.uxml`. A window 200 across and 150 down is there on every screen, and over the same place in
  a field, as a field's camera shows at least the picture you framed.
- **A unit is not a pixel.** Text, borders and corners are drawn at the screen's own size: a unit is one pixel on a
  1920 by 1080 screen, two on a 4K one and two thirds of one on a 1280 by 800 handheld. So give an image twice as many
  pixels as it has units, 80 for a 40-unit icon, and it is sharp at 4K.
- **For something laid out from the screen's edges**, such as a display in its corners, put it beside `Root` in a layout of
  your own.
- **To draw for another size**, give each module scene's Panel Renderer Panel Settings of your own, and a `Root` of that
  size.

**The safe area** is the part of the screen sure to be seen: a television may cut the edges off, and a phone has a notch.
Core keeps every module's UI inside it, one of your own included, from the root `FindUIRootAsync` gives.

- **What is in your layout's flow is inside it. What is `position: absolute` still fills the screen**, so make a backdrop,
  a fade or a splash screen's background absolute, with all four sides 0.
- **Where 1920 by 1080 would no longer fit inside it, the UI is drawn smaller** until it does. Panel Settings that scale in
  another way than Core's are only kept inside.
- **It is read twice a second**, as a phone turned over has its notch on the other side. On a computer it is the whole
  window, and nothing is changed.
- **To see it in the editor**, open Window > General > Device Simulator and choose a phone.

### The display

`IDisplayService` is how the game is shown: its window, its frame rate and its graphics quality level. Core binds it, and
RPGFramework.Menu's Config menu puts it in the player's hands.

- **Unity remembers the window and the quality level** between launches by itself, so neither is a setting of Core's. Only
  the frame rate is, `ISettingsStore.FrameRate`: whoever changes it calls `SetFrameRate` on both, and `Commit`.
- **As the game starts, Core puts right a window its display cannot show**, one larger than the display or a full screen at
  a size the display does not list, and sets the player's frame rate.
- **`HasWindow` says whether the game may choose** its size, full screen and frame rate: on Windows, macOS and Linux. On a
  console, on a phone or in a browser it is false, and there Core leaves the rate alone: a console's is its quality level's.
- **A frame rate** is a number of frames a second, `FrameRates.VSYNC`, which follows the display and is what a new map
  begins at, or `FrameRates.UNLIMITED`. A cap waits for no refresh, as Unity ignores a cap while it waits for one, so a
  picture may tear where VSync's would not.
- **VSync waits for as many refreshes as the quality level's own VSync Count**, or one where that is Don't Sync.
- **In the editor the window is only pretended**, the Game view being the editor's; the frame rate and the quality level are
  real, and Unity puts both back as play mode ends.

**A console's Performance and Quality** are two quality levels of your project. In Edit > Project Settings > Quality, add
the two, tick them for the console, and give each its own Render Pipeline Asset — its render scale, its shadows, its
anti-aliasing — and its VSync Count: Every V Blank for 60 frames a second on a 60 Hz television, Every Second V Blank for
30. `GetLevels` lists the levels ticked for the platform the game is on, `SetLevel` chooses one by its name, and Menu's
Config shows them to the player. A desktop's Low, Medium and High are the same, the player's frame rate kept whichever is
chosen.

**To do any of it otherwise** — a television's 40 frames a second, a console's own interface — bind an `IDisplayService` of
your own in your global installer, and Core uses yours.

---

## Input

- **`InputAdapter`**, one per module scene, takes one map of your input actions — give it the project-wide actions,
  which UI Toolkit reads too, and the map's name, as Unity's `PlayerInput` takes an asset and a map — and passes every
  button action in that map on by name, so an action you add is passed on with nothing to wire. It holds the direction
  held, its `Movement`, the map's action you name, for what moves to read each tick. A direction held through a
  transition or a conversation moves the player as soon as movement reaches it again; a button held through one does not
  act again. `IsHeld(action)` says whether a button action, by the hash of its name, is held down now, read from its
  controls, so one held through a change counts at once, as Field's `Run` is read each tick. Give the gameplay modules a map of their own, `Player` in the Starter's, and the menus the `UI` map, so a
  menu's confirm, cancel and the rest come from the one map UI Toolkit reads.
- **Actions are named for what they do**, each read as the hash of its name, so `Cancel` is `Cancel` in any map:
  `CoreActions.Confirm` and `CoreActions.Cancel` are Core's — dialogue reads them — and each module names the rest it
  reads in its README.
- **The player can rebind their controls**, through **`IInputRebindingService`**, which Menu's Controls page uses: the
  Input System's own interactive rebinding on the project-wide actions — any key or button, Escape included, waiting a
  few seconds cancelling — a control in several maps rebound as one, a clash swapped through every map it reaches (or
  refused where two would still meet on one key), and Reset to defaults. `ControlText` is what to show for a control: its
  icon, as rich text, where the screen it is given has one (*Button icons*), or else its name. The
  player's bindings are kept with the other settings, in the `InputBindings` variable, and put back as the game
  starts.
- **A map missing an action a module reads is found before the game runs.** Each module declares what it reads, and
  every module scene's adapter is checked against its scene's module: in the adapter's inspector — which also picks
  its map and movement action from your actions, and has **Add Missing Actions**, adding them unbound for you to bind —
  as the scene loads in play mode, where a problem is logged, and in a player build, which fails naming each. It checks
  each action is there, is a button or a direction as it is read, and is bound to something; that the adapter is given
  the project-wide actions; and, for the menus, that they route the `UI` map. Your own modules can declare theirs the
  same way, with an `IRequiredActions`.
- **`IInputRouter`** passes presses down a stack of **input contexts** until one uses them, and says whether movement
  reaches a context (`MovementReaches`): only when no context above it takes movement (`TakesMovement`). A conversation
  the player can walk away from takes only confirm, and movement reaches the field beneath. Nothing is passed on while
  the screen fades, so a press during a change of module does nothing and nothing moves.
- **`ClockText`** writes the play time as hours and minutes, uncapped, and the countdown as minutes and seconds, two
  digits each, and **`ClockBlink`** blinks a clock's colon once a second. **`CountdownLabel`** is the countdown on
  screen, shown while it is shown, which the field and a battle place; restyle it through `rpg-countdown`.
  **`PauseWindow`** is the window a paused module shows in the middle of the screen, still, its word blinking: the
  module adds it, `Show`s it with the text it chose and `IPauseStore.BlinkSeconds`, your map's `PauseBlinkSeconds`,
  `Tick`s it on real time and `Hide`s it as it resumes; restyle the window through `rpg-pause` and the word through `rpg-pause-word`.
  **`NoticeLine`** is a line at the top of the screen that nothing waits on: an item received, a page added to a journal. The
  field shows one for a script's `SHOW_NOTICE`; a module of yours adds its own, made with `IMarkupService` and `INoticeStore`,
  which Core binds, `Show`s it a text, a name and a number, and `Tick`s it on real time. One is up at a time, for your map's
  `NoticeSeconds`, the next following it; restyle the frame through `rpg-notice-line` and the words through `rpg-notice-line-text`.
- **`FrameTime.Unscaled`** is the seconds since the last frame for whatever of yours counts real time, those `Tick`s included:
  Unity's `Time.unscaledDeltaTime`, but following `Time.captureDeltaTime` in the editor where that is set, which Unity's own
  does not. So a game recorded or tested there at a fixed frame length keeps its fades, typing and clocks in step.
- **`SelectionScope`** is for UI Toolkit screens you build yourself, such as a battle's commands. Over a root element,
  **any elements you link in it take the cursor** — UI Toolkit's own `Label`s, `Button`s, or a `VisualElement` holding
  a portrait and two labels — with nothing of the framework's to place in your layout. Link them with `LinkColumn` and
  `LinkRow`, or one direction with `SetNeighbour`; the cursor moves only between those neighbours, by key, pad or
  pointer alike, and a direction with none goes to the element, as a slider's row wants. `RegisterChosen` says what
  choosing one does — a click on it or anything inside it, or a submit while it has focus. While its input is off
  nothing in it reacts at all. It plays no sound: it raises `Moved` when the player moves the cursor, for your logic to
  play the cursor sound — focus your code sets is not a move. **An element can have a name**, given with `SetName` as the
  hash of what it shows, an item or a character, and given again as a row comes to show something else. `TryFindStep`
  then says which direction to press next to reach the nearest element of a name: none on it already, and false where no
  presses lead to one.
- **The cursor is drawn by USS.** Every element a scope links gets the class `rpg-selectable`: room at its left, and
  the hand drawn there while it has focus (`.rpg-selectable:focus` in `UIShared.uss`). Restyle both in your own
  stylesheet — another image, size or place — and every cursor in the game follows. **`rpg-greyed`** is a choice not
  offered now, half see-through and still on the cursor's path, for any UI to add and your stylesheet to restyle.

## Dialogue

Dialogue windows type text with markup in curly braces, which a menu's help and descriptions read too (*Marked-up text
in a menu*, below):

```
You found a {KeyItem}sword{/KeyItem}!{Wait 1} You have {Var 0} gold.
```

| Markup | Does |
| --- | --- |
| `{Location}…{/Location}` | a style from your **Dialogue Text Styles** asset, by its name: a colour, and whether it flashes |
| `{Colour c}…{/Colour}` | a colour directly, `#RRGGBB` or a name such as `yellow` |
| `{Blink}…{/Blink}` | flashing text |
| `{Character c}` | a character's name: the one the player chose, or else their own from your Character Database |
| `{Member n}` | the name of whoever is in that place in the party, counted from the leader, 0; nothing for an empty place |
| `{Text k}` | the text of any key, such as `{Text Items/Potion}` |
| `{Var n}` | message variable n, 0 to 7, set by the module showing the window, its thousands grouped as the language groups them: `1,234`. `{Var n plain}` is its digits alone, and `{Var n hex}` hexadecimal |
| `{Var name}` | a whole number of your Variable Map's, by the name the map lists it by: `{Var Money}`, `{Var Roster[0].Level}`, with `plain` and `hex` as above |
| `{Plural n a\|b}` | the form of a word that fits a number, message variable n or one of the map's: `{Plural 0 potion\|potions}`, `{Plural Money coin\|coins}` |
| `{Amount}` | in an item's or a spell's description, the first number its effect is given, and in what using it says, what it did; `{Amount 2}` is the second |
| `{Name}` | in what using an item or casting a spell on one member says, that member's name; in a notice, the name it is given |
| `{Button a}` | the player's button for an action, by its icon or its name: `{Button Confirm}`, `{Button Battle/Confirm}` for one map's, `{Button Movement up}` for one direction |
| `{Icon s}` | a sprite, by its name in the Sprite Asset the button icons come from |
| `{Wait s}` | a pause of s seconds, which a press never skips; one at the end of a page holds it before it can be closed |
| `{Speed x}…{/Speed}` | a run typed at x times the message's speed: 0.5 half as fast, 2 twice |
| `{Instant}…{/Instant}` | a run shown all at once |
| `{Mark m}` | nothing: a point called m, `{Mark Slam}`, that whatever shows the window can wait for the typing to pass |
| `{NewPage}` | a new page; where your window shows an arrow while a page waits to be turned, `{NewPage Unmarked}` leaves it off at that break |
| `[…]` | at the start of a page, who is speaking, on a line of their own: `[Old Man]`, `[{Character Knight}]` |
| `{{` | a literal brace |
| any other name | a command of your game's own (*Your own commands*) |

The `\|` in the table is the table's own: a line has a plain `|`.

- **Name a style for what a thing is**, such as a location or a key item, rather than giving it a colour. Recolouring
  every location is then one edit.
- **What a command puts in is only words.** A name the player typed, an item's name or what your game gives is never read
  for markup, so a `{` in one is a letter.
- **List every sheet a line needs where the line is shown**: `Items` for `{Text Items/Potion}`, and the sheet your
  Character Database keeps a character's name in for `{Character Knight}`, as the player may not have chosen one.
  `{Member n}` can be anyone, so it needs every sheet with a character's name. A key no loaded sheet has shows as
  `MISSING KEY` or `MISSING SHEET`. Field's export says which sheet a field is short of.
- **A number by its name is any the map keeps** but a Float, a `ULong`, which holds a hash, and one in Temp, which is the
  running script's. It is the number as the page opens. One of several is named with its place, counting from 0:
  `{Var Inventory[3].Count}`.
- **A plural has as many forms as the language does**, in the order Unicode lists them: two in English, German, Spanish and
  Italian, one and then the rest; two in French, where 0 takes the first; one in Japanese; three in Polish and Russian;
  six in Arabic. It does not show the number, so write `{Var 0}` beside it.
- **A command is written the same in every language**: tell your translators to leave `{Button Cancel}` or `{Amount}` as it
  is and translate only the words around it, and a `{Plural}`'s own words.
- **Tell your translators** too that a word put into a line does not change to suit it: "a" or "an", a gender or a case
  cannot follow `{Text Items/Potion}`. A language that needs them writes the word out in that line.
- **A speaker can have a name, a colour, a style or an icon**, but nothing that types, as their line is shown whole.
- **A run's speed multiplies the message's**, so a player who chose slow text still reads it slowly. A `{Wait}` inside an
  instant run still holds.
- **A mark lets something land on a word**: in `I said {Mark Slam}GET OUT!` it is passed as the "G" is about to show. Each in
  a line has a name of its own, and it is the same name in every language, before the word that matters there. A press that
  finishes the typing passes every mark up to where it stops, so write `{Mark Slam}{Wait 0.3}` where a beat should be kept.
  `IDialogueWindow.HasTypedPast` says whether the typing has passed one; a field's script waits with
  `WAIT_FOR_DIALOGUE_MARK`.
- **An arrow that says there is another page is your layout's to have.** Core's window has none. To have one, copy
  `Runtime/Dialogue/UXML/DialogueWindowUI.uxml` into your project, add
  `<ui:VisualElement name="NextPage" class="dialogue-window-next-page"/>` inside the window, and pick your copy on your
  Dialogue Window UI Provider. It blinks once a page is typed and a press will turn it, and the last page never shows it.
  The class is Core's arrow in the window's corner; leave it out to draw your own. The Dialogue Preview shows Core's arrow
  where your layout has the element.
- **A button is shown as the player has it now**: `E` on a keyboard, a pad's button once they pick one up, and the new
  key once they rebind it. It is the last device they used, never the mouse, and a message already open changes with it.
  The action is one of your project-wide actions; where two maps have it, the one taking input. It is drawn as an icon
  where there is one for it, and otherwise named, `Cross` or `A` as the pad in their hands calls it; the names are the
  Input System's own, and an action with nothing on that device shows `-`. An icon types, blinks and takes a style as one
  letter does.
- **Windows have styles**, spoken, thought or transparent, and type at the player's message speed, within the range
  your variable map sets (`MessageSpeedSlowest`, `MessageSpeedFastest`). They open and close in the time it sets,
  `MessageWindowSeconds`, zero for windows that appear and go at once.
- **A press finishes the typing only where your game says**, `PressFinishesTyping`, and then only up to the next
  `{Wait}`, which counts down whatever is pressed. A module can say otherwise for a window with
  `IDialogueWindow.SetMessageSkip` — `GamesChoice`, `OnPress` or `Never` — as the field does for a channel. A window the
  player does not answer, one left up while they carry on, always types at its speed: the press is what is under it.
- **A window can be sized to its text** at a point (`IDialogueWindow.FitToText`): one size for every page, lines breaking
  where the author breaks them, kept on the screen.
- **A question's answers are chosen like a menu's**, by key, pad or pointer: hovering one selects it, and a confirm
  press or a click answers. They take input only once the last answer has typed.
- **RPG Framework > Dialogue > Dialogue Preview** types a line as the game will and lists any mistakes in its markup, in
  the language you pick there. It has no player to ask, so a character has their own name, a button is the keyboard's, by
  name, a command of yours gives its sample, and an icon shows its sprite's name.

### Your own commands

A name in braces that the framework does not know can be your game's. Its class gives the words shown in its place:

```csharp
[DialogueCommand("Weather", "raining")]
internal sealed class WeatherCommand : IDialogueCommand
{
    private readonly IWeather m_Weather;

    public WeatherCommand(IWeather weather)
    {
        m_Weather = weather;
    }

    // What the writer put after the name, or empty: "tomorrow" for {Weather tomorrow}.
    string IDialogueCommand.GetText(string argument) => argument == "tomorrow" ? m_Weather.Tomorrow : m_Weather.Today;
}
```

Hold each by its name in an **`IDialogueCommandDatabase`**, and bind that in your global installer:

```csharp
internal sealed class GameDialogueCommands : IDialogueCommandDatabase
{
    private readonly Dictionary<string, IDialogueCommand> m_Commands;

    public GameDialogueCommands(IWeather weather)
    {
        m_Commands = new Dictionary<string, IDialogueCommand> { { "Weather", new WeatherCommand(weather) } };
    }

    IReadOnlyDictionary<string, IDialogueCommand> IDialogueCommandDatabase.Commands => m_Commands;
}
```

- **The attribute is for the editor**: a line naming a command no class declares is reported as a mistake, as is a name
  the framework or a style of yours has, and its second argument is what the Dialogue Preview shows. As the game starts
  in the editor, an error names a command declared and not in the database, or in it and not declared.
- **It is asked once as each page opens**, and gives words alone. To play a sound or shake the screen, use a script.
- **If it reads text from a sheet**, list that sheet yourself wherever the command is used: export cannot see into code.

### Marked-up text in a menu

**`MarkupLabel`** is a label whose text is read as a message's is and shown all at once: buttons by the player's own
control, icons, colours, styles, names, words, numbers and your own commands. Use it for a menu's help line and its longer
texts, and bind its **`markup`**, not its `text`:

```xml
<RPGFramework.Core.UI.MarkupLabel class="rpg-ui-label">
    <Bindings>
        <RPGFramework.Localisation.StaticLocalisedText property="markup" key="CodexMenu/ReadHelp"/>
    </Bindings>
</RPGFramework.Core.UI.MarkupLabel>
```

A menu of RPGFramework.Menu's reads every one in its layout. In a UI of your own, take **`IMarkupService`**, which Core
binds, and call `Attach(root)` once the layout is made, and again for any label you add later; until then a label shows
its text as written.

- **It follows the player's controls**: a button in it changes as they turn to another device or rebind it.
- **What only a message does is left out** — `{Wait}`, `{Speed}`, `{Instant}`, `{Mark}`, `{NewPage}` and the message
  variables 0 to 7 — and the editor says so. A `[` begins no speaker.
- **An item's or a spell's description can show its own number**: `Restores {Amount} HP to one member.` is right however
  you change the Potion. `{Amount}` and `{Amount 2}` are the two numbers the entry gives its effect, as the database
  shows them, and `{Plural Amount turn|turns}` and `{Plural Amount 2 turn|turns}` fit a word to one. A line of your own
  shows one with `ShowDescription`, and what came of a use, with `{Name}`, with `ShowNotice`.
- **Every other text is shown as written**, a name, a title or a plain label's, so a command in one would show its braces.
- **The exports check these texts** in every language you have them in: a description asking for a number its effect is not
  given, what a use on everyone says asking for a name, a mistake in the markup, or a command in a name stops the export. The sheets of the words a description shows,
  such as `{Text Items/Potion}`'s, are loaded with the database.

### Button icons

Core comes with 19 plain icons for a pad's buttons, sticks and triggers, on its own **Panel Settings**, which show the
button's place rather than any one maker's symbols. A keyboard's keys have none, so they are named. To draw your own:

1. **Slice a texture into sprites in the Sprite Editor, each named for its control**: the device's layout in the Input
   System, then the control's path — `Gamepad/buttonSouth`, `Gamepad/dpad/up`, `Gamepad/leftTrigger`, `Keyboard/enter`.
   The Input Debugger lists both. Put each pivot at the sprite's left edge, as it sets where the icon starts on the line.
2. **Make a Sprite Asset from it**, Assets > Create > UI Toolkit > Text > Sprite Asset, and set each icon's size and height
   on the line there.
3. **Name it as the Default Sprite Asset** of a Panel Text Settings (Assets > Create > UI Toolkit > Panel Text Settings),
   named in turn by the Panel Settings your module scenes' Panel Renderers use.

- **A pad's own family comes first.** An icon is looked for by the layout of the pad in use, then by each layout that one
  is based on: `DualSenseGamepadHID`, `DualShockGamepad`, then `Gamepad`. So one set can serve every pad, a family's own
  beside it is used for that family alone, and a console's pad needs only sprites named for its layout.
- **A control with no icon is named**, so a set can hold as few as you like. A direction made of four keys is always named.
- **Every icon must be in that one Sprite Asset**: Unity's text does not look for a sprite by name in its fallbacks.
- **A picture that is not a button goes there too**, under any name you like, and `{Icon Star}` draws it.
- **The makers' own symbols are not included**: use them on the terms of whoever owns them.

## Transitions, system sounds and the update loop

- **`ITransitionService`** covers and reveals the screen, drawing on a panel above every module's UI, so menus and
  dialogue are covered too. Core uses it around every change; a module uses it for its own steps, such as a field jump
  or a menu change. A **transition** is an asset that covers or reveals over its own seconds and curve, and may play a
  **sound** as it starts — chosen in its inspector by name from your sound effect providers and stored as the name's
  hash, so it loads from wherever your `ISfxPlayer` gets its sounds, bundles included. Core has five kinds (Create >
  RPG Framework > Transitions):
  - **Colour** — a colour laid over the screen by opacity.
  - **Subtractive** — an amount taken from each channel of the live screen and clamped at zero, so colours sink into
    black, dark ones first: the look of PS1-era fades. Its colour is what is taken once covered; white takes
    everything. It is a UI Toolkit backdrop filter, which only URP draws, so on another pipeline fade with a colour.
    Core ships **`SubtractiveFade`**, half a second to black.
  - **Mask Wipe** — a greyscale texture stretched over the screen, with a softness for its edge: a cover reaches the
    texture's black first and its white last, and a reveal through the same texture uncovers its white first.
  - **Material** — any UI material, such as a UI Shader Graph's, given how covered the screen is, 0 to 1, in its
    `_Covered` float; one that captures the frame draws over a picture of the screen as its element's texture.
  - **Sequence** — stages played one after another, each through its own curve in a share of the sequence's seconds
    in proportion to its own, and staying as it finished beneath those after it, as a flash before a wipe. It plays
    its own sound, not its stages'.

  Core ships **`NoTransition`** too, for a change made in plain sight: named as the cover, it leaves the screen as it is and
  there is nothing to reveal after it, whatever the change names. Input is still held until the change is made. It is for a
  change that keeps a camera drawing throughout, such as a menu opening over a battle: one scene making way for another is seen
  as it happens.

  Your own derives from `TransitionAsset`: it builds what it draws in `Begin`, in the context's `Host`, and shows it as
  covered as the screen in its playback's `Show`; `Seconds` tells it how long it lasts, for motion it times itself. One
  that returns true from `CapturesFrame` is handed a picture of the screen as it starts, and owns the whole screen, so
  the change it covers is carried out beneath it at once. Black lies beneath a transition once the screen is fully
  covered, and beneath a captured frame, so a frame in which no camera renders never shows, as between one module's
  scene going and the next's loading. Transitions are named by the hash of their names (`NameHash`), `0` for the
  defaults; a `ModuleChange` names its cover and reveal (`WithTransitions`), and `CoverSeconds` says how long a cover
  takes, for a music fade timed to it. A cover while the screen is covered, or a reveal while it is clear, does
  nothing, and nothing routed reaches a module from a cover starting until a reveal starts. `RevealAsync` completes
  `true` once the screen is clear, or `false` when a cover asked for meanwhile took over.
- **A module's own transitions**: a **`TransitionLayer`** plays the same transitions into an element of the module's
  own, beneath its UI — Field fades the screen under its message windows with one — each from wherever the last left
  it, with `Cut` to cover or clear at once. It plays no sound: play the transition's `Sound`, found with `FindCover` or
  `FindReveal`, as you start one. A **`ScreenColour`** takes a colour from everything beneath an element, or
  adds one, live, drawn with the config's `ScreenColourShader`; it is what the Subtractive kind draws with, and needs
  URP.
- **`ISystemSoundConfig`**: the sounds every module shares — `Cursor`, `Confirm`, `Cancel`, `Error` — and `NewGame`,
  `LoadGame` and `SaveGame`, each a sound's name hash, `0` for none. Your game picks them in a **System Sound Config**
  asset and binds it; the menus, the dialogue's questions and the debug room play them through the `ISfxPlayer`, so
  your game writes no audio code for them. A sound of your own — your menu's, an item's — is yours to pick and play the
  same way: a `ulong` field marked `[SoundName]`, which the inspector offers by name, played with `ISfxPlayer.PlayAsync` when it is not `0`.
- **`[VariableName(VariableWidth.Bool)]`** marks a `string` as a variable's name, which the inspector and the UI Builder
  offer as a list of the map's single variables of that width, outside Temp — as a menu entry's `when` is picked.
- **`IVibrationService`** runs the motors of the player's gamepad for a time, and does nothing without one.
- **`UpdateManager`** ticks `IUpdatable` every frame, `IFixedUpdatable` every physics step and `ILateUpdatable` every
  frame after Unity has animated, so a module owns its own
  update and stops it by unregistering. A change asked for during a tick takes effect before the next, the last asked
  for each standing, and registering twice ticks once.

---

## The Game Data window

**RPG Framework › Game Data** holds the game's data in one window, its tabs listed down its left. Each tab shows the
project's asset through the inspector it already has, so an edit there is the same as one in the Inspector, with
Unity's Undo. Each package brings its own tabs, so you see those of the packages you have:

| Tab | Asset | Package |
| --- | --- | --- |
| Fields | the Field Designer: the fields, and each one's prefab, text, scripts and encounters | Field |
| Variables | the Variable Map | Core |
| Characters | the Character Database | Core |
| Items | the Item Database | Core |
| Spells | the Spell Database | Core |
| Equipment | the Equipment Database | Core |
| Shops | the Shop Database | Core |
| Statuses | the Status Database | Core |
| Classes | the Class Database | Core |
| Codex | the Codex Database | Core |
| Tutorials | the Tutorial Database | Menu |
| Enemies | the Enemy Database | Battle |
| Enemy Groups | the Enemy Group Database | Battle |
| Encounters | the Encounter Database (Battle), then the Encounter Config (Field) | Battle, Field |
| Battle Arenas | the Battle Arena Database | Battle |
| Music | the Music Asset Provider | Core |
| Sound Effects | the SFX Asset Provider | Core |
| Text | the Localisation Master | Core |
| System | the System Sound Config, the Transition Config, the Transition Database, the Dialogue Window UI Provider and the Dialogue Text Styles (Core); the Menu UI Provider and the Menu Transition Config (Menu); the Module Router Config (the module router); the Battle Audio Provider (Battle) | several |
| Debug Room | a Scenario, picked from the project's, only with `ENABLE_RPG_FRAMEWORK_DEBUG` defined | Debug room |

Where the project has none of an asset under `Assets`, its tab offers to create one, named as its create menu names it:
in `Assets/RPG Framework` where a player build can load it, such as the Variable Map, and in
`Assets/RPG Framework/Editor` where its type is an editor assembly's, as the Item Database's is; where it has several, a
picker above the inspector chooses which to show. An asset is found by its type wherever it is, so one moved elsewhere,
or a sample's, is still the project's. The window opens on the tab it was last on.

**A database lists its entries master–detail** — the Item, Spell, Equipment, Shop, Status, Class, Codex and Character Databases, the Dialogue
Text Styles, Menu's Tutorial Database, and Battle's Enemy, Enemy Group and Encounter Databases: the entries by name on the left, narrowed by the
search field above them, and the chosen entry's fields on the right. **Add**, **Duplicate**, **Delete**, **Copy** and
**Paste** are on the toolbar and each row's context menu; several entries can be chosen at once, and a row dragged moves
its entry while nothing is searched for. A name is an entry's identity, so Add, Duplicate and Paste give a free one, a
number added (`IronSword2`). Copy puts the entries on the clipboard as text, to paste into a database of the same type,
in this project or another; an asset an entry names, a portrait or an icon, travels by its GUID, so another project
shows it only if it has that asset. Delete always asks first, and its question lists what names an entry: an enemy group
its enemy, an encounter its group, an equipment piece a character who may wear it. Every change undoes.

**The Variables tab lists the map's variables the same way**, as the Variable Map's own inspector does, beneath the
banks' sizes, the required variables while any are missing, and **Validate**. Beside the search, a choice of bank —
**All**, **Persistent**, **Session**, **Temp** or **Settings** — narrows the list, and rows are dragged only under All
with nothing searched for. **Add** makes a **Value**, a `Byte`, or a **Record** of one field, in the bank shown, and
the chosen variable shows its name, bank, width and count, its id and offset, its description and its default, or a
record's fields, with a note under a name that is taken or that scripts cannot use. The map gives every variable
added, duplicated or pasted the next id and the first gap it fits, and moves no other, so a copy never takes its
original's id or a deleted variable's. **Delete** never deletes a variable a package requires, and says so; its
question lists what reads a variable, such as a shop's ware shown only while it holds, wherever a package says so
through Core's editor's `IVariableReaders`, found by type, as your own tools can.

**A list of assets is master–detail too** — the Music tab's songs, the Sound Effects tab's sounds, the Transition
Database's transitions and Battle's arenas: each named by its asset, and the chosen asset's own inspector on the right,
or for an arena its prefab and Open Prefab. **Add** makes an asset beside the chosen one's, or in a folder of
`Assets/RPG Framework` with none chosen — a song; a sound or a collection; a transition of any type the project has,
Core's or your own; an empty prefab for an arena. **Duplicate** copies the asset under a free name, and **Remove** takes
it off the list and keeps its file. The Music and Sound Effects tabs show the provider's own tools above the list, its
generators and Build bundles, **Play** on each row and **Stop** on the toolbar.

**Play and Stop are beside every sound and song picker** — a sound effect's field anywhere, the battle music in the
Variable Map, the music and sound arguments of the Field Designer's blocks — playing in the editor, one at a time.

**A character's starting values** show beneath its fields on the Characters tab: the Variable Map's `Roster` record
whose `Character` is that character, each field drawn as the Variable Map draws it. A change there is the map's
default for that record, which a new game begins from. Which record starts as which character stays the Variable
Map's choice, so a character no record starts as says so.

**A tab of your own, or a section on one of the framework's**, is a class implementing `IGameDataSection` in an editor
assembly. The window finds it by type, so it needs a public parameterless constructor, as a class without a
constructor has:

```csharp
using RPGFramework.Core.Editor;
using UnityEngine.UIElements;

internal sealed class CardRulesSection : IGameDataSection
{
    private const string TITLE = "Card Rules";

    string IGameDataSection.Tab => "Cards";

    int IGameDataSection.Order => 1600;

    string IGameDataSection.Title => TITLE;

    VisualElement IGameDataSection.Create()
    {
        IProjectAssetInspectorFactory inspectors = new ProjectAssetInspectorFactory();

        return inspectors.Create(typeof(CardRules), TITLE);
    }
}
```

`IProjectAssetInspectorFactory` makes what the framework's own tabs show — your project's asset of that type through its
inspector, Create where there is none, a picker where there are several — and takes an internal type as readily as a
public one. `Create` can return any element instead; a section that shows more than an asset's inspector, as the
Fields tab does, creates its asset where the window would through `IProjectAssetFactory`:

```csharp
IProjectAssetFactory assets = new ProjectAssetFactory();

assets.Create(typeof(CardRules), TITLE);
```

**Your own database** lists its entries master–detail through `IDatabaseInspectorFactory`, every other field drawn as
the default inspector draws it:

```csharp
using RPGFramework.Core.Editor;
using UnityEditor;
using UnityEngine.UIElements;

[CustomEditor(typeof(CardDatabase))]
internal sealed class CardDatabaseEditor : UnityEditor.Editor
{
    public override VisualElement CreateInspectorGUI()
    {
        IDatabaseInspectorFactory inspectors = new DatabaseInspectorFactory();

        return inspectors.Create(serializedObject, "m_Cards", "m_Name", "NewCard", null);
    }
}
```

The arguments are the array of entries, each entry's name, what Add names a new one, and what else names an entry,
given its name, for Delete's question to list — null where nothing does. A sixth, of the entry's name too, gives what
the chosen entry shows below its fields, such as a button that tries it in the game.

**A list of assets of your own** goes through `CreateForAssets`, given the array, the asset within each element (empty
where the element is the asset) and an `IListedAssetFactory`, which says what Add makes:

```csharp
internal sealed class BoardFactory : IListedAssetFactory
{
    private readonly string[] m_Kinds;

    public BoardFactory()
    {
        m_Kinds = new[] { "Board" };
    }

    string[] IListedAssetFactory.Kinds => m_Kinds;

    string IListedAssetFactory.Folder => "Assets/RPG Framework/Boards";

    string IListedAssetFactory.Extension(int kind) => ".asset";

    string IListedAssetFactory.NewName(int kind) => "NewBoard";

    UnityEngine.Object IListedAssetFactory.Create(int kind, string path)
    {
        CardBoard board = ScriptableObject.CreateInstance<CardBoard>();

        AssetDatabase.CreateAsset(board, path);

        return board;
    }
}
```

```csharp
return inspectors.CreateForAssets(serializedObject, "m_Boards", string.Empty, new BoardFactory());
```

With several kinds, Add offers them in a menu, and `Create` is given the one chosen; `Folder` is where a new asset goes
when none is chosen to put it beside. The path `Create` is given has a free name and the kind's extension.

Sections naming one tab share its page, each under its title, in `Order`; the tabs are listed by name, alphabetically.
`GameDataTabs` names the framework's tabs and the order of each one's first section, a hundred apart, so a section can
go on System, or before or after another on its tab. A section's content is made the first time its tab is shown.

- **A page scrolls**, unless its tab has one section marked **`[GameDataFillsTab]`**, which is given the tab's whole
  height to lay itself out over, scrolling where it needs to, as the Fields tab is. A database's list takes the height
  the rest of its page leaves, so the page scrolls only in a window too short for it.
- **A section holding edits it has not saved** — the Fields tab holds a field's prefab as a copy until you save it —
  implements **`IGameDataSectionChanges`**: whether it has any, Save and Discard. The window asks before it closes with
  any, as Unity asks of any window, and lets every such section go as it closes.

### Exporting

What a player reads is written from the data by exports. The window's toolbar runs them: **Export** runs the shown
tab's, **Export All** every tab's, in this order, as the fields' checks read every other tab's names:

| Tab | What its export writes |
| --- | --- |
| Text | the `.locbin` files, the manifest and any keys classes, from the master's last Pull (Generate files) |
| Statuses, Classes, Characters, Items, Spells, Equipment, Shops, Codex, Tutorials | the database's file in `StreamingAssets` |
| Music, Sound Effects | a bundle per song or sound, once the project reads them from bundles: build them first with the provider's Build bundles |
| Battle Arenas | `Arenas.bin`, their list, and a bundle per arena |
| Fields | `Fields.bin`, their list, and a bundle per field, its scripts compiled into it |

- **One refused leaves the rest to run.** An export reports what stops it before it runs — a database's problems, a
  field's — and the console lists each refused export's problems.
- **A generated script — a sheet's keys class — is compiled once every export has run**, and only when one was written, as building bundles in
  the same call would drop the compile its write started.
- **Edits the Fields tab holds unsaved** are offered a save first, as an export reads what is saved.
- **A tab whose data has changed since its export** is marked with a yellow dot in the list, where its export can tell:
  a database edited, a song added, a variable moved since the fields were exported. Hovering the tab says so too, and
  Export clears it.
- **Only the bundles whose data changed are built again**, the rest kept from the last export, and those no longer
  listed deleted. **Rebuild All**, beside Export All, runs every export building every bundle afresh, for when
  something they cannot see has changed, such as a graphics setting deciding which shader variants a bundle keeps.

**An export of your own** is a class implementing `IGameDataExport` in an editor assembly, found as a section is:

```csharp
using System;
using RPGFramework.Core.Editor;
using UnityEditor;

internal sealed class CardRulesExport : IGameDataExport
{
    string IGameDataExport.Tab => "Cards";

    int IGameDataExport.Order => GameDataExportOrder.FIELDS - 50;

    string[] IGameDataExport.Problems => Array.Empty<string>();

    bool IGameDataExport.IsExported => CardRulesFile.IsCurrent();

    bool IGameDataExport.Export(bool rebuild)
    {
        CardRulesFile.Write();

        return false;
    }

    string[] IGameDataExport.BuildForPlayer(BuildTarget platform, bool rebuild)
    {
        CardRulesFile.Write();

        return Array.Empty<string>();
    }
}
```

`Export` returns whether it wrote a script, so the window knows to compile. `BuildForPlayer` is what a player build runs
(below): it writes what is data, for the build's platform, and returns what refuses the build — what stops it, a
script that would change. `rebuild` asks both to build afresh what an earlier run left to be reused, as Rebuild All and
a clean player build do; an export keeping nothing between runs, as this one, ignores it. `GameDataExportOrder` names the framework's exports' places, a hundred apart; an export whose
checks read the fields' names goes after them.

**An inspector showing its export**, as the Item Database's does — what stops it, whether what it wrote is current,
and an Export running the same export the window runs — adds `IExportPanelFactory`'s element below its own:

```csharp
IExportPanelFactory exports = new ExportPanelFactory();

root.Add(exports.Create(serializedObject, new CardRulesExport(), "The file holds these rules as they are.",
                        "The file is out of date.", "Write the rules to StreamingAssets"));
```

It looks again a moment after the asset changes, and asks for a compile when the export wrote a script.

**An export of one asset to one file**, as the framework's databases are, is made by `IDatabaseFileExportFactory`, given what
finds its problems and what writes its bytes. It finds the project's one asset of the type, says so where there are several,
and writes only what changed, so each member of your `IGameDataExport` passes on to it:

```csharp
IDatabaseFileExportFactory files = new DatabaseFileExportFactory();
IDatabaseFileExport        cards = files.Create<CardDatabase>("Card Database", "Cards.bin", FindProblems, Write);
```

### A player build

**Every player build runs the exports first**, before it starts, in Export All's order, so nothing it ships is stale:

- **What is data is written again for the build's platform**, each file only where it has changed: the item, spell,
  equipment, shop, codex and tutorial files, the lists of arenas and fields, the text's `.locbin` files and manifest, and the music, sound, arena and field bundles, the
  fields' scripts compiled against the variable map and the opcodes as they are.
- **What is code is compared**, as a build cannot compile a script it writes: a sheet's keys class. **One that would change
  refuses the build**: Export All, let it compile, then build.
- **What stops an export refuses the build too** — a database's problems, a field's — every one listed by tab once all
  have run.
- **Only the bundles that changed are built again**, the rest kept from the last build, and those no longer listed
  deleted. **Unity's Clean Build** (the Build Profiles window's Build menu) builds every bundle afresh too.
- **The bundles are built for the platform being built**, so after building for another than the editor's, Export All
  again before playing in the editor. Text is built from the master's last Pull on this machine; a machine that has
  not pulled ships the files it has.

**What only a bundle uses is kept in the player.** Unity strips from an IL2CPP player what nothing in the build names, and
it does not look in asset bundles, so a component only a field holds could be missing there and never in the editor. As the
player is stripped, Core tells Unity every type the bundles under `StreamingAssets` hold, read from the `.manifest` file
Unity leaves beside each: their scripts, the classes a `[SerializeReference]` field holds, and Unity's own components,
which a phone's build links in one by one.

- **A bundle of your own is covered** where it is under `StreamingAssets`, its manifest beside it, as the player is built.
  What only a bundle from elsewhere uses, one downloaded say, is yours to name in a `link.xml`.
- **An export of your own that builds bundles** ends with `IAssetBundleFolder.Tidy`, giving it the folder and the bundles it
  should hold. It deletes the others, and takes your machine's folders out of the manifests: Unity writes the full path of
  each bundle another uses, and the manifests ship with the player.
- **What was kept** is listed in `Library/RPGFramework/BundledTypes.xml`, written again by every build that strips.
- **Leave Managed Stripping Level at Minimal**, IL2CPP's default. Above it Unity strips the constructors dependency
  injection calls, and the game does not start.

---

## Tests

Core's tests are in `Tests/Editor`, on Unity's Test Framework. They compile only in a project that lists Core as
testable, so a game that doesn't builds none of them. To run them, add Core to `testables` in `Packages/manifest.json`:

```json
"testables": [
  "com.rpgframework.core"
]
```

then open **Window › General › Test Runner** and run the **EditMode** tests.
