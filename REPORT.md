# Project 2 Report

Read the [project 2
specification](https://github.com/feit-comp30019/project-2-specification) for
details on what needs to be covered here. You may modify this template as you
see fit, but please keep the same general structure and headings.

Remember that you should maintain the Game Design Document (GDD) in the
`README.md` file (as discussed in the specification). We've provided a
placeholder for it [here](README.md).

## Table of Contents

- [Evaluation Plan](#evaluation-plan)
- [Evaluation Report](#evaluation-report)
- [Shaders and Special Effects](#shaders-and-special-effects)
- [Summary of Contributions](#summary-of-contributions)
- [References and External Resources](#references-and-external-resources)

## Evaluation Plan

### Evaluation techniques

To evaluate the game, we chose two evaluation techniques from the lectures: **Think Aloud** as our observational method, and a **Short Questionnaire** as our querying method. We will use five participants per technique, with a different set of people for each, for a total of ten participants. We kept the two groups separate on purpose, as discussed further below. The participants will play through the entire game end to end, without using the skip to episode button to get the real experience of playthrough. 

#### Technique 1: Think Aloud

**Methodology**

- Each participant will play a WebGL build of The Leossey on their own, speaking out loud as they play through.
- They will walk us through what they are thinking, what they are trying, what they think will happen, and where they get stuck or confused.
- One team member will run the session, while taking notes during the session. Since they are not assisting and only watching unless absolutely needed, one facilitator will be able to run the session and take notes.
- No help will be given to the participant unless they are completely blocked and unable to progress. In this case, we will give a small hint, only after the blocker has been observed and understood.
- A hint will be recorded as a key piece of data to evaluate later.

**Why this technique**

-This technique was chosen as it best aligned with our game. Each episode is unique, with different ways to fail and different gameplay mechanics.
- The camera's vision cone works differently to the passengers grabbing you, and the casino games and drones could confuse a new player.
- The goals are shown but the exact details on how to achieve them are not, and the player is expected to work them out. This technique lets us see whether a player can really work out the game from the context given, and where that breaks down.

**Alternatives we ruled out**

- **Cooperative evaluation** would not work for this, because the questions participants ask are exactly what we want them to solve themselves, rather than us solving it for them.
- **A post-task walkthrough** is less awkward, but once someone has finished a level, they might have forgotten the specifics of what tripped them up, and people's recollection afterwards is rarely as accurate as their thoughts in the moment.

**Limitations and mitigation**

- Think aloud does have downsides: it can feel unnatural and change how people play the game, but each session will be quick, around 20-25 mins.
- Furthermore, the facilitator can provide a 30-second intro explaining how to think out loud, so the participant is clear on what to do.
- Finally, the questionnaire group plays unobserved, so their playthrough acts as a more natural test.

#### Technique 2: Questionnaire

**Protocol**

- The other group will play the game on their own, and then answer a set of written questions.

**Why this technique**

- We chose a questionnaire to get a controlled set of questions, and because it allows participants to take part async.
- Scheduling five interviews would take time we don't have between testing, fixing, and other work outside the subject.

**Limitations and mitigation**

- The downside is that we lose some depth, since answers may not tell us why something failed, but the think-aloud group covers this by providing info as they play.

**Custom questions over a standard scale**

- We are writing our own questions instead of using a standard scale like SUS or NASA TLX.
- Standard scales are useful for getting a number-based score to compare against, but they can't tell us specifics, e.g. whether the spear throw was understandable or whether the order of the casino games was clear.
- The specific questions are listed under [Data collection and analysis](#data-collection-and-analysis).

### Goals and tasks

TODO — Ishan.

### Participants

TODO — Shweth.

### Data collection and analysis

TODO — Sean.

### Timeline

The Evaluation plan and Game demo are due on the 9th of October, and the final deliverable is due on the 4th of November. This gives us three and a half weeks to recruit, test, analyse, and improve the game based on evaluation, as well as making the gameplay video. We will run testing after the build is submmited on gradescope so we have a deployed link to share, with a stable build, and all testers play the same consistent version.

- **Fri 9 Oct.** Demo and this plan submitted. The interactive orals in weeks 11–12 only need the plan completed.
- **5–12 Oct.** Recruiting. Schedule five people for an in-person think aloud and send out surveys to five others for the questionnaire method. Starts sooner for more time to recruit.
- **13–19 Oct.** Run the sessions. We're leaving Friday 16 Oct clear because the gameplay video is due that night and the team needs to be finalizing editing it.
- **20–22 Oct.** Turn the notes and scores into a clear issue list, roughly ranked by how many people hit it and how severe each issue is evaluated to be
- **23 Oct – 1 Nov.** Each episode owner fixes the issues for their chapter, hopefully all clarity and polish fixes. Any large mechanic fixes only done if the chapter is broken for multiple users.
- **2–4 Nov.** Write up what we found and what we changed and fixed.

This timeline and tasks are provided in our group Linear (project management software), and the Gantt chart below reflects the timeline and key milestones, synced to our Linear.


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

Each of us owns one part of this plan, everyone sits in on at least one think-aloud session ( facilitating and taking notes), and everyone reads the whole plan before we submit. That last bit matters because the IOA asks each of us individually to explain the plan, not just our own section.


| Person | Before the sessions                                                                                                           | During                                     | After                                                                         |
| ------ | ----------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------ | ----------------------------------------------------------------------------- |
| Skanda | Techniques, the timeline, and this table. Combines everyone's sections together in `REPORT.md` (handles merges and conflicts) | Facilitates and takes notes at least once. | Merges the issue list. Fixes Episode 4, and any shared audio issues.          |
| Ishan  | Goals, and the tasks we ask people to do.                                                                                     | Same.                                      | Fixes Episode 1 and `StartScene` /shared asset issues..                       |
| Shweth | Who we recruit and how. Books the five think-aloud slots.                                                                     | Same.                                      | Fixes Episode 2, and any shared UI issues.                                    |
| Sean   | What we record, the questionnaire itself, and how we analyse it.                                                              | Same.                                      | First pass on the notes and scores. Fixes Episode 3, and any cutscene issues. |


## Evaluation Report

TODO - see specification for details

## Shaders and Special Effects

TODO - see specification for details

## Summary of Contributions

TODO - see specification for details

## References and External Resources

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
| Ep4 front door                                            | doorOpen_1                                                                | Kenney, RPG Audio        | CC0     | [kenney.nl](https://kenney.nl/assets/rpg-audio)                                |
| Ep4 gate shuts                                            | doorClose_1                                                               | Kenney, RPG Audio        | CC0     | [kenney.nl](https://kenney.nl/assets/rpg-audio)                                |
| Ep4 porch ambience                                        | crickets_1                                                                | Wolfgang_                | CC0     | [OpenGameArt](https://opengameart.org/content/crickets-ambient-noise-loopable) |


