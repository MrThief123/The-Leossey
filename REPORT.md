# Project 2 Report

The Game Design Document (GDD) for *The Leossey* is maintained in `[README.md](README.md)`.

## Table of Contents

- [Evaluation Plan](#evaluation-plan)
- [Evaluation Report](#evaluation-report)
- [Shaders and Special Effects](#shaders-and-special-effects)
- [Summary of Contributions](#summary-of-contributions)
- [References and External Resources](#references-and-external-resources)

## Evaluation Plan

### Evaluation techniques

We use one method of each type required in the lecture, with different participants:

- **Think Aloud (T1–T5, observational):** participants verbalise their thoughts while playing. This reveals where a first-time player hesitates and what they expected at that moment.
- **GUESS-18 (Q1–Q5, querying):** participants play silently, then complete the validated 18-item game-satisfaction scale and a short diagnostic supplement.

All ten participants play the same WebGL build from title screen to ending without the skip menu. Results remain separate (`n/5` for each method); the silent group is complementary evidence, not a control.

#### Think Aloud

The lecture describes think aloud as simple and insightful, but subjective, potentially awkward and reactive. It suits *The Leossey* because each episode introduces a different mechanic that players must infer from context. We need to see the exact point at which discovery of the spear throw, held Interact, casino order or punch breaks down.

Our protocol follows the University of Melbourne guidance (Evans, 2022):

1. Obtain consent, check the build, read the script below and run a 1–2 minute unrelated verbalisation practice.
2. Record screen and audio. The facilitator remains quiet, logs brief timestamps and does not coach or ask why.
3. If the participant falls silent, show a **KEEP TALKING** card; if needed, say only "Please keep talking."
4. After play, use a three-minute debrief to clarify logged incidents. Retrospective comments remain separate from statements made during play.

> "Play this short game from the title screen to the ending. Please say what you notice, expect, or find confusing as those thoughts occur. You do not need to explain them. There is no right or wrong way to play; we are testing the game, not you. I will stay quiet and save questions until the end."

**Alternatives:** Cooperative evaluation is more relaxed, but facilitator help could hide the breakdowns we need to observe. A full post-task walkthrough avoids interrupting play but risks forgotten or post-hoc explanations. We therefore use concurrent think aloud, followed only by a short incident-specific debrief.

#### Silent play and GUESS-18

The lecture notes that questionnaires are easy to administer and compare but provide little depth, and that standard scales may be combined with custom questions. GUESS-18 is a validated 3–5 minute measure of nine aspects of game satisfaction: Usability/Playability, Narratives, Play Engrossment, Enjoyment, Creative Freedom, Audio Aesthetics, Personal Gratification, Social Connectivity and Visual Aesthetics (Keebler et al., 2020).

Q1–Q5 complete all 18 statements immediately after playing, before a separately labelled diagnostic supplement. Each item uses the official anchors: 1 Strongly Disagree, 2 Disagree, 3 Somewhat Disagree, 4 Neutral, 5 Somewhat Agree, 6 Agree and 7 Strongly Agree, with N/A where the official form permits it. We retain every statement, including Social Connectivity for this single-player game. The supplement identifies specific mechanics or episodes behind the broad scores; it is never included in GUESS-18 scoring.

With five respondents, results are descriptive. We do not claim norms, reliability, statistical significance or generalisability.

### Goals and tasks

#### Evaluation goals

We ask whether a first-time player can learn *The Leossey* from the game itself and whether the result matches the GDD.


| #   | Goal                                                     | Evidence                                                                                                                   |
| --- | -------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------- |
| G1  | Learn controls and episode objectives without help       | Think-aloud discovery incidents; supplement mechanic checklist; GUESS-18 gives only global perceived Usability/Playability |
| G2  | Understand failures and what to change on retry          | Think-aloud reactions after failure; supplement                                                                            |
| G3  | Fair difficulty and pacing                               | T-group times/restarts; Q-group difficulty/pacing and estimated time                                                       |
| G4  | Understand the story, Odyssey link and intended mood     | Think-aloud comments; supplement story recall; GUESS-18 Narratives measures global narrative satisfaction                  |
| G5  | Stable WebGL build                                       | Load failures, observed bugs and supplement reports                                                                        |
| G6  | Navigate menus and understand objective/Interact prompts | Think-aloud incidents and supplement; GUESS-18 gives global interface ease                                                 |
| G7  | Clear and satisfying reunion ending                      | Ending reaction/debrief and supplement; GUESS-18 Narratives/Enjoyment provide broader context                              |


The facilitator uses this episode checklist rather than a second, overlapping goals list:


| Segment      | Key observations                                                                                |
| ------------ | ----------------------------------------------------------------------------------------------- |
| Opening/menu | Start and pause navigation; prompt clarity; story-card reading and story understanding          |
| Office       | First spear piece; all pieces found; camera cone noticed; catches; throw discovery; darkness    |
| Transit      | Direction confusion or dead time                                                                |
| Train        | Held Interact discovery; passenger pattern; grabs/restarts; timer expiry; billboard reaction    |
| Casino       | Game order; hint-bar comprehension; time and mistakes per game; slot pattern; fog understanding |
| House        | Time to first punch; in-range discovery; cover use; restarts by wave                            |
| Ending       | Story clarity, reaction to Pen and sense of closure                                             |


The remaining GUESS-18 subscales describe experience quality; they are not additional pass/fail goals.

#### Measurable targets (timing and completion)

For T1–T5, the facilitator checks episode times and restarts against these internal design benchmarks. Q-group time is self-reported and analysed separately. Think aloud may slow play, so crossing a benchmark triggers investigation rather than automatically proving a defect.


| Segment        | Design target | Acceptable time | Expected restarts               |
| -------------- | ------------- | --------------- | ------------------------------- |
| Opening cards  | ~20 sec       | ~30 sec         | n/a                             |
| 1 - Office     | ~3 min        | ~4.5 min        | 2                               |
| Transit        | ~10 sec       | ~15 sec         | n/a                             |
| 2 - Train      | ~2 min        | ~3 min          | 4                               |
| 3 - Casino     | ~2.5 min      | ~3.75 min       | 2 mistakes-resets per mini game |
| 4 - House      | ~2 min        | ~3 min          | 2                               |
| **Whole game** | **~10 min**   | **~15 min**     | n/a                             |


**Design benchmarks**

- At least 4/5 T participants complete each episode within its acceptable time and finish the game in one sitting.
- Median T-group full-run time is at most 15 minutes; report every result and the full range.
- More than twice an episode target is a Major issue; two minutes without progress is a Blocker.
- Expected restarts define "repeated": more than 2 Office/House restarts, 4 Train restarts, or 2 resets per Casino game.



#### Tasks for participants

Both groups **play *The Leossey* from title screen to ending in one sitting**, with no gameplay or solution instructions. The T group also receives the think-aloud script. The Q group receives:

> "You are playing a short game about a man trying to get home. Play it from start to finish. There is no right or wrong way to play, and we are testing the game, not you."

**Hint policy**

The KEEP TALKING cue is a verbalisation reminder, not gameplay help. After two minutes without progress, the facilitator records a blocker and gives the smallest standard hint: read the objective; use the spear on the camera; hold Interact at the train door; follow the displayed Casino order; or press Interact near a drone. The exact hint and time are logged. All later measures that the hint could plausibly influence are marked **assisted/exposed** and are not treated as independent discovery.

**Session structure (think aloud, about 19–25 minutes)**

Consent/setup 3 min; script 2 min; practice 1–2 min; play 10–15 min; debrief 3 min. Q1–Q5 instead play alone, then complete GUESS-18 before the supplement.

### Participants

**Who we are looking for**

We're recruiting the audience from our GDD: students aged roughly 18–25 who play short indie and narrative games, and who like stories and puzzles. Knowing the Odyssey or being interested in AI is a bonus, not a requirement. The game needs to work for someone who brings neither.

**Ten participants, in two groups of five**

Five people do the think aloud and five do the questionnaire. Nobody does both.

We split them on purpose. We're testing whether a first-time player can work the game out from what it shows them. Once someone has played, they aren't a first-time player anymore, so putting the same person through both would ruin what the think aloud is for, and it would make the questionnaire results look better than they really are.

Keeping the groups separate also means the two sets of data are independent. The questionnaire group plays without us watching, so we can compare the two and see how much the think-aloud instruction changed the way people played.

We record age range, gaming frequency and relevant puzzle/narrative-game experience for all ten participants, then alternate eligible recruits between the T and Q groups to reduce allocation bias.

**Who we don't include**

- Team members. We already know where everything is.
- Anyone who has played a build, read the GDD, or seen the gameplay video.

We don't rule anyone out based on gaming experience. We want a mix of people who play a lot and people who play now and then. The GDD assumes some familiarity with short indie games, but the game still has to be learnable without it.

**A bias we know about**

A lot of the people we can reach are other computing students, since they're the easiest for us to find on campus. They use interfaces differently to a general player. They're more willing to try random controls, and more forgiving of rough edges. To stop this affecting the results, no more than half of each group will be computing students, and the rest come from non-computing friends, housemates and uni club chats. We also note who is a computing student, so we can check later whether their feedback is different to everyone else's. This remains a small convenience sample.

**What participants need**

A laptop with a current browser that runs the WebGL build, and a keyboard, since the game is keyboard only. For the think-aloud sessions we check the build loads on their machine before we start, so setup problems don't eat into play time or get written down as gameplay issues.

**Consent and recording**

We capture the think-aloud sessions as written notes plus screen and audio recordings. The lecture says audio suits think aloud best, and it means we can quote people properly in the Evaluation Report instead of paraphrasing them. We record only screen behaviour available in that mode, not unrecorded body language. Questionnaire participants play alone and are not recorded.

Before each session we explain the purpose, voluntary participation, pseudonymisation, recording, withdrawal and data retention. We tell the participant that we're recording and transcribing the session, what we'll use it for, and that they can stop at any time or ask us to turn the recording off. We ask for consent and don't start until we have it. Recordings and transcripts are only used for this subject, and we delete them after final marking. Questionnaire responses don't have names on them.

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

Data is stored in the team's restricted Google Drive. A separate code key lets us locate data for withdrawal and is deleted when analysis begins. Recordings, Forms and Sheets are deleted after final marking; participants may request withdrawal before analysis begins. T participants use a clean browser window to avoid recording personal content.

Everyone receives the same deployed build. A load failure is recorded separately as a G5 device/browser incident before a replacement is recruited to preserve five completed sessions.

### Data collection and analysis

Participant codes keep the datasets anonymous and separate. We report T and Q findings as separate `n/5` counts.


| Group | Data and tools                                                                                                                                                                          |
| ----- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| T1–T5 | OBS screen/audio; Google Sheet timestamps, episode/full-run time, restarts, Casino resets, reminders, hints, two-minute stalls, bugs, relevant speech/actions and debrief clarification |
| Q1–Q5 | Google Forms GUESS-18 responses, N/A entries and supplementary answers                                                                                                                  |


Think-aloud rows contain participant, time, episode, event, observation/quote, assisted status and retrospective clarification. The facilitator takes sparse live notes, then reviews and transcribes each logged incident from the recording. Casino resets remain distinct from episode restarts; House restarts include the wave.

#### GUESS-18

Only Q1–Q5 complete this scale, immediately after they finish the game and before any other question. The wording below is Appendix B of Keebler et al. (2020), unchanged. The form introduces it with: "Based on your experience playing this game, please rate the following statements on a scale from Strongly Disagree to Strongly Agree. Select N/A if a statement does not apply."


| Subscale               | Statements                                                                                                                                           |
| ---------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------- |
| Usability/Playability  | I find the controls of the game to be straightforward. / I find the game's interface to be easy to navigate.                                         |
| Narratives             | I am captivated by the game's story from the beginning. / I enjoy the fantasy or story provided by the game.                                         |
| Play Engrossment       | I feel detached from the outside world while playing the game. / I do not care to check events that are happening in the real world during the game. |
| Enjoyment              | I think the game is fun. / I feel bored while playing the game. *(reverse coded)*                                                                    |
| Creative Freedom       | I feel the game allows me to be imaginative. / I feel creative while playing the game.                                                               |
| Audio Aesthetics       | I enjoy the sound effects in the game. / I feel the game's audio (e.g., sound effects, music) enhances my gaming experience.                         |
| Personal Gratification | I am very focused on my own performance while playing the game. / I want to do as well as possible during the game.                                  |
| Social Connectivity    | I find the game supports social interaction (e.g., chat) between players. / I like to play this game with other players.                             |
| Visual Aesthetics      | I enjoy the game's graphics. / I think the game is visually appealing.                                                                               |




#### Supplementary diagnostic questions

These appear after GUESS-18 and are never included in its score. We use plain game terms and do not name the Odyssey in the recall prompt.


| #   | Question                                                                                                            | Answer format                                                                                                                                                        | Goal           |
| --- | ------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------- |
| S1  | What is your age range?                                                                                             | 18–21 / 22–25 / 26+                                                                                                                                                  | Audience check |
| S2  | How often do you play video games?                                                                                  | Daily / Weekly / Monthly / Rarely                                                                                                                                    | Audience check |
| S3  | How well do you know the story of the Odyssey?                                                                      | Not at all / A little / Well                                                                                                                                         | Context for S8 |
| S4  | Which of these did you work out without help? Tick any that apply. What, if anything, stayed unclear?               | Throw the spear at the camera / Hold Interact to open the train doors / Play the casino games in order / Punch the drones once they were in range; then an open line | G1             |
| S5  | When you failed, was the cause clear, and was it clear what to try next? Describe any failure that was not.         | Open                                                                                                                                                                 | G2             |
| S6  | For Office, Train, Casino and House: how difficult was it, and how did the length feel?                             | Difficulty: too easy / about right / too hard. Pacing: too short / about right / too long                                                                            | G3             |
| S7  | Roughly how long did the whole game take? This is your estimate, not a timed result.                                | Under 10 / 10–15 / 15–20 / 20+ min                                                                                                                                   | G3             |
| S8  | In one or two sentences, what was the story about? Did it remind you of any other story? If so, which?              | Open                                                                                                                                                                 | G4             |
| S9  | Did anything break, glitch, lag, or behave unexpectedly? If yes, where and what happened?                           | Yes / No, then where                                                                                                                                                 | G5             |
| S10 | Did you have trouble starting, pausing, resuming, or understanding the objective or Interact prompt? If yes, where? | Yes / No, then where                                                                                                                                                 | G6             |
| S11 | How did the ending feel, and why? Was anything unclear, abrupt, or unsatisfying?                                    | Open                                                                                                                                                                 | G7             |




#### How we analyse it

1. **Think aloud:** code each incident by episode, goal, type, severity and assisted/exposed status. The facilitator and Sean reconcile their coding. Report participant-level times/restarts, median and full range against the design benchmarks. Debrief comments remain retrospective.
2. **GUESS-18:** reverse-score boredom as `8 − response`; average each subscale's two items. If either is N/A/missing, leave that subscale unscored. Sum all nine subscales to 9–63 only when all are scorable. Report individual scores, median, range and denominator—no pass mark, norms, reliability or inferential tests.
3. **Supplement:** report closed responses as `n/5` and group open answers by concrete issue. Check story recall for three beats: job lost to AI, company pursuit and journey home to Pen. Odyssey recognition is interpreted alongside prior familiarity.
4. **Triangulation:** describe matching T and Q findings together but never pool them. For example, `3/5 T` observed and, separately, `2/5 Q` self-reported.
5. **Prioritisation:** investigate every blocker. Fix technical blockers; make design changes when corroborated by at least two participants or when one severe incident clearly prevents progress.


| Severity    | Meaning                                                      | Fix rule                                                             |
| ----------- | ------------------------------------------------------------ | -------------------------------------------------------------------- |
| **Blocker** | Hint/two-minute stall, load failure or progress-stopping bug | Investigate always; fix if reproducible or clearly progress-stopping |
| **Major**   | Repeated restarts or episode beyond acceptable time          | Fix when corroborated by 2+ participants                             |
| **Minor**   | Brief self-resolved confusion or cosmetic issue              | Fix if time allows                                                   |


Issues become Linear tickets sorted by severity, then frequency.

### Timeline

Testing starts from the submitted, stable WebGL build so every participant receives the same version. The three-and-a-half-week window leaves time to prepare, test, analyse and improve the game before the final report. Tasks are tracked in Linear and reviewed at Friday stand-ups.

- **5–12 Oct:** recruit ten eligible participants; prepare consent, script, cue card, event log and GUESS-18 form; calibrate facilitators so reminders and hints stay consistent.
- **9 Oct:** submit evaluation plan and demo.
- **13–19 Oct:** run sessions and review each T recording. Keep 16 Oct clear for the gameplay video.
- **Weeks 11–12:** prepare each member to explain the demo, participant walkthrough, method rationale and progress in the IOA.
- **20–22 Oct:** verify and score GUESS-18, code T incidents, summarise supplementary answers and create the ranked issue list.
- **23 Oct–1 Nov:** episode owners implement supported clarity, tuning, bug and polish fixes; major mechanic changes require strong evidence.
- **2–4 Nov:** document participants, results, issues and resulting game changes; submit the final report on 4 Nov.

| Deliverable / activity | Owner | W10 (5–11 Oct) | W11 (12–18 Oct) | W12 (19–25 Oct) | SWOTVAC (26 Oct–1 Nov) | Exam W1 (2–4 Nov) |
| ---------------------- | ----- | -------------- | ---------------- | ---------------- | ---------------------- | ----------------- |
| Evaluation plan + demo **(9 Oct)** | All | ████ | | | | |
| Recruit and prepare materials | Shwethan / All | ███ | █ | | | |
| Think-aloud and silent-play sessions | All | | ████ | █ | | |
| Gameplay video **(16 Oct)** | All | | █ | | | |
| IOA preparation and delivery | Each member | | ██ | ██ | | |
| Review recordings and analyse data | Sean / Ishan | | ██ | ████ | | |
| Implement evaluation-supported fixes | Episode owners | | | ██ | ████ | |
| Evaluation report **(4 Nov)** | Skanda / All | | | | | ████ |

`████` indicates the primary period for that activity.



### Responsibilities

Everyone reads the plan, calibrates the protocol and runs at least one T session. We review progress at Friday stand-ups.


| Person | Before the sessions                                             | After                                                                            |
| ------ | --------------------------------------------------------------- | -------------------------------------------------------------------------------- |
| Skanda | Techniques, facilitator script, timeline and report integration | Keep T/Q reporting separate; fix Episode 4/shared audio                          |
| Ishan  | Goals, task and observation checklist                           | Build issue list with Sean; fix Episode 1/shared assets                          |
| Shwethan | Recruitment, allocation, consent and scheduling                 | Chase complete forms; fix Episode 2/shared UI                                    |
| Sean   | Log, GUESS-18 form, supplement and scoring                      | Review/code recordings, verify scores, build issue list; fix Episode 3/cutscenes |




## Evaluation Report

TODO - see specification for details

## Shaders and Special Effects

TODO - see specification for details

## Summary of Contributions

TODO - see specification for details

## References and External Resources



### Evaluation methods

Keebler, J. R., Shelstad, W. J., Smith, D. C., Chaparro, B. S., & Phan, M. H. (2020). Validation of the GUESS-18: A short version of the Game User Experience Satisfaction Scale (GUESS). *Journal of Usability Studies, 16*(1), 49–62. [https://doi.org/10.5555/3532747.3532752](https://doi.org/10.5555/3532747.3532752)

The 18 statements in this plan are reproduced unchanged from Appendix B of that paper, for this coursework report. Scoring follows the paper: reverse-code the boredom statement, average the two statements in a subscale, and sum the nine subscale means for a total from 9 to 63 when every subscale has a score.

Evans, V. (2022, August 23). *Using think-aloud methods for student usability testing*. The University of Melbourne, Teaching and Learning Innovation. [https://www.unimelb.edu.au/tli/news/articles/using-think-aloud-methods-for-student-usability-testing](https://www.unimelb.edu.au/tli/news/articles/using-think-aloud-methods-for-student-usability-testing)

The think-aloud script, the request to say thoughts as they occur, the KEEP TALKING reminder, the decision to stay quiet during play, and the debrief straight after the session follow this guidance. The two-minute hint rule is ours, and the plan says so.

RUX Research. (n.d.). *The Game User Experience Satisfaction Scale (GUESS)*. [https://www.ruxresearch.com/the-guess](https://www.ruxresearch.com/the-guess)

### Fonts


| Where                                        | Asset                                  | Author / pack | License                   | Source                                                                                                    |
| -------------------------------------------- | -------------------------------------- | ------------- | ------------------------- | --------------------------------------------------------------------------------------------------------- |
| Main Menu (`StartScene`), HUD and Pause Menu | Anton, used as `Anton SDF`             | Vernon Adams  | SIL Open Font License 1.1 | [Google Fonts](https://fonts.google.com/specimen/Anton); licence in `Assets/Fonts/Anton OFL.txt`          |
| Main Menu (`StartScene`), HUD and Pause Menu | Oswald Bold, used as `Oswald Bold SDF` | Vernon Adams  | SIL Open Font License 1.1 | [Google Fonts](https://fonts.google.com/specimen/Oswald); licence in `Assets/Fonts/Oswald-Bold - OFL.txt` |




### Models and animations

| Where                                                                                                                                                                                                     | Asset                                                                                                                                                                                                                                                                                 | Author / pack                                                             | License                                                                     | Source                                                                                                                                     |
| --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------- | --------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------ |
| Leo (all episodes)                                                                                                                                                                                        | Suit head, body and feet with the Worker legs, recoloured by the team to the concept sheet; Idle, Walk, Run, Death, Sword_Slash (spear throw), Punch_Right (drones) and the first two-thirds of Interact (forcing the train doors) animations                                         | Quaternius, Ultimate Modular Men Pack                                     | CC0                                                                         | [quaternius.com](https://quaternius.com/packs/ultimatemodularcharacters.html)                                                              |
| Ep1 spear (held, thrown and the four pickups)                                                                                                                                                             | Spear2H_Basic model and materials                                                                                                                                                                                                                                                     | Blink, FREE - RPG Weapons                                                 | Standard Unity Asset Store EULA                                             | [Unity Asset Store](https://assetstore.unity.com/packages/3d/props/weapons/free-rpg-weapons-199738)                                        |
| Ep2 train passengers                                                                                                                                                                                      | The same Quaternius Suit and Worker parts as Leo, cloned per passenger and recoloured into six shirt palettes by `Assets/Editor/TrainPassengerModels.cs`; Idle and Push (reaching for Leo) animations                                                                                 | Quaternius, Ultimate Modular Men Pack                                     | CC0                                                                         | [quaternius.com](https://quaternius.com/packs/ultimatemodularcharacters.html)                                                              |
| Ep1 office interior (desks, office chairs, shelves, drawers, kitchen module, vending machine, water dispenser, printer, PC, desk light, clock, coffee pot, book piles, sofa, conference table, trash can) | 29 prefabs and meshes from OfficeEssentialsPack                                                                                                                                                                                                                                       | nappin, Office Pack - Free                                                | Standard Unity Asset Store EULA                                             | [Unity Asset Store](https://assetstore.unity.com/packages/3d/props/interior/office-interior-essentials-258600)                             |
| Ep1 office shell and the reception, meeting, lounge and storage furniture prefabs                                                                                                                         | wall_small, wall_medium, wall_medium_door_frame, whiteboard_wall, small_whiteboard, counter_a_1, door_a, door_b, desk_1, desk_2, office_chair, modern_chair, stool_1, stool_2, bookshelf, shelf, file_cabinet_medium, small_trash_bin, coffee_table, rug_a, new_monitor, new_keyboard | VNB (Leo), Low Poly Office Set 1.1.0                                      | Free for commercial and non-commercial use; resale of the models prohibited | [vnbp.itch.io](https://vnbp.itch.io/)                                                                                                      |
| Ep1 train station at the end of the office level (cement platform, long track, abandoned carriage, benches, fencing, rusted metal walls, roof and entryway, vending machines, window frames)              | 15 prefabs from the modular set                                                                                                                                                                                                                                                       | little dog creations, pixel horror abandoned rural train station(Modular) | Standard Unity Asset Store EULA                                             | [Unity Asset Store](https://assetstore.unity.com/packages/3d/environments/urban/pixel-horror-abandoned-rural-train-station-modular-218424) |
| Ep1 flashlight prop                                                                                                                                                                                       | FlashLight model, materials and textures                                                                                                                                                                                                                                              | kuropen, Free-FlashLight                                                  | Standard Unity Asset Store EULA                                             | [Unity Asset Store](https://assetstore.unity.com/packages/3d/props/electronics/free-flashlight-293680)                                     |
| Ep1 and Ep4 street and street lights                                                                                                                                                                      | road-straight, light-curved                                                                                                                                                                                                                                                           | Kenney, City Kit (Roads) 2.1                                              | CC0                                                                         | [kenney.nl](https://kenney.nl/assets/city-kit-roads)                                                                                       |
| Ep1 and Ep4 background buildings; Ep4 fences and planters                                                                                                                                                 | building-type-a, -e, -h, -k, -o, fence, planter                                                                                                                                                                                                                                       | Kenney, City Kit (Suburban) 2.0                                           | CC0                                                                         | [kenney.nl](https://kenney.nl/assets/city-kit-suburban)                                                                                    |
| Ep4 car in the driveway                                                                                                                                                                                   | suv                                                                                                                                                                                                                                                                                   | Kenney, Car Kit 3.1                                                       | CC0                                                                         | [kenney.nl](https://kenney.nl/assets/car-kit)                                                                                              |
| Ep4 Pen (`Pen_Model`)                                                                                                                                                                                     | character-female-d                                                                                                                                                                                                                                                                    | Kenney, Mini Characters 1.0                                               | CC0                                                                         | [kenney.nl](https://kenney.nl/assets/mini-characters)                                                                                      |
| Ep4 yard crates                                                                                                                                                                                           | box, placed four times                                                                                                                                                                                                                                                                | Kenney, Survival Kit 2.0                                                  | CC0                                                                         | [kenney.nl](https://kenney.nl/assets/survival-kit)                                                                                         |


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


| Where                                                     | Clip                                                                                                                                                                                                      | Author / pack                    | License   | Source                                                                         |
| --------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------- | --------- | ------------------------------------------------------------------------------ |
| Leo's footsteps (all episodes)                            | footstep_concrete_000 to 004                                                                                                                                                                              | Kenney, Impact Sounds            | CC0       | [kenney.nl](https://kenney.nl/assets/impact-sounds)                            |
| Opening story cards knock (`Audio/Menu/OpeningKnock.mp3`) | Wooden Thud (Mono), arranged into a double knock by the team in AudioMass                                                                                                                                 | Breviceps                        | CC0       | [Freesound](https://freesound.org/people/Breviceps/sounds/449955/)             |
| Ep4 drone hum                                             | engineCircular_004                                                                                                                                                                                        | Kenney, Sci-fi Sounds            | CC0       | [kenney.nl](https://kenney.nl/assets/sci-fi-sounds)                            |
| Ep4 drone shatter                                         | explosionCrunch_000                                                                                                                                                                                       | Kenney, Sci-fi Sounds            | CC0       | [kenney.nl](https://kenney.nl/assets/sci-fi-sounds)                            |
| Ep4 wave arrives                                          | forceField_000                                                                                                                                                                                            | Kenney, Sci-fi Sounds            | CC0       | [kenney.nl](https://kenney.nl/assets/sci-fi-sounds)                            |
| Ep4 wave cleared                                          | confirmation_002                                                                                                                                                                                          | Kenney, Interface Sounds         | CC0       | [kenney.nl](https://kenney.nl/assets/interface-sounds)                         |
| Ep1 office doors and Ep4 front door                       | doorOpen_1                                                                                                                                                                                                | Kenney, RPG Audio                | CC0       | [kenney.nl](https://kenney.nl/assets/rpg-audio)                                |
| Ep1 office doors closing and Ep4 gate shuts               | doorClose_1                                                                                                                                                                                               | Kenney, RPG Audio                | CC0       | [kenney.nl](https://kenney.nl/assets/rpg-audio)                                |
| Ep1 night ambience and Ep4 porch ambience                 | crickets_1                                                                                                                                                                                                | Wolfgang_                        | CC0       | [OpenGameArt](https://opengameart.org/content/crickets-ambient-noise-loopable) |
| Ep1 spear piece pickup                                    | glass_002                                                                                                                                                                                                 | Kenney, Interface Sounds         | CC0       | [kenney.nl](https://kenney.nl/assets/interface-sounds)                         |
| Ep1 spear throw                                           | swish-9                                                                                                                                                                                                   | artisticdude, Swishes Sound Pack | CC0       | [OpenGameArt](https://opengameart.org/content/swishes-sound-pack)              |
| Ep1 camera destroyed                                      | machinedeath_hq (Machine Death Sound; mixes "Machine Shutting Down" by Cough-E, CC0, with sounds from Little Robot Sound Factory, [littlerobotsoundfactory.com](https://www.littlerobotsoundfactory.com)) | OptimusGnu                       | CC-BY 3.0 | [OpenGameArt](https://opengameart.org/content/machine-death-sound)             |
| Ep1 camera spots Leo                                      | alarm_0                                                                                                                                                                                                   | yd, Short alarm                  | CC0       | [OpenGameArt](https://opengameart.org/content/short-alarm)                     |
| Ep2 a passenger gets hold of Leo                          | `Audio/Ep2/grab.wav`                                                                                                                                                                                      | Made by the team                 | Original  | No external source; synthesised with a Python and NumPy script                 |
| Ep2 carriage cleared                                      | `Audio/Ep2/complete.wav`                                                                                                                                                                                  | Made by the team                 | Original  | No external source; synthesised with a Python and NumPy script                 |
| Ep2 Leo forces a carriage door                            | `Audio/Ep2/door_force.wav`                                                                                                                                                                                | Made by the team                 | Original  | No external source; synthesised with a Python and NumPy script                 |
| Ep2 carriage door slides open                             | `Audio/Ep2/door_open.wav`                                                                                                                                                                                 | Made by the team                 | Original  | No external source; synthesised with a Python and NumPy script                 |
| Ep2 passenger phone ping (the tell before a grab)         | `Audio/Ep2/phone_ping.wav`                                                                                                                                                                                | Made by the team                 | Original  | No external source; synthesised with a Python and NumPy script                 |


### Use of AI tools

Every use of an AI tool in this report is listed below, as the specification's Academic Honesty section requires. The evaluation goals, the end-to-end task, the episode risks, the timing benchmarks and the episode-owner fixes started as the team's decisions. AI was then used to check the two techniques against the sources below and to draft the revisions that bring the plan into line with them. The team checked those sources and decided what to keep. AI was not used to run the evaluation, analyse participant results, or produce any participant data.


| Where                             | Tool            | Exactly how it was used                                                                                                                                                                                                                                                                                            |
| --------------------------------- | --------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Evaluation Plan (all subsections) | Claude (Cursor) | After the team wrote each section, we asked the tool to suggest clearer wording, fix grammar, and reorganise existing content into tables and lists. It did not add, remove or change any goal, technique, task, question, target or analysis rule. The team reviewed every suggestion and accepted or rewrote it. |


