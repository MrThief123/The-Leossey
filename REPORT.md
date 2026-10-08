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

**Who we are looking for**

We're recruiting the audience from our GDD: students aged roughly 18–25 who play short indie and narrative games, and who like stories and puzzles. Knowing the Odyssey or being interested in AI is a bonus, not a requirement. The game needs to work for someone who brings neither.

**Ten participants, in two groups of five**

Five people do the think aloud and five do the questionnaire. Nobody does both.

We split them on purpose. We're testing whether a first-time player can work the game out from what it shows them. Once someone has played, they aren't a first-time player anymore, so putting the same person through both would ruin what the think aloud is for, and it would make the questionnaire results look better than they really are.

Keeping the groups separate also means the two sets of data are independent. The questionnaire group plays without us watching, so we can compare the two and see how much the think-aloud instruction changed the way people played.

**Who we don't include**

- Team members. We already know where everything is.
- Anyone who has played a build, read the GDD, or seen the gameplay video.

We don't rule anyone out based on gaming experience. We want a mix of people who play a lot and people who play now and then. The GDD assumes some familiarity with short indie games, but the game still has to be learnable without it.

**A bias we know about**

A lot of the people we can reach are other computing students, since they're the easiest for us to find on campus. They use interfaces differently to a general player. They're more willing to try random controls, and more forgiving of rough edges. To stop this affecting the results, no more than half of each group will be computing students, and the rest come from non-computing friends, housemates and uni club chats. We also note who is a computing student, so we can check later whether their feedback is different to everyone else's.

**What participants need**

A laptop with a current browser that runs the WebGL build, and a keyboard, since the game is keyboard only. For the think-aloud sessions we check the build loads on their machine before we start, so setup problems don't eat into play time or get written down as gameplay issues.

**Consent and recording**

We capture the think-aloud sessions as written notes plus an audio recording. The lecture says audio suits think aloud best, and it means we can quote people properly in the Evaluation Report instead of paraphrasing them.

Before each session we tell the participant that we're recording and transcribing the audio, what we'll use it for, and that they can stop at any time or ask us to turn the recording off. We ask for consent and don't start until we have it. Recordings and transcripts are only used for this subject, and we delete them after the final submission. Questionnaire responses don't have names on them.

### Recruitment

**Where we find people**

| Channel | Who it reaches | Why we use it |
| ------- | -------------- | ------------- |
| Friends and housemates | Mixed degrees, 18–25 | Quickest to book, and most likely to actually turn up |
| COMP30019 and other computing students | Student players on campus | Easy to reach in person, but capped at half of each group for the reason above |
| Uni club group chats | Non-computing students who still fit the GDD audience | Widest reach outside our own degree, and the people with no reason to go easy on us |

**Qualifying criteria**

Before we book anyone, we check in a short message that they:

1. are a student, roughly 18–25;
2. play games at least sometimes, including some short indie or narrative games;
3. haven't played *The Leossey*, read our GDD, or seen our gameplay video;
4. aren't on the team; and
5. for think aloud only, can do a 30-minute in-person session during the testing window.

**How we run the two groups**

- **Think aloud (5 people, in person).** We book each session as its own slot. We use a library or study room when we can get one, since it's quiet enough for a clean recording. If we can't, we run the session on the participant's own laptop somewhere quiet. Using different machines means WebGL performance will vary, so we write down the device and browser in the notes, and treat any stutter as a problem with that session rather than with the game.
- **Questionnaire (5 people, remote).** We send the deployed Gradescope WebGL link along with the form, so everyone plays the same build as the think-aloud group. People do these in their own time with a return-by date, and we chase once if we haven't heard back within three days.

**Timing and drop-outs**

Recruiting runs 5–12 Oct and the sessions run 13–19 Oct, matching the timeline above. Friday 16 Oct stays clear for the gameplay video deadline.

People drop out or don't show up, so we confirm 13–14 people rather than exactly 10, and send a reminder the day before each booked session. If the think-aloud group is still short, we move a confirmed questionnaire participant across. We don't do it the other way round, since the in-person sessions are harder to re-book and give us better data.

**Owner**

Shwethan books the five think-aloud slots, gets consent from each participant, sends the questionnaire link to the other five, and chases up responses. This is set out in [Responsibilities](#responsibilities).

### Data collection and analysis

We collect numbers (times, restarts, ratings) to check against the targets above, and what people say and write to explain those numbers. Each person gets a code: **T1–T5** for think aloud, **Q1–Q5** for the questionnaire.

#### What we record

| Data | Group | How | Tool | Goals |
| ---- | ----- | --- | ---- | ----- |
| Time on each episode and the full game | Think aloud | Facilitator notes the time each episode loads | Shared log sheet (Google Sheets) | G3 |
| Episode restarts, casino game resets, hints, and moments stuck for 2+ minutes | Think aloud | One row per event | Same shared log sheet | G1, G2, G3 |
| What the player says and does at each logged moment | Think aloud | Short notes, key quotes word for word | Same log sheet, plus screen and audio | G1, G2, G4, G6, G7 |
| Bugs, glitches, frame drops | Both | Facilitator notes, or the bug question on the form | Same log sheet, survey on Google Forms | G5 |
| Ratings, the mechanic checklist, and written answers | Questionnaire | Filled in straight after playing | Same survey on Google Forms | G1–G7 |

Each log row is: time, episode, event type, note. Types are `episode restart`, `game reset`, `hint`, `stuck`, `bug` and `quote`. A house row also gets the wave (1, 2 or 3). A casino row also gets the game (shell, blackjack or slots). A `game reset` is the fog taking that one game, which the GDD keeps separate from an episode restart. Same columns every session, so all four of us count them the same way.

Notes miss things when a lot is happening, so with consent we also record the think-aloud screen and audio in OBS. The questionnaire group plays alone and is not recorded. We only use a recording to check a time or a quote. It stays in the team, and we delete it once the report is submitted.

#### The questionnaire

Questions ask one thing at a time. We say "the camera", not "the Cyclops". Most answers are closed so five people can be lined up; the open ones are for the why.

| # | Question | Answer format | Goal |
| - | -------- | ------------- | ---- |
| 1 | What is your age range? | 18–21 / 22–25 / 26+ | Background |
| 2 | How often do you play video games? | Daily / Weekly / Monthly / Rarely | Background |
| 3 | How well do you know the story of the Odyssey? | Not at all / A little / Well | Background |
| 4 | For each episode: how clear was what you had to do? | 1 (not clear) to 5 (very clear) | G1 |
| 5 | For each episode: how difficult was it? | 1 (far too easy), 3 (about right), 5 (far too hard) | G3 |
| 6 | For each episode: roughly how many times did you restart? On the casino row: how many times did a game reset? | 0 / 1–2 / 3–5 / 6+ | G3 |
| 7 | How easy were the controls to learn? | 1 to 5 | G1 |
| 8 | When you failed, did you know why? | Never / Rarely / Sometimes / Usually / Always | G2 |
| 9 | How easy were the menus to use? | 1 to 5 | G6 |
| 10 | How clear were the on-screen prompts (the objective, and the Interact prompt)? | 1 (not clear) to 5 (very clear) | G6 |
| 11 | Roughly how long did your playthrough take? | Under 10 / 10–15 / 15–20 / 20+ min | G3 |
| 12 | Did anything break, glitch or run slowly? If so, where? | Yes / No, then where | G5 |
| 13 | Which of these did you work out on your own? Tick any that apply. | Throw the spear at the camera / Hold Interact to open the train doors / Play the casino games in order / Punch the drones once they were in range | G1 |
| 14 | In a sentence or two, what was the story about? | Open | G4 |
| 15 | Did the game remind you of any other story? If so, which? | Open | G4 |
| 16 | How satisfying was the ending? | 1 (not at all) to 5 (very) | G7 |
| 17 | What was the most frustrating moment, and is there anything else you want to tell us? | Open | All |

Questions 4–6 are one grid. The rows are Office, Train, Casino and House. Opening cards and the walk to the train are short, so they stay in the think-aloud notes. Questions 14 and 15 check whether the story and the Odyssey link came across, without telling players what to look for. Asking "did you understand the story?" would mostly get a polite yes.

#### How we analyse it

1. **Check the targets.** For each episode we take the median and longest think-aloud time, plus the restart counts, and check them against the acceptable times, the expected restarts and the pass conditions above. Median, not mean: with five people, one bad run skews an average. Episode restarts are checked against the table (office 2, train 4, house 2). Casino game resets are counted per game, against about 2 each. House restarts are split by wave, so wave 3 is visible on its own. Someone who misses a time but was never stuck and never needed a hint is the cost of thinking aloud. We look at the questionnaire brackets (questions 6 and 11) before calling that a design problem.
2. **Summarise the ratings.** For each rated question we report the median and range. With five people, we don't run statistics. An episode is flagged if its clarity median is 3 or lower, or its difficulty median is 2 or lower (too easy) or 4 or higher (too hard). Question 10 uses the same clarity rule. The ending (question 16) is flagged if its median is 3 or lower. On the checklist (question 13), a mechanic is flagged if fewer than 4 of 5 people ticked it. The build under test shows the reunion as a text card; the cinematic in the GDD comes later. A low ending score is about that card. What we can still act on now is whether players say the story landed.
3. **Score the story.** Each answer to question 14 is checked against three beats: AI took Leo's job, the company is hunting him, and he is heading home to Pen. The target is at least 4 of 5 players naming two or more beats. For question 15 we count mentions of the Odyssey, next to question 3, since someone who doesn't know it can't be expected to spot it. Of the people who know it a little or well, we want at least half to mention it. Question 1 is the audience check. The GDD is aimed at students 18–25, so if a 26+ answer disagrees with that group, we follow the students. Question 2 is context only. Five people is too few to split by how often they play.
4. **Group the comments.** Every note, quote and open answer gets an episode and a goal, then joins others describing the same problem (for example, "didn't know to hold Interact at the doors"). We count how many of the ten people hit it. The checklist, the prompts and the ending line up with things the facilitator is already logging, so those can back each other up. Anything the form doesn't ask still counts when two or more think-aloud players hit it. A problem only one person had is checked against the recording first. Talking can change how someone plays.
5. **Rank and fix.** Severity decides the fix:

| Severity | Meaning | Fix rule |
| -------- | ------- | -------- |
| **Blocker** | Needed a hint, stuck for 2+ minutes, or a bug that stops play | Always fix that moment: a prompt, feedback, or the bug |
| **Major** | Repeated restarts, or an episode past its acceptable time | Fix if 2+ people hit it |
| **Minor** | Brief confusion they solved alone, or cosmetic | Fix if time allows |

Sorted by severity, then by how many people hit it. Each issue becomes a Linear ticket for that episode's owner. A mechanic (the throw, the door hold, the game order, the punch, the size of wave 3) only changes if it blocked two or more people. One person's blocker is a clearer prompt or a tuning change.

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


### Use of AI tools

Every use of an AI tool in this report is listed below, as the specification's Academic Honesty section requires. The evaluation goals, techniques, tasks, questionnaire, targets, analysis method, timeline and responsibilities are the team's own decisions. AI was used only to improve the clarity and structure of text the team had already written. It was not used to conduct the evaluation, analyse results, or produce any participant data.

| Where | Tool | Exactly how it was used |
| ----- | ---- | ----------------------- |
| Evaluation Plan (all subsections) | Claude (Cursor) | After the team wrote each section, we asked the tool to suggest clearer wording, fix grammar, and reorganise existing content into tables and lists. It did not add, remove or change any goal, technique, task, question, target or analysis rule. The team reviewed every suggestion and accepted or rewrote it. |