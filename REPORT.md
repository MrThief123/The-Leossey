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

- This technique was chosen as it best aligned with our game. Each episode is unique, with different ways to fail and different gameplay mechanics.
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

**Methodology**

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

**Who we are looking for**

We are recruiting to the audience named in the GDD: student players aged roughly **18–25 who play short indie and narrative games**, and who enjoy stories and puzzles. Familiarity with the Odyssey or an interest in AI is a bonus rather than a requirement, since the game has to stand up for a player who brings neither.

**Ten participants, in two separate groups of five**

- Five for think aloud, five for the questionnaire, with **nobody doing both**.
- This is deliberate rather than a scheduling accident. What we are testing is whether a *first-time* player can work the game out from the context it gives them. Someone who has already played once is no longer a first-time player, so running the same person through both techniques would destroy the thing the think aloud is for, and would quietly flatter the questionnaire results as well.
- It also keeps the two data sets independent: the questionnaire group plays unobserved, so it acts as a check on how much the think-aloud instruction changed the way people played.

**Who we exclude**

- **Team members.** We know where everything is and cannot un-know it.
- **Anyone who has already played a build, read the GDD, or seen the gameplay video.** Again, no longer a first-time player.
- No exclusion on gaming experience. We want a spread from people who play a lot to people who play occasionally, because the GDD assumes some familiarity with short indie games but the game still has to be learnable without it.

**A bias we are aware of**

Part of our reach is other computing students, who are the easiest people for us to find on campus. They read interfaces differently from a general player — they are more willing to experiment with controls and more forgiving of rough edges. To stop that skewing the results we are **capping computing students at roughly half of each group** and filling the rest from non-computing friends, housemates and university club channels. Where a participant is a computing student we note it, so we can check during analysis whether their feedback diverges from the rest.

**Practical requirements**

Participants need a laptop with a current browser that runs the WebGL build, and a keyboard, since the game is keyboard-only. For the think-aloud sessions we confirm the build loads on their machine before the session proper begins, so that setup problems do not eat into the play time or get recorded as gameplay issues.

**Consent and recording**

Think-aloud sessions are captured as written notes **plus an audio recording**, which the lecture notes is the capture method best suited to think aloud, and which lets us quote participants accurately in the Evaluation Report rather than relying on paraphrase. Before each session we tell the participant that the audio is recorded and transcribed, what it will be used for, and that they can stop at any point or ask us to stop recording. We take their consent explicitly and do not begin until we have it. Recordings and transcripts are used only for this subject and are deleted after the final submission. Questionnaire responses are collected without names.

### Recruitment

**Where we find people**

| Channel | Who it reaches | Why we use it |
| ------- | -------------- | ------------- |
| Friends and housemates | Mixed disciplines, 18–25 | Fastest to book and most likely to show up to a scheduled slot |
| COMP30019 and other computing students | Student players on campus | Easy to reach in person, but capped at about half of each group for the bias reason above |
| University club group chats | Non-computing students who still fit the GDD audience | Broadest reach outside our own degree, and the group with the least reason to be polite about the game |

**Qualifying criteria**

Before booking anyone we check, in a short message, that they:

1. are a student, roughly 18–25;
2. play games at least occasionally, with some exposure to short indie or narrative games;
3. have not played *The Leossey*, read our GDD, or seen our gameplay video;
4. are not on the team; and
5. for think aloud only, can commit to a single **30-minute in-person slot** in the testing window.

**How the two groups are run**

- **Think aloud (5 people, in person).** Sessions are booked in advance as individual slots. We use a bookable library or study room where we can get one, because it is quiet enough for a clean audio recording; otherwise we run the session on the participant's own laptop somewhere quiet. Running across different machines means WebGL performance will vary, so we record the device and browser in the session notes and treat any stutter as a property of that session rather than as a design issue.
- **Questionnaire (5 people, remote).** We send the deployed Gradescope WebGL link together with the form, so everyone plays the same build as the think-aloud group. These are asynchronous with a stated return-by date, and are chased once if they have not come back within three days.

**Timing, and allowing for drop-out**

Recruiting runs **5–12 Oct** and sessions **13–19 Oct**, per the timeline above, with Friday 16 Oct kept clear for the gameplay video deadline.

No-shows and silent drop-outs are normal, so we confirm **13–14 people** rather than exactly 10, and send a reminder the day before each booked slot. If the think-aloud group still falls short, the fallback is to move a confirmed questionnaire participant into a think-aloud slot — never the reverse, since the in-person sessions are the harder ones to re-book and the richer source of data.

**Owner**

Shwethan books the five think-aloud slots, collects consent from each participant, sends the questionnaire link to the other five, and chases responses, as set out in [Responsibilities](#responsibilities).

### Data collection and analysis

TODO — Sean.

### Timeline

The Evaluation plan and Game demo are due on the 9th of October, and the final deliverable is due on the 4th of November. This gives us three and a half weeks to recruit, test, analyse, and improve the game based on evaluation, as well as making the gameplay video. We will run testing after the build is submitted on Gradescope so we have a deployed link to share, with a stable build, and all testers play the same consistent version.

- **Fri 9 Oct.** Demo and this plan submitted. The interactive orals in weeks 11–12 only need the plan completed.
- **5–12 Oct.** Recruiting. Schedule five people for an in-person think aloud and send out surveys to five others for the questionnaire method. Starts sooner for more time to recruit.
- **13–19 Oct.** Run the sessions. We're leaving Friday 16 Oct clear because the gameplay video is due that night and the team needs to be finalizing editing it.
- **20–22 Oct.** Turn the notes and scores into a clear issue list, roughly ranked by how many people hit it and how severe each issue is evaluated to be.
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

Each of us owns one part of this plan, everyone runs at least one of the five think-aloud sessions (facilitating and taking notes), and everyone reads the whole plan before we submit. This ensures all team members know the plan and evaluation in depth, which also helps us for the IOA . Each task below is a ticket on our Linear, assigned to its owner, and we will sync progress at our Friday standups.


| Person | Before the sessions | After |
| ------ | ------------------- | ----- |
| Skanda | Techniques, the timeline, and this table. Combines everyone's sections together in `REPORT.md` (handles merges and conflicts). | Fixes Episode 4, and any shared audio issues. |
| Ishan | Goals, and the tasks we ask people to do. | Builds the issue list with Sean. Fixes Episode 1 and `StartScene`/shared asset issues. |
| Shweth | Who we recruit and how. Books the five think-aloud slots, collects permission from each participant, and sends out the questionnaire link to the other five as well as chasing up, or answering qs. | Fixes Episode 2, and any shared UI issues. |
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


