# The Leossey

> Fired from your job, and hunted down by a surveillance state. Make it home.

## Play the Game

**[Play The Leossey in your browser](https://feit-comp30019.github.io/2026s2/#/preview/goats-unite/2/66e500ae9230a5e5dbb9c01ac62ee0cc17a818e5)**

## Gameplay Trailer

**[Watch the gameplay trailer on YouTube](https://www.youtube.com/watch?v=y9_SgaOZQnk)**

## Poster

<div>
  <img  src="Images/game_poster.png" alt="Leossey Poster" width="500">
</div>

## Table of Contents

- [Game Overview](#game-overview)
- [Story and Narrative](#story-and-narrative)
- [Gameplay and Mechanics](#gameplay-and-mechanics)
- [Levels and World Design](#levels-and-world-design)
- [Art and Audio](#art-and-audio)
- [User Interface](#user-interface)
- [Technology and Tools](#technology-and-tools)
- [Team Communication, Timelines and Task Assignment](#team-communication-timelines-and-task-assignment)
- [Possible Challenges](#possible-challenges)
- [References](#references)

---

## Game Overview

### Core Concept

*The Leossey* is a short 2.5D game: Leo, an office worker, is laid off from his job in 2177, in the city of Mythica, and must journey back home to his AI wife **Pen** after he retaliates against his company. Play starts inside the dark, empty office tower he used to work in, and follows the player through 4 chapters: a darkened office building, a train, a casino, and a battle at home. The run is designed to take about ten minutes for a player who knows the controls; first-time testers took longer (see [Progression](#progression)).

The city seeks to find and kill Leo for his actions. The obstacles and enemies are a modern retelling of the Odyssey, cameras for cyclopses, ads for sirens, drones for suitors, casinos for lotus flowers. A simple win state exists throughout the game - get back to your wife.

### A Future 150 Years From Now

The theme is a mapped epic, a Greek-style Nostos, in a futuristic world controlled by evil interests. An AI replaces Leo, an AI machine is his wife, the city runs on cameras, information, and addiction. Taking inspiration from **The Odyssey**, the goal is to get home. The setting is informed by the time of the game, set 150 years in the future, in 2177.

How it Compares to The Odyssey:


| The Odyssey     | The Leossey obstacle                | What the player meets                                                       |
| --------------- | ----------------------------------- | --------------------------------------------------------------------------- |
| Cyclops         | Giant surveillance camera           | An office security-camera hub that watches, detects, and blocks the way out |
| Sirens          | Passengers + holographic billboards | Phone-addicted grabbers inside the train; personal ads outside the train    |
| Lotus / Calypso | Casinos                             | Games that fog the mind until puzzles clear it                              |
| Suitors         | Enforcement drones                  | Corporate swarm on the doorstep after you finally get home                  |
| Penelope        | Pen                                 | Domestic AI at the house: sincere, waiting, the goal                        |


### Genre

Narrative adventure with 2.5D action: angled third-person, WASD/arrows, episode-specific chapters with unique battles, but a single overarching story.


| Comparable | Shared DNA                                         | How *The Leossey* differs                                            |
| ---------- | -------------------------------------------------- | -------------------------------------------------------------------- |
| *Inside*   | Short, dark path through a hostile environment     | Not purely mute dystopia, the end goal is a sincere homecoming       |
| *Hades*    | Myth retelling players can live through the story, | Not a roguelike; one short, linear epic.                             |
| *Stray*    | Future-city voyage through connected chapters      | Not a cat, not an open district: four authored chapters to get home. |


### Target Audience

Student players, ages **18-25** who may have seen the Odyssey or are interested in that story, as well as knowing about AI, and understanding the future it may pose. They play short indie games and narrative games, enjoy compelling stories and puzzles.

### Unique Selling Points

- **Myths as mechanics, not costumes:** The Cyclops is a camera you have to blind, the Sirens are passengers and ads that hold you on the train, Lotus/Calypso is a casino that fogs the will to leave, the Suitors are drones on the doorstep. Same nostos as the Odyssey; the threats are systems, not skins.
- **Sincere homecoming to an AI partner:** The only win is reaching Pen. Every chapter either gets Leo closer to her or resets and delays him. The future took his job and still left him someone to get home to — that is the point of the run, not a twist ending.
- **One short run, four authored looks:** Flashlight and emergency lighting against the camera, holographic scanlines on the train, mind-fog in the casino, drone deformation at the house. Each chapter's light *is* how that obstacle plays, not one combat loop with a shader stuck on.

---

## Story and Narrative

### Backstory and Setting

The year is 2177. The city of Mythica is a surveillance state, watched over by cameras, drones, and AI. Workplace AI takes the jobs that used to belong to the people, and integrates into every facet of human lives.

Leo lives in this world. His job as a data janitor has been replaced today, with an AI that he trained with his work. Instead of taking the job back, he lashes out, installing a Trojan Horse virus on their systems. He is now a man on the run, trying to get back to his AI wife, **Pen**.

AI has replaced his job, his wife, and his life. He just wants to get home, but faces a long journey ahead of him.

The game is a modern retelling of the Odyssey, set in an AI future where technology, not magic, poses the threats.

### How the story unfolds

The story runs linearly and is told through rigged, captioned cutscenes with no voiceover. The opening (the AI Leo trained, his termination, the desk and the Trojan, Pen waiting at home) plays straight into four playable chapters. Each chapter opens with its own cutscene, and Episode 1 has a second one when the Eye goes down. Between chapters, Leo stumbles to the station and boards, staggers off the train into the casino, and talks with EVA about what he has forgotten. A drone swarm opens Episode 4. The ending plays the reunion, Pen's reveal and the blackout: the city goes dark and the drones fall, Pen's AI glow glitches on and off, and she and Leo hold hands looking out over the city. The game freezes on that frame, Pen still glitching, and the title card comes up over it. Failure resets the character within the chapter and has no bearing on the overall story.

The scrawl is captions over the cutscene shots, not a still: AI has taken the role Leo trained it on, and his job is terminated. That beat sits between the office image and the desk image, over the `Trailer_Terminated` shot.

| #   | Stage  | Image                                 | Information                                                                                     |
| --- | ------ | ------------------------------------- | ----------------------------------------------------------------------------------------------- |
| 1   | Office | ![Office](Images/still-01-office.jpg) | Leo at his workstation. The room is ordinary; the systems are all AI.                           |
| 2   | Desk   | ![Desk](Images/still-03-desk.png)     | He clears the desk before plugging in a USB marked **Virus** into his computer.                 |


> *The two images above illustrate the opening beats for this document. In the build those beats are told with the captioned `Trailer_Agamemnon`, `Trailer_Terminated`, `Trailer_Desk` and `Trailer_PenWaiting` cutscene shots.*

These two stills plus the scrawl set the scene. Gameplay starts with Leo still inside the dark office tower he used to work in, now powered down for the night, with the company hunting him through the same camera network that watched over the job he just lost.

From there, the story continues along the voyage:

1. **Episode 1 — Office (playable).** Dark, powered-down office building at night. Flashlight, four spear pieces hidden around desks and side rooms, a giant security-camera hub (Cyclops) built into the building's network. He must collect the pieces to assemble a spear and destroy the camera hub to escape.
2. **Transit (playable, short).** He finds a way out of the building and boards a train.
3. **Episode 2 — Train (playable).** Reach the front of the train. Mindless passengers on their phone try to grab you, and draw you in to use your phone, as holographic billboards outside display personalised ads like sirens.
4. **Episode 3 — Casino district (playable).** The lure has two faces: **EVA**, a holographic host, and the games themselves (Lotus). Beating puzzles clears the mind-fog, and your only goal is to escape the casino.
5. **Episode 4 — Closing: House (playable, then cinematic).** Drones arrive as enforcement for the property damage of the virus, from the company. They are the suitors. Clear them to reunite with Pen.

There is one win: he gets home to his AI wife, Pen.

```mermaid
flowchart TD
  skip["Skip-to-episode menu<br/>tutor / 10-minute path"]
  stills["Cutscene: captioned opening<br/>AI, termination, desk, Pen"]
  office["Playable: Episode 1 Office<br/>flashlight, spear, giant camera"]
  station["Playable: transit line<br/>boards the train"]
  train["Playable: Episode 2 Train<br/>phone-grabbers and billboards"]
  casino["Playable: Episode 3 Casino<br/>EVA lure and game-fog"]
  house["Playable: closing House<br/>enforcement drones"]
  reunion["Cutscene: reunion with Pen"]
  stills --> office --> station --> train --> casino --> house --> reunion
  skip -.-> office
  skip -.-> train
  skip -.-> casino
  skip -.-> house
```



### Characters


| Name                          | Odyssey analogue          | Appearance                               | Motivation                                                                        | Relationship to Leo                                       |
| ----------------------------- | ------------------------- | ---------------------------------------- | --------------------------------------------------------------------------------- | --------------------------------------------------------- |
| **Leo**                       | Odysseus                  | ![Leo](Images/concept-leo.png)<br/>_White shirt and red tie; same model all four episodes._ | Get home to Pen.                                                                  | Player. Replaced at work, not at home.                    |
| **Pen**                       | Penelope                  | ![Pen](Images/concept-pen.png)<br/>_Watch HUD and chibi on the sheet are flavour; in this GDD she appears at the house reunion._ | Wait for Leo.                                                                     | Partner. Sincere. The only goal of the game.              |
| **The Camera**                | Cyclops                   | ![The Camera](Images/concept-camera.jpg)<br/>_Sheet explores a sealed dark space with a torch; Episode 1 as shipped is the powered-down office tower, flashlight not torch._ | Watch, detain, keep the building sealed.                                          | First obstacle. Destroying it is how Leo beats Episode 1. |
| **Passengers and billboards** | Sirens                    | ![Sirens](Images/concept-sirens.jpg)     | Hold attention. Grab, distract, stop the walk to the front.                       | The hazard of the train: a grab sends Leo back to the start of his carriage and burns his clock. They are a chorus, not named NPCs. |
| **EVA**                       | Calypso / Lotus, combined | ![EVA](Images/eva_gameplay_sheet.jpg)<br/>_Holographic casino host._ | Keep Leo at the tables while the mind-fog closes in. | Beat her three games, clear the fog, and leave.           |
| **Drones**                    | Suitors                   | ![Drones](Images/concept-drones.jpg)     | Occupy the house; bill the virus and the path home as damage, paid through death. | Last delay. "Get these bots out of here," then you win.   |


### Win and failure

**Win:** reunion with Pen at the house.
**Failure:** whatever form a fail takes in the chapter (caught, grabbed, out of time, overrun), it delays homecoming and restarts the current episode. Two chapters cost less than that. In the casino the fog can only take Leo inside one of EVA's games, and that game starts over rather than the episode. On the train a grab returns him to the carriage he was in, with the clock still running, so only the clock restarts the episode. It does not produce a different ending, a death cutscene that replaces Pen, or a "stay in the casino" branch.

## Gameplay and Mechanics

### Core Loop

*The Leossey* is a short authored path. One loop always runs; each episode has its own challenge to beat before Leo can move on.

**Always (homeward spine)**

```mermaid
flowchart LR
  obstacle["Obstacle between Leo and Pen"]
  challenge["Beat this episode's challenge"]
  ground["Gain ground toward home"]
  obstacle --> challenge --> ground --> obstacle
```



**Per episode (challenge only — full mechanics below)**

```mermaid
flowchart TD
  subgraph always ["Always"]
    o["Obstacle"] --> v["Beat episode challenge"] --> g["Closer to Pen"] --> o
  end

  subgraph office ["Episode 1 — Office"]
    c1["Explore dark floors"] --> c2["Find spear piece"] --> c3["Assemble"] --> c4["Throw / destroy camera"]
  end

  subgraph train ["Episode 2 — Train"]
    t1["Move toward front"] --> t2["Dodge grabs"] --> t3["Reach exit"]
  end

  subgraph casino ["Episode 3 — Casino"]
    a1["Accept lure"] --> a2["Play the three games in order"] --> a3["Fog clears / leave"]
  end

  subgraph house ["Episode 4 — House"]
    h1["Drones arrive"] --> h2["Fight"] --> h3["Clear bots → reunion"]
  end

  v -.-> a1
  v -.-> c1
  v -.-> t1
  v -.-> h1
```



Failure delays homecoming and does not branch the story. It restarts the current episode, except in the casino, where only the failed game restarts, and on the train, where a grab returns Leo to the start of his current carriage. Exact fail conditions are listed per episode under Gameplay Mechanics.

### **Player Perspective**

*The Leossey* is played from a **third-person, 2.5D angled perspective**. The camera sits above and slightly behind Leo, similar to *Stardew Valley* and *Tunic*. Levels are built in 3D for depth, lighting, and custom shaders.

The camera **tracks Leo as he moves through each level**, keeping him centred and visible on screen. The player **cannot freely rotate or control the camera**; its angle remains fixed throughout each episode. This provides consistent visibility and keeps the player focused on navigating the level and responding to its challenges.

The game is divided into **four separate playable episodes**: the Office, Train, Casino, and House. Each episode takes place in its own level/scene rather than being one continuous open world. When Leo completes the main objective of an episode, the game transitions him to the next stage. This keeps the levels compact and allows each episode to introduce a distinct environment, challenge, and shader effect while staying inside the ten-minute budget in the Progression table. The skip-to-episode menu is the tutor path if any chapter still runs long.

Leo is **visible on screen throughout all playable sections**. He uses the **same character model and clothing across all four episodes**. His appearance is that of an ordinary office worker who has had a job that morning: white shirt, red tie, the same look as the concept sheet and the opening stills. His immediate equipment can change between episodes depending on the gameplay—for example, he carries and uses the spear in the Office—but his underlying character model remains consistent.

![Camera and Movement](Images/camera-and-movement.gif)

Camera and character movement example

Source: [gif source](https://www.youtube.com/watch?v=Se6BeI5HN-k&t=502s)


### Controls

Controls stay identical across all four episodes


| Input                  | Action           | Notes                                                                                                      |
| ---------------------- | ---------------- | ---------------------------------------------------------------------------------------------------------- |
| WASD / Arrow keys      | Move Leo         | 2.5D movement along the room's walkable plane. Spear pieces are picked up by walking over them.             |
| Space / E / Left click | Interact / Use   | Context-sensitive: throw the spear at the camera, hold to open a train carriage door, open a casino game, punch a drone. |
| Space (while grabbed)  | Struggle         | On the train, mashing Space while a passenger holds Leo pushes him back and shortens the grab. |
| Space / Enter          | Continue         | Advances the controls card. Held for 1 s (or the mouse button), skips the current cutscene shot; a ring fills while held. |
| Esc                    | Pause menu       | Includes the skip-to-episode tutor menu and volume sliders (see User Interface).                           |
| Casino game keys       | Play a game      | Shell game `1`–`3`; blackjack `H` hit, `S` stand, `Space` next hand; slot machine `Space` pull, `1`–`5` predict; `Q` walks away. Each game shows its keys on its hint bar. |


Outside the casino games, every mechanic in *The Leossey* is reachable with move & interact. Same inputs across episodes so we do not invent new controls per chapter (see Possible Challenges); the casino games are the one place with their own keys, and they are always shown on screen.

### Progression

#### How the Game Moves Forward

Progression is entirely narrative: every action either brings Leo closer to Pen or delays him. This mirrors the *Odyssey*'s own structure, where the "reward" for beating an obstacle is never treasure, only forward passage home.

Each of the four episodes gates progress behind one clear, escalating challenge. The cut list from *Possible Challenges* is: shorten the casino first, simplify the drone fight to a clear-out, and never cut the reunion. Transit is a connector, not a fifth chapter.

| Episode / Segment           | Target Length | Player Progression / What the Player Is Doing                                                                                                                         | Main Challenge                                                                                                                                    | Difficulty / Pressure Increase                                                                                                                                                   |
| --------------------------- | ------------: | --------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Opening cutscene** | ~35s | Captioned cutscene shots: the AI Leo trained, his termination, the desk and the Trojan, Pen waiting at home. Not playable; holding Space, Enter or the mouse button for a second skips a shot. | —                                                                                                                                                 | —                                                                                                                                                                                |
| **1 — Office**              |        ~3 min | Find four scattered spear pieces, assemble the spear, and destroy the Camera-Cyclops built into the building's security hub to open the exit. | Navigate the darkened office floor while avoiding the camera's sweeping vision cone; once the spear is assembled, throw it to destroy the camera. | Limited visibility from a flashlight and flickering emergency lighting, with increasing risk of detection by the camera.                                                         |
| **Transit**                 |          ~10s | A short cutscene plays as the Eye goes down and Leo stumbles out, then the objective becomes *Reach the train station*: walk from the office exit to the platform. The next cutscene shows him boarding the train. No combat. | Walk to platform                                                                                                                                                                      | —                                                                                                                   |
| **2 — Train**               |      ~1.5 min | Move through the train carriages and reach the front before time runs out.                                                                                            | Weave past phone-obsessed passengers; a grab sends Leo back to the start of the carriage, with the clock still running.                                                                          | Five carriages of passengers, four doors that must be held open while the crowd keeps reaching, all against a 90-second clock.                                                    |
| **3 — Casino**              |      ~2.5 min | Beat **three numbered games** around EVA, in order: a shell game, blackjack and a rigged slot machine. Winning all three clears the mind-fog and unlocks the exit. | Beat each game through the fog while EVA's lure pulls at the room. | Each game gets harder round by round. Four mistakes in one game and the fog takes Leo: that game starts over, solved games stay solved. |
| **4 — House**               |        ~2 min | Reach the house, clear **three waves** of drones, then reunite with Pen.                                                                                              | Doorstep drone clear-out rather than a boss health bar.                                                                                           | Wave 1 has three drones; Wave 2 has five; Wave 3 has ten. The last drone opens the front door; Pen appears in the doorway, and Leo interacts with her to trigger the reunion.                                |

**Playable total:** the targets above add up to about ten minutes for a player who already knows each mechanic. First-time players take longer: in our think-aloud sessions the median full run was 17:05 (range 14:50–22:15), mostly because of retries ([REPORT.md, Evaluation Report](REPORT.md#think-aloud-results-t1t5)). Skip-to-episode is how a tutor sees all four chapters within ten minutes without a full run.

Across the run, difficulty is paced by escalating **pressure**: tighter timing windows, more simultaneous threats, and less safe space. Leo's toolset—move, interact, throw—does not grow.

### Failure

There is no game over screen and no permanent death. Losing a chapter, by being caught by the camera, running out of time on the train, or being overrun by drones, resets Leo to the start of the current episode only. Three chapters are gentler than that. In the casino, four mistakes in one of EVA's games restarts only that game. On the train, a grab returns Leo to the start of the carriage he was in rather than the front of the train, and the clock keeps running, so repeated grabs still cost him the episode. At the house, a drone catch after the gate puts Leo back just inside the gate and restarts the waves, rather than at the far end of the street. Failure delays Leo's return to Pen, but never removes his progress permanently or changes the destination.


### Gameplay Mechanics

**Shared mechanics (all episodes).** Move, interact, throw. No inventory screen, no menus mid-episode, no stats to manage — the spear is carried in Leo's hands; the "cleared mind" state is a screen-space effect, not a meter.

**Episode 1 — Office (Camera / Cyclops).**

- Explore a darkened, powered-down office floor lit only by Leo's flashlight and flickering emergency lighting, which defines what the player can see. The camera only sees Leo inside its red cone of light, with nothing blocking its line of sight.
- Find four scattered spear pieces; walking over one picks it up. Each piece uses the same spear model as the finished spear, so the player can tell at a glance what they are collecting.
- The last pickup automatically assembles the spear.
- Throw the spear at the camera-Cyclops hub built into the building's security network: in range and in its line of sight, Interact sends the spear straight into the lens, destroying the hub and opening the exit.
- Leo fails if he is caught in the camera's red vision cone with nothing blocking its view.

![Office like Gameplay](Images/office-gameplay.gif)

Dark office building and flashlight gameplay inspiration

Source: [gif source](https://www.youtube.com/watch?v=Se6BeI5HN-k&t=502s)

**Episode 2 — Train (Sirens).**

- A single-direction dodging level: the goal is only ever to reach the front carriage.
- Phone-fixated passengers reach out to grab Leo if he moves through their space. **A grab costs the carriage, not the run.** Leo is pulled toward the passenger for a brief beat, the screen edges flash red, and he is returned to the start of the carriage he was in. The clock does not stop, so being caught repeatedly still runs it down. Mashing Space while held is a struggle: each press pushes Leo back from the passenger and shortens the grab, but it can never cancel a grab outright.
- Four doors join the carriages. Holding Interact for about a second opens one, and Leo has to stay within reach of the door while it does, so a door beside a crowd is where the run is most at risk.
- The Sirens are deadly, as they are in the Odyssey, where sailors who answer their song never leave. Leo survives the same way Odysseus does: by not stopping for them.
- Holographic billboards scroll past the train windows in the background, each showing personalised ads. As a billboard passes Leo's carriage it turns red and its ad becomes an eye that follows him, then it goes back to its ad once it has passed. They are the visual half of the Sirens: the passengers are the physical threat, and the billboards are the city watching Leo the whole way down the train. Their scrolling is also what makes the train read as moving, since the carriage itself stays still. The eye is a warning, not a hazard: billboards never hold or fail Leo.
- Must reach the front of the train within **90 seconds**. Running out of time is the only way to fail the episode; a grab only costs time.

<div>
  <img src="Images/train_gameplay.png" alt="train gameplay" width="380">
</div>

**Episode 3 — Casino (Calypso / Lotus).**

- The casino sits on a neon rooftop above the city skyline. Three numbered games sit around EVA, not an open floor of games.
- Games must be played in order (1, 2, 3). Interact opens a full-screen game; trying one out of turn is refused and thickens the fog.
- The three games, each with rounds that get harder:
  1. **Shell game** — follow the chip under three cups through faster and longer shuffles, then pick with `1`–`3`.
  2. **The dealer's deck** — blackjack against EVA. The next cards in the shoe show through the fog; win three hands as the dealer stands on higher totals and the preview shrinks.
  3. **EVA's slot machine** — the middle reel isn't random. Read its pattern from the history strip and call the next symbol, then do it again after the machine changes its pattern.
- A wrong pick, a lost hand or a wrong call is a mistake, shown as `FOG 0/4` on the game's hint bar. **Four mistakes in one game and the fog takes Leo**: that game starts over from its first round. Games already won stay won, so the casino itself can't be failed.
- `Q` walks away from a game at any time; walking back in starts it fresh.
- Winning a game rolls the fog back in a radius around that station, and winning all three clears the room and opens the exit.
- The fog is a screen-space effect, not a HUD meter; although EVA's sheet shows a 0–100% bar, the shipped model uses the screen-space effect instead.
- The fog slowly thickens while Leo walks the rooftop, and pauses while he plays, so reading a game is never punished.
- EVA draws focus with a pulsing spotlight. She's a lure, not a threat, and can't touch Leo.

<div>
  <img src="Images/casino_gameplay.png" alt="casino gameplay" width="380">
</div>

**Episode 4 — House (Drones / Suitors).**

- A doorstep **clear-out**, not a boss with a health bar: drones arrive as corporate enforcement over the Trojan Horse virus ("get these drones out of here"). Target length ~2 min, then the reunion cinematic.
- Combat uses the same two actions as every episode: move to outrun the drones and kite them around cover, `Interact`/`Use` to punch a drone once it's in range. A drone touching Leo restarts the fight from just inside the gate.
- Three waves: three drones, then five, then ten on a larger doorstep arena so the final swarm has room to spread. The last drone opens the front door; Pen appears in the doorway, and Leo interacts with her to trigger the reunion.
- The arena is broken up by solid cover (a parked car, crate stacks and planters). Drones path around it rather than through it, so Leo can loop an obstacle to split the swarm and pick drones off one at a time. Cover is walked around, never climbed, so no new controls are needed.
- Drones are solid to each other as well as to cover, so a wave spreads out and approaches from several sides instead of stacking into one point.

<div>
  <img src="Images/drone_gameplay.png" alt="drone gameplay" width="380">
</div>


---

## Levels and World Design

### 2.5D Decision

*The Leossey* uses a **Stardew Valley–style angled third-person** 2.5D perspective: 3D-modelled spaces and characters viewed from a fixed, slightly-elevated angle, with camera-facing or layered sprite elements where needed (billboards, UI, some props). This was chosen over full 3D or flat 2D for three reasons:

- **Readability under a 10-minute budget** — a fixed angled camera keeps the player oriented in four very different spaces (office, train, casino, house) without a free camera the player has to fight.
- **Room for per-episode effects** — the angled view keeps each chapter's effect in frame while the player is using it (the flashlight in the dark office, the billboards outside the train, the casino mind-fog, the drone hulls) without needing full 3D lighting complexity.
- **WebGL performance ceiling** — see [Possible Challenges](#possible-challenges): capping to 2.5D lets us bound draw calls and overdraw (target 30 fps, 250 MB `Assets`) with NPC crowds (train) and swarms (house).

Each episode is a **linear corridor/arena** - matching the "authored path, not a roguelike" design in Gameplay and Mechanics. Lengths match the Progression time-box: Office ~3 min, Transit ~10s, Train ~1.5 min, Casino ~2.5 min (three stations), House ~2 min (three waves).

### Episode Layouts

Top-down sketches of the three spaces the player has to read to survive. They are sketches, not schematics — proportions are indicative and the labels carry the design. The episode-connectivity flowchart further down this section is the *order* of chapters; these are the *shape* of the rooms.

#### Episode 1 — Office floor plan

<div>
  <img src="Images/office-floorplan.jpg" alt="Episode 1 office floor plan, top-down sketch" width="1000">
</div>

*Episode 1, top-down. Leo starts in the lobby (left) and has one main corridor to travel. The two side offices off that corridor are the spear-piece pockets; the other pieces sit in the cubicle rows, which double as cover from the camera's sweep. The camera hub occupies the far end and its vision cone sweeps back down the corridor, so the corridor is both the only route and the only exposure. The exit out to the train station sits beyond the hub and only unlocks when the lens is destroyed — the player can see the way out long before they can use it.*

#### Episode 3 — Casino rooftop ring

<div>
  <img src="Images/casino-floorplan.jpg" alt="Episode 3 casino rooftop ring layout, top-down sketch" width="900">
</div>

*Episode 3, top-down. The casino is a square rooftop deck above the city skyline, dressed with a Vegas sign pod and a neon lounge in the near corners. EVA stands in a low diamond enclosure at the centre and the three game stations (shell game, blackjack, rigged slot) sit on a ring around her, played in order, so every walk between stations passes her lure. Winning a game rolls the mind-fog back within a radius (dashed circles), which is why the three are spaced rather than clustered: the cleared pockets never quite join up until all three are done. Leo arrives at the near edge; the single exit is a doorway in the far wall that stays blocked until 3/3. The sketch predates the move to the rooftop, but the ring of stations around EVA is unchanged.*

#### Episode 4 — House doorstep arena

<div>
  <img src="Images/house-floorplan.jpg" alt="Episode 4 house doorstep arena, top-down sketch" width="900">
</div>

*Episode 4, top-down. The fenced street in front of the house is the whole arena, with the porch and Pen's door at the top edge. Drones spawn on a ring around the middle, so every wave closes in from several sides. The parked car, crate stacks and planters are solid cover: drones path around them and around each other, so Leo survives by looping cover to string the swarm out, then punching the closest drone. Three waves (3, 5, 10); the door opens only when the last drone of wave 3 is down.*

| Episode                 | Space                                                                                | Critical path                                                                       | Width of play space                                                                            |
| ----------------------- | ------------------------------------------------------------------------------------ | ----------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------- |
| **1 — Office**          | Dark, powered-down office building at night; Leo starts inside, in the lobby          | Explore → find spear pieces → assemble → throw at camera → building exit opens      | Narrow cubicle rows and side offices as branching pockets for spear pieces off a main corridor |
| **Transit**             | Short connector — out of the office to the train station platform                    | Walk to platform → board train (~10s). Not a chapter.                               | Linear, single corridor, no combat                                                             |
| **2 — Train**           | Moving train carriages, windows show a passing holographic-billboard cityscape       | Enter rear carriage → move car-to-car toward the front, dodging grabbing passengers | Long linear strip, carriage-by-carriage gating                                                 |
| **3 — Casino**          | Casino rooftop above the city skyline: **three** game stations on a ring — shell game, dealer's deck, slot machine — with EVA centred in a diamond enclosure | Accept EVA's invite → win all three games → mind-fog rolls back → single exit opens | Semi-open rooftop deck, one entrance and one exit, the exit gated by the three stations               |
| **4 — House (closing)** | Street approach to the house, then the house doorstep/interior                       | Three waves (3, then 5, then 10 drones) → reunion cinematic                         | Larger fenced doorstep arena broken up by solid cover (car, crates, planters) to kite drones around; still a clear-out, not a boss arena |


```mermaid
flowchart LR
  office["Office<br/>(cubicles, branching pockets)"] --> transit["Transit<br/>(linear connector)"] --> train["Train<br/>(carriage-by-carriage)"] --> casino["Casino<br/>(rooftop ring of stations)"] --> house["House<br/>(doorstep arena)"]
```



### Objects


| Episode | Key objects                                                               | Behaviour                                                                                                                   |
| ------- | ------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------- |
| Office  | Four spear piece pickups, assembled spear, the camera hub (Cyclops) | Pickups trigger on overlap and the last one assembles the spear; the spear flies straight into the lens when thrown in range; the hub is destroyed on hit and the exit unlocks. The camera's vision cone is the only fail volume — it resets the episode when Leo is caught in the red cone. |
| Transit | Office exit, station platform, parked trains                              | Set dressing on a ~10-second walk to the objective. No pickups, no hazards, no enemies, nothing that can fail the run — Transit is a connector between Episodes 1 and 2, not a chapter and not a combat space.                                                                            |
| Train   | Grabbing passengers (**a setback volume**), holographic billboards (**the Sirens' watching eyes**) | A grabbing passenger pulls Leo toward them for a short beat, then returns him to the start of his current carriage with the clock still running. **The 90-second timer is the only way to fail the episode outright.** The billboards outside the windows use our custom holographic vertex/fragment shader (scanlines, flicker, fresnel glow). Each one turns red and shows an eye that follows Leo as it passes his carriage, so the city is visibly watching him. Their scrolling is also what makes the train read as moving. They never block, hold or fail Leo. |
| Casino  | Three game stations — **1 shell game, 2 dealer's deck, 3 slot machine** — plus **EVA** in the centre diamond       | Three different games, played in order; an out-of-turn station thickens the fog. Four mistakes in one game restarts that game. A won game rolls the fog back around it, and winning all three opens the single exit. EVA is a lure, not a threat; the fog thickens on its own while the games are unsolved.        |
| House   | Enforcement drones, three waves (3, then 5, then 10); solid cover (parked car, crate stacks, planters) | Clear-out on arrival; the last drone of wave 3 opens the front door, Pen appears in the doorway, and Leo interacts with her to trigger the reunion. No boss health bar. Drones chase Leo and restart the fight from the gate on contact; they path around cover and each other, so the cover is what Leo uses to split and outrun the swarm. |

Objects & layout mood board

<div>
  <img src="Images/object_mood_board.png" alt="Leossey Aesthetic Moodboard" width="1000">
</div>



### Physics

- **Player movement**: simple character-controller movement (WASD/arrows) on a fixed-angle plane per episode — no free-look, no jump puzzles beyond simple traversal.
- **Office — spear throw**: a straight-line projectile from player to camera, fired when Leo is in range and in the camera's line of sight; needs tuning against the flashlight shader's visibility radius and the flickering emergency lights so the throw is readable in low light (flagged as a risk in Possible Challenges).
- **Train — dodge**: proximity-based hazard detection (grabbing passengers) rather than full ragdoll/physics. Contact suspends player input and pulls Leo toward the passenger through the same `CharacterController` for a short beat, then returns him to the start of the carriage he was in. The 90 s clock keeps running, so only running out of time restarts the episode.
- **Casino**: three station trigger-volumes that open 2D games, not physics-driven; no combat physics in this episode.
- **House — combat**: hits are simple distance checks, not physics collisions: a punch lands on a drone within reach, and a drone that gets within touching distance of Leo restarts the fight from the gate; three waves (peak of ten), kept within the WebGL frame budget.
- **House — movement**: drones navigate on a baked NavMesh, treating cover and each other as solid, so they route around obstacles and spread out instead of stacking. Leo's character controller collides with the same cover. No rigidbody physics or knockback.

## Art and Audio

### Art Style

The game has 4 chapters, with 4 lighting styles. Across the game, we use low-poly geometry, and the same basis, with lighting colours and style changing. Combined with shaders per chapter, this will create a unique experience per chapter, while still remaining a cohesive flowing game. 

<div>
  <img src="Images/Leossey_Aesthetic_Moodboard_V2.jpg" alt="Leossey aesthetic mood board, four columns: office, train, casino, house" width="1100">
</div>

*Mood board, four columns: Office / Train / Casino / House. Assembled from third-party screenshots and stills collected as **tone reference only** . Sources listed under [Visual reference material](#visual-reference-material).*

#### Palette


**Base (constant across all four episodes)**


| Swatch      | Name           | Used for                                                                          |
| ----------- | -------------- | --------------------------------------------------------------------------------- |
| `#F2EDE3`   | Paper          | Text on the controls card and the closing title card; wireframe UI (see [User Interface](#user-interface)) |
| `#F2B806`   | Signal yellow  | Pause menu buttons (including its skip-to-episode list) and its volume slider fills |
| `#1A1815`   | Ink            | Menu text, rule lines, unlit geometry, the dark the flashlight cuts into          |
| `#3A3D42`   | Concrete       | Untinted environment: desks, carriage panels, walls, road                 |
| `#8C8F94`   | Dust           | Mid-value props and edge highlights, keeps silhouettes visible against background  |

**Episode accents (one each — the chapter's light source, shader tint, and prompt colour)**


| Swatch      | Episode     | Reads as                                                    |
| ----------- | ----------- | ----------------------------------------------------------- |
| `#E0332B`   | 1 — Office  | Camera red — the sweep cone and detection only (the corridor emergency lights are exit-sign green `#3FBF5A`, so red always means the camera) |
| `#3FE0E8`   | 2 — Train   | Holographic cyan — billboards, phone glow on passenger faces |
| `#8A4FD1`   | 3 — Casino  | Fog purple — EVA, the mind-fog, the games                   |
| `#F2A33C`   | 4 — House   | Doorstep amber — porch light, Pen's window, the only warm accent in the game |

In the world, amber is used **only** at the house. Nothing earlier in the run is warm, so the reunion reads as arrival before any dialogue plays.

#### On the concept art in this document

The character and level images throughout this GDD are **2D illustrated concept art, generated with AI and itemised in [Use of AI tools](#use-of-ai-tools)**. They are a tone and staging reference — composition, colour, silhouette, what a beat should feel like — **not a fidelity target**. The shipped game is low-poly 3D geometry viewed from a fixed angled camera, in the palette above.


### Sound and Music

All audio is free to use and credited per clip in REPORT.md's [References](REPORT.md#references-and-external-resources): CC0, CC-BY and CC-BY-SA music and clips from OpenGameArt and Kenney, Pixabay clips under the Pixabay Content License, freeSFX clips under the freeSFX licence, and five Episode 2 clips the team synthesised itself. Nothing ships with code attached. The brief is the same as the art direction — **one world, four moods** — with its own track per chapter: a low, tense loop in the Office, an upbeat loop on the Train, jazz in the Casino, and a Greek-pantheon battle track at the House that gives way to a warm closing track when the front door opens. The story cutscenes share one track of their own ("The_Odyssey"): it plays in full over the opening, and its opening chords, cut before the guitar comes in, loop under the intros to Chapters II, III and IV. Each chapter's track fades in when play starts. The opening hands straight over to the Office loop on Chapter I's title shot.


| Episode          | Player SFX                                                                    | World / ambient                                                                                   | Music                                                                       |
| ---------------- | ----------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------- |
| **All episodes** | Footsteps                                                                     | —                                                                                                 | A different track per chapter (below); menu and pause menu share one track  |
| **1 — Office**   | Spear piece pickup chime, spear throw whoosh                                  | Camera alarm when Leo is spotted, machine-death burst when the camera is destroyed, office doors, night crickets | Low, tense loop ("When the Shadows Gather")                               |
| **2 — Train**    | A passenger grabbing Leo (fail), forcing a carriage door                      | Passenger phone ping (the tell before a grab), carriage door sliding open, carriage cleared       | Upbeat loop ("Catchy")                                                      |
| **3 — Casino**   | Game opened, wrong pick or call (fog thickens), game lost, game won           | Cup shuffles, card flips and shuffles, slot crank and payout, cash register, EVA's spoken praise  | Jazz loop ("Jazz Aug 30")                                                   |
| **4 — House**    | Drone destroyed (shatter), wave arrives, wave cleared                         | Drone engine hum, front door opening, gate shutting, porch crickets                               | Battle loop ("Sons of the Storm", trimmed so the drums land as wave 1 arrives), crossfading to "Finally Home" as the front door opens for the reunion |

**Sources used** (every clip and track is credited individually in REPORT.md's [References](REPORT.md#references-and-external-resources)):


| Source                                                                                              | License                        | Used for                                                    |
| ---------------------------------------------------------------------------------------------------- | ------------------------------ | ----------------------------------------------------------- |
| [OpenGameArt — audio](https://opengameart.org/art-search-advanced?field_art_type_tid%5B%5D=13)      | CC0 / CC-BY / CC-BY-SA (GPL avoided) | All music; Office alarm, throw whoosh and camera destroyed; crickets |
| [Kenney — Audio packs](https://kenney.nl/assets/category:Audio)                                     | CC0                            | Footsteps, doors, pickup chime, drone hum, shatter and wave sounds |
| [Pixabay Sound Effects](https://pixabay.com/sound-effects/)                                         | Pixabay Content License        | Casino wrong-answer buzzer, card shuffle and EVA's spoken praise |
| [freeSFX](https://www.freesfx.co.uk/)                                                               | freeSFX End User License (credit with site URL) | Casino game sounds: cups, cards, slot crank and payout, win and lose stings |

### Assets

The four episodes differ heavily in location and mood (office, train, casino, house), so we need a wide range of assets. Our approach is **source the set dressing, build the hero objects ourselves**: environment props, textures and animations come from free CC0 libraries, while the objects the player actually fights (the Cyclops camera and the drones) are built by us, so the assessed work is our own. The spear is the exception: its model is Blink's free *FREE - RPG Weapons* pack from the Unity Asset Store, credited in [References](#references).

**Style target: low-poly geometry with smooth-shaded normals** — clean and non-faceted rather than tessellated or pixelated, but cheap enough to hold 30 fps in WebGL inside the 250 MB `Assets` budget. We avoid photoreal/PBR-heavy packs for this reason (see [Possible Challenges](#possible-challenges)). Textures are capped at 2K.

All third-party assets are artistic only — models, textures, animations, audio. No external code, components, or game logic is imported; any scripts bundled with a pack are deleted on import.

**Candidate sources:**


| Source                                                                                                                                                                                                                                                                                            | License                                | Used for                                                                                   |
| ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------- | ------------------------------------------------------------------------------------------ |
| [Quaternius](https://quaternius.com) — [Sci-Fi Essentials Kit](https://quaternius.itch.io/sci-fi-essentials-kit)                                                                                                                                                                                  | CC0                                    | Sci-fi props, animated screens, crates, office tech, drone reference                       |
| [Kenney](https://kenney.nl/assets) — [City Kit Commercial](https://kenney.nl/assets/city-kit-commercial), [City Kit Industrial](https://kenney.nl/assets/city-kit-industrial), [City Kit Roads](https://kenney.nl/assets/city-kit-roads), [Furniture Kit](https://kenney.nl/assets/furniture-kit) | CC0                                    | Office interior/desks, train platform and exterior, casino interior, Ep 4 house furnishing |
| [Poly Pizza](https://poly.pizza)                                                                                                                                                                                                                                                                  | CC0 / CC-BY                            | Single gap-filling props (e.g. [flying robot enemy](https://poly.pizza/m/lF3jeRJwiH))      |
| [Poly Haven](https://polyhaven.com)                                                                                                                                                                                                                                                               | CC0                                    | HDRIs for casino and train lighting, PBR surface textures (2K)                             |
| [ambientCG](https://ambientcg.com)                                                                                                                                                                                                                                                                | CC0                                    | Office flooring, carpet, drywall, ceiling tile, and metal fixture textures                 |
| [Quaternius](https://quaternius.com) — [Ultimate Modular Men Pack](https://quaternius.com/packs/ultimatemodularcharacters.html) | CC0 | Leo's model and animations — idle, walk, run, spear throw, death |
| [itch.io free 3D assets](https://itch.io/game-assets/free/tag-3d)                                                                                                                                                                                                                                 | Varies per pack — checked individually | Cyberpunk/neon set dressing not covered above                                              |
| [Sketchfab](https://sketchfab.com/3d-models?features=downloadable&licenses=322a749bcfa841b29dff1e8a1bb74b0b)                                                                                                                                                                                      | CC0 / CC-BY only, downloadable filter  | One-off hero props; tri count checked before import                                        |
| [OpenGameArt](https://opengameart.org/art-search-advanced?field_art_type_tid[]=10)                                                                                                                                                                                                                | CC0 / CC-BY (GPL avoided)              | Fallback props and audio                                                                   |
| [Unity Asset Store](https://assetstore.unity.com) (free)                                                                                                                                                                                                                                          | Per-asset                              | Artistic imports only; bundled scripts removed                                             |

## User Interface

### Aesthetic

The pause menu is a **dimmed freeze-frame**: the live scene stays visible under a dark overlay, with solid signal-yellow buttons and dark labels on top, so the player can see exactly where they stopped. The controls card keeps a **paper-and-ink** feel in a dark form: off-white paper text on a near-black panel (the closing title card is the same paper text in the menu title's Anton, over a dimmed freeze of the last shot instead of the panel), because the framing text belongs to Leo — an office worker with a paper trail — and not to the city that replaced him. The main menu sits over a live **neon cityscape** (drones overhead, traffic on the street) with cyan-outlined buttons, so the first screen already shows the city Leo has to cross. The wireframes below show the layout of these screens, not their final look. Everything drawn *inside* the world is **neon-on-dark**: the objective and interact prompts pick up the chapter's own light (camera red, holographic cyan, fog purple, doorstep amber), so the HUD reads as part of the environment it sits in instead of a layer on top of it. The chapter titles in each intro cutscene stay white, like the captions, so all four chapters open with the same title look. Story beats are told in cutscenes with large white captions at the bottom of the screen. Each caption has a dark outline and a soft shadow instead of a backing band, so it reads over any shot without covering it, and it never sits over the HUD. The skip-to-episode menu is styled and labelled like every other menu rather than hidden as a debug screen, because it is a deliberate part of the design: it exists so a tutor can see all four chapters inside ten minutes without a clean run.

### HUD

Minimal HUD so the frame stays on the world, not the UI, across a 10-minute run:


| Element            | Shown when                  | Purpose                                                                                                                           |
| ------------------ | --------------------------- | --------------------------------------------------------------------------------------------------------------------------------- |
| Objective prompt   | Always, top or corner       | Short current-goal text per episode (e.g. "Find spear pieces", "Reach the front carriage", "Solve the games", "Clear the drones") |
| Interact prompt    | Near an interactable object | Contextual hint (puzzle station, door, Pen); spear pieces are walk-over pickups, and the throw hint is part of the objective text once the spear is assembled                                                                                   |
| Chapter title      | In each chapter's intro cutscene | The chapter's numeral and name (e.g. "CHAPTER I — THE CYCLOPS") over the intro shot, before play starts                                  |


No health bar/score HUD — failure is binary per episode (caught/out of time/overrun resets the episode, per Story and Narrative; a train grab only sends Leo back to the start of his carriage, and in the casino only the current game resets), so a fail state is communicated as a quick prompt + restart rather than a persistent meter.

### Menus


| Menu                 | Access                      | Contents                                                                                                                                                                      |
| -------------------- | --------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Main menu            | Game launch                 | Start, Skip-to-Episode, Master / Music / SFX volume sliders (the same saved settings as the pause menu), Quit (desktop and editor only; hidden in the browser build, where quitting does nothing) |
| Skip-to-Episode menu | Main menu, or pause menu    | Direct entry into Office / Train / Casino / House — required so a tutor can review all content inside the 10-minute mark without a full playthrough (see Possible Challenges) |
| Pause menu           | In-episode, Esc/pause input | Resume, Skip-to-Episode, Master / Music / SFX volume sliders (saved between scenes), Quit to main menu. All game audio pauses while it is open.                              |


### Wireframes

Low-fi structural renders. Full interactive version: [ui-wireframes.html](https://github.com/feit-comp30019/2026s2-project-1-goats-unite/blob/main/docs/wireframes/ui-wireframes.html) (in the Project 1 repo).


| Main Menu                                              | In-Episode HUD                             |
| ------------------------------------------------------ | ------------------------------------------ |
| ![Main menu wireframe](Images/wireframe-main-menu.png) | ![HUD wireframe](Images/wireframe-hud.png) |



| Pause Menu                                               | Skip-to-Episode Menu                                              |
| -------------------------------------------------------- | ----------------------------------------------------------------- |
| ![Pause menu wireframe](Images/wireframe-pause-menu.png) | ![Skip-to-episode menu wireframe](Images/wireframe-skip-menu.png) |

## Technology and Tools

### Engine

- **Unity 6000.3.18f1** (Unity 6.3 LTS stream)
- Target platform: **WebGL**, per the performance budget in Possible Challenges (30 fps, 250 MB).

### Key packages (`Packages/manifest.json`)


| Package                    | Version | Used for                                                                                             |
| -------------------------- | ------- | ---------------------------------------------------------------------------------------------------- |
| `com.unity.inputsystem`    | 1.19.0  | All keyboard and mouse input: movement, interact/throw, casino game keys, cutscene skip, controls card, pause menu    |
| `com.unity.ai.navigation`  | 2.0.13  | Ep 4 drones path around cover and each other on a baked NavMesh                                      |
| `com.unity.timeline`       | 1.8.12  | Installed but unused: the cutscenes are keyframed in code by the team's own rig (`TrailerRig`) instead |
| `com.unity.cloud.gltfast`  | 6.16.0  | Imports the Ep 3 Sketchfab props and rooftop (`.gltf` / `.glb`)                                       |

The fixed angled camera (`EpisodeCamera`) and every visual effect (flashlight lens and flicker, bloom, holographic billboards, mind-fog, drones) are our own scripts and Cg/HLSL shaders rather than package features. The flashlight beam itself is a standard Unity spot light.


### Version control

- **GitHub**: `feit-comp30019/2026s2-project-2-goats-unite`.
- Branch-per-feature workflow, merged through Discord review; shared scenes (`StartScene`, skip menu) owned by one person per week; Skanda manages the repo and branch protection (per Team Communication and Possible Challenges).

## Team Communication, Timelines and Task Assignment

### Communication


| Channel                                           | Use                                                                                                                                |
| ------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------- |
| Discord groupchat: **graphics**                   | Day-to-day chat, blockers, PR reviews                                                                                              |
| **Friday sync** (in person)                       | After tute, **9-11 am**: review Linear board, assign week's work, standup and sync                                                 |
| **Sunday sync** (Discord)                         | **5 pm** online: Larger meeting - progress checks, prototyping, code assistance for other sections as needed, reviewing work done. |
| GitHub (`goats-unite`)                            | GDD and code; merge via PR to `main`                                                                                               |
| [Linear](https://linear.app/graphicsinteractions) | Task ownership, milestones, timeline                                                                                               |
| Language                                          | English only for all project discussion (spec requirement)                                                                         |


### Merge conflict process

- One owner for `StartScene.unity` and shared scene flow (Ishan).
- Everyone else prototypes in their own scene; integrate on a schedule, not ad hoc.
- Feature branches + Discord review before merge to `main`.
- Skanda manages GitHub: branch protection, conflict resolution.

### Task ownership


| Person | GDD (M2)                                                 | Episode (M3 prototype → final)    | Shader                                 |
| ------ | -------------------------------------------------------- | --------------------------------- | -------------------------------------- |
| Skanda | Overview, Narrative, Team/Timeline, Challenges, diagrams | Controller + camera, Ep 4 House   | Drone vertex deformation               |
| Ishan  | Gameplay & Mechanics, assembly                           | Opening + Ep 1 Office, StartScene | Office flashlight                      |
| Shwethan | Levels, UI, Technology                                   | Ep 2 Train                        | Holographic billboards                 |
| Sean   | Art & Audio, References, visuals                         | Ep 3 Casino                       | Casino mind-fog                        |


### Project tracking

![Linear issue board — tasks by owner](Images/linear-board.png)

![Linear project timeline](Images/linear-timeline.png)

### Timeline

The table below is the plan we made in Project 1, kept for reference. The Project 2 schedule we actually followed, from the evaluation demo through testing, fixes and the final report, is in the [timeline in `REPORT.md`](REPORT.md#timeline).

| Deliverable                               | Owner      | W6 (24–30 Aug)  | W7 (31 Aug–6 Sep) | W8 (7–13 Sep) | W9 (14–20 Sep) | P2 (21 Sep–4 Nov) |
| ----------------------------------------- | ---------- | --------------- | ----------------- | ------------- | -------------- | ----------------- |
| GDD sections                              | All        | ████            | ██                |               |                |                   |
| GDD assembly + **M2 submit (6 Sep)**      | Ishan      |                 | ████              |               |                |                   |
| Episode prototypes + shaders              | Each owner |                 | ██                | ████          |                |                   |
| Trial Gradescope + **M3 submit (13 Sep)** | Ishan      |                 |                   | ████          |                |                   |
| IOA prep (Wk 8–9 tutorials)               | All        |                 |                   | ██            | ██             |                   |
| Peer evaluation **(20 Sep)**              | All        |                 |                   |               | █              |                   |
| Full game + user testing                  | All        |                 |                   |               | ██             | ████              |
| **P2 eval demo (9 Oct)**                  | All        |                 |                   |               |                | █                 |
| **P2 gameplay video (16 Oct)**            | All        |                 |                   |               |                | █                 |
| **P2 final prototype + report (4 Nov)**   | All        |                 |                   |               |                | ████              |


`████` = primary focus that week. Dates match LMS deadlines and our [Linear board](https://linear.app/graphicsinteractions).

---

## Possible Challenges

Real risks for *The Leossey* — scoped to this game, not generic Unity advice. We wrote these in Project 1, so the mitigations refer to the Week 7 prototype (Milestone 3). Where we know how a risk turned out in Project 2, the outcome is noted at the end of its row.


| Risk                                                                                      | Why it hits *The Leossey*                                                                                                                                                                                                                                             | Mitigation                                                                                                                                                                                                                                                                                                                        |
| ----------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Four distinct chapters in one 10-minute game, don't cohesively blend or get too large** | Office (explore / build / use), train (dodge passengers & move forward), casino (clear puzzles / fog), and house (drone clear-out) each need a working loop. Scope creep on any one episode eats the others and breaks the tutor 10-minute path.                        | Confirm a clear order before Week 7, and what to cut first: shorten casino puzzles first, then simplify the drone fight to a clear-out, **never** cut the homecoming or reunion. Prototype one episode each (E.g. Ishan: office; Shwethan: train; Sean: casino; Skanda: house) so chapters are proven in isolation before assembly. **Outcome:** all four chapters shipped in this order, and none was cut. |
| **2.5D camera + WebGL performance (30 fps, 250 MB** `Assets`**)**                         | Stardew-style angled third person plus train NPCs, billboards, and a drone swarm on the doorstep can spike draw calls and overdraw in WebGL, especially with shaders running.                                                                                         | Cap visible NPCs and layers per scene; use simple sprites and materials that are batch-friendly in the prototype builds. Map each episode's performance on the WebGL trial submit; if train or house dips, reduce density before adding polish. **Outcome:** `Assets` came in at about 234 MB, under the 250 MB cap.                                                                                   |
| **Office readability vs spear throw + flashlight**                                        | Episode 1 is dark by design. The player must find spear pieces, build and throw it, and destroy the Cyclops camera while the flashlight's spot light (with our custom glowing-lens shader) and flickering emergency lights define what is visible — bad contrast or throw feedback makes the opening chapter unplayable. | Prototype office + flashlight together in Week 7 (Ishan). Test throw arc and piece pickup against lit vs unlit areas early; tune the light's radius and a simple aim indicator before art polish.                                                                                                                               |
| **Four students working on one Unity project and one Repo**                               | Parallel work on levels, shaders, UI, and opening stills in the same repo could cause merge conflicts and broken scenes — especially near Milestone 2 assembly and Milestone 3 prototype deadlines.                                                                    | Named ownership per episode and shader; one person combines (Ishan) for the GDD. Branch per feature, merge through Discord review; keep shared scenes (`StartScene`, skip menu) owned by one person per week. Skanda to manage github, resolve merge conflicts, ensure branch protection.                                         |
| **Shader rules (handwritten vert/frag only, no Shader Graph)**                            | Project 2 requires **two custom vertex/fragment shaders** and **one custom particle system**, fully integrated into gameplay. The two submitted for assessment are `DroneShader` (House: the drones' hull ripple and threat glow) and `HolographicBillboard` (Train billboards, reused on EVA in the Casino); the particle system is `DroneShatter`, the burst when a drone is punched. All three are documented in [REPORT.md](REPORT.md#shaders-and-special-effects). The build also uses three more shaders of our own that are not submitted for assessment: `FlashlightLens` and `SimpleBloom` (Office) and `CasinoMindFog` (Casino). *The Leossey* leans on lighting (office flashlight/emergency lighting, train/casino/house effects), so Shader Graph is impractical and a shader that only runs in editor fails the spec.                    | Assign one shader owner per effect; implement in `.shader` files only. Week 7 deliverable: each prototype scene shows its shader in a WebGL build, not just Scene view.                                                                                                                                                           |
| **Episode length vs skip-to-episode tutor path**                                          | Requirement for tutor to see all content in 10 minutes. If game runs long, the full run exceeds the window even with fast playthrough.                                                                                                                                | Time-box each episode in the GDD (target minutes per chapter). Cut puzzle count / office floor size before cutting episodes. Finally, add a skip button to the pause menu to enable easy skipping ahead for a tutor, if sections remain too long to complete in 10 minutes. **Outcome:** first-time players took a median of 17:05, so Skip-to-Episode shipped on both the main menu and the pause menu.                                                       |
| **Narrative–mechanics drift across sections in GDD**                                      | Odyssey-inspired story (Cyclops camera, Siren grabs, Lotus casino, Suitor drones) must stay across Overview, Narrative, mechanics, and layouts. Contradictions confuse game implementation and weaken feasibility of the game.                                        | This GDD treats **Story and Narrative** as the source of truth; mechanics and layouts reference episode chapters without inventing new terms. Short alignment pass, reviewing all the work before submission.                                                                                                                     |

## References

All external resources used in this project are listed below, per the project specification's Academic Honesty requirements. Third-party imports are **artistic assets only** (models, textures, animations, audio) — no external code, components, or game logic. Any scripts bundled with an imported pack are removed.

### Asset libraries

Asset sources that ship in the build. Every individual model, music track and sound clip is credited with its author, licence and link in REPORT.md's [References](REPORT.md#references-and-external-resources).


| Resource                                                                                                                                                                                                                                                                                          | License                         | Use in this project                                          |
| ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------- | ------------------------------------------------------------ |
| [Kenney](https://kenney.nl/assets) — [City Kit Suburban](https://kenney.nl/assets/city-kit-suburban), [Car Kit](https://kenney.nl/assets/car-kit), [City Kit Roads](https://kenney.nl/assets/city-kit-roads), [Survival Kit](https://kenney.nl/assets/survival-kit), [Mini Characters](https://kenney.nl/assets/mini-characters) | CC0 | Ep 1 and Ep 4 streets, street lights and background buildings; Ep 4 fences, planters, the parked car, crates and Pen's model |
| [Quaternius](https://quaternius.com) — [Ultimate Modular Men Pack](https://quaternius.com/packs/ultimatemodularcharacters.html) | CC0 | Leo's model (recoloured) and animations |
| [Sketchfab](https://sketchfab.com/3d-models?features=downloadable) | CC-BY 4.0 (each model listed below) | Ep 3 casino props and rooftop |
| [OpenGameArt](https://opengameart.org) — [audio](https://opengameart.org/art-search-advanced?field_art_type_tid%5B%5D=13) | CC0 / CC-BY / CC-BY-SA (GPL avoided) | All music; Ep 1 alarm, throw whoosh and camera destroyed; crickets |
| [Pixabay — Sound Effects](https://pixabay.com/sound-effects/) | Pixabay Content License | Ep 3 casino sound effects (some clips edited by the team) |
| [Kenney — Audio packs](https://kenney.nl/assets/category:Audio)                                                                                                                                                                                                                                   | CC0                             | Interface, impact and interaction SFX                        |
| [Unity Asset Store](https://assetstore.unity.com)                                                                                                                                                                                                                                                 | Per-asset                       | Artistic imports only                                        |
| [Low-Poly Office Set #1 \[+140 Models\]](https://assetstore.unity.com/packages/slug/327126) (v1.1.0) by [VNB (Leo)](https://vnbp.itch.io/) — Unity Asset Store | Free for commercial and non-commercial use (pack readme); Standard Unity Asset Store EULA | Ep 1 office walls, door frames and furniture |
| [Office Pack - Free](https://assetstore.unity.com/packages/slug/258600) (v2.0.0) by [nappin](https://nappin.dev) — Unity Asset Store | Standard Unity Asset Store EULA | Ep 1 office props: vending machines, drawers, shelves, sofas, printers |
| [pixel horror abandoned rural train station (Modular)](https://assetstore.unity.com/packages/slug/218424) (v2.1) by little dog creations — Unity Asset Store | Standard Unity Asset Store EULA | Ep 1 train station, platform, shelter and tracks |
| [Free-FlashLight](https://assetstore.unity.com/packages/slug/293680) (v1.0) by kuropen — Unity Asset Store | Standard Unity Asset Store EULA | Leo's flashlight model and materials |
| [FREE - RPG Weapons](https://assetstore.unity.com/packages/3d/props/weapons/free-rpg-weapons-199738) by Blink — Unity Asset Store | Standard Unity Asset Store EULA | Ep 1 spear model and materials (held, thrown and the four pickups) |
| ["NTGL Just Vegas POD"](https://sketchfab.com/3d-models/ntgl-just-vegas-pod-a3f897322b7046e28438a1c3cb49441c) by [Neberkenezer](https://sketchfab.com/neberkenezer) — Sketchfab | [CC-BY-4.0](http://creativecommons.org/licenses/by/4.0/) | Ep 3 casino prop |
| ["Experimental Neon Room"](https://sketchfab.com/3d-models/experimental-neon-room-5afbea235d5647c9b5a3ff4dca5695d6) by [jimbogies](https://sketchfab.com/jimbogies) — Sketchfab | [CC-BY-4.0](http://creativecommons.org/licenses/by/4.0/) | Ep 3 casino floor material |
| ["Objetos Cyberpunk"](https://sketchfab.com/3d-models/objetos-cyberpunk-1c41565ff0c04bbebf08d2ea36650238) by Darien.V (Sketchfab account now [Vaas_Mind](https://sketchfab.com/Vaas_Mind)) — Sketchfab | [CC-BY-4.0](http://creativecommons.org/licenses/by/4.0/) | Ep 3 casino props |
| ["Jazz Aug 30"](https://opengameart.org/content/jazz-aug-30) by Alex McCulloch (Pro Sensory) — OpenGameArt | CC0 | Ep 3 casino music (trimmed and re-encoded by the team) |
| ["Procedural Cityscape"](https://www.fab.com/listings/8892206d-a98f-4eb3-83f3-93f766bf476a) by Gerardo Justel — Fab | [CC BY 4.0](http://creativecommons.org/licenses/by/4.0/) | Ep 3 casino city backdrop (textures downscaled to 2K) |
| ["Rooftop 1 HD JFG - Roblox Showcase Prop"](https://sketchfab.com/3d-models/rooftop-1-hd-jfg-roblox-showcase-prop-a1bc290c55ee4d93b220b45bf3a6ae8a) by [Jesus Fernandez Garcia](https://sketchfab.com/jamyzgenius) — Sketchfab | [CC BY 4.0](http://creativecommons.org/licenses/by/4.0/) | Ep 3 casino rooftop |
| [freeSFX](https://www.freesfx.co.uk/) | [freeSFX End User License](https://www.freesfx.co.uk/) (credit with site URL required) | Ep 3 casino SFX: shellStart, Shell, flip1, Flip2, shuffle, winBlackJackHand, PlayerLoseBJ, SlotCrank, Payout, loseMinigame, winWholeLevel, chaching (trimmed and edited by the team) |

*Per-clip music and sound effect credits are in REPORT.md's References.*

### EVA and Cyclops assets

These assets were first used for the M3 video and are now connected to the gameplay scenes. The Cyclops camera prefab follows the existing office head sweep and is hidden when the spear destroys it. EVA replaces the casino host capsule visually; the existing collider, pulsing spotlight and puzzle progression remain in place.

| Asset | Source and licence | Files and gameplay use |
| ----- | ------------------ | -------------- |
| EVA host | [Quaternius, Ultimate Modular Men Pack](https://quaternius.com/packs/ultimatemodularcharacters.html), CC0 1.0 | `Assets/Art/EVA/EVA_Host.prefab` and `Art/`: Formal character, adapted hair/skirt meshes, materials and holographic overlay. Licence: `Assets/Art/EVA/Art/License.txt`. |
| Cyclops security camera | [Chafmere, Low Poly Rigged Security Camera](https://chafmere.itch.io/low-poly-security-camera), CC0 | `Assets/Art/Chafmere/SecurityCamera/`: OBJ, albedo texture, materials and `SecurityCameraVisual.prefab` with a red emissive optic. Licence: `LICENSE.txt` in that folder. |

Codex / Unity MCP use for the video is recorded in [REPORT.md — Use of AI tools](REPORT.md#use-of-ai-tools).

### Visual reference material

Third-party imagery used **inside this document only**, as tone and gameplay reference. None of it ships in the game, and nothing here is imported into `Assets/`.


| Where | Material | Source |
| ----- | -------- | ------ |
| [Art Style](#art-style) — aesthetic mood board | Screenshots and stills collected for lighting and mood across the four episodes | Includes stills from [*Persona 5*](https://atlus.com/persona5/) (casino column) and [*INSIDE*](https://playdead.com/games/inside/) (office column), alongside cyberpunk cityscape and casino stock imagery |
| [Player Perspective](#player-perspective) — camera and movement GIF | Third-party gameplay footage illustrating the intended angled camera | [YouTube](https://www.youtube.com/watch?v=Se6BeI5HN-k&t=502s) |
| [Gameplay Mechanics](#gameplay-mechanics) — office gameplay GIF | Third-party gameplay footage illustrating dark-environment flashlight play | [YouTube](https://www.youtube.com/watch?v=Se6BeI5HN-k&t=502s) |

### Documentation and technical resources


| Resource                                                                                                                  | Use                                    |
| ------------------------------------------------------------------------------------------------------------------------- | -------------------------------------- |
| [Unity Manual](https://docs.unity3d.com/Manual/index.html) and [Scripting API](https://docs.unity3d.com/ScriptReference/) | General Unity reference                |
| [Unity ShaderLab / Cg-HLSL documentation](https://docs.unity3d.com/Manual/SL-Reference.html)                              | Shader authoring reference             |
| [Project 1 specification](https://github.com/feit-comp30019/project-1-specification) | Original GDD design requirements, which still apply in Project 2 |
| COMP30019 workshops [4](https://github.com/feit-comp30019/workshop-4), [5](https://github.com/feit-comp30019/workshop-5), [6](https://github.com/feit-comp30019/workshop-6) | Drone shader: sine displacement (4), Blinn-Phong lighting (5), layered sums of sines (6) |


### Use of AI tools

Every use of an AI tool **in producing this document** is itemised below, per the specification's Academic Honesty requirements. The **game concept, story, mechanics, level, art and audio designs** described here are the team's own: no AI tool made a design decision. AI was used only for the secondary tasks the specification permits — drafting or reformatting prose from decisions the team had already made, drawing diagrams and layouts from those decisions, and generating concept art for the document.


| Where                       | Tool                        | Exactly how it was used                                                                                                                                            |
| --------------------------- | --------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Possible Challenges section | ChatGPT | Reformatting a team-written list of risks into a cohesive Markdown table. The content — every risk and every mitigation — was authored by the team; the tool only restructured the existing list into table form and did not add, remove or reword any risk. |
| Mermaid diagrams (Story flow, Core Loop, Levels connectivity) | Claude (Cursor chat) | Turned the team's locked chapter order and per-episode challenge loops into Mermaid flowchart markdown. Episode list and mechanics were already decided in Story / Gameplay; the tool only wrote the diagram syntax. Prompt: *"Turn this chapter order into Mermaid flowchart markdown."* |
| User Interface — wireframes (`Images/wireframe-*.png`) | Claude Opus 5 | The UI structure — which screens exist, what is on each, the paper-and-ink aesthetic — is the team's design, written up in *User Interface*. AI was used only to write [`render_wireframes.py`](https://github.com/feit-comp30019/2026s2-project-1-goats-unite/blob/main/docs/wireframes/render_wireframes.py), which screenshots the wireframe frames out of [`ui-wireframes.html`](https://github.com/feit-comp30019/2026s2-project-1-goats-unite/blob/main/docs/wireframes/ui-wireframes.html) so the PNGs cannot drift from the interactive version. Not an image generator — the script and page are in the Project 1 repo. |
| Episode Layouts — `Images/office-floorplan.jpg`, `Images/casino-floorplan.jpg`, `Images/house-floorplan.jpg` | Claude Opus 5, rendering through Matplotlib; updated with Claude Opus 5.5 (Claude Code) | The layouts are team design decisions, taken from the locked Levels and Gameplay text (corridor + spear-piece pockets + camera hub at the far end; EVA centred with three stations on a ring, one exit; fenced doorstep arena with cover). AI was used only to draw them: it wrote the [plotting script](https://github.com/feit-comp30019/2026s2-project-1-goats-unite/blob/main/docs/floorplans/make_floorplans.py), which renders the sketches deterministically. Not an image generator — no AI-generated pixels, and the script is in the Project 1 repo. For M1, Claude Code edited a local copy of that script so the office and casino sketches match the build (Leo starts in the lobby, four spear pieces, exit to the train station; the three shipped casino games and the four-mistake rule) and re-rendered them; the House sketch is unchanged. Prompt: *"Draw a paper-style top-down sketch of Episode 1: crash site at one end, main corridor, two side offices as spear-piece pockets, camera hub at the far end, exit beyond it. Then a second sketch of the casino ring: EVA centre, three stations, one exit."* |
| Art and Audio — *Art Style* and *Sound and Music* subsections | Claude Opus 5 (Claude Code) | Drafted the prose for these two subsections from decisions the team had already locked elsewhere in this GDD: the per-episode light colours stated in *User Interface*, the low-poly / smooth-shaded style target stated in *Assets*, and the team-written per-episode list of sound events. The tool proposed the palette hex values and the shape-language wording; both were reviewed and confirmed by the team before commit. Also used to check this GDD against the project specification and list defects to fix. Later used to update the *Sound and Music* track names and credits after the team swapped in new opening, fight and ending tracks. No design decision originated with the tool. |
| Final consistency pass (Overview, Progression, Gameplay Mechanics, Objects, Art Style palette, User Interface, Possible Challenges) | Claude (Claude Code) | Checked this GDD against the shipped build and the evaluation results, then redrafted the passages that no longer matched: the ten-minute claim (now stated as a design target, with the measured first-run times), the role of the train billboards, the stale story-card mentions, and which two shaders are submitted for assessment. No design decision originated with the tool, and the team reviewed every change. |
| Story Stills | MetaAI | Generating Images for intro exposition story beats |
| Story still 1 — office (`Images/still-01-office.jpg`) | MetaAI | Initial Prompt:  New Scene, opening game exposition 2D comic panel: LEO (from the reference) at his workstation at his office. A seemingly completely regular beige cubicle office. except all the other coworkers are AI, he works as a data janitor. |
| Story still 2 — desk / USB (`Images/still-03-desk.png`) | MetaAI | Used for initial generation but had to be further edited with Canva. Prompt (same message thread as first still): LEO inserting a black plain USB, make his expression such that he is looking over his shoulder / trying to be sneaky. keep all else constant. |
| Leo concept art (`Images/concept-leo.png`) | MetaAI | Prompt: I am creating concept art for a game design document, main character: LEO, Human salaryman white shirt tucked into green pants, red tie, brown breifcase, he's crouched behind a box hiding from lights/machines. setting: Dystopian cyberpunk world surveillance state. |
| Pen concept art (`Images/concept-pen.png`) | MetaAI | Prompt:  New Concept: PEN Leo's AI Girlfriend/wife waiting for him at home. Domestic AI embodied at the house: warm, still, waiting. relationship to leo: Partner. Sincere. The only goal of the game. red dress, bob cut, hologram. include smaller icons / holograms of her that could be included in other levels, on leo's watch, or in his car. She talks to LEO and it appears in on screen pink text |
| The Camera / Cyclops concept art (`Images/concept-camera.jpg`) | MetaAI | Prompt: Concept art for new character: The Camera (Cyclops). A giant surveillance lens in a dystopian shut down office (backrooms esque). Motivation: Watch, detain, keep the Leo Trapped. Destroying it with an assembled spear is how Leo beats Episode 1. the camera casts an arcing red spotlight, if LEO is caught by it he loses the level. setting: dark room lit only by Leo's torch |
| Sirens concept art (`Images/concept-sirens.jpg`) | MetaAI | Prompt: New Level Concept art: Passengers & billboards (representing sirens). LEO enters a packed train where the cyberpunk passengers are all glued to their phones, the phones emitting a bright blue light. outside the carriage you can see holographic ads streaming past the train. as leo attempts to go to the other side of the train, the passengers and billboards hold his attention. Grab, distract, stopping the walk to the front. |
| EVA concept art (`Images/eva_gameplay_sheet.jpg`) | MetaAI | Prompt: New concept: Casino host and games Holographic host plus the floor of games around her and futuristic vices to keep Leo dull. level gameplay includes solving puzzles (casino games) while dodging vices that increase brainfog. include icons for fog meter in concept.|
| Drones concept art (`Images/concept-drones.jpg`) | MetaAI | Prompt: New Concept: Drone Swarm Drones (Suitors), clear them to unite with PEN. PEN in the window of the house, LEO attacking a drone outside the house with a cyberpunk city backdrop |
| Gameplay image — Episode 1 Office | ChatGPT | Prompt: Gameplay image of **LEO avoiding a sweeping red spotlight** in a dark room, using his torch to find safe areas. Show the danger zone and game-over effect if caught. |
| Gameplay image — Episode 2 Train (`Images/train_gameplay.png`) | ChatGPT | Prompt: Gameplay image of **LEO moving through a crowded cyberpunk train**, avoiding distractions from glowing phones and holographic billboards that stop his progress. |
| Gameplay image — Episode 3 Casino (`Images/casino_gameplay.png`) | ChatGPT | Generated from the locked Episode 3 design in this GDD: EVA holographic at the centre, three match stations around her, mind-fog across the floor. Illustration only: the shipped episode is low-poly 3D and set on a rooftop rather than an indoor floor. |
| Gameplay image — Episode 4 House (`Images/drone_gameplay.png`) | ChatGPT | Generated from the locked Episode 4 design: enforcement drones at the doorstep, Pen visible inside the house. Illustration only. |
| Title poster (`Images/game_poster.png`) | ChatGPT | Cover image for this GDD, generated from the team's own premise and the four Odyssey mappings (camera / sirens / lotus casino / suitors). Presentation art for the document; not a game asset. |
| Objects and layout mood board (`Images/object_mood_board.png`) | ChatGPT | Four panels illustrating the key objects and layout of each episode, generated from the object tables the team wrote in *Levels and World Design*. Illustration only. |
