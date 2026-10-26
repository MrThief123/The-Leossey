using UnityEngine;
using UnityEngine.SceneManagement;

// Scene routing and the pause menu. Lives on PauseMenu/GameFlow in every
// episode, and as a bare object in StartScene.
public class GameFlow : MonoBehaviour
{
    // Left empty in StartScene: the main menu has nothing to pause.
    [SerializeField] private GameObject pauseMenu;

    // The knock under the opening's story cards. StartScene only.
    [SerializeField] private AudioSource openingKnock;

    // Main menu Quit. Hidden in the browser, where Application.Quit does nothing.
    [SerializeField] private GameObject quitButton;

    private bool isPaused;

    private void Awake()
    {
        // Leaving from the pause menu would otherwise keep the new scene muted.
        AudioListener.pause = false;

        if (this.quitButton != null && Application.platform == RuntimePlatform.WebGLPlayer)
            this.quitButton.SetActive(false);

        SetPaused(false);
    }

    // Each call is independent: one throwing shouldn't silently cancel the
    // other (an uncaught exception aborts the rest of the method it came
    // from), and a menu dress-up failing is a cosmetic bug, not one that
    // should ever take down the rest of StartScene with it.
    private void Start()
    {
        if (SceneManager.GetActiveScene().name != "StartScene") return;

        TryInstall("MenuLook", MenuLook.Install);
        TryInstall("MenuCityscape", MenuCityscape.Install);
    }

    private static void TryInstall(string name, System.Action install)
    {
        try
        {
            install();
        }
        catch (System.Exception e)
        {
            Debug.LogError($"{name}.Install() failed; continuing without it.");
            Debug.LogException(e);
        }
    }

    // Esc is read by PlayerController and raised as an event, so the key is
    // bound in one place rather than polled here as well.
    private void OnEnable()
    {
        PlayerController.Paused += Toggle;
    }

    private void OnDisable()
    {
        PlayerController.Paused -= Toggle;
    }

    private void Toggle()
    {
        SetPaused(!this.isPaused);
    }

    private void SetPaused(bool paused)
    {
        // Bail before touching timeScale, or Esc on the main menu freezes it.
        if (this.pauseMenu == null) return;

        // The died screen and the ending both hold timeScale at zero and
        // restore it themselves. Letting Esc through while either is up would
        // un-freeze the episode behind the card -- and the ending waits for
        // input, so it can sit there indefinitely with the game live under it.
        if (this.failing || this.finishing) return;

        // Same for the story cards: skipping from the pause menu keeps the
        // episode frozen until the next scene loads.
        if (StoryCard.IsPlaying) return;

        this.pauseMenu.SetActive(paused);
        Time.timeScale = paused ? 0.0f : 1.0f;
        this.isPaused = paused;

        // The pause menu is silent: all game music and SFX stop with it.
        AudioListener.pause = paused;
    }

    public void Resume()
    {
        SetPaused(false);
    }

    // Does nothing on WebGL -- Application.Quit is a browser no-op.
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene("StartScene");
    }

    // Start plays the opening, then Episode 1's card.
    public void StartGame()
    {
        Time.timeScale = 1.0f;

        var pages = new System.Collections.Generic.List<string>(StoryCard.Opening);
        pages.Add(StoryCard.ChapterFor("Ep1_Office"));

        // The knock only plays under the story cards, so it has to fire
        // before they hand off into the cutscenes below -- by then StartScene
        // (and this openingKnock) no longer exists.
        StoryCard.Play(pages.ToArray(),
            () => IntroCutscene.PlaySequence(IntroCutscene.Opening, () => LoadEpisodeScene("Ep1_Office")),
            this.openingKnock);
    }

    // The trailer shot that introduces an episode, played once right before
    // its scene loads. Only the paths that arrive at an episode fresh go
    // through here -- Reload() deliberately bypasses this and reloads the
    // episode directly, so dying doesn't replay the intro every time.
    private static void LoadEpisodeScene(string sceneName)
    {
        IntroCutscene.Play(IntroCutscene.ForEpisode(sceneName), () => SceneManager.LoadScene(sceneName));
    }

    // Shows the controls card first. timeScale is left alone until the load,
    // so an episode paused behind the pause menu stays paused under the card.
    public void LoadEpisode(string sceneName)
    {
        StoryCard.Play(new[] { StoryCard.Controls, StoryCard.ChapterFor(sceneName) }, () =>
        {
            Time.timeScale = 1.0f;
            LoadEpisodeScene(sceneName);
        });
    }

    // The next episode's card, then the episode. The finished one is frozen
    // behind the card so nothing can fail Leo on the way out.
    private void LoadWithCard(string sceneName)
    {
        Time.timeScale = 0.0f;
        StoryCard.Play(new[] { StoryCard.ChapterFor(sceneName) }, () =>
        {
            Time.timeScale = 1.0f;
            LoadEpisodeScene(sceneName);
        });
    }

    // Called by episode owners when their chapter is finished.
    public void CompleteEpisode()
    {
        Time.timeScale = 1.0f;

        var currentScene = SceneManager.GetActiveScene().name;

        switch (currentScene)
        {
            case "Ep1_Office":
                LoadWithCard("Ep2_Train");
                break;

            case "Ep2_Train":
                LoadWithCard("Ep3_Casino");
                break;

            case "Ep3_Casino":
                LoadWithCard("Ep4_House");
                break;

            // Ep4 is the last episode. The reunion card plays, then the run
            // finishes at the menu once the player leaves it.
            case "Ep4_House":
                FinishRun();
                break;

            // Scene names arrive as free strings, so typos land here instead
            // of doing nothing at all.
            default:
                Debug.LogError($"CompleteEpisode called from '{currentScene}', not an episode.");
                break;
        }
    }

    private bool finishing;

    // Guarded the same way as RestartEpisode: nothing should be able to start
    // the ending twice.
    private void FinishRun()
    {
        if (this.finishing) return;
        this.finishing = true;

        IntroCutscene.PlayEnding(() => EndingScreen.Play(ReturnToMainMenu));
    }

    // Set while the died screen is playing, so a second hazard landing during
    // the beat doesn't queue a second reload on top of the first.
    private bool failing;

    // The only fail handler. Episodes reset, they never game-over.
    //
    // The reason is optional so the four existing call sites keep compiling
    // untouched; episode owners can pass one when they want the died screen to
    // say what happened ("A passenger grabbed you"), and it reads sensibly
    // without.
    public void RestartEpisode(string reason = null)
    {
        if (this.failing) return;
        this.failing = true;
        this.failReason = reason;

        // The died screen freezes time the moment it starts, so Leo's fall
        // has to play out first or nobody would ever see it.
        var leo = Object.FindFirstObjectByType<PlayerController>();
        if (leo == null)
        {
            ShowDiedScreen();
            return;
        }

        leo.Die();
        Invoke(nameof(ShowDiedScreen), this.deathBeat);
    }

    // Seconds of Leo's death animation before the died screen covers it.
    [SerializeField] private float deathBeat = 1.0f;

    private string failReason;

    private void ShowDiedScreen()
    {
        DiedScreen.Play(this.failReason, Reload);
    }

    private void Reload()
    {
        this.failing = false;
        Time.timeScale = 1.0f;
        HUD.SkipNextIntro = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
