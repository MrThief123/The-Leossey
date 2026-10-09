# Project 2 Report

The Game Design Document (GDD) for *The Leossey* is maintained in [`README.md`](README.md).

## Table of Contents

- [Evaluation Plan](#evaluation-plan)
- [Evaluation Report](#evaluation-report)
- [Shaders and Special Effects](#shaders-and-special-effects)
- [Summary of Contributions](#summary-of-contributions)
- [References and External Resources](#references-and-external-resources)

## Evaluation Plan

### Evaluation techniques

To evaluate the game, we chose two evaluation techniques from the lectures: **Think Aloud** as our observational method, and a **Short Questionnaire** as our querying method. We will use five participants per technique, with a different set of people for each, for a total of ten participants. We kept the two groups separate on purpose, as discussed further below. The participants will play through the entire game end to end, without using the skip-to-episode menu, so they get the real experience of a full playthrough.

#### Technique 1: Think Aloud

**Methodology**

- Each participant will play a WebGL build of The Leossey on their own, speaking out loud as they play through.
- They will walk us through what they are thinking, what they are trying, what they think will happen, and where they get stuck or confused.
- One team member will run the session and take notes during it. Since they are not assisting and only watching unless absolutely needed, one facilitator will be able to run the session and take notes.
- No help will be given to the participant unless they are completely blocked and unable to progress. In this case, we will give a small hint, only after the blocker has been observed and understood.
- A hint will be recorded as a key piece of data to evaluate later.

**Why this technique**

- This technique was chosen as it best aligned with our game. Each episode is unique, with different ways to fail and different gameplay mechanics.
- The camera's vision cone works differently to the passengers grabbing you, and the casino games and drones could confuse a new player.
- The goals are shown but the exact details on how to achieve them are not, and the player is expected to work them out. This technique lets us see whether a player can really work out the game from the context given, and where that breaks down.

**Alternatives we ruled out**

- **Cooperative evaluation** would not work for this, because the questions participants ask are exactly what we want them to solve themselves, rather than us solving it for them.
- **A post-task walkthrough** is less awkward, but once someone has finished a level, they might have forgotten the specifics of what tripped them up, and people's recollection afterwards is rarely as accurate as their thoughts in the moment.

**Limitations and mitigation**

- Think aloud does have downsides: it can feel unnatural and change how people play the game, but each session will be quick, around 20–25 minutes.
- Furthermore, the facilitator can provide a 30-second intro explaining how to think out loud, so the participant is clear on what to do.
- Finally, the questionnaire group plays unobserved, so their playthrough acts as a more natural test.

#### Technique 2: Questionnaire

**Methodology**

- The other group will play the game on their own, and then answer a set of written questions.

**Why this technique**

- We chose a questionnaire to get a controlled set of questions, and because it allows participants to take part asynchronously.
- Scheduling five interviews would take time we don't have between testing, fixing, and other work outside the subject.

**Limitations and mitigation**

- The downside is that we lose some depth, since answers may not tell us why something failed, but the think-aloud group covers this by providing info as they play.

**Custom questions over a standard scale**

- We are writing our own questions instead of using a standard scale like SUS or NASA TLX.
- Standard scales are useful for getting a number-based score to compare against, but they can't tell us specifics, e.g. whether the spear throw was understandable or whether the order of the casino games was clear.
- The specific questions are listed under [Data collection and analysis](#data-collection-and-analysis).

### Goals and tasks

#### Evaluation goals

Our evaluation aims to answer two questions: can **a first-time player** work out *The Leossey* from the context and instructions the game provides, and does it feel the way our GDD intends? The game has four different episodes with no tutorial, so the goals below are split into game-wide goals and episode-specific goals. Each goal specifies what we want to learn and how we will get this information.

**Game-wide goals**

| # | Goal | What we want to find out | Mainly answered by |
| - | ---- | ------------------------ | ------------------ |
| G1 | **Learnability** | Can players understand the controls (move, interact, throw, punch) and each episode's objective without help? | Think aloud (where they hesitate, and what they say they expect), reactions to the objective prompt |
| G2 | **Clarity of failure** | When players fail (caught, grabbed, out of time, overrun), do they understand *why* and know what to change on the retry? | Think aloud (reaction after a restart), questionnaire |
| G3 | **Difficulty and pacing** | Is the difficulty fair across the four episodes, and does any episode feel too hard, too easy or too long? | Number of restarts per episode, time per episode, questionnaire |
| G4 | **Intended experience and theme** | Do players pick up the story (AI took Leo's job, the company is hunting him, he is trying to reach Pen), the Odyssey retelling, and the mood of each chapter? Does the reunion land emotionally? | Questionnaire, think-aloud comments at the ending |
| G5 | **Technical stability** | Does the WebGL build run without crashes, glitches and bugs on participants' machines? | Session notes, questionnaire |
| G6 | **Menu and UI navigation** | Can players find their way around the Main Menu and Pause Menu (start, resume, quit to main menu) and read the on-screen prompts (objective and interact) without help? | Think aloud (hesitation at menus, whether they find the menu buttons), questionnaire |
| G7 | **Satisfying ending** | Is the story easy to follow and does it make sense, and does the reunion with Pen feel like a worthwhile payoff for the journey? Is the ending clear, emotionally satisfying, and not abrupt or anticlimactic? | Think aloud (reaction at the ending, final comments), questionnaire |

**Episode-specific goals**

| Episode | What could go wrong for a new player | What we are testing |
| ------- | ------------------------------------ | ------------------- |
| **Opening cards** | The story cards could be skipped, misread or unclear. | Do players understand who Leo is, why he is running and the game objective before they start playing? |
| **1 - Office** | The room is dark by design. Players may not notice the spear pieces, may not realise the red security camera is a fail condition, or may not understand what to do with the spear. | Can players find all four pieces, read the camera's detection pattern, and discover the throw without being told? Is the flashlight view sufficient? |
| **Transit** | It is a short walk with no hazards, so it should be trivial. | Is it clear what to do after the security camera falls, or does it feel like dead time? |
| **2 - Train** | One grab restarts the episode, and the doors need Interact held for about a second while the player stays within reach. | Do players discover that they must hold Interact for doors? Is the 90-second timer fair? Do players understand why they restart the level? |
| **3 - Casino** | • The three games have their own keys and must be played in order.<br>• Players may be confused by the fog.<br>• Players may not know how to play each game (shell game, blackjack, rigged slot machine).<br>• The games could feel too hard, boring or too slow. | • Can players work out the controls from the hint bar?<br>• Do they understand the order and the four-mistake rule?<br>• Can they figure out how to play each game without help?<br>• Is each game too difficult, too easy, boring or time consuming?<br>• Can a player solve each challenge given enough time? |
| **4 - House** | • Players may not realise they can punch drones, or that Interact is the attack button.<br>• Players may not work out that a drone has to be in range to be hit.<br>• Players may only run from the drones, or not understand why they fail the level. | • Can players work out how to eliminate the drones without being told?<br>• How long does it take them to find the punch, and do they find it at all?<br>• Do they discover that cover can be used to split the swarm?<br>• Is wave 3 (ten drones) a fair final challenge? |

#### Measurable targets (timing and completion)

We time each episode from the moment it loads to the moment the next one begins. Think-aloud sessions are timed by the facilitator, and the questionnaire group times themselves where possible. The design target is a clean run with no restarts. The **acceptable time** is 1.5× the design target, to allow for the expected restarts of a first-time player.

| Segment | Design target | Acceptable time | Expected restarts |
| ------- | ------------- | --------------- | ----------------- |
| Opening cards | ~20 sec | ~30 sec | n/a |
| 1 - Office | ~3 min | ~4.5 min | 2 |
| Transit | ~10 sec | ~15 sec | n/a |
| 2 - Train | ~2 min | ~3 min | 4 |
| 3 - Casino | ~2.5 min | ~3.75 min | 2 mistakes-resets per mini game |
| 4 - House | ~2 min | ~3 min | 2 |
| **Whole game** | **~10 min** | **~15 min** | n/a |

**Pass conditions**

- **At least 4 of 5** think-aloud participants finish **each episode** within its acceptable time.
- The **average full-run time** across the think-aloud group is within the whole-game acceptable time (~15 minutes).
- **No participant** takes more than **twice** the design target on any single episode. If someone does, we treat it as a design problem and identify the cause (e.g. unclear objective, confusing mechanic).
- **At least 4 of 5** think-aloud participants **complete the whole game in a single sitting**.
- **No moment** holds a participant for **more than 2 minutes without progress**.

#### Tasks for participants

Both groups do the **same task**: **play *The Leossey* from the title screen to the ending, in one sitting**.
We give **no instructions about how to play**. The only things we say are:

> "You are playing a short game about a man trying to get home. Play it from start to finish. There is no right or wrong way to play, and we are testing the game, not you."

**What the facilitator watches for (think-aloud sessions)**

The facilitator logs the time and event for each of the following, along with what the participant says at that moment. Follow-up questions are saved for the wrap-up, so play is not interrupted.

| Episode | Moments we log |
| ------- | -------------- |
| Menus and UI | • Time to start the game from the Main Menu and find the Pause Menu (Esc)<br>• Whether the objective and interact prompts are understandable |
| Opening cards | • Time spent on the cards, and whether the participant can understand and summarise the story |
| 1 - Office | • Time to find the first spear piece, and whether all four are found<br>• Whether they notice the camera's red cone before being caught, and number of times caught<br>• Whether they know where to go with the spear, and where and how to throw it<br>• Whether the room is too dark to play |
| Transit | • Any confusion about where to go |
| 2 - Train | • Time to discover that doors need Interact held<br>• Whether they understand the passengers' pattern and how to dodge them<br>• Whether passengers feel predictable, or the player gets stuck often<br>• Number of grabs, and whether they understand why they were grabbed<br>• Whether the 90-second clock runs out<br>• Reaction to the billboards |
| 3 - Casino | • Whether they play the games out of order<br>• Whether they understand how each mini-game works, and how long it takes them to work out the rules<br>• Time spent on each game, and number of mistakes per game<br>• How difficult each game feels relative to the others<br>• Whether they figure out the slot machine's pattern<br>• Whether they understand what the fog does |
| 4 - House | • Initial reaction to the drones<br>• Time from the first drone appearing to the first punch, and whether they find the punch at all<br>• Number of restarts per wave |
| Ending | • Reaction to the reunion with Pen<br>• Whether the ending feels satisfying, with a sense of closure |

**Hint policy**

- We do not help unless a participant has made **no progress for 2 minutes**, matching the pass condition above.
- Before hinting, the facilitator asks one neutral prompt (for example, "What are you thinking right now?"), then waits a moment longer.
- If a hint is needed, it is the **smallest hint that unblocks them** (for example, pointing to the objective text rather than explaining the mechanic).
- **Every hint is recorded**: the time, episode and exact reason the participant was stuck. A hint counts as a participant failing that goal.

**Session structure (think aloud, about 20–25 minutes)**

1. **Consent and setup (about 3 min).** Explain the recording, collect consent, and confirm the build loads on their device and browser.
2. **Think-aloud instruction (about 30 sec).** Explain how to think aloud, with a short practice of speaking while doing something simple.
3. **Playthrough (about 10–15 min).** Participant plays start to finish while the facilitator observes and takes notes.
4. **Wrap-up (about 2 min).** Ask follow-up questions about moments logged during play, then ask if there is anything they did not mention while playing.

**Session structure (questionnaire, about 20 minutes)**

The questionnaire group plays the same task alone, then completes the written questions.

### Participants

TODO - Shweth.

### Data collection and analysis

TODO - Sean.

### Timeline

The Evaluation plan and Game demo are due on the 9th of October, and the final deliverable is due on the 4th of November. This gives us three and a half weeks to recruit, test, analyse, and improve the game based on evaluation, as well as making the gameplay video. We will run testing after the build is submitted on Gradescope so we have a deployed link to share, with a stable build, and all testers play the same consistent version.

- **Fri 9 Oct.** Demo and this plan submitted. The interactive orals in weeks 11–12 only need the plan completed.
- **5–12 Oct.** Recruiting. Schedule five people for an in-person think aloud and send out surveys to five others for the questionnaire method. Starts sooner for more time to recruit.
- **13–19 Oct.** Run the sessions. We're leaving Friday 16 Oct clear because the gameplay video is due that night and the team needs to be finalising the edit.
- **20–22 Oct.** Turn the notes and scores into a clear issue list, roughly ranked by how many people hit it and how severe each issue is evaluated to be.
- **23 Oct – 1 Nov.** Each episode owner fixes the issues for their chapter, ideally all clarity and polish fixes. Large mechanic changes are only made if the chapter is broken for multiple participants.
- **2–4 Nov.** Write up what we found and what we changed and fixed.

The timeline and tasks are tracked in our team's Linear (project management software), and the Gantt chart below reflects the timeline and key milestones, synced to Linear.

| Deliverable                                  | Owner          | W10 (5–11 Oct) | W11 (12–18 Oct) | W12 (19–25 Oct) | SWOTVAC (26 Oct–1 Nov) | Exam W1 (2–4 Nov) |
| -------------------------------------------- | -------------- | -------------- | --------------- | --------------- | ------------------- | ----------------- |
| Evaluation plan + demo **(submit 9 Oct)**    | All            | ████           |                 |                 |                     |                   |
| Recruit participants                         | Shweth         | ██             | █               |                 |                     |                   |
| Think-aloud + questionnaire sessions         | All            |                | ████            | █               |                     |                   |
| Gameplay video **(submit 16 Oct)**           | All            |                | █               |                 |                     |                   |
| IOA (Wk 11–12 tutorials)                     | All            |                | ██              | ██              |                     |                   |
| Build issue list from notes and scores       | Sean, Ishan    |                |                 | ████            |                     |                   |
| Fix issues in each episode                   | Episode owners |                |                 | ██              | ████                |                   |
| Evaluation report + **final submit (4 Nov)** | Skanda         |                |                 |                 |                     | ████              |


`████` = primary focus that week.

### Responsibilities

Each of us owns one part of this plan, everyone runs at least one of the five think-aloud sessions (facilitating and taking notes), and everyone reads the whole plan before we submit. This ensures all team members know the plan and evaluation in depth, which also helps us for the IOA. Each task below is a ticket on our Linear, assigned to its owner, and we will sync progress at our Friday standups.

| Person | Before the sessions | After |
| ------ | ------------------- | ----- |
| Skanda | Techniques, the timeline, and this table. Combines everyone's sections together in `REPORT.md` (handles merges and conflicts). | Fixes Episode 4, and any shared audio issues. |
| Ishan | Goals, and the tasks we ask people to do. | Builds the issue list with Sean. Fixes Episode 1 and `StartScene`/shared asset issues. |
| Shweth | Who we recruit and how. Books the five think-aloud slots, collects permission from each participant, and sends out the questionnaire link to the other five and chases up responses and answers participants' questions. | Fixes Episode 2, and any shared UI issues. |
| Sean | What we record, the questionnaire itself, and how we analyse it. | First pass on the notes and scores, and builds the issue list with Ishan. Fixes Episode 3, and any cutscene issues. |


## Evaluation Report

TODO - see specification for details

## Shaders and Special Effects

TODO - see specification for details

## Summary of Contributions

TODO - see specification for details

## References and External Resources

### Models and animations

| Where | Asset | Author / pack | License | Source |
| ----- | ----- | ------------- | ------- | ------ |
| Leo (all episodes) | Suit head, body and feet with the Worker legs, recoloured by the team to the concept sheet; Idle, Walk, Run, Death, Sword_Slash (spear throw), Punch_Right (drones) and the first two-thirds of Interact (forcing the train doors) animations | Quaternius, Ultimate Modular Men Pack | CC0 | [quaternius.com](https://quaternius.com/packs/ultimatemodularcharacters.html) |
| Ep1 spear (held, thrown and the four pickups) | Spear2H_Basic model and materials | Blink, FREE - RPG Weapons | Standard Unity Asset Store EULA | [Unity Asset Store](https://assetstore.unity.com/packages/3d/props/weapons/free-rpg-weapons-199738) |
| Ep3 casino carpet and Las Vegas sign pod | NTGL Just Vegas POD | Neberkenezer | CC-BY-4.0 | [Sketchfab](https://sketchfab.com/3d-models/ntgl-just-vegas-pod-a3f897322b7046e28438a1c3cb49441c) |
| Ep3 casino lounge sofa and table | Objetos Cyberpunk | Darien.V | CC-BY-4.0 | [Sketchfab](https://sketchfab.com/3d-models/objetos-cyberpunk-1c41565ff0c04bbebf08d2ea36650238) |
| Ep3 casino rooftop floor material | Experimental Neon Room | jimbogies | CC-BY-4.0 | [Sketchfab](https://sketchfab.com/3d-models/experimental-neon-room-5afbea235d5647c9b5a3ff4dca5695d6) |
| Ep3 casino rooftop | Rooftop 1 HD JFG - Roblox Showcase Prop | Jesus Fernandez Garcia | CC-BY-4.0 | [Sketchfab](https://sketchfab.com/3d-models/rooftop-1-hd-jfg-roblox-showcase-prop-a1bc290c55ee4d93b220b45bf3a6ae8a) |
| Ep3 city skyline | Procedural Cityscape (`p_100_city_sf`), textures downscaled to 2K | Gerardo Justel | CC-BY-4.0 | [Fab](https://www.fab.com/listings/8892206d-a98f-4eb3-83f3-93f766bf476a) |

### Music


| Where                     | Track                                                      | Author                       | License      | Source                                                                         |
| ------------------------- | ---------------------------------------------------------- | ---------------------------- | ------------ | ------------------------------------------------------------------------------ |
| Main menu                 | Ethereal Realms, from Ethereal Gospel (Full Soundtrack)    | Trevor Lentz                 | CC-BY-SA 3.0 | [OpenGameArt](https://opengameart.org/content/ethereal-gospel-full-soundtrack) |
| Ep1 Office                | When the Shadows Gather                                    | Tsorthan Grove               | CC0          | [OpenGameArt](https://opengameart.org/content/when-the-shadows-gather)         |
| Ep2 Train                 | Catchy                                                     | Spring Spring                | CC0          | [OpenGameArt](https://opengameart.org/content/catchy)                          |
| Ep3 Casino                | Jazz Aug 30                                                | Alex McCulloch (Pro Sensory) | CC0          | [OpenGameArt](https://opengameart.org/content/jazz-aug-30)                     |
| Ep4 House (drone fight)   | Cynic Battle Loop (loop of "Battle Theme A" by cynicmusic) | Ferk                         | CC0          | [OpenGameArt](https://opengameart.org/content/cynic-battle-loop)               |
| Ending (reunion with Pen) | Together (converted from WAV to MP3)                       | hothxcc                      | CC0          | [OpenGameArt](https://opengameart.org/content/together)                        |


### Sound effects


| Where                                                     | Clip                                                                      | Author / pack            | License | Source                                                                         |
| --------------------------------------------------------- | ------------------------------------------------------------------------- | ------------------------ | ------- | ------------------------------------------------------------------------------ |
| Leo's footsteps (all episodes)                            | footstep_concrete_000 to 004                                              | Kenney, Impact Sounds    | CC0     | [kenney.nl](https://kenney.nl/assets/impact-sounds)                            |
| Opening story cards knock (`Audio/Menu/OpeningKnock.mp3`) | Wooden Thud (Mono), arranged into a double knock by the team in AudioMass | Breviceps                | CC0     | [Freesound](https://freesound.org/people/Breviceps/sounds/449955/)             |
| Ep4 drone hum                                             | engineCircular_004                                                        | Kenney, Sci-fi Sounds    | CC0     | [kenney.nl](https://kenney.nl/assets/sci-fi-sounds)                            |
| Ep4 drone shatter                                         | explosionCrunch_000                                                       | Kenney, Sci-fi Sounds    | CC0     | [kenney.nl](https://kenney.nl/assets/sci-fi-sounds)                            |
| Ep4 wave arrives                                          | forceField_000                                                            | Kenney, Sci-fi Sounds    | CC0     | [kenney.nl](https://kenney.nl/assets/sci-fi-sounds)                            |
| Ep4 wave cleared                                          | confirmation_002                                                          | Kenney, Interface Sounds | CC0     | [kenney.nl](https://kenney.nl/assets/interface-sounds)                         |
| Ep1 office doors and Ep4 front door                       | doorOpen_1                                                                | Kenney, RPG Audio        | CC0     | [kenney.nl](https://kenney.nl/assets/rpg-audio)                                |
| Ep1 office doors closing and Ep4 gate shuts               | doorClose_1                                                               | Kenney, RPG Audio        | CC0     | [kenney.nl](https://kenney.nl/assets/rpg-audio)                                |
| Ep1 night ambience and Ep4 porch ambience                 | crickets_1                                                                | Wolfgang_                | CC0     | [OpenGameArt](https://opengameart.org/content/crickets-ambient-noise-loopable) |
| Ep1 spear piece pickup                                    | glass_002                                                                 | Kenney, Interface Sounds | CC0     | [kenney.nl](https://kenney.nl/assets/interface-sounds)                         |
| Ep1 spear throw                                           | swish-9                                                                   | artisticdude, Swishes Sound Pack | CC0 | [OpenGameArt](https://opengameart.org/content/swishes-sound-pack)          |
| Ep1 camera destroyed                                      | machinedeath_hq (Machine Death Sound; mixes "Machine Shutting Down" by Cough-E, CC0, with sounds from Little Robot Sound Factory, [littlerobotsoundfactory.com](https://www.littlerobotsoundfactory.com)) | OptimusGnu | CC-BY 3.0 | [OpenGameArt](https://opengameart.org/content/machine-death-sound) |
| Ep1 camera spots Leo                                      | alarm_0                                                                   | yd, Short alarm          | CC0     | [OpenGameArt](https://opengameart.org/content/short-alarm)                     |
| Ep3 blackjack shuffle (new shoe)                          | shuffling cards                                                           | RobertWulfman (Freesound), via freesound_community | Pixabay Content License | [Pixabay](https://pixabay.com/sound-effects/shuffling-cards-74757/) |
| Ep3 wrong pick or call                                    | BUZZER OR WRONG ANSWER                                                    | eritnhut1992             | Pixabay Content License | [Pixabay](https://pixabay.com/sound-effects/buzzer-or-wrong-answer-20582/) |
| Ep3 shell game won                                        | You're doing a good job (female, spoken)                                  | faespencer               | Pixabay Content License | [Pixabay](https://pixabay.com/sound-effects/youx27re-doing-a-good-job-femalespoken-212818/) |
| Ep3 blackjack won                                         | Congratulations (Deep Voice)                                              | VoiceBosch               | Pixabay Content License | [Pixabay](https://pixabay.com/sound-effects/congratulations-deep-voice-172193/) |
| Ep3 casino games (`Casino Assets/Sound/`)                 | shellStart, Shell, flip1, Flip2, shuffle, winBlackJackHand, PlayerLoseBJ, SlotCrank, Payout, loseMinigame, winWholeLevel, chaching (trimmed and edited by the team) | freeSFX | freeSFX End User License (credit with site URL) | [freesfx.co.uk](https://www.freesfx.co.uk/) |


