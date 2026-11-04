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

The design requirement is an unassisted full run of about 10 minutes. Because speaking can slow play, T1–T5 also have a 1.5× think-aloud investigation allowance. Q-group time is self-reported and analysed separately.

| Segment        | Design target | T-session allowance | Expected restarts               |
| -------------- | ------------- | ------------------- | ------------------------------- |
| Opening cards  | ~20 sec       | ~30 sec         | n/a                             |
| 1 - Office     | ~3 min        | ~4.5 min        | 2                               |
| Transit        | ~10 sec       | ~15 sec         | n/a                             |
| 2 - Train      | ~2 min        | ~3 min          | 4                               |
| 3 - Casino     | ~2.5 min      | ~3.75 min       | 2 mistakes-resets per mini game |
| 4 - House      | ~2 min        | ~3 min          | 2                               |
| **Whole game** | **~10 min**   | **~15 min**     | n/a                             |

**Design benchmarks**

- At least 4/5 T participants complete each episode within its T-session allowance and finish the game in one sitting.
- Median T-group full-run time is at most 15 minutes; report every result and the full range.
- Exceeding the T-session allowance is a Major issue; two minutes without progress is a Blocker.
- Expected restarts define "repeated": more than 2 Office/House restarts, 4 Train restarts, or 2 resets per Casino game.

#### Tasks for participants

Both groups **play *The Leossey* from title screen to ending in one sitting**, with no gameplay or solution instructions. The T group also receives the think-aloud script. The Q group receives:

> "You are playing a short game about a man trying to get home. Play it from start to finish. There is no right or wrong way to play, and we are testing the game, not you."

**Hint policy**

This policy applies only to T sessions. The KEEP TALKING cue is a verbalisation reminder, not gameplay help. After two minutes without progress, the facilitator records a blocker and gives the smallest standard hint: read the objective; use the spear on the camera; hold Interact at the train door; follow the displayed Casino order; or press Interact near a drone. The exact hint and time are logged. All later measures that the hint could plausibly influence are marked **assisted/exposed** and are not treated as independent discovery.

Q participants are told not to seek gameplay help. If they cannot continue, they stop and record the last segment reached and the reason in S0; they remain one of Q1–Q5 and are reported as an incomplete playthrough. If they did receive help, they record it and affected mechanic/time answers are marked assisted. A build-load failure is instead recorded under G5 and replaced because no gameplay occurred.

**Session structure (think aloud, about 19–25 minutes)**

Consent/setup 3 min; script 2 min; practice 1–2 min; play 10–15 min; debrief 3 min. Q1–Q5 instead play alone, then complete GUESS-18 before the supplement.

### Participants

Shwethan recruits through student networks. Eligible participants are students aged 18–25 who play games at least sometimes, have not played or watched a full run of *The Leossey*, and can use a laptop/desktop browser and keyboard. Team members are excluded. We record age range, gaming frequency and relevant puzzle/narrative-game experience for all ten, then alternate eligible recruits between T and Q groups. This remains a small convenience sample.

- **T1–T5:** live think-aloud sessions in a quiet room or by screen share, with consent for screen/audio recording.
- **Q1–Q5:** silent play through the deployed link followed by the form; not observed or recorded.

Consent covers purpose, voluntary participation, pseudonymisation, recording, withdrawal and retention. A restricted code key allows withdrawal until analysis begins, then is deleted. Recordings, Forms and Sheets are stored in the team's restricted Google Drive and deleted after final marking. T participants use a clean browser window so personal content is not recorded.

Everyone receives the same build. Device and browser are logged for T sessions. A load failure is recorded separately under G5 before a replacement is recruited to preserve five completed sessions per method.

### Data collection and analysis

Participant codes keep the datasets pseudonymised and separate. We report T and Q findings as separate `n/5` counts.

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
| S0  | Did you reach the ending without help? If not, what was the last segment reached, why did you stop, and what help did you receive? | Yes / No, then details | G1, G5 |
| S1  | What is your age range?                                                                                             | 18–21 / 22–25                                                                                                                                                        | Audience check |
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
3. **Supplement:** report completion/help status from S0, closed responses as `n/5`, and open answers by concrete issue. Check story recall for three beats: job lost to AI, company pursuit and journey home to Pen. Odyssey recognition is interpreted alongside prior familiarity.
4. **Triangulation:** describe matching T and Q findings together but never pool them. For example, `3/5 T` observed and, separately, `2/5 Q` self-reported.
5. **Prioritisation:** investigate every blocker. Fix technical blockers; make design changes when corroborated by at least two participants or when one severe incident clearly prevents progress.

| Severity    | Meaning                                                      | Fix rule                                                             |
| ----------- | ------------------------------------------------------------ | -------------------------------------------------------------------- |
| **Blocker** | Hint/two-minute stall, load failure or progress-stopping bug | Investigate always; fix if reproducible or clearly progress-stopping |
| **Major**   | Repeated restarts or episode beyond its T-session allowance  | Fix when corroborated by 2+ participants                             |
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

We ran the plan above with 10 participants: five think-aloud sessions (T1–T5) and five silent-play GUESS-18 responses (Q1–Q5). Raw data is in [`Evaluation Results/`](Evaluation%20Results/): the [think-aloud logs](Evaluation%20Results/The_Leossey_Think_Aloud_T1-T5.xlsx) and the [GUESS-18 and supplement responses](Evaluation%20Results/The%20Leossey%20—%20GUESS-18%20+%20Diagnostic%20Supplement%20%28Responses%29.xlsx). Everything needed to follow the results is reproduced below.

**Key findings**

- Players liked the game. The median GUESS-18 total was 54.5 out of 63, and 4/5 Q called the ending satisfying.
- No T participant finished without help. Four of the five think-aloud runs needed a logged hint or skip, and T3's run was also recorded as assisted.
- The median think-aloud run took 17:05, which misses our 15-minute benchmark. Most of the extra time came from four problems: falling off the Transit platform, passenger grabs on the Train, the Casino slot machine, and House combat.
- Story delivery was the weakest part. All five T participants had trouble with it: T3 and T5 skipped the story cards, T1 and T2 found them hard to follow, and T4 said EVA was never introduced. In the Q group, 0/5 recalled all three story beats.
- After the fixes below, two external participants and the team replayed the updated build informally. This was a check that the fixes worked, not a second survey (see [Checking the fixes](#checking-the-fixes)).

### Method as run

We followed the protocol in the [Evaluation Plan](#evaluation-plan). The differences from the plan were:

| Planned                                  | What happened                                                                                                    |
| ---------------------------------------- | ---------------------------------------------------------------------------------------------------------------- |
| T sessions on 13–19 Oct                  | Ran 21–29 Oct because of scheduling. Q responses came in 13–27 Oct.                                              |
| Facilitator says nothing except "keep talking" | Hints were given 4 times (T1, T2, T4, T5), and T4 was also helped out of a stuck door. Each is logged and marked assisted. |

As planned, all ten participants (T1–T5 and Q1–Q5) played the same build, the M3 submission build `28e2bd7`. Four team members facilitated the sessions. Sean double-checked the scoring and the issue coding (GRA-98).

### Participants

All ten participants were students aged 18–25 who play games and had not seen *The Leossey* before. No team members took part.

| Group | Age                       | Gaming frequency                                  | Device                                         |
| ----- | ------------------------- | ------------------------------------------------- | ---------------------------------------------- |
| T1–T5 | 19, 20, 20, 23, 24        | Daily 1, every other day 2, weekly 2              | Chrome; macOS 3, Windows 1, not recorded 1     |
| Q1–Q5 | All 18–21                 | Weekly 2, monthly 1, rarely 2                     | Own device, not recorded                       |

All five Q participants said they knew the Odyssey "well".

### Think-aloud results (T1–T5)

**Timing.** ✓ marks a time within the T-session allowance and ✗ marks one over it.

| Segment (allowance) | T1      | T2              | T3      | T4      | T5      | Within allowance |
| ------------------- | ------- | --------------- | ------- | ------- | ------- | ---------------- |
| Opening (0:30)      | 1:05 ✗  | 2:00 ✗          | 0:30 ✓  | 1:19 ✗  | 0:20 ✓  | 2/5              |
| Office (4:30)       | 1:54 ✓  | 2:30 ✓          | 4:15 ✓  | 3:35 ✓  | 2:37 ✓  | **5/5**          |
| Transit (0:15)      | 2:11 ✗  | 0:50 ✗          | 0:15 ✓  | 1:19 ✗  | 2:37 ✗  | 1/5              |
| Train (3:00)        | 2:43 ✓  | 2:40, skipped ✗ | 3:50 ✗  | 4:54 ✗  | 3:36 ✗  | 1/5              |
| Casino (3:45)       | 5:26 ✗  | 3:30 ✓          | 4:30 ✗  | 3:58 ✗  | 5:14 ✗  | 1/5              |
| House (3:00)        | 2:11 ✓  | 3:20 ✗          | 2:50 ✓  | 5:05 ✗  | 7:51 ✗  | 2/5              |
| **Full run (15:00)** | 15:30  | 14:50           | 17:05   | 20:10   | 22:15   | **1/5**          |

The median full run was **17:05** (range 14:50–22:15), against a benchmark of at most 15 minutes. The only run under 15 minutes was T2's, and T2 skipped the Train. Only Office met the 4/5 per-episode benchmark.

**Game length and the 10-minute rule.** These are first-time runs, most with retries, so the full game takes longer than the specification's 10 minutes to play through. To keep every feature testable within 10 minutes, the game has a skip-to-episode menu on both the main menu and the pause menu, which jumps straight to any of the four episodes. The [GDD](README.md#menus) explains why it is a designed part of the game rather than a debug screen.

**Restarts and resets.** ✗ marks a count above the expected number from the plan.

| Segment (expected) | T1  | T2     | T3  | T4  | T5  | Above expected |
| ------------------ | --- | ------ | --- | --- | --- | -------------- |
| Office (2)         | 1   | 1      | 1   | 1   | 0   | 0/5            |
| Train (4)          | 2   | 10 ✗   | 5 ✗ | 4   | 3   | 2/5            |
| House (2)          | 0   | 6 ✗    | 1   | 1   | 8 ✗ | 2/5            |
| Casino, per game (2) | 2 | 1      | 2   | 1   | 3 ✗ | 1/5            |

**Help given.**

| Participant | Help                                                                                                   |
| ----------- | ------------------------------------------------------------------------------------------------------ |
| T1          | Hint on the Casino slot pattern                                                                        |
| T2          | Skipped the Train after 10 restarts                                                                    |
| T3          | Logged as "finished with assistance", but no hint row was recorded                                     |
| T4          | Moved off a door that had pinned Leo. Shown Skip to Episode after falling off the Transit platform     |
| T5          | Told to watch the slot machine for four spins before predicting. Told that Space punches               |

**What worked.** Participants praised the music and sound (T1, T2, T4). T1 liked the look of the Train, and T2 liked Leo's slide. T3 understood the ending.

**In their words.** A selection from the logs, quoted as the facilitators wrote them down:

| Who | Where | What they said | Issue |
| --- | ----- | -------------- | ----- |
| T2 | Train | "I'm so confused. Wait do they hit me? It's a bit unclear the way they're moving." | 3 |
| T3 | Office | Found the fourth spear piece "tucked way out of the way". | 7 |
| T3 | Casino slots | The pattern "doesn't really make sense". | 4 |
| T2 | Casino slots | "Slots watch section is not clear on what supposed to do." | 4 |
| T5 | Opening | "I didn't read them" (the story cards). | 6 |
| T2 | Opening | The opening's words "don't make sense". | 6 |
| T5 | House | "Can't see anything." | 9 |
| T2 | Transit | "Idk what the green dot is but I'm gonna assume it's a good thing." | 1 |
| T2 | Casino | "This reminds me why I don't gamble." | – |
| T1 | Title screen | The start scene "looks ugly". | – |

### GUESS-18 results (Q1–Q5)

We scored the responses as planned. The boredom item is reverse-scored (8 − response), and each subscale is the mean of its two items. There were no N/A answers, so every subscale and total could be scored.

| Subscale               | Q1  | Q2  | Q3  | Q4  | Q5  | Median | Range   |
| ---------------------- | --- | --- | --- | --- | --- | ------ | ------- |
| Usability/Playability  | 7   | 4.5 | 7   | 7   | 6   | 7      | 4.5–7   |
| Narratives             | 6.5 | 5   | 7   | 5.5 | 6.5 | 6.5    | 5–7     |
| Play Engrossment       | 6   | 2.5 | 1.5 | 7   | 6   | 6      | 1.5–7   |
| Enjoyment              | 7   | 4   | 7   | 4.5 | 6.5 | 6.5    | 4–7     |
| Creative Freedom       | 5.5 | 4   | 6.5 | 5   | 6   | 5.5    | 4–6.5   |
| Audio Aesthetics       | 7   | 6   | 7   | 7   | 6.5 | 7      | 6–7     |
| Personal Gratification | 7   | 6.5 | 7   | 7   | 6   | 7      | 6–7     |
| Social Connectivity    | 3   | 6   | 3   | 6   | 5.5 | 5.5    | 3–6     |
| Visual Aesthetics      | 7   | 6   | 7   | 5.5 | 6   | 6      | 5.5–7   |
| **Total (9–63)**       | 56  | 44.5 | 53 | 54.5 | 55 | **54.5** | 44.5–56 |

- Audio, Usability and Personal Gratification all had a median of 7, which matches the think-aloud praise for the sound.
- Q4 rated Enjoyment low (4.5) because they agreed they felt bored. Their written comment points to the last level: "last level hella boring almost stopped playing".
- Play Engrossment varied the most (1.5–7).
- Social Connectivity has little meaning for a single-player game. We kept it only so the scale stays complete.

### Supplement results (Q1–Q5)

| Question                      | Result                                                                                                                                          |
| ----------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------- |
| S0 Reached the ending unaided | 3/5 said yes. Q3 and Q4 said no, but both answered the ending question and described difficulty rather than help: "The train was challenging" (Q3), "train segment hit boxes make zero sense" (Q4). |
| S4 Worked out without help    | Casino order 5/5, punch 5/5, hold Interact on the train door 4/5, spear throw 3/5. Q3 was unsure "where to throw the spear". |
| S5 Failures clear             | Q1, Q3 and Q5 said yes or had no failures. Q4's answer was ambiguous and Q2 left it blank.                                       |
| S6 Difficulty                 | "About right" for most answers. Exceptions: Office too easy (Q1), Train too hard (Q3), House too easy (Q4).                                       |
| S6 Pacing                     | "About right" except Casino too short (Q4) and House too short (Q1).                                                                             |
| S7 Estimated length           | 10–15 min for 4/5, under 10 min for 1/5                                                                                                         |
| S8 Story recall               | 4/5 named the Odyssey. Only 1/5 described Leo's journey home to Pen. 0/5 mentioned the job lost to AI or the company chasing Leo.          |
| S9 Bugs                       | 0/5 reported a bug in S9, but Q4 criticised the train hitboxes under S0                                                                                  |
| S10 Menus and prompts         | 0/5 had trouble                                                                                                                                 |
| S11 Ending                    | 4/5 positive ("satisfying. well set up", "emotionally satisfying"). Q2 left it blank.                                                              |

### Results against the goals

Each goal from the plan, scored against the evidence it named. "Met" needs both groups to support it; "Partly" means one group or one part of the goal fell short.

| #   | Goal | Result | Evidence | Issues |
| --- | ---- | ------ | -------- | ------ |
| G1  | Learn controls and episode objectives without help | **Not met** | 0/5 T finished without help (four logged hints or a skip, and T3 recorded as assisted). In S4, Q worked out casino order 5/5, punch 5/5 and the train door 4/5, but the spear throw only 3/5. | 3, 4, 5, 7 |
| G2  | Understand failures and what to change on retry | **Partly** | 3/5 Q said failures were clear (S5); Q4 was ambiguous and Q2 blank. 5/5 T were grabbed on the Train from outside the passenger's visible reach, so those failures did not explain themselves. | 3, 5 |
| G3  | Fair difficulty and pacing | **Partly** | Q rated most episodes "about right" (S6), and 4/5 estimated 10–15 minutes (S7). T missed the benchmarks: median 17:05 against 15:00, and only Office met the 4/5 per-episode target. | 1, 3, 4, 5 |
| G4  | Understand the story, Odyssey link and mood | **Not met** | 0/5 Q recalled all three story beats and only 1/5 described the journey home (S8). 4/5 Q named the Odyssey, but all five already knew it well. 5/5 T had trouble with the story. | 6 |
| G5  | Stable WebGL build | **Partly** | All ten participants loaded and played the build, and 0/5 Q reported a bug in S9. In T, the Transit fall (3/5), the door pin (1/5) and the magenta artifacts (2/5) were real defects. | 1, 2, 8 |
| G6  | Navigate menus and understand objective/Interact prompts | **Partly** | 0/5 Q had trouble with menus or prompts (S10). In T, the House had no punch prompt (2/5) and the train timer went unnoticed (1/5 T, 1/5 Q). | 5, 10 |
| G7  | Clear and satisfying reunion ending | **Met** | 4/5 Q described the ending positively (S11), and T3 said it was clear that Leo had been trying to get home. | – |

G1 and G4 were the two clear failures. They drove the largest changes: hold-to-skip captioned cutscenes for the story, and on-screen prompts for each mechanic.

### Issues identified

Each issue was coded with the severity rules from the plan. Counts are shown separately for each group: T means observed in a think-aloud session and Q means self-reported in the questionnaire.

| #   | Issue                                                                                     | Severity | T    | Q    | Ticket |
| --- | ----------------------------------------------------------------------------------------- | -------- | ---- | ---- | ------ |
| 1   | Transit: Leo can fall off the platform into the void; unclear which way to go             | Blocker  | 3/5  | –    | GRA-88 |
| 2   | Office: Leo gets pinned on a door when moving diagonally                                  | Blocker  | 1/5  | –    | GRA-90 |
| 3   | Train: passengers grab Leo from beyond their visible reach                                | Blocker  | 5/5  | 2/5  | GRA-93 |
| 4   | Casino slots: players don't see that "watch" and "predict" are separate phases            | Blocker  | 4/5  | –    | GRA-96 |
| 5   | House: no prompt for punch, its range or its timing                                       | Major    | 2/5  | –    | GRA-99 |
| 6   | Story cards skipped or hard to follow; EVA never introduced                               | Major    | 5/5  | 4/5  | GRA-92 |
| 7   | Office: spear pieces and camera hard to find; no feedback when throwing an incomplete spear | Minor  | 3/5  | 2/5  | GRA-91 |
| 8   | Office: magenta rendering artifacts                                                       | Minor    | 2/5  | –    | GRA-89 |
| 9   | House: scene too dark; wave 1 clearing looks like the end                                 | Minor    | 2/5  | –    | GRA-100 |
| 10  | Train: 90 s timer goes unnoticed; door hold gives no progress cue                         | Minor    | 1/5  | 1/5  | GRA-94 |
| 11  | Casino: out-of-order stations give no response; can walk behind a door; heavy fog; "yay" sound breaks immersion | Minor | 2/5 | – | GRA-97 |

How the less obvious counts were made:

- **Issue 3:** T2's 10 restarts and skip push the Train to Blocker. In the Q group, Q3 rated the Train too hard and Q4 criticised the hitboxes.
- **Issue 5:** T2 and T5 both went over the House restart limit. The issue is rated Major rather than Blocker because no two-minute stall was logged.
- **Issue 6:** The Q count is the 4/5 who did not recall Leo's journey home in S8. No Q participant recalled the other two story beats either.
- **Issues 7 and 10:** Each Q count is the number who left that mechanic unticked in S4.

### Changes made

Fixes followed the plan's rule: always fix Blockers, and make design changes only when at least two participants showed the problem.

| #   | Change                                                                                                                                              | Commit                    |
| --- | --------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------- |
| 1   | Invisible walls around the Transit platform. If Leo still falls below the platform, he returns to his last grounded spot. A green arrow now points to the train. | `142f77f`, `b2f2700` (#25) |
| 2   | Each door now picks one swing direction per opening and no longer collides with Leo. In a 390-run simulation, blocked runs fell from 149 to 27 and the door stopped flipping direction (350 flips to 0). | `142f77f` (#25)           |
| 3   | Passengers now grab from 1.05 m instead of 1.3 m, so a grab only lands inside their visible reach. Passengers who grab without a wind-up now reach for 0.4 s instead of 0.3 s, their arms start moving earlier, and they turn to face Leo as they reach. A grab now sends Leo back to the start of his current carriage with the clock still running, instead of restarting the episode. | `422d7e3` (#29)           |
| 4   | The watch phase now plays on its own instead of waiting for Space. On-screen text names both phases and says the machine is rigged.               | `e201f5d` (#24)           |
| 5   | Drones catch Leo at 1.0 m instead of 1.3 m and can be punched from 2.65 m instead of 2.2 m. That nearly doubles the time to punch, from 0.37 s to 0.67 s. A ring at Leo's feet shows the punch range, and the objective names the key ("Wave 1/3: punch the drones [Space]"). The punch animation now lands in 0.11 s instead of 0.57 s, in time with the shatter. The punch range was later cut back to about 2.3 m (see below). | `a520261`, #38            |
| 6   | The story cards were replaced with captioned cutscenes built from our trailer shots, including a new scene where EVA introduces herself before the Casino. A shot is skipped by holding Space, Enter or the mouse button for a second while a ring fills, so pressing quickly can't skip the story by accident. The captions were later restyled as outlined subtitles. | `c9f9076`, `dbfe860`, `d90746f` (#32) |
| 7   | Spear pieces now pulse, a red arrow points to the nearest piece after 60 s, and throwing early shows "I need to collect all the pieces first". Office lights went from 13 to 43. | `b2f2700` (#25)           |
| 8   | Removed a stray mesh and every empty material slot. Office went from 15+ unassigned slots to 0, and we checked that the other scenes also have 0.                                    | `142f77f` (#25)           |
| 9   | Between waves the objective reads "Wave 1 cleared! Wave 2/3 incoming", and during a wave it shows the wave number. Ambient light is 1.5x brighter with the same dusk tint, and the main light went from 1 to 1.5. | `a520261`                 |
| 10  | The 90 s clock now has its own large label at the top centre, which turns red and pulses in the last 15 s. Holding a door fills a bar at the bottom of the screen, and the screen edges flash red on every grab. | `697580d` (#30)           |
| 11  | A beacon now shows the correct next station. Fog is lighter at the start and the "yay" sound is gone.                                              | `d8eba21` (#24)           |

We also redesigned the title screen after T1 said it "looks ugly" (`5408bb2`).

**Not changed.** Each of these came from one participant only, or went against the GDD, so we left them as they are:

- Blackjack felt too easy (T4, who already knew blackjack well)
- EVA should talk to the player (T4)
- Music could be more exciting (T4)
- Being able to shoot in the House (T2). Punching is the core mechanic of Episode 4 in the GDD.

### Checking the fixes

Once the fixes were merged, two external participants and the four of us played the updated build from title screen to ending. This round was informal. Participants were not surveyed again, and we did not record timings, restarts or a think-aloud log, so it produces no scores. Its purpose was to confirm that each fix in the table above works in the browser build and doesn't break anything around it, not to measure whether the game improved.

After this check we made a last round of smaller changes (#38). No participant has played these:

- **House:** a drone catch after the gate now restarts the fight just inside the gate, instead of sending Leo back to the far end of the street. The punch range went from about 2.65 m to 2.3 m and the ring from 2.4 m to 2.1 m, so the fight is a little harder. The 1.0 m catch radius is unchanged.
- **Office:** in the browser the office was much darker than in the editor, because the browser build uses fewer per-pixel lights. Ambient light is now a fixed level that looks the same in both, and the main light went from 0.08 to 0.2. Pressing throw with the full spear now says why nothing happened when the camera is too far away or out of sight.
- **HUD and cutscenes:** the objective box widens to fit long objectives instead of letting them spill out. The "Hold Space to skip" label went from 26 pt to 36 pt, with a larger ring.

### Limitations

- **Small sample.** There were five participants per method, recruited by convenience, so all results are descriptive.
- **Odyssey familiarity.** Every Q participant was aged 18–21 and said they knew the Odyssey well, so their 4/5 Odyssey recognition says little about whether the game itself makes the link clear.
- **Timing records.** For T3, the segment times add up to 16:10, but the total recorded is 17:05. T5's Transit time is the same as their Office time (2:37); Sean queried this in GRA-98 and it has not been confirmed. T3 is marked "assisted" without a logged hint.
- **Build changes.** Testing used build `28e2bd7`, which told the story with text cards. Later builds added cutscenes (`5408bb2`, 26 Oct) and then replaced the cards with captioned cutscenes (`c9f9076`, `dbfe860` and `d90746f`), so the story findings describe the card version. The new cutscenes were only seen in the informal check, so we have no formal evidence that they fixed the story problems in issue 6.

## Shaders and Special Effects

The game uses two custom Cg/HLSL shaders and one custom particle system. Both shaders were first written for Project 1. In Project 2, each was extended to react to Leo: the drones glow on the side facing him as they close in, and the train billboards turn red and watch him as they pass his carriage. Both now run in the final episodes during normal play rather than only in test scenes. The drone shader is used on every enemy in Episode 4. The billboard shader is used on the train in Episode 2, and its material was retuned for EVA in Episode 3. The particle system is new for Project 2.

All GIFs below were recorded in play mode with the HUD hidden. For the Episode 4 ones, we set the drones' catch radius to 0 while recording. Otherwise they catch Leo and the episode restarts before we can film the punch.

### Shader 1: Drone deformation on hull

**Source:** [`Assets/Shaders/DroneShader.shader`](Assets/Shaders/DroneShader.shader)

#### What it does

The shader makes the drone ripple, creating the visual effect of the outer layer of the drone being alive. This is done with a custom shader built in two stages, a vertex and a fragment:

- **Vertex stage.** Each vertex is moved along its normal, by a sum of three sine waves. Each wave moves in its own direction (`WAVE_DIR_0/1/2`), and the directions are chosen so they aren't parallel, so the ripples cross each other rather than lining up. Each wave doubles the frequency and halves the amplitude, and each scrolls at a different speed (×1, ×1.6, ×2.3). These are deliberately not whole-number multiples like ×1, ×2, ×3, so the pattern never loops in an obvious way. Pushing along the normal keeps the hull closed. Pushing along a fixed axis would split it at the seams. The vertex stage also passes the gradient of the waves (the derivative of each sine) and the total displacement to the fragment stage.
- **Fragment stage.** Moving the vertices doesn't change the normals, so without a fix the lighting looks like the hull is still smooth. It's the bump map idea from lectures, but backwards: the surface actually moved and the normals didn't. We take the wave gradient, drop the part of it that points along the normal, and tilt the normal by what's left. The tilt is capped at `_MaxTilt`, because with high frequency waves the slope got bigger than the normal and the crests went dark. The wave height also blends the colour from `_BaseColour` to a copper `_CrestColour`, so the crests look like stretched metal. Lighting is Blinn-Phong (ambient + diffuse + specular) from workshop 5, using the main directional light.
- **Threat glow (Project 2).** We treat Leo like a point light that heats up the drone. `Drone.cs` sends Leo's position (`_LeoPos`) to each drone every frame, and the fragment stage runs the diffuse formula from lecture 4 with Leo as the light:

  `heat = min(1, I / r²) * max(0, n · ωi)`

  `r` is the distance from the pixel to Leo, `ωi` is the direction to him, and `I` is `_HeatIntensity`. We cap `I / r²` at 1 because it shoots up as `r` gets close to 0. Using the corrected normal means only the side facing Leo heats up, and the glow follows the ripples. The heat pulses with a sine (offset by `_Phase` so the drones don't all pulse together). It's then added on top of the lighting as emission, like the `Le` term in the rendering equation from lecture 6, so it still shows on the side of the drone that's in shadow.

  The vertex stage uses the same `I / r²`, measured from the drone's centre (its model matrix times the origin), to make the hull swell as it gets closer. The amplitude is multiplied by `1 + threat * _ThreatSwell`. We only scale the amplitude. Changing the speed made the ripples jump, because the phase is `speed * time`.

If we did not use a custom shader, we would have to rewrite every vertex of the drone per frame, and reupload the mesh. Even then, the Standard shader wouldn't be able to bend its normals to match. By using a custom shader on the GPU, each drone only needs a few sines per vertex.

#### How it is used in the game

In Episode 4, the drones play the suitors of the Odyssey, the final fight Leo faces, and are enemies Leo has to punch. The drones spawn in 3 waves after the player walks through the gate, and the wave effect is what makes them look alive and futuristic. In testing, T2 and T5 both went over the House restart limit, and nothing showed the punch range or timing (issue 5, GRA-99). With the threat glow, the drone about to catch Leo is the one that swells and glows red on the side facing him, so the player can see which drone to punch first. After killing a drone, the drone shatters into the particle effect below; its copper debris matches the copper crests.

| Episode 4 during play (drone waves arriving) | Follow camera on a single drone until it is punched |
| --- | --- |
| ![Drone waves in Episode 4](Images/shader-ep4-drone-gameplay.gif) | ![Close-up of the drone deformation](Images/shader-ep4-drone-closeup.gif) |

In the close-up you can see the ripples crossing the hull in three directions, the copper following the crests, and the highlight bending with the ripples (that's the normal fix). The drone starts out copper. As it flies at Leo, the hull swells and the side facing him turns red and pulses, until he punches it. In the gameplay GIF, only the drones next to Leo glow. The ones still behind the car don't.

#### Setup

- **Material.** [`Assets/Materials/Drone.mat`](Assets/Materials/Drone.mat) sets the parameters below. It is applied to the `Body` mesh of [`Assets/Resources/Drone.prefab`](Assets/Resources/Drone.prefab). Only the body uses it; the arms and rotors stay on a plain material, so the moving parts stay rigid.
  | Parameter | Value | Why |
  | --- | --- | --- |
  | `_Amplitude` | 0.12 | Big enough to see from the top-down camera, small enough that the hull keeps its shape |
  | `_Frequency` | 6 | About two or three ripples across the body; higher looked like noise from gameplay distance |
  | `_Speed` | 2 | Calm, breathing motion rather than vibration |
  | `_NormalFix` | 1 | Full normal correction (0 shows the uncorrected lighting, for comparison) |
  | `_MaxTilt` | 1 | Stops the normals flipping on the highest octave |
  | `_BaseColour` / `_CrestColour` | grey-blue (0.42, 0.44, 0.48) / copper (0.62, 0.44, 0.34) | Cold machine colour in the troughs, warm stretched metal on the crests |
  | `_AmbientColour` | (0.35, 0.37, 0.42) | `UNITY_LIGHTMODEL_AMBIENT` comes out black with Skybox ambient, so ambient is set on the material instead |
  | `_Ka`, `_Kd`, `_Ks`, `_SpecN` | 1, 1, 1, 40 | Standard Blinn-Phong weights from workshop 5 |
  | `_HeatColour` | HDR red (2, 0.15, 0.05) | Above 1 so it reads as hot against the copper crests and the warm street lighting; at 1 it was lost |
  | `_HeatIntensity` | 2 | `I` in `I / r²`. Full glow inside about 1.4 m, half at 2 m, almost nothing past 5 m, so only the drone about to catch Leo lights up |
  | `_PulseRate` | 8 | A fast pulse that reads as a warning |
  | `_ThreatSwell` | 1 | Ripples double in height at full threat, without the hull losing its shape |
- **Uniform set from C#:** `_LeoPos`**.** `SendLeoToShader` in [`Assets/Scripts/House/Drone.cs`](Assets/Scripts/House/Drone.cs) sends Leo's centre (feet + 1 m) every frame, through the same `MaterialPropertyBlock` as `_Phase`. It reads the block first so it doesn't wipe the phase. The shader does all the maths, so the script stays tiny. The default value is 1000 m below the map, because the drones in the cutscenes and trailer shots use the same material but don't have `Drone.cs`. With a default of (0, 0, 0) they would glow as if Leo was standing at the origin.
- **Uniform set from C#:** `_Phase`**.** [`Assets/Scripts/House/DronePhase.cs`](Assets/Scripts/House/DronePhase.cs) is on the same `Body` object. In `Awake`, it gives the drone a random phase between 0 and 2π and passes it to the shader through a `MaterialPropertyBlock`. Without this, every drone (up to 10 in the last wave) would ripple in perfect lockstep, because they share one material. A property block is used instead of `renderer.material`, so that Unity doesn't create a new material copy for every drone.
- **Spawning.** [`Assets/Scripts/House/DroneWaves.cs`](Assets/Scripts/House/DroneWaves.cs) loads the prefab from `Resources` and spawns waves of 3, 5 and 10 drones around the gate once Leo walks through it.

#### Limitations

- The shader only uses the main directional light (`ForwardBase`). There is no additional-light pass.
- Shadows come from the `Fallback "Diffuse"` shadow caster, which uses the undeformed mesh, so the shadow doesn't ripple. From the top-down camera, this is hard to notice.
- Leo is a "light" with no shadows, so nothing blocks the glow. A drone behind a car still glows on the side facing him.

#### External resources

The code stub is © 2010–2012 SharpDX (Alexandre Mutel), adapted for COMP30019 by Jeremy Nicholson, Chris Ewin and Alex Zable. The shader also builds on the sine displacement from [workshop 4](https://github.com/feit-comp30019/workshop-4), Blinn-Phong from the [workshop 5 solution](https://github.com/feit-comp30019/workshop-5-solution), and layered sums of sines from [workshop 6](https://github.com/feit-comp30019/workshop-6). The threat glow is based on the point light and diffuse maths from lecture 4 (Rasterization and Shading) and the emission term from lecture 6 (Ray Tracing and the Rendering Equation). These are also listed under [Code and shader references](#code-and-shader-references).

### Shader 2: Holographic billboard

**Source:** [`Assets/Shaders/HolographicBillboard.shader`](Assets/Shaders/HolographicBillboard.shader)

#### What it does

The shader draws a see-through, glitching hologram without any texture. Everything on the surface is generated in the fragment stage from UVs, time and a one-line hash:

- **Procedural ad content.** The shader splits UV y into `_ContentRows` rows. For each row, the hash decides whether the row has a bar, where the bar starts and how long it is. It cuts a gutter above and below each bar so the rows read as separate lines of text. The rows scroll slowly upwards.
- **Scanlines.** `frac` gives a sawtooth up the panel, `sin(saw * PI)` rounds each tooth into a band, and `pow(…, _ScanSharpness)` tightens the bands. The bands scroll with time.
- **Refresh sweep.** A bright band travels up the panel on its own cycle, like a projector redrawing.
- **Rim and border.** A fresnel rim, `1 - |N·V|`, makes edges turning away from the camera glow. The `abs` is needed because the shader is two-sided (`Cull Off`), so back faces arrive with flipped normals. Seen head-on, the rim is almost zero, so a border drawn from the UVs keeps the frame visible.
- **Glitch.** The shader divides time into ticks. On about 20% of ticks (`step(0.80, Hash(tick))`), a glitch fires. The vertex stage shoves the whole panel sideways in object space, and the fragment stage tears horizontal bands sideways by different amounts. A flicker term dims the whole panel slightly at random.
- **Watching Leo (Project 2).** `TrainEpisode.cs` sets a global `_LeoPos` every frame. In the vertex stage, each panel gets its centre from its model matrix (times the origin) and works out `watch`. It's 1 when the panel is level with Leo along the track, and fades to 0 over `_WatchRange` either side. The vertex stage also turns the direction to Leo into the panel's local space with the inverse model matrix, so x and y match the UVs. In the fragment stage, the ad fades into an eye as `watch` goes up. The eye is a thin ring (the iris) and a filled circle (the pupil) drawn with `step`, and the pupil is pushed towards Leo. We scale the UVs by `_Aspect` first so the eye stays round on wide panels. The colours fade from cyan to `_AlertColour` red at the same time. The eye goes on after the glitch tear, so it glitches along with the ads.
- **Transparency.** Alpha follows brightness, so the gaps between scanlines and rows are mostly clear and the city shows through. The pass uses `Blend SrcAlpha OneMinusSrcAlpha` and `ZWrite Off`, so near panels don't cut holes in far ones.

None of this is possible with the Standard shader. Faking it in C# would need a render texture per panel redrawn every frame. Here it is roughly 30 lines of fragment code and no texture memory, which also helps with the 250 MB build limit.

#### How it is used in the game

- **Episode 2 (train).** The train tracks have 30 billboards on either side that fly past to simulate a train moving, visible outside the carriage windows. If we didn't have them, the view would be empty, and the train would feel stationary, not moving. They glitch out of sync, making the skyline feel alive. As each panel passes Leo's carriage, it drops its ad, turns red and shows an eye that follows him, then goes back to its ad once it has passed.
- **Episode 3 (casino).** The casino host is EVA, a hologram. We use the same shader, layered over her body and clothes as a second material, so that EVA can glow at the edges and seem like a hologram, showing to the player she's not a normal human.
  | Episode 2 from the carriage during play (panels level with Leo turn red) | Close-up of one panel as it passes Leo (ad, eye, then ad again) |
  | --- | --- |
  | ![Billboards passing the train](Images/shader-ep2-billboards-gameplay.gif) | ![Close-up of a billboard](Images/shader-ep2-billboard-closeup.gif) |

![EVA hologram overlay in Episode 3](Images/shader-ep3-eva-hologram.gif)

#### Setup

- **Episode 2 material.** [`Assets/Materials/HologramBillboard.mat`](Assets/Materials/HologramBillboard.mat) is shared by all 30 panels in [`Assets/Scenes/Ep2_Train.unity`](Assets/Scenes/Ep2_Train.unity). It uses the default "advert" look:
  | Parameter | Value | Why |
  | --- | --- | --- |
  | `_TintColour` / `_GlowColour` | cyan / pale cyan | Matches the cyan neon in the rest of the train episode |
  | `_Brightness`, `_Opacity` | 1.4, 0.85 | Bright enough to read against the dark sky, still see-through |
  | `_ContentRows`, `_ContentDensity`, `_ContentStrength` | 14, 0.62, 0.8 | Few, thick rows that read as text from the moving train |
  | `_ScanDensity`, `_ScanStrength` | 140, 0.55 | Clear scanlines without hiding the content |
  | `_GlitchRate`, `_GlitchTear`, `_GlitchPush` | 4, 0.09, 0.06 | Glitches roughly once per second per panel |
  | `_FresnelStrength`, `_BorderStrength` | 1, 1.2 | The frame is visible even when the panel faces the camera |
  | `_WatchAmount` | 1 | Turns watching on. It is 0 by default, so other materials using the shader ignore Leo |
  | `_WatchRange` | 12 | About half a carriage either side of Leo (doors are 22 m apart), so only the panels next to him watch |
  | `_AlertColour` | red (1, 0.2, 0.25) | Reads as a warning against the cyan of everything else in the episode |
  | `_EyeSize` | 0.3 | The iris fills most of the panel's height |
- **Episode 3 material.** [`Assets/Art/EVA/Art/EVA_HologramOverlay.mat`](Assets/Art/EVA/Art/EVA_HologramOverlay.mat) uses the same shader on a person instead of a flat panel. The border is turned off (`_BorderStrength` 0), because the UV edges of a character mesh are seams, not a frame. It uses more, finer content rows (30 rows, density 0.55) so they read as data on clothing. The fresnel is stronger (2) so her outline glows, and the glitch is much weaker (tear 0.03, push 0.01) so she doesn't fall apart while talking. Opacity is 1, because the overlay sits on top of her normal materials rather than replacing them. `_WatchAmount` is left at 0, so EVA is not affected by the Project 2 extension. On [`Assets/Art/EVA/EVA_Host.prefab`](Assets/Art/EVA/EVA_Host.prefab), each body part (body, head, legs, feet, skirt, sleeves and collar) has a child renderer named `Projection scanlines …`, which draws the same mesh again with this material.
- **Uniform set from C#:** `_Phase`**.** [`Assets/Scripts/Train/Billboard.cs`](Assets/Scripts/Train/Billboard.cs) is on every panel. In `Awake`, it sets a random `_Phase` through a `MaterialPropertyBlock`, the same way `DronePhase` does for the drones. The phase is added to every hash and to the sweep timer, so each panel shows a different ad and glitches on different frames while all 30 still share one material. It also sets `_Aspect` (width / height, from the panel's scale) in the same block, for the eye. `Billboard.cs` also moves the panel backwards at 14 m/s and wraps it to the far end of the row. The train itself stays still and the world moves past it.
- **Global uniform set from C#:** `_LeoPos`**.** [`Assets/Scripts/Train/TrainEpisode.cs`](Assets/Scripts/Train/TrainEpisode.cs) calls `Shader.SetGlobalVector` with Leo's position every frame. Using a global means the 30 panels don't need a reference to Leo. `_LeoPos` is only declared as a uniform here, not in `Properties`, because a material value would override the global. The drone shader is the other way round. It has `_LeoPos` in `Properties` and sets it per drone, so it never picks up the global.

#### Limitations

- Because it uses `ZWrite Off`, overlapping transparent panels aren't sorted per pixel. Panels are sorted per object, which is fine with flat billboards spaced out along a row.
- On EVA, cyan on her ivory outfit is low-contrast, so the effect is strongest on her outline and darker parts.
- Watching only compares positions along the track (z), which works because the train runs straight. A curved track would need the full distance.
- Globals stay set when the scene changes, so `_LeoPos` still holds Leo's last train position in later episodes. It doesn't matter, since only the train material has `_WatchAmount` above 0 and the drone material has its own `_LeoPos`.
- The eye uses `step`, so its edges are hard and a bit jagged up close. From the train, the panels go past too fast to notice.

#### External resources

The hash one-liner is from [The Book of Shaders, chapter 10](https://thebookofshaders.com/10/), and the transparency and blending setup is from [workshop 6](https://github.com/feit-comp30019/workshop-6). These are also listed under [Code and shader references](#code-and-shader-references).

### Particle system: Drone shatter

**Prefab:** [`Assets/Prefabs/DroneShatter.prefab`](Assets/Prefabs/DroneShatter.prefab)

#### What it does

When Leo punches a drone, [`Drone.Interact()`](Assets/Scripts/House/Drone.cs) removes the drone and spawns this prefab at its position. The drone then bursts into a cloud of tumbling copper cubes. The cubes fly outwards, fall, bounce off the floor and shrink away within about a second. This is the main hit feedback in Episode 4. It confirms the punch landed and that the drone is gone. A fast, readable burst matters because in the last wave there are 10 drones at once.

| Shatter during play (Episode 4) | Same moment slowed down |
| --- | --- |
| ![Drone shatter](Images/particle-ep4-shatter.gif) | ![Drone shatter, slowed](Images/particle-ep4-shatter-slow.gif) |

#### Attributes modified

| Module / attribute | Value | Reasoning |
| --- | --- | --- |
| Duration / Looping | 1 s, off | One burst per hit, not a continuous emitter |
| Stop action | Destroy | The prefab cleans itself up, so no script is needed to remove it |
| Emission | one burst of 28–40 at t = 0, rate 0 | Everything appears at once, which reads as breaking apart rather than leaking |
| Max particles | 60 | Covers the largest burst, and keeps 10 overlapping shatters cheap |
| Start lifetime | 0.8–1.4 s | Long enough to see the pieces land, short enough not to clutter the next wave |
| Start speed | 3–7 | Pieces leave the drone quickly, so it feels like a hard hit |
| Start size | 0.08–0.25 | Small enough to look like pieces of the hull, not whole blocks |
| 3D start rotation | 0–2π on each axis | Every cube starts at a different angle |
| Rotation over lifetime | ±540°/s on each axis | Debris tumbles in the air instead of sliding |
| Size over lifetime | holds at 1 until 70% of life, then shrinks to 0 | Pieces stay fully visible for most of the effect, then fade out without popping |
| Gravity modifier | 1.2 | Slightly heavier than default, so the pieces arc down onto the floor quickly |
| Shape | Sphere, radius 0.35, emit from volume | Roughly the size of the drone body, so pieces come from all over it, not one point |
| Collision | World, dampen 0.5 | Pieces bounce off the floor and walls instead of falling through them |
| Simulation space | World | Pieces keep flying on their own paths instead of moving with the spawner |
| Renderer | Mesh (Cube) | Solid 3D chunks match the low-poly style better than flat sprites |
| Material | [`Assets/Materials/DroneDebris.mat`](Assets/Materials/DroneDebris.mat): copper (0.62, 0.44, 0.34), smoothness 0.55, metallic 0.3, slight emission | Same colour as the drone shader's `_CrestColour`, so the debris looks like it came from the hull. The slight emission keeps it visible on the dark floor; the earlier dark grey frame material disappeared against it |

#### Randomness

- **Burst count:** 28–40 per burst, so no two shatters have the same number of pieces.
- **Per-particle values:** lifetime, speed and size are each random between two constants. The pieces spread out unevenly, land at different times and differ in size.
- **3D start rotation and rotation over lifetime:** random per particle on every axis, so the cubes tumble in different ways.
- **Emit from the sphere volume:** each piece starts at a random point inside the drone body, with its direction pointing outwards from the centre.

## Summary of Contributions

### Ishan

- **Episode 1 (Office):** I developed the first level from my Project 1 prototype to the shipped version. Leo wakes up in a dark office, collects four spear pieces and avoids the sweeping security camera, then escapes through to a train station platform. I built the office and train station layout, and added the level's sound effects ([`Ep1_Office.unity`](Assets/Scenes/Ep1_Office.unity)).
- **Flashlight shader and effects:** I wrote the flashlight lens shader, which makes the torch's lens glow as the visible source of the beam ([`FlashlightLens.shader`](Assets/Shaders/FlashlightLens.shader)). The beam itself is a Unity spot light. An earlier cone-lighting shader ([`FlashLightLighting.shader`](Assets/Shaders/FlashLightLighting.shader)) is still in the project, but the shipped build doesn't use it. I also set up the flashlight model and its effects, including the flicker ([`FlashlightFlicker.cs`](Assets/Scripts/FlashlightFlicker.cs)).
- **Mechanics:** I made the security camera mechanic. The camera sweeps side to side, restarts the episode if Leo is caught in its cone, and is destroyed by the spear ([`OfficeCyclops.cs`](Assets/Scripts/OfficeCyclops.cs)). I also made the door animations ([`SwingDoor.cs`](Assets/Scripts/SwingDoor.cs)).
- **Title screen and scene flow:** I created the home and title screen, and linked every scene together so the game runs from title to ending. I also did general bug fixes and flow control ([`MenuCityscape.cs`](Assets/Scripts/Core/MenuCityscape.cs), [`GameFlow.cs`](Assets/Scripts/Core/GameFlow.cs)).
- **Cutscenes and trailer:** I created the cutscenes that play between levels ([`IntroCutscene.cs`](Assets/Scripts/Core/IntroCutscene.cs)). I also built the animations and shots used in the gameplay trailer ([`TrailerChapters.cs`](Assets/Editor/TrailerChapters.cs)).
- **Story and GDD:** I contributed to the story and flow control sections of the GDD.
- **Testing:** I ran observational testing sessions and playtested the game throughout development.
- **Acting on feedback:** I fixed the bugs and feedback from testing. I raised the Office's brightness (lights went from 13 to 43) and made the level objective obvious: the spear pieces now pulse and a red arrow points to the nearest one ([`SpearPieceGlow.cs`](Assets/Scripts/Core/SpearPieceGlow.cs), [`FollowArrow.cs`](Assets/Scripts/Core/FollowArrow.cs)). I also improved the story flow and cutscenes between levels.

### Shwethan Potu

- **Episode 2 (Train).** I owned the train in both projects and rebuilt it for
this one: five carriages, four doors held open with Interact, 25 commuters who
reach for Leo, and a 90-second clock. Ten editor tools place the carriage
rather than hand placement. `TrainPassengerDensity` checks every passenger
against the grab radius, so no two of them can seal the aisle.

- **Shader.** The procedural holographic billboards outside the train, reused on
EVA in Episode 3.

- **UI and audio.** The spear badge, the reunion card and the shared died
screen, plus the five Episode 2 sound effects, which I synthesised rather than
sourced.

- **Evaluation.** I wrote the Participants and Recruitment subsections of the
plan, and ran recruitment, allocation, consent and scheduling.

- **Fixes from the evaluation.** Passengers were grabbing Leo from outside their
visible reach, so I cut the grab radius to 1.05 m and lengthened the warning.
Players restarted so often that one quit the episode, so a grab now costs a
carriage rather than the whole run. The clock and the door hold each have
their own place on screen.

- **Report and GDD.** The asset and audio references, a review of the shader
report, and a pass over the GDD to match the shipped build.

### Sean

- **Episode 3 (Casino):** I developed the casino from a basic greybox scene to a fully completed level with assets (casino rooftop scene), and built the three puzzle stations Leo must solve in order ([`Ep3_Casino.unity`](Assets/Scenes/Ep3_Casino.unity), [`CasinoPuzzleStation.cs`](Assets/Scripts/Casino/CasinoPuzzleStation.cs)).
- **Minigames:** I made the three minigames: a shell game, blackjack (the Dealer's Deck) and EVA's rigged slot machine. They share one base class and UI ([`CasinoMinigame.cs`](Assets/Scripts/Casino/Minigames/CasinoMinigame.cs), [`ShellGameMinigame.cs`](Assets/Scripts/Casino/Minigames/ShellGameMinigame.cs), [`DealersDeckMinigame.cs`](Assets/Scripts/Casino/Minigames/DealersDeckMinigame.cs), [`RiggedSlotMinigame.cs`](Assets/Scripts/Casino/Minigames/RiggedSlotMinigame.cs)).
- **Mind-fog shader:** I wrote the casino's full-screen fog shader, an animated purple fog that clears around each station as Leo solves it ([`CasinoMindFog.shader`](Assets/Shaders/CasinoMindFog.shader), [`CasinoFogController.cs`](Assets/Scripts/Casino/CasinoFogController.cs)).
- **Sound effects:** I implemented the casino sound effects for positive and negative gameplay feedback across all three minigames ([`CasinoSfxBank.cs`](Assets/Scripts/Casino/CasinoSfxBank.cs)).
- **Fixes from evaluation:** Most players didn't get that the slots were rigged, so the watch phase now plays by itself and the text explains it. I extended the walls so players cannot go around barriers, and added a pulsing guide light that briefly illuminates the correct next station whenever Leo interacts with one out of order. I also made the fog lighter at the start and removed the "yay" sound ([`RiggedSlotMinigame.cs`](Assets/Scripts/Casino/Minigames/RiggedSlotMinigame.cs), [`CasinoFogController.cs`](Assets/Scripts/Casino/CasinoFogController.cs)).
- **Evaluation:** I made the GUESS-18 Google Form and the think-aloud notes sheet, and double-checked the scoring and issue coding for the Evaluation Report.
- **GDD:** I wrote the Art and Audio and References sections, and made the mood board, palette and concept art.

### Skanda Ramanan

- **Episode 4 (House):** I took my Project 1 prototype to the shipped level. Leo walks down the street, fights three waves of drones, and the front door opens to his reunion with Pen. I also did the episode's art, lighting and sound ([`DroneWaves.cs`](Assets/Scripts/House/DroneWaves.cs), [`Drone.cs`](Assets/Scripts/House/Drone.cs)).
- **Shader and particles:** I wrote the drone deformation shader, which makes each drone's hull ripple ([`DroneShader.shader`](Assets/Shaders/DroneShader.shader)), and the shatter burst when Leo punches a drone ([`DroneShatter.prefab`](Assets/Prefabs/DroneShatter.prefab)). For Project 2, I extended the drone shader with a threat glow, so a drone swells and glows red on the side facing Leo as it closes in. I also wrote both of their report sections and recorded their GIFs.
- **Leo:** I wrote the player controller and camera ([`PlayerController.cs`](Assets/Scripts/PlayerController.cs)), and rigged and animated Leo's model ([`Leo.controller`](Assets/Prefabs/Leo.controller)).
- **Audio:** I set up the mixer and volume sliders, music for every scene that crossfades on scene change, and footsteps ([`MusicPlayer.cs`](Assets/Scripts/Core/MusicPlayer.cs), [`VolumeControl.cs`](Assets/Scripts/Core/VolumeControl.cs)).
- **Story and UI:** I made the story cards, chapter intros and controls card ([`StoryCard.cs`](Assets/Scripts/Core/StoryCard.cs)). Later I turned Ishan's cutscenes into captioned scenes with hold-to-skip ([`TrailerCutscenes.cs`](Assets/Editor/TrailerCutscenes.cs)).
- **Gameplay video:** I shot and edited a large part of the M3 video. I structured it as five chapters following the Odyssey, set up custom cameras for staged cinematic shots, captured them in 4K, and cut them together with real gameplay clips.
- **Evaluation:** I wrote the techniques, timeline and responsibilities in the Evaluation Plan. I ran think-aloud sessions T4 and T5, wrote the Evaluation Report, and fixed the two House issues it found.
- **Project management:** I set up the repo, created and assigned our Linear tickets, reviewed and merged most PRs and handled branch management, kept the GDD and References up to date, and made the Gradescope submissions.

## References and External Resources

### Evaluation methods

Keebler, J. R., Shelstad, W. J., Smith, D. C., Chaparro, B. S., & Phan, M. H. (2020). Validation of the GUESS-18: A short version of the Game User Experience Satisfaction Scale (GUESS). *Journal of Usability Studies, 16*(1), 49–62. DOI: 10.5555/3532747.3532752. [ACM record](https://dl.acm.org/doi/abs/10.5555/3532747.3532752) · [Open full text](https://commons.erau.edu/cgi/viewcontent.cgi?article=2647&context=publication)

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
| Cyclops camera (Ep1 and M3 video) | SecurityCamera OBJ and albedo texture, adapted into `SecurityCameraVisual.prefab` with a red emissive optic | Chafmere, Low Poly Rigged Security Camera | CC0 | [itch.io](https://chafmere.itch.io/low-poly-security-camera); licence in `Assets/Art/Chafmere/SecurityCamera/LICENSE.txt` |
| EVA host (Ep3 and M3 cutscenes) | Formal character from `Quaternius_Formal.fbx`, adapted into `EVA_Host.prefab` with custom hair/skirt meshes, recoloured materials and a holographic overlay using the existing project shader | Quaternius, Ultimate Modular Men Pack | CC0 1.0 | [quaternius.com](https://quaternius.com/packs/ultimatemodularcharacters.html); licence in `Assets/Art/EVA/Art/License.txt` |
| Ep2 train passengers                                                                                                                                                                                      | The same Quaternius Suit and Worker parts as Leo, cloned per passenger and recoloured into six shirt palettes by `Assets/Editor/TrainPassengerModels.cs`; Idle and Push (reaching for Leo) animations                                                                                 | Quaternius, Ultimate Modular Men Pack                                     | CC0                                                                         | [quaternius.com](https://quaternius.com/packs/ultimatemodularcharacters.html)                                                              |
| Ep1 office interior (desks, office chairs, shelves, drawers, kitchen module, vending machine, water dispenser, printer, PC, desk light, clock, coffee pot, book piles, sofa, conference table, trash can) | 29 prefabs and meshes from OfficeEssentialsPack                                                                                                                                                                                                                                       | nappin, Office Pack - Free                                                | Standard Unity Asset Store EULA                                             | [Unity Asset Store](https://assetstore.unity.com/packages/3d/props/interior/office-interior-essentials-258600)                             |
| Ep1 office shell and the reception, meeting, lounge and storage furniture prefabs                                                                                                                         | wall_small, wall_medium, wall_medium_door_frame, whiteboard_wall, small_whiteboard, counter_a_1, door_a, door_b, desk_1, desk_2, office_chair, modern_chair, stool_1, stool_2, bookshelf, shelf, file_cabinet_medium, small_trash_bin, coffee_table, rug_a, new_monitor, new_keyboard | VNB Productions (VNB / Leo), Low-Poly Office Set #1 [+140 Models] 1.1.0  | Standard Unity Asset Store EULA (pack readme: free for commercial and non-commercial use, resale of the models prohibited) | [Unity Asset Store](https://assetstore.unity.com/packages/slug/327126)                                                                      |
| Ep1 train station at the end of the office level (cement platform, long track, abandoned carriage, benches, fencing, rusted metal walls, roof and entryway, vending machines, window frames)              | 15 prefabs from the modular set                                                                                                                                                                                                                                                       | little dog creations, pixel horror abandoned rural train station(Modular) | Standard Unity Asset Store EULA                                             | [Unity Asset Store](https://assetstore.unity.com/packages/3d/environments/urban/pixel-horror-abandoned-rural-train-station-modular-218424) |
| Ep1 flashlight prop                                                                                                                                                                                       | FlashLight model, materials and textures                                                                                                                                                                                                                                              | kuropen, Free-FlashLight                                                  | Standard Unity Asset Store EULA                                             | [Unity Asset Store](https://assetstore.unity.com/packages/3d/props/electronics/free-flashlight-293680)                                     |
| Ep1 and Ep4 street and street lights                                                                                                                                                                      | road-straight, light-curved                                                                                                                                                                                                                                                           | Kenney, City Kit (Roads) 2.1                                              | CC0                                                                         | [kenney.nl](https://kenney.nl/assets/city-kit-roads)                                                                                       |
| Ep1 and Ep4 background buildings; Ep4 fences and planters                                                                                                                                                 | building-type-a, -e, -h, -k, -o, fence, planter                                                                                                                                                                                                                                       | Kenney, City Kit (Suburban) 2.0                                           | CC0                                                                         | [kenney.nl](https://kenney.nl/assets/city-kit-suburban)                                                                                    |
| Ep4 car in the driveway                                                                                                                                                                                   | suv                                                                                                                                                                                                                                                                                   | Kenney, Car Kit 3.1                                                       | CC0                                                                         | [kenney.nl](https://kenney.nl/assets/car-kit)                                                                                              |
| Ep4 Pen (`Pen_Model`)                                                                                                                                                                                     | character-female-d                                                                                                                                                                                                                                                                    | Kenney, Mini Characters 1.0                                               | CC0                                                                         | [kenney.nl](https://kenney.nl/assets/mini-characters)                                                                                      |
| Ep4 yard crates                                                                                                                                                                                           | box, placed four times                                                                                                                                                                                                                                                                | Kenney, Survival Kit 2.0                                                  | CC0                                                                         | [kenney.nl](https://kenney.nl/assets/survival-kit)                                                                                         |
| Ep3 casino carpet and Las Vegas sign pod                                                                                                                                                                  | NTGL Just Vegas POD                                                                                                                                                                                                                                                                   | Neberkenezer                                                              | CC-BY-4.0                                                                   | [Sketchfab](https://sketchfab.com/3d-models/ntgl-just-vegas-pod-a3f897322b7046e28438a1c3cb49441c)                                          |
| Ep3 casino lounge sofa and table                                                                                                                                                                          | Objetos Cyberpunk                                                                                                                                                                                                                                                                     | Darien.V (Sketchfab account now Vaas_Mind)                                | CC-BY-4.0                                                                   | [Sketchfab](https://sketchfab.com/3d-models/objetos-cyberpunk-1c41565ff0c04bbebf08d2ea36650238)                                            |
| Ep3 casino rooftop floor material                                                                                                                                                                         | Experimental Neon Room                                                                                                                                                                                                                                                                | jimbogies                                                                 | CC-BY-4.0                                                                   | [Sketchfab](https://sketchfab.com/3d-models/experimental-neon-room-5afbea235d5647c9b5a3ff4dca5695d6)                                       |
| Ep3 casino rooftop                                                                                                                                                                                        | Rooftop 1 HD JFG - Roblox Showcase Prop                                                                                                                                                                                                                                               | Jesus Fernandez Garcia                                                    | CC-BY-4.0                                                                   | [Sketchfab](https://sketchfab.com/3d-models/rooftop-1-hd-jfg-roblox-showcase-prop-a1bc290c55ee4d93b220b45bf3a6ae8a)                        |
| Ep3 city skyline                                                                                                                                                                                          | Procedural Cityscape (`p_100_city_sf`), textures downscaled to 2K                                                                                                                                                                                                                     | Gerardo Justel                                                            | CC-BY-4.0                                                                   | [Fab](https://www.fab.com/listings/8892206d-a98f-4eb3-83f3-93f766bf476a)                                                                   |

### Music

| Where                     | Track                                                      | Author                       | License      | Source                                                                         |
| ------------------------- | ---------------------------------------------------------- | ---------------------------- | ------------ | ------------------------------------------------------------------------------ |
| Main menu                 | Ethereal Realms, from Ethereal Gospel (Full Soundtrack)    | Trevor Lentz                 | CC-BY-SA 3.0 | [OpenGameArt](https://opengameart.org/content/ethereal-gospel-full-soundtrack) |
| Opening (full) and Chapter II–IV intros (opening chords, looped) | The_Odyssey      | HitCtrl                      | CC-BY 3.0    | [OpenGameArt](https://opengameart.org/content/theodyssey)                      |
| Ep1 Office                | When the Shadows Gather                                    | Tsorthan Grove               | CC0          | [OpenGameArt](https://opengameart.org/content/when-the-shadows-gather)         |
| Ep2 Train                 | Catchy                                                     | Spring Spring                | CC0          | [OpenGameArt](https://opengameart.org/content/catchy)                          |
| Ep3 Casino                | Jazz Aug 30 (trimmed and re-encoded by the team as `Ep3_JazzNCas.mp3`) | Alex McCulloch (Pro Sensory) | CC0          | [OpenGameArt](https://opengameart.org/content/jazz-aug-30)                     |
| Ep4 House (drone fight)   | Sons of the Storm (trimmed by the team to a loop from 45.05 s to 162.51 s and re-encoded as `Ep4_SonsOfTheStorm.mp3`) | Patrick Maney | CC-BY 3.0 | [OpenGameArt](https://opengameart.org/node/144874) |
| Ending (reunion with Pen) | Finally Home ("written, produced and performed by Ove Melaa") | Ove Melaa                | CC-BY-SA 3.0 | [OpenGameArt](https://opengameart.org/node/64891)                              |

### Sound effects

| Where                                                     | Clip                                                                                                                                                                                                      | Author / pack                    | License   | Source                                                                         |
| --------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------- | --------- | ------------------------------------------------------------------------------ |
| Leo's footsteps (all episodes)                            | footstep_concrete_000 to 004                                                                                                                                                                              | Kenney, Impact Sounds            | CC0       | [kenney.nl](https://kenney.nl/assets/impact-sounds)                            |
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
| Ep2 a passenger gets hold of Leo                          | `Audio/Ep2/grab.wav`                                                                                                                                                                                      | Made by the team                 | Original  | No external source; synthesised with a Python and NumPy script (script not included in the repository)                 |
| Ep2 carriage cleared                                      | `Audio/Ep2/complete.wav`                                                                                                                                                                                  | Made by the team                 | Original  | No external source; synthesised with a Python and NumPy script (script not included in the repository)                 |
| Ep2 Leo forces a carriage door                            | `Audio/Ep2/door_force.wav`                                                                                                                                                                                | Made by the team                 | Original  | No external source; synthesised with a Python and NumPy script (script not included in the repository)                 |
| Ep2 carriage door slides open                             | `Audio/Ep2/door_open.wav`                                                                                                                                                                                 | Made by the team                 | Original  | No external source; synthesised with a Python and NumPy script (script not included in the repository)                 |
| Ep2 passenger phone ping (the tell before a grab)         | `Audio/Ep2/phone_ping.wav`                                                                                                                                                                                | Made by the team                 | Original  | No external source; synthesised with a Python and NumPy script (script not included in the repository)                 |
| Ep3 blackjack shuffle (new shoe)                          | shuffling cards                                                                                                                                                                                           | RobertWulfman (Freesound), via freesound_community | Pixabay Content License | [Pixabay](https://pixabay.com/sound-effects/shuffling-cards-74757/)            |
| Ep3 wrong pick or call                                    | BUZZER OR WRONG ANSWER                                                                                                                                                                                    | eritnhut1992                     | Pixabay Content License | [Pixabay](https://pixabay.com/sound-effects/buzzer-or-wrong-answer-20582/)     |
| Ep3 shell game won                                        | You're doing a good job (female, spoken)                                                                                                                                                                  | faespencer                       | Pixabay Content License | [Pixabay](https://pixabay.com/sound-effects/youx27re-doing-a-good-job-femalespoken-212818/) |
| Ep3 blackjack won                                         | Congratulations (Deep Voice)                                                                                                                                                                              | VoiceBosch                       | Pixabay Content License | [Pixabay](https://pixabay.com/sound-effects/congratulations-deep-voice-172193/) |
| Ep3 casino cleared (all games won)                        | Me saying good job I'm so proud of you (spoken)                                                                                                                                                           | freesound_community (Pixabay)    | Pixabay Content License | [Pixabay](https://pixabay.com/sound-effects/me-saying-good-job-im-am-so-proud-of-you-100765/) |
| Ep3 casino games (`Casino Assets/Sound/`)                 | shellStart, Shell, flip1, Flip2, shuffle, winBlackJackHand, PlayerLoseBJ, SlotCrank, Payout, loseMinigame, winWholeLevel, chaching (trimmed and edited by the team)                                       | freeSFX                          | freeSFX End User License (credit with site URL) | [freesfx.co.uk](https://www.freesfx.co.uk/)                                    |

### Code and shader references

Each source below is also linked in a comment in the file that uses it.

| Where | Source | Used for |
| ----- | ------ | -------- |
| [`Assets/Scripts/PlayerController.cs`](Assets/Scripts/PlayerController.cs), [`Assets/Scripts/EpisodeCamera.cs`](Assets/Scripts/EpisodeCamera.cs) | COMP30019 [workshop 3](https://github.com/feit-comp30019/workshop-3) | Polling the Input System devices, moving with `CharacterController.Move`, and the "track the protagonist" camera that `EpisodeCamera` extends |
| [`Assets/Scripts/House/DroneWaves.cs`](Assets/Scripts/House/DroneWaves.cs) | COMP30019 [workshop 7](https://github.com/feit-comp30019/workshop-7) | Coroutine timing for the gap between drone waves |
| [`Assets/Shaders/DroneShader.shader`](Assets/Shaders/DroneShader.shader) | Cg/HLSL code stub © 2010–2012 SharpDX (Alexandre Mutel), adapted for COMP30019 by Jeremy Nicholson, Chris Ewin and Alex Zable | Starting shader structure |
| [`Assets/Shaders/DroneShader.shader`](Assets/Shaders/DroneShader.shader) | COMP30019 [workshop 4](https://github.com/feit-comp30019/workshop-4), [workshop 5 solution](https://github.com/feit-comp30019/workshop-5-solution) and [workshop 6](https://github.com/feit-comp30019/workshop-6) | Sine vertex displacement (4), Phong/Blinn-Phong illumination (5), layered sums of sines (6) |
| [`Assets/Shaders/DroneShader.shader`](Assets/Shaders/DroneShader.shader) | COMP30019 lecture 4 (Rasterization and Shading) and lecture 6 (Ray Tracing and the Rendering Equation) | `I / r²` falloff and `max(0, n · ωi)` diffuse for the threat glow (4), adding the glow as emission `Le` (6) |
| [`Assets/Shaders/HolographicBillboard.shader`](Assets/Shaders/HolographicBillboard.shader) | [The Book of Shaders, chapter 10](https://thebookofshaders.com/10/) (Patricio Gonzalez Vivo and Jen Lowe) | One-line random hash |
| [`Assets/Shaders/HolographicBillboard.shader`](Assets/Shaders/HolographicBillboard.shader) | COMP30019 [workshop 6](https://github.com/feit-comp30019/workshop-6) | Transparency and blending |

### Use of AI tools

Every use of an AI tool in this report is listed below, as the specification's Academic Honesty section requires. The evaluation goals, the end-to-end task, the episode risks, the timing benchmarks and the episode-owner fixes started as the team's decisions. AI was then used to check the two techniques against the sources below and to draft the revisions that bring the plan into line with them. The team checked those sources and decided what to keep. AI was not used to run the evaluation or produce any participant data. The row for the Evaluation Report below explains how it helped with the analysis.

| Where                             | Tool            | Exactly how it was used                                                                                                                                                                                                                                                                                            |
| --------------------------------- | --------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| M3 Gameplay Video Captures | Codex (Unity MCP) | Codex was used through Unity MCP to adapt trailer assets, rig custom cameras and stage custom cutscene shots. The team selected and edited the captured custom footage, as well as capturing gameplay footage, mixing audio, and editing the video. |
| In-game cutscenes (`IntroCutscene.cs`, `Assets/Editor/TrailerCutscenes.cs`, `Trailer_EyeDown`/`Station`/`TrainArrival`/`EvaTalk`/`DroneOpening`/`PenReveal`/`Blackout` scenes) | Claude (Claude Code, Unity MCP) | The team chose which beats get a cutscene, where each one plays and all caption text. Claude wrote the caption/sequencing code in `IntroCutscene.cs` and staged the new shots with the team's existing trailer rig and editor builder, then rendered preview frames. The team reviewed every shot, asked for framing and lighting changes, and play-tested the flow. No shader or particle system was AI-written. |
| Music for the cutscenes, drone fight and ending (`Opening_TheOdyssey.ogg`, `Cutscene_OdysseyChords.wav`, `Ep4_SonsOfTheStorm.mp3`, `Ending_FinallyHome.ogg`, `Trailer_Agamemnon`/`Station`/`TrainArrival`/`IntroHouse` scenes, `GameFlow.LoadEpisode`) | Claude (Claude Code) | The team decided which scenes needed new music, picked the three tracks after Claude searched OpenGameArt for CC0/CC-BY/CC-BY-SA candidates, and chose to play The Odyssey over the Chapter II–IV intros, looping only its opening chords. Claude checked each licence, found where the guitar enters in The Odyssey from its spectrum and cut the 16 s of chords before it into a loop with a short crossfade at the seam, found the drum entry and a bar-aligned loop point in "Sons of the Storm" by measuring its energy over time, trimmed and re-encoded it with ffmpeg, set the cutscenes' `SceneMusic`, fixed skip-to-episode from the pause menu leaving audio paused through the intro, and updated the music credits. The team listened to and play-tested the result. |
| Ending shot and title card (`Assets/Editor/TrailerCutscenes.cs` `BuildBlackout`/`HoldHands`, `TrailerRig.cs` glow flicker, `IntroCutscene.cs` freeze, `StoryCard.cs` title) | Claude (Claude Code) | The team asked for Leo and Pen to hold hands after the drones fall, for Pen to stay lit but flicker to look like an AI, for the title card to sit over a freeze of that frame, and for a better title font. Claude wrote the builder changes (the arm and head poses for the hand-hold, Pen's flicker, the final camera and rim light), the freeze on the last frame and the title card in the menu title's font. |
| Evaluation Plan | Claude (Cursor) | After the team wrote each section, we asked the tool to suggest clearer wording, fix grammar, and reorganise existing content into tables and lists. It did not add, remove or change any goal, technique, task, question, target or analysis rule. The team reviewed every suggestion and accepted or rewrote it. |
| Evaluation Report | Claude (Claude Code) | The team ran every session and collected all participant data. We used AI to draft the tables in the Evaluation Section, based on results we provided as well as help with general markdown formatting. The team checked every score and count against the raw sheets (Sean verified the scoring in GRA-98), confirmed each issue's severity, and edited the wording, as well as chosing which issues are key. |
