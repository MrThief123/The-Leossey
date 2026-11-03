using UnityEngine;
using UnityEngine.SceneManagement;

// Scene routing and the pause menu. Lives on PauseMenu/GameFlow in every
// episode, and as a bare object in StartScene.
public class GameFlow : MonoBehaviour
{
    // Left empty in StartScene: the main menu has nothing to pause.
    [SerializeField] private GameObject pauseMenu;

    // Main menu Quit. Hidden in the browser, where Application.Quit does nothing.
    [SerializeField] private GameObject quitButton;

    private bool isPaused;

    // True while an episode is being reloaded after a fail, so an episode can
    // put Leo back at a checkpoint instead of the very start (Ep4's gate).
    // Every fresh way into an episode clears it.
    public static bool Retrying { get; private set; }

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
        if (StoryCard.IsPlaying || IntroCutscene.IsPlaying) return;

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
        Retrying = false;
        Time.timeScale = 1.0f;
        SceneManager.LoadScene("StartScene");
    }

    // Start shows the controls, then plays the opening cutscene straight
    // into Episode 1's.
    public void StartGame()
    {
        Retrying = false;
        Time.timeScale = 1.0f;

        var shots = IntroCutscene.Join(IntroCutscene.Opening, IntroCutscene.ForEpisode("Ep1_Office"));
        StoryCard.Play(new[] { StoryCard.Controls },
            () => IntroCutscene.PlaySequence(shots, () => SceneManager.LoadScene("Ep1_Office")));
    }

    // The cutscene that leads into an episode, played once right before its
    // scene loads. Only the paths that arrive at an episode fresh go through
    // here -- Reload() deliberately bypasses this and reloads the episode
    // directly, so dying doesn't replay the cutscene every time.
    private static void LoadEpisodeScene(string sceneName)
    {
        Retrying = false;
        IntroCutscene.PlaySequence(IntroCutscene.ForEpisode(sceneName), () => SceneManager.LoadScene(sceneName));
    }

    // Shows the controls card first. timeScale is left alone until the load,
    // so an episode paused behind the pause menu stays paused under the card.
    public void LoadEpisode(string sceneName)
    {
        StoryCard.Play(new[] { StoryCard.Controls }, () =>
        {
            Time.timeScale = 1.0f;

            // Skipping from the pause menu left all audio paused, and cutscene
            // scenes have no GameFlow to undo it, so the intro played silent.
            AudioListener.pause = false;
            LoadEpisodeScene(sceneName);
        });
    }

    // The next episode's cutscene, then the episode. The finished one is
    // frozen while the cutscene fades in so nothing can fail Leo on the way out.
    private void LoadNext(string sceneName)
    {
        Time.timeScale = 0.0f;
        LoadEpisodeScene(sceneName);
    }

    // Called by episode owners when their chapter is finished.
    public void CompleteEpisode()
    {
        Time.timeScale = 1.0f;

        var currentScene = SceneManager.GetActiveScene().name;

        switch (currentScene)
        {
            case "Ep1_Office":
                LoadNext("Ep2_Train");
                break;

            case "Ep2_Train":
                LoadNext("Ep3_Casino");
                break;

            case "Ep3_Casino":
                LoadNext("Ep4_House");
                break;

            // Ep4 is the last episode. The ending cutscene plays, then the run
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

        // The ending cutscene, then the title over its frozen last frame; the run finishes at
        // the menu once the player leaves it.
        IntroCutscene.PlaySequence(IntroCutscene.Ending,
            () => StoryCard.PlayTitle("THE LEOSSEY", ReturnToMainMenu));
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
    public void RestartEpisode(string reason = null, string headline = "CAUGHT")
    {
        if (this.failing) return;
        this.failing = true;
        this.failReason = reason;
        this.failHeadline = headline;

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
    private string failHeadline;

    private void ShowDiedScreen()
    {
        DiedScreen.Play(this.failReason, this.failHeadline, Reload);
    }

    private void Reload()
    {
        this.failing = false;
        Time.timeScale = 1.0f;
        HUD.SkipNextIntro = true;
        Retrying = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
