using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Builds the demo's presentation and menu without requiring manual scene wiring.</summary>
public sealed class DemoBootstrap : MonoBehaviour
{
    private const string SaveFileName = "neo-demo-save.json";
    private const string OptionsPrefix = "NeoDemo.";
    private static DemoBootstrap instance;
    private Canvas canvas;
    private RectTransform content;
    private Text statusText;
    private Text hudText;
    private Text toastText;
    private Image toastFrame;
    private Text partnerText;
    private Text roleText;
    private Text energyText;
    private Image energyFill;
    private Image healthFill;
    private Text healthText;
    private GameObject teamRows;
    private Text emptyTeamText;
    private Image ballCounter;
    private Text ballText;
    private Image enemyBox;
    private Text enemyName;
    private Text enemyTag;
    private NeoGbaMotion enemyTagBlink;
    private Image enemyFill;
    private DemoBattleEnemy[] enemies;
    private Controller controller;
    private DemoAdventureCourse course;
    private NeoFirstRoom room;
    private NeoForestChapter forest;
    private NeoForestProgress forestProgress;
    private string gameplayScene = "DemoLevel1";
    private string currentObjective = "Busca al guardabosques.";
    public int RoomTutorialStep { get; set; }
    public static float InputBlockedUntil { get; private set; }
    private string currentScreen = "";
    private string previousScreen = "menu";
    private string checkpoint = "inicio";
    private bool saveIsInvalid;
    private bool tutorialComplete;
    private bool pikachuCaptured;
    private bool bossDefeated;
    private bool startArrivalIntro;
    private bool explorationPresentation;
    private readonly HashSet<string> completedPuzzles = new HashSet<string>();
    private float toastUntil;
    private Sprite[] menuCompanionFrames;
    private Image menuCompanion;
    private float menuAnimationClock;
    private int menuFrame;

    public static bool IsPaused { get; private set; } = true;
    public bool TutorialComplete => tutorialComplete;
    public bool PikachuCaptured => pikachuCaptured;
    public bool BossDefeated => bossDefeated;
    public string Checkpoint => checkpoint;
    public NeoMedallionProgress MedallionProgress { get; private set; } = new NeoMedallionProgress();
    public NeoForestStoryProgress ForestStoryProgress { get; private set; } = new NeoForestStoryProgress();
    private bool forestStoryMode;

    internal static bool UseExplorationFlow
    {
        get
        {
            if (FindAnyObjectByType<NeoExplorationScene>() == null) return false;
            if (FindAnyObjectByType<NeoForestStoryDirector>() != null) return true;
            var intro = FindAnyObjectByType<NeoArrivalIntro>();
            return FindAnyObjectByType<NeoForestChapter>() == null ||
                (intro != null && intro.PreviewOnGameplayReady);
        }
    }

    [Serializable]
    private sealed class DemoSave
    {
        public int version = 3;
        public string scene;
        public NeoForestProgress forest;
        public NeoMedallionProgress medallion;
        public NeoForestStoryProgress forestStory;
        public int roomTutorialStep;
        public string checkpoint = "inicio";
        public bool tutorialComplete;
        public string[] completedPuzzles = Array.Empty<string>();
        public bool pikachuCaptured;
        public bool bossDefeated;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreateOnSceneLoad()
    {
        if (UseExplorationFlow) return;
        if (instance != null) return;
        GameObject root = new GameObject("Neo Demo Flow");
        instance = root.AddComponent<DemoBootstrap>();
    }

    internal static void BeginExploration()
    {
        var story = FindAnyObjectByType<NeoForestStoryDirector>();
        if (story != null)
        {
            if (instance != null && instance.currentScreen == "loading")
            {
                instance.StartCoroutine(instance.PrepareGameplay());
                return;
            }
            if (instance == null) instance = new GameObject("Neo Story Preview Flow").AddComponent<DemoBootstrap>();
            instance.StopAllCoroutines();
            instance.explorationPresentation = true;
            instance.forestStoryMode = true;
            instance.forest = null; instance.room = null; instance.course = null;
            instance.controller = story.controller;
            instance.ShowGameHud();
            InputBlockedUntil = 0;
            story.Initialize(instance, instance.ForestStoryProgress);
            if (story.intro != null && story.intro.PreviewOnGameplayReady) story.intro.BeginIntro(instance);
            return;
        }
        var intro = FindAnyObjectByType<NeoArrivalIntro>();
        if (intro != null && intro.PreviewOnGameplayReady)
        {
            if (instance == null)
                instance = new GameObject("Neo Intro Preview Flow").AddComponent<DemoBootstrap>();
            instance.StopAllCoroutines();
            instance.explorationPresentation = true;
            instance.forest = null;
            instance.room = null;
            instance.course = null;
            instance.controller = FindAnyObjectByType<Controller>();
            instance.currentObjective = "Llegada al bosque";
            instance.ShowGameHud();
            InputBlockedUntil = 0;
            intro.BeginIntro(instance);
            return;
        }
        if (instance != null) Destroy(instance.gameObject);
        IsPaused = false;
        InputBlockedUntil = 0;
        Time.timeScale = 1;
    }

#if UNITY_EDITOR
    // Unity 6000.6.7f1 crashes in SceneVisibilityState while the URP debug overlay
    // moves its polling object to DontDestroyOnLoad during Play Mode startup.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void PrepareEditorPreview()
    {
        if (Application.unityVersion == "6000.6.7f1")
            UnityEngine.Rendering.DebugManager.instance.enableRuntimeUI = false;
    }
#endif

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
#if !UNITY_EDITOR
        DontDestroyOnLoad(gameObject);
#endif
        SceneManager.sceneLoaded += OnSceneLoaded;
        BuildCanvas();
    }

    private void Start()
    {
        if (explorationPresentation) return;
        if (FindAnyObjectByType<NeoForestStoryDirector>() != null)
        {
            gameplayScene = NeoForestChapter.SceneName;
            currentScreen = "loading";
            StartCoroutine(PrepareGameplay());
            return;
        }
        AudioListener.volume = PlayerPrefs.GetFloat(OptionsPrefix + "volume", 1f);
        Screen.fullScreen = PlayerPrefs.GetInt(OptionsPrefix + "fullscreen", 1) == 1;
        if (FindAnyObjectByType<NeoForestChapter>() != null)
        {
            gameplayScene = NeoForestChapter.SceneName;
            currentScreen = "loading";
            SetPaused(true);
            StartCoroutine(PrepareGameplay());
            return;
        }
        if (File.Exists(SavePath)) TryReadSave(out _);
        SetPaused(true);
        SetControllerEnabled(false);
        StartCoroutine(ShowSplash());
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (currentScreen == "game") ShowPause();
            else if (currentScreen == "pause") Resume();
            else if (currentScreen == "controls" || currentScreen == "options") ReturnFromSubscreen();
            else if (currentScreen == "team") ShowPause();
        }

        if (currentScreen == "game") RefreshHud();
        if (toastFrame != null && toastFrame.gameObject.activeSelf && Time.unscaledTime >= toastUntil)
        {
            toastText.text = "";
            toastFrame.gameObject.SetActive(false);
        }
        if (currentScreen == "menu")
        {
            menuAnimationClock += Time.unscaledDeltaTime;
            if (menuCompanion != null && menuCompanionFrames != null && menuCompanionFrames.Length > 1 && menuAnimationClock >= .24f)
            {
                menuAnimationClock = 0f;
                menuFrame = (menuFrame + 1) % menuCompanionFrames.Length;
                menuCompanion.sprite = menuCompanionFrames[menuFrame];
            }
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (UseExplorationFlow)
        {
            // NeoExplorationScene starts the preview after the board is initialized.
            return;
        }
        StartCoroutine(RefreshSceneBindings());
    }

    private IEnumerator RefreshSceneBindings()
    {
        yield return null;
        controller = FindAnyObjectByType<Controller>();
        if (controller != null)
        {
            controller.ActiveChanged -= OnActiveChanged;
            controller.ActiveChanged += OnActiveChanged;
        }
        if (currentScreen == "loading") StartCoroutine(PrepareGameplay());
        else if (currentScreen == "game") SetControllerEnabled(true);
    }

    private IEnumerator PrepareGameplay()
    {
        yield return null;
        controller = FindAnyObjectByType<Controller>();
        if (controller == null)
        {
            ShowScreen("error");
            AddMessage("Algo salió mal", "No se encontró el controlador del nivel.", new Vector2(0, 150));
            AddChoices(new Vector2(0, -96), 552, ("VOLVER AL MENÚ", ShowMainMenu));
            yield break;
        }

        controller.ActiveChanged -= OnActiveChanged;
        controller.ActiveChanged += OnActiveChanged;
        var story = FindAnyObjectByType<NeoForestStoryDirector>();
        if (story != null)
        {
            if (story.Ready) yield break;
            forestStoryMode = true;
            explorationPresentation = false;
            forest = null; room = null; course = null;
            gameplayScene = NeoForestChapter.SceneName;
            ShowGameHud();
            story.Initialize(this, ForestStoryProgress);
            if (startArrivalIntro && story.intro != null) story.intro.BeginIntro(this);
            startArrivalIntro = false;
            SetControllerEnabled(true);
            SetPaused(false);
            yield break;
        }
        forest = FindAnyObjectByType<NeoForestChapter>();
        if (forest != null)
        {
            course = null; room = null;
            gameplayScene = NeoForestChapter.SceneName;
            ShowGameHud();
            forest.Initialize(this, forestProgress);
            var arrival = FindAnyObjectByType<NeoArrivalIntro>();
            if (arrival != null && (startArrivalIntro || arrival.PreviewOnGameplayReady))
                arrival.BeginIntro(this);
            startArrivalIntro = false;
            SetControllerEnabled(true);
            SetPaused(false);
            yield break;
        }
        room = controller.GetComponent<NeoFirstRoom>();
        if (room != null)
        {
            course = null;
            ShowGameHud();
            room.Initialize(this);
            SetControllerEnabled(true);
            SetPaused(false);
            yield break;
        }
        course = controller.GetComponent<DemoAdventureCourse>();
        if (course == null) course = controller.gameObject.AddComponent<DemoAdventureCourse>();
        course.Initialize(this, controller);
        ShowGameHud();
        if (checkpoint == "final")
        {
            FinishDemo();
            yield break;
        }
        SetControllerEnabled(true);
        SetPaused(false);
        if (!tutorialComplete) SetObjective("Habla con el guardabosques para recibir a Machop.");
        else SetObjective(ObjectiveForSavedProgress());
    }

    private IEnumerator ShowSplash()
    {
        ShowScreen("splash");
        AddTitle("NEO", new Vector2(0, 150));
        AddLabel("UNA AVENTURA POKÉMON", new Vector2(0, -30));
        Text press = NeoGbaUi.Label(content, "PULSA UNA TECLA", NeoGbaUi.Px, new Vector2(0, -300), new Vector2(1400, 90), NeoGbaUi.Gold, NeoGbaUi.GoldShadow);
        press.gameObject.AddComponent<NeoGbaMotion>().kind = NeoGbaMotion.Kind.Blink;
        float end = Time.unscaledTime + 2f;
        while (Time.unscaledTime < end && !Input.anyKeyDown && !Input.GetMouseButtonDown(0)) yield return null;
        if (currentScreen == "splash") ShowMainMenu();
    }

    private void BuildCanvas()
    {
        GameObject canvasObject = new GameObject("Demo Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);
        canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.pixelPerfect = true;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0f;

        if (FindAnyObjectByType<EventSystem>() == null)
        {
            GameObject events = new GameObject("Demo Event System", typeof(EventSystem), typeof(StandaloneInputModule));
            events.transform.SetParent(transform, false);
        }
    }

    private void ShowScreen(string name)
    {
        currentScreen = name;
        if (content != null) Destroy(content.gameObject);
        GameObject root = new GameObject(name + " Screen", typeof(RectTransform), typeof(Image));
        root.transform.SetParent(canvas.transform, false);
        content = root.GetComponent<RectTransform>();
        content.anchorMin = Vector2.zero;
        content.anchorMax = Vector2.one;
        content.offsetMin = Vector2.zero;
        content.offsetMax = Vector2.zero;
        // Over-world screens let the map show through, like a GBA text box or start menu;
        // the rest sit on the green menu pattern.
        Image background = root.GetComponent<Image>();
        bool dimmed = name == "storyChoice" || name == "pause" || name == "capture";
        bool overWorld = dimmed || name == "game" || name == "dialogue";
        background.color = dimmed ? new Color(.02f, .05f, .06f, .35f) : overWorld ? Color.clear : NeoGbaUi.Hex("2c5a44");
        background.raycastTarget = name != "game";
        if (!overWorld) NeoGbaUi.Pattern(content, "Pattern");
        menuCompanion = null;
        menuCompanionFrames = null;
        toastFrame = null;
        if (name == "menu") AddAnimatedBackdrop();
    }

    private void AddAnimatedBackdrop()
    {
        menuCompanionFrames = Resources.Load<NeoForestPortraits>("ForestPortraits")?.idle ?? Array.Empty<Sprite>();
        if (menuCompanionFrames.Length > 0)
            menuCompanion = AddSpriteImage(content, menuCompanionFrames[0], new Vector2(660f, -180f), new Vector2(252f, 252f));
        Sprite[] rangerFrames = Resources.LoadAll<Sprite>("Demo/Art/Ranger");
        if (rangerFrames.Length > 0)
            AddSpriteImage(content, rangerFrames[0], new Vector2(-660f, -174f), new Vector2(228f, 264f));
    }

    private void ShowMainMenu()
    {
        SetPaused(true);
        SetControllerEnabled(false);
        ShowScreen("menu");
        AddTitle("NEO", new Vector2(0, 336));
        AddLabel("Tu primera aventura en el Bosque del Cauce", new Vector2(0, 186));
        Button[] choices = AddChoices(new Vector2(0, -66), 552,
            ("JUGAR", () =>
            {
                if (File.Exists(SavePath)) ShowNewGameConfirmation();
                else StartNewGame();
            }),
            ("CONTINUAR", ContinueGame),
            ("OPCIONES", ShowOptions),
            ("SALIR", () => Application.Quit()));
        choices[1].interactable = HasSave() && !saveIsInvalid;
        statusText = AddHint(saveIsInvalid
            ? "Guardado incompatible o dañado. Se conserva; Jugar permite reemplazarlo."
            : Key("WASD") + " Mover  ·  " + Key("ESPACIO") + " Cambiar  ·  " + Key("E") + " Interactuar", new Vector2(0, -456), 1320, 1);
        EventSystem.current?.SetSelectedGameObject(choices[0].gameObject);
    }

    private void ShowNewGameConfirmation()
    {
        ShowScreen("new game confirmation");
        AddMessage("¿Empezar una partida nueva?", saveIsInvalid ? "El guardado existente no se pudo leer. ¿Quieres reemplazarlo?" : "Se reemplazará el progreso guardado.", new Vector2(0, 150));
        AddChoices(new Vector2(0, -138), 552, ("SÍ, EMPEZAR", StartNewGame), ("VOLVER", ShowMainMenu));
    }

    private void StartNewGame()
    {
        startArrivalIntro = true;
        gameplayScene = NeoForestChapter.SceneName;
        forestProgress = new NeoForestProgress();
        MedallionProgress = new NeoMedallionProgress();
        ForestStoryProgress = new NeoForestStoryProgress();
        forestStoryMode = true;
        checkpoint = "forest_entry";
        RoomTutorialStep = 0;
        saveIsInvalid = false;
        tutorialComplete = false;
        pikachuCaptured = false;
        bossDefeated = false;
        completedPuzzles.Clear();
        WriteSave(false);
        LoadGameplay();
    }

    private void ContinueGame()
    {
        startArrivalIntro = false;
        if (!TryReadSave(out DemoSave save))
        {
            saveIsInvalid = true;
            ShowMainMenu();
            return;
        }
        ApplySave(save);
        if (forestStoryMode && ForestStoryProgress.forestClosed)
        {
            ShowForestEnding();
            return;
        }
        LoadGameplay();
    }

    private void LoadGameplay()
    {
#if UNITY_EDITOR
        // Only the menu-to-game transition requires a persistent editor preview.
        if (gameObject.scene == SceneManager.GetActiveScene()) DontDestroyOnLoad(gameObject);
#endif
        SetPaused(true);
        SetControllerEnabled(false);
        ShowScreen("loading");
        AddLabel("Cargando la aventura…", Vector2.zero);
        StartCoroutine(LoadGameplayScene());
    }

    private IEnumerator LoadGameplayScene()
    {
        yield return null;
        if (Application.CanStreamedLevelBeLoaded(gameplayScene))
        {
            AsyncOperation operation = SceneManager.LoadSceneAsync(gameplayScene);
            while (operation != null && !operation.isDone) yield return null;
            yield break;
        }

        string scenePath = SceneManager.GetActiveScene().path;
        if (string.IsNullOrEmpty(scenePath))
        {
            StartCoroutine(PrepareGameplay());
            yield break;
        }
        AsyncOperation fallbackOperation = SceneManager.LoadSceneAsync(scenePath);
        while (fallbackOperation != null && !fallbackOperation.isDone) yield return null;
    }

    private void ApplySave(DemoSave save)
    {
        gameplayScene = save.version == 3 ? "DemoLevel1" : save.scene;
        forestProgress = save.forest;
        MedallionProgress = save.medallion ?? new NeoMedallionProgress();
        ForestStoryProgress = save.forestStory ?? new NeoForestStoryProgress();
        forestStoryMode = save.version == 5;
        checkpoint = save.checkpoint;
        RoomTutorialStep = save.roomTutorialStep;
        tutorialComplete = save.tutorialComplete;
        pikachuCaptured = save.pikachuCaptured;
        bossDefeated = save.bossDefeated;
        completedPuzzles.Clear();
        if (save.completedPuzzles != null)
            foreach (string id in save.completedPuzzles)
                if (!string.IsNullOrWhiteSpace(id)) completedPuzzles.Add(id);
    }

    private IEnumerator ShowDialogue(string[] lines, Action completed, string speaker = "GUARDABOSQUES")
    {
        ShowScreen("dialogue");
        SetPaused(true);
        Text line = AddTextBox(speaker, out Image arrow);
        foreach (string message in lines) yield return TypeLine(line, arrow, message);
        completed?.Invoke();
    }

    /// <summary>
    /// GBA text box: three lines at the bottom of the screen, an optional name plate on top
    /// and a ▼ that bobs once the line has finished typing.
    /// </summary>
    private Text AddTextBox(string speaker, out Image arrow)
    {
        const float boxWidth = 1776f, boxHeight = 270f;
        Image box = NeoGbaUi.Frame(content, "FrameDialogue", new Vector2(0, -384), new Vector2(boxWidth, boxHeight));
        if (!string.IsNullOrEmpty(speaker))
        {
            Image plate = NeoGbaUi.Frame(content, "FrameDialogue", new Vector2(-612, -204), new Vector2(552, 108));
            NeoGbaUi.Label(plate.transform, speaker, NeoGbaUi.Px, Vector2.zero, new Vector2(504, 78), NeoGbaUi.InkBlue, NeoGbaUi.InkShadow).horizontalOverflow = HorizontalWrapMode.Overflow;
        }
        arrow = NeoGbaUi.Icon(box.transform, "NextArrow", new Vector2(boxWidth / 2 - 72, -boxHeight / 2 + 54));
        arrow.gameObject.AddComponent<NeoGbaMotion>();
        return NeoGbaUi.Label(box.transform, "", NeoGbaUi.Px, new Vector2(0, -6), new Vector2(boxWidth - 120, 234), NeoGbaUi.Ink, NeoGbaUi.InkShadow, TextAnchor.UpperLeft);
    }

    /// <summary>Types one message letter by letter; E, Space or click finishes it, and again moves on.</summary>
    private IEnumerator TypeLine(Text line, Image arrow, string message)
    {
        arrow.enabled = false;
        line.text = "";
        yield return null;
        while (Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0)) yield return null;
        float typed = 0f;
        while (typed < message.Length)
        {
            if (AdvancePressed()) typed = message.Length;
            else typed += Time.unscaledDeltaTime * 48f;
            line.text = Typed(message, Mathf.Min(message.Length, Mathf.FloorToInt(typed)));
            yield return null;
        }
        arrow.enabled = true;
        while (!AdvancePressed()) yield return null;
        yield return null;
    }

    private static IEnumerator WaitUnscaled(float seconds)
    {
        float end = Time.unscaledTime + seconds;
        while (Time.unscaledTime < end) yield return null;
    }

    /// <summary>Capture sequence: the ball drops, shakes three times, clicks shut and registers the new partner.</summary>
    public void ShowCapture(string creature, string skill, Sprite[] frames, Action completed)
    {
        StartCoroutine(CaptureSequence(creature, skill, frames, completed));
    }

    private IEnumerator CaptureSequence(string creature, string skill, Sprite[] frames, Action completed)
    {
        SetPaused(true);
        SetControllerEnabled(false);
        ShowScreen("capture");
        const float ballPixel = NeoGbaUi.Px * 2f;
        Image ball = NeoGbaUi.Icon(content, "Ball", new Vector2(0, 600), ballPixel);
        RectTransform ballRect = ball.rectTransform;
        for (float y = 600f; y > 72f; y -= 48f)
        {
            ballRect.anchoredPosition = new Vector2(0, y);
            yield return WaitUnscaled(.016f);
        }
        ballRect.anchoredPosition = new Vector2(0, 72);
        yield return WaitUnscaled(.4f);
        for (int shake = 0; shake < 3; shake++)
        {
            foreach (float step in new[] { -1f, 1f, -1f, 0f })
            {
                ballRect.anchoredPosition = new Vector2(step * ballPixel, 72);
                yield return WaitUnscaled(.08f);
            }
            yield return WaitUnscaled(.5f);
        }
        // Click: three sparkles blink around the ball.
        foreach (Vector2 offset in new[] { new Vector2(-120, 114), new Vector2(120, 114), new Vector2(0, 168) })
        {
            Text sparkle = NeoGbaUi.Label(content, "*", NeoGbaUi.Px, new Vector2(0, 72) + offset, new Vector2(78, 78), NeoGbaUi.Gold, NeoGbaUi.GoldShadow);
            NeoGbaMotion blink = sparkle.gameObject.AddComponent<NeoGbaMotion>();
            blink.kind = NeoGbaMotion.Kind.Blink;
            blink.speed = 6f;
        }
        Text line = AddTextBox(null, out Image arrow);
        yield return TypeLine(line, arrow, "¡Ya está! ¡" + creature.ToUpperInvariant() + " fue capturado!");

        // Registration card: the new partner, animated, with what it can do in the world.
        ball.enabled = false;
        foreach (NeoGbaMotion motion in content.GetComponentsInChildren<NeoGbaMotion>())
            if (motion.kind == NeoGbaMotion.Kind.Blink) motion.gameObject.SetActive(false);
        Image card = NeoGbaUi.Frame(content, "FrameMenu", new Vector2(0, 96), new Vector2(1080, 360));
        if (frames != null && frames.Length > 0 && frames[0] != null)
        {
            Sprite first = frames[0];
            float pixel = Mathf.Max(1f, Mathf.Floor(216f / Mathf.Max(first.rect.width, first.rect.height)));
            Image portrait = NeoGbaUi.Node("Portrait", card.transform, new Vector2(-330, 0), first.rect.size * pixel, typeof(Image)).GetComponent<Image>();
            portrait.sprite = first;
            portrait.raycastTarget = false;
            NeoGbaMotion flipbook = portrait.gameObject.AddComponent<NeoGbaMotion>();
            flipbook.kind = NeoGbaMotion.Kind.Flipbook;
            flipbook.frames = frames;
            flipbook.speed = 5f;
        }
        NeoGbaUi.Label(card.transform, "NUEVO COMPAÑERO", NeoGbaUi.SmallPx, new Vector2(150, 96), new Vector2(660, 42), NeoGbaUi.InkBlue, NeoGbaUi.InkShadow, TextAnchor.MiddleLeft);
        NeoGbaUi.Label(card.transform, creature.ToUpperInvariant(), NeoGbaUi.Px * 2f, new Vector2(150, 12), new Vector2(660, 156), NeoGbaUi.Ink, NeoGbaUi.InkShadow, TextAnchor.MiddleLeft);
        NeoGbaUi.Label(card.transform, skill, NeoGbaUi.SmallPx, new Vector2(150, -96), new Vector2(660, 84), NeoGbaUi.Ink, NeoGbaUi.InkShadow, TextAnchor.MiddleLeft);
        yield return TypeLine(line, arrow, "Los datos de " + creature + " se registraron en el equipo.");
        completed?.Invoke();
    }

    private static bool AdvancePressed() => Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0);

    // The untyped rest stays in the string but transparent, so words never jump lines while typing.
    private static string Typed(string message, int visible) =>
        visible >= message.Length ? message : message.Substring(0, visible) + "<color=#00000000>" + message.Substring(visible) + "</color>";

    private void ShowGameHud()
    {
        SetPaused(false);
        ShowScreen("game");
        const float px = NeoGbaUi.Px, small = NeoGbaUi.SmallPx;

        // Team status plate, top left, like the GBA battle box: name, heart + PS bar, energy bar.
        // The heart is the one from the original Neo health bar.
        Image plate = NeoGbaUi.Frame(content, "FrameStatus", new Vector2(-660, 396), new Vector2(552, 252));
        partnerText = NeoGbaUi.Label(plate.transform, "", px, new Vector2(0, 66), new Vector2(480, 78), NeoGbaUi.Ink, NeoGbaUi.InkShadow, TextAnchor.MiddleLeft);
        roleText = NeoGbaUi.Label(plate.transform, "", small, new Vector2(0, 21), new Vector2(480, 42), NeoGbaUi.InkBlue, NeoGbaUi.InkShadow, TextAnchor.MiddleLeft);
        teamRows = NeoGbaUi.Node("Team Rows", plate.transform, Vector2.zero, Vector2.zero).gameObject;
        NeoGbaUi.Icon(teamRows.transform, "Heart", new Vector2(-222, -27), small);
        healthFill = NeoGbaUi.Bar(teamRows.transform, new Vector2(-30, -27), 300, NeoGbaUi.HpGreen);
        healthText = NeoGbaUi.Label(teamRows.transform, "", small, new Vector2(186, -27), new Vector2(120, 48), NeoGbaUi.Ink, NeoGbaUi.InkShadow, TextAnchor.MiddleRight);
        NeoGbaUi.Icon(teamRows.transform, "Energy", new Vector2(-222, -78), small);
        energyFill = NeoGbaUi.Bar(teamRows.transform, new Vector2(-30, -78), 300, NeoGbaUi.EnergyBlue);
        energyText = NeoGbaUi.Label(teamRows.transform, "", small, new Vector2(186, -78), new Vector2(120, 48), NeoGbaUi.Ink, NeoGbaUi.InkShadow, TextAnchor.MiddleRight);
        emptyTeamText = NeoGbaUi.Label(plate.transform, "", small, new Vector2(0, -51), new Vector2(480, 84), NeoGbaUi.Ink, NeoGbaUi.InkShadow, TextAnchor.MiddleLeft);

        // Objective, top right, in a leaf-green menu frame.
        Image objective = NeoGbaUi.Frame(content, "FrameMenu", new Vector2(486, 435), new Vector2(900, 162));
        NeoGbaUi.Icon(objective.transform, "Leaf", new Vector2(-390, 30));
        hudText = NeoGbaUi.Label(objective.transform, ObjectiveLabel(currentObjective), small, new Vector2(39, 0), new Vector2(750, 120), NeoGbaUi.Ink, NeoGbaUi.InkShadow, TextAnchor.MiddleLeft);

        AddHint(Key("WASD") + " Mover  ·  " + Key("ESPACIO") + " Controlar  ·  " + Key("1/2") + " Equipo  ·  " + Key("Clic") + " Atacar  ·  " +
                Key("E") + " Interactuar  ·  " + Key("ESC") + " Pausa", new Vector2(0, -477), 1584, 1);

        // Poké Ball counter under the status plate, a nod to the Pokeball Counter in Dungeons.
        ballCounter = NeoGbaUi.Frame(content, "FrameStatus", new Vector2(-822, 228), new Vector2(228, 84));
        NeoGbaUi.Icon(ballCounter.transform, "Ball", new Vector2(-54, 0), small);
        ballText = NeoGbaUi.Label(ballCounter.transform, "", px, new Vector2(36, 0), new Vector2(120, 78), NeoGbaUi.Ink, NeoGbaUi.InkShadow, TextAnchor.MiddleLeft);

        // Wild or boss battle box under the objective, visible only while an encounter is live nearby.
        enemyBox = NeoGbaUi.Frame(content, "FrameStatus", new Vector2(612, 246), new Vector2(600, 168));
        enemyName = NeoGbaUi.Label(enemyBox.transform, "", px, new Vector2(0, 33), new Vector2(528, 78), NeoGbaUi.Ink, NeoGbaUi.InkShadow, TextAnchor.MiddleLeft);
        enemyTag = NeoGbaUi.Label(enemyBox.transform, "", small, new Vector2(0, 33), new Vector2(528, 42), NeoGbaUi.InkRed, NeoGbaUi.InkShadow, TextAnchor.MiddleRight);
        enemyTagBlink = enemyTag.gameObject.AddComponent<NeoGbaMotion>();
        enemyTagBlink.kind = NeoGbaMotion.Kind.Blink;
        NeoGbaUi.Label(enemyBox.transform, "PS", small, new Vector2(-228, -33), new Vector2(72, 42), NeoGbaUi.InkRed, NeoGbaUi.InkShadow, TextAnchor.MiddleLeft);
        enemyFill = NeoGbaUi.Bar(enemyBox.transform, new Vector2(30, -33), 444, NeoGbaUi.HpGreen);
        enemies = FindObjectsByType<DemoBattleEnemy>(FindObjectsInactive.Include);

        toastFrame = NeoGbaUi.Frame(content, "FrameDark", new Vector2(0, -300), new Vector2(1320, 114));
        toastText = NeoGbaUi.Label(toastFrame.transform, "", small, Vector2.zero, new Vector2(1236, 84), NeoGbaUi.Gold, NeoGbaUi.PaperShadow);
        toastFrame.gameObject.SetActive(false);
        RefreshHud();
        room?.RefreshObjective();
        forest?.RefreshObjective();
        Canvas.ForceUpdateCanvases();
    }

    private void RefreshHud()
    {
        if (energyText == null || energyFill == null) return;
        if (controller == null) controller = FindAnyObjectByType<Controller>();
        RefreshEncounter();
        int balls = forest != null ? forest.TutorialBalls : 0;
        ballCounter.gameObject.SetActive(balls > 0);
        ballText.text = "×" + balls;
        PartnerAI partner = FindDisplayPartner();
        if (partner == null)
        {
            partnerText.text = "EXPLORADOR";
            roleText.text = "SIN COMPAÑERO";
            teamRows.SetActive(false);
            emptyTeamText.gameObject.SetActive(true);
            emptyTeamText.text = forestStoryMode ? "Habla con el anciano para formar equipo." : "Habla con el guardabosques para formar equipo.";
            return;
        }
        teamRows.SetActive(true);
        emptyTeamText.gameObject.SetActive(false);
        float ratio = partner.MAX_TIRERNESS <= 0f ? 0f : Mathf.Clamp01(partner.GetTirerness() / partner.MAX_TIRERNESS);
        NeoGbaUi.SetBar(energyFill, ratio);
        energyFill.color = ratio < .25f ? NeoGbaUi.HpRed : NeoGbaUi.EnergyBlue;
        DemoPartnerCombat combat = partner.GetComponent<DemoPartnerCombat>();
        string name = combat != null ? combat.DisplayName.ToUpperInvariant() : partner.name.ToUpperInvariant();
        bool controlled = controller != null && controller.Active == partner;
        partnerText.text = name;
        roleText.text = controlled ? "CONTROLANDO" : "COMPAÑERO";
        energyText.text = Mathf.CeilToInt(partner.GetTirerness()) + "%";
        BasicCombatScript health = partner.GetComponent<BasicCombatScript>();
        if (health != null)
        {
            float healthRatio = health.MaximumHealth <= 0f ? 0f : Mathf.Clamp01(health.CurrentHealth / health.MaximumHealth);
            NeoGbaUi.SetBar(healthFill, healthRatio);
            healthFill.color = NeoGbaUi.HealthColor(healthRatio);
            healthText.text = Mathf.CeilToInt(health.CurrentHealth) + "%";
        }
    }

    private void RefreshEncounter()
    {
        DemoBattleEnemy shown = null;
        float nearest = 8f;
        Transform focus = controller != null && controller.Active != null ? controller.Active.transform : null;
        if (focus != null && enemies != null)
            foreach (DemoBattleEnemy enemy in enemies)
            {
                if (enemy == null || !enemy.isActiveAndEnabled || !enemy.Engaged) continue;
                float distance = Vector2.Distance(focus.position, enemy.transform.position);
                if (distance < nearest) { nearest = distance; shown = enemy; }
            }
        enemyBox.gameObject.SetActive(shown != null);
        if (shown == null) return;
        float ratio = shown.MaximumHealth <= 0f ? 0f : Mathf.Clamp01(shown.CurrentHealth / shown.MaximumHealth);
        bool capturable = !shown.IsBoss && ratio <= .25f;
        enemyName.text = shown.DisplayName.ToUpperInvariant();
        enemyTag.text = shown.IsBoss ? "JEFE" : capturable ? "¡ATRÁPALO CON E!" : "SALVAJE";
        enemyTag.color = capturable ? NeoGbaUi.InkBlue : NeoGbaUi.InkRed;
        enemyTagBlink.enabled = capturable;
        if (!capturable) enemyTag.enabled = true;
        NeoGbaUi.SetBar(enemyFill, ratio);
        enemyFill.color = NeoGbaUi.HealthColor(ratio);
    }

    private PartnerAI FindDisplayPartner()
    {
        if (controller != null && controller.Active is PartnerAI activePartner) return activePartner;
        PartnerAI[] partners = FindObjectsByType<PartnerAI>();
        PartnerAI fallback = null;
        foreach (PartnerAI partner in partners)
        {
            if (controller != null && !controller.ContainsPartner(partner)) continue;
            fallback = partner;
            DemoPartnerCombat combat = partner.GetComponent<DemoPartnerCombat>();
            if (combat == null || combat.Species == DemoSpecies.Machop) return partner;
        }
        return fallback;
    }

    private void ShowPause()
    {
        SetPaused(true);
        ShowScreen("pause");
        // Start-menu style: the map stays visible and the options open on the right.
        Button[] choices = AddChoices(new Vector2(576, 276), 720,
            ("REANUDAR", Resume),
            ("EQUIPO", ShowTeam),
            ("CONTROLES", ShowControls),
            ("OPCIONES", ShowOptions),
            ("REINICIAR PUZZLE", ResetPuzzleAndResume),
            ("VOLVER AL MENÚ", ShowMainMenu));
        choices[4].interactable = (forest != null && forest.CanResetPuzzle) || room != null || (course != null && course.CanResetCurrentPuzzle());
        AddHint("PAUSA  ·  " + Key("ESC") + " Reanudar", new Vector2(-660, 477), 552, 1);
    }

    /// <summary>GBA party screen: one card per team member; choosing a card hands control to it.</summary>
    private void ShowTeam()
    {
        SetPaused(true);
        ShowScreen("team");
        AddLabel("EQUIPO", new Vector2(0, 432), 2f);
        if (controller == null) controller = FindAnyObjectByType<Controller>();
        List<PartnerAI> partners = controller != null ? controller.GetPartners() : new List<PartnerAI>();
        PlayerAI human = FindAnyObjectByType<PlayerAI>();
        const float row = 168f;
        float top = 264f;
        List<Button> cards = new List<Button>
        {
            AddTeamCard(new Vector2(0, top), SpriteOf(human), "EXPLORADOR", "Habla, interactúa y lanza Poké Balls.", null, null,
                controller != null && controller.Active is PlayerAI, true, () => { controller?.ReturnControlToHuman(); Resume(); })
        };
        for (int i = 0; i < partners.Count; i++)
        {
            PartnerAI partner = partners[i];
            int index = i;
            DemoPartnerCombat combat = partner.GetComponent<DemoPartnerCombat>();
            string name = combat != null ? combat.DisplayName.ToUpperInvariant() : partner.name.ToUpperInvariant();
            string skill = combat == null ? "" : combat.CanPushRocks ? "Empuja rocas con E." : combat.CanActivateRelays ? "Activa relés con E." : "";
            bool rested = controller == null || partner.GetTirerness() >= controller.RetryEnergyThreshold;
            if (!rested) skill = "Descansando: vuelve con " + Mathf.CeilToInt(controller.RetryEnergyThreshold) + "% de energía.";
            cards.Add(AddTeamCard(new Vector2(0, top - (i + 1) * row), SpriteOf(partner), name, skill, (i + 1).ToString(), partner,
                controller != null && controller.Active == partner, rested, () => SelectTeamMember(index)));
        }
        AddChoices(new Vector2(0, top - cards.Count * row - 36f), 552, ("VOLVER", ShowPause));
        EventSystem.current?.SetSelectedGameObject(cards[0].gameObject);
    }

    private static Sprite SpriteOf(Component actor)
    {
        SpriteRenderer renderer = actor != null ? actor.GetComponentInChildren<SpriteRenderer>() : null;
        return renderer != null ? renderer.sprite : null;
    }

    private Button AddTeamCard(Vector2 position, Sprite sprite, string name, string detail, string key, PartnerAI partner, bool controlled, bool available, Action action)
    {
        RectTransform rect = NeoGbaUi.Node(name + " Card", content, position, new Vector2(1320, 156), typeof(Image), typeof(Button));
        rect.GetComponent<Image>().color = Color.clear;
        // The controlled member gets the green menu frame, like the highlighted slot of a GBA party.
        Image panel = NeoGbaUi.Frame(rect, controlled ? "FrameMenu" : "FrameStatus", new Vector2(36, 0), new Vector2(1248, 156));
        if (sprite != null)
        {
            float pixel = Mathf.Max(1f, Mathf.Floor(144f / Mathf.Max(sprite.rect.width, sprite.rect.height)));
            Image portrait = NeoGbaUi.Node("Portrait", panel.transform, new Vector2(-528, 0), sprite.rect.size * pixel, typeof(Image)).GetComponent<Image>();
            portrait.sprite = sprite;
            portrait.raycastTarget = false;
        }
        if (key != null)
        {
            Image chip = NeoGbaUi.Frame(panel.transform, "Key", new Vector2(-462, -42), new Vector2(54, 54));
            NeoGbaUi.Label(chip.transform, key, NeoGbaUi.SmallPx * 2f, Vector2.zero, new Vector2(54, 54), NeoGbaUi.Paper, Color.clear);
        }
        NeoGbaUi.Label(panel.transform, name, NeoGbaUi.Px, new Vector2(-168, 33), new Vector2(480, 78), NeoGbaUi.Ink, NeoGbaUi.InkShadow, TextAnchor.MiddleLeft);
        if (controlled) NeoGbaUi.Label(panel.transform, "CONTROLANDO", NeoGbaUi.SmallPx, new Vector2(-36, 33), new Vector2(696, 42), NeoGbaUi.InkRed, NeoGbaUi.InkShadow, TextAnchor.MiddleRight);
        NeoGbaUi.Label(panel.transform, detail, NeoGbaUi.SmallPx, new Vector2(-48, -33), new Vector2(720, 42), NeoGbaUi.InkBlue, NeoGbaUi.InkShadow, TextAnchor.MiddleLeft);
        if (partner != null)
        {
            BasicCombatScript health = partner.GetComponent<BasicCombatScript>();
            float healthRatio = health == null || health.MaximumHealth <= 0f ? 1f : Mathf.Clamp01(health.CurrentHealth / health.MaximumHealth);
            float energyRatio = partner.MAX_TIRERNESS <= 0f ? 0f : Mathf.Clamp01(partner.GetTirerness() / partner.MAX_TIRERNESS);
            NeoGbaUi.Icon(panel.transform, "Heart", new Vector2(342, 30), NeoGbaUi.SmallPx);
            Image hp = NeoGbaUi.Bar(panel.transform, new Vector2(480, 30), 228, NeoGbaUi.HealthColor(healthRatio));
            NeoGbaUi.SetBar(hp, healthRatio);
            NeoGbaUi.Icon(panel.transform, "Energy", new Vector2(342, -30), NeoGbaUi.SmallPx);
            Image energy = NeoGbaUi.Bar(panel.transform, new Vector2(480, -30), 228, energyRatio < .25f ? NeoGbaUi.HpRed : NeoGbaUi.EnergyBlue);
            NeoGbaUi.SetBar(energy, energyRatio);
        }
        Image cursor = NeoGbaUi.Icon(rect, "Cursor", new Vector2(-630, 0));
        Button button = rect.GetComponent<Button>();
        button.targetGraphic = panel;
        ColorBlock colors = button.colors;
        colors.normalColor = colors.highlightedColor = colors.selectedColor = Color.white;
        colors.pressedColor = new Color(.85f, .85f, .85f);
        colors.disabledColor = new Color(.7f, .7f, .7f, .85f);
        colors.fadeDuration = 0f;
        button.colors = colors;
        button.interactable = available;
        button.onClick.AddListener(() => action());
        rect.gameObject.AddComponent<NeoGbaChoice>().cursor = cursor;
        cursor.enabled = false;
        return button;
    }

    private void SelectTeamMember(int index)
    {
        if (controller == null) return;
        // Controller toggles back to the human when a different partner is requested mid-control.
        if (controller.Active is PartnerAI) controller.ReturnControlToHuman();
        controller.SelectPartnerByIndex(index);
        Resume();
    }

    private void ResetPuzzleAndResume()
    {
        if (forest != null) forest.ResetPuzzle();
        else if (room != null) room.ResetRoom();
        else if (course != null) course.ResetCurrentPuzzle();
        Resume();
    }

    private void ShowControls()
    {
        previousScreen = currentScreen;
        ShowScreen("controls");
        AddLabel("CONTROLES", new Vector2(0, 396), 2f);
        Image panel = NeoGbaUi.Frame(content, "FrameDialogue", new Vector2(0, 66), new Vector2(1560, 528));
        (string key, string action)[] rows =
        {
            ("WASD", "Moverse"), ("ESPACIO", "Controlar / llamar al compañero"), ("CLIC", "Atacar hacia el cursor"),
            ("E", "Interactuar"), ("1 / 2", "Elegir compañero"), ("ESC", "Pausa"),
        };
        for (int i = 0; i < rows.Length; i++)
        {
            float y = 195 - i * 78;
            NeoGbaUi.Label(panel.transform, rows[i].key, NeoGbaUi.Px, new Vector2(-414, y), new Vector2(420, 78), NeoGbaUi.InkBlue, NeoGbaUi.InkShadow, TextAnchor.MiddleRight);
            NeoGbaUi.Label(panel.transform, rows[i].action, NeoGbaUi.Px, new Vector2(288, y), new Vector2(936, 78), NeoGbaUi.Ink, NeoGbaUi.InkShadow, TextAnchor.MiddleLeft);
        }
        AddChoices(new Vector2(0, -330), 552, ("VOLVER", ReturnFromSubscreen));
    }

    private void ShowOptions()
    {
        previousScreen = currentScreen;
        ShowScreen("options");
        AddLabel("OPCIONES", new Vector2(0, 396), 2f);
        Image panel = NeoGbaUi.Frame(content, "FrameMenu", new Vector2(0, 120), new Vector2(1440, 264));
        NeoGbaUi.Label(panel.transform, "VOLUMEN", NeoGbaUi.Px, new Vector2(-330, 48), new Vector2(660, 78), NeoGbaUi.Ink, NeoGbaUi.InkShadow, TextAnchor.MiddleLeft);
        Slider volume = AddSlider(panel.transform, new Vector2(366, 48));
        volume.value = PlayerPrefs.GetFloat(OptionsPrefix + "volume", 1f);
        volume.onValueChanged.AddListener(value => { AudioListener.volume = value; PlayerPrefs.SetFloat(OptionsPrefix + "volume", value); });
        NeoGbaUi.Label(panel.transform, "PANTALLA COMPLETA", NeoGbaUi.Px, new Vector2(-330, -48), new Vector2(660, 78), NeoGbaUi.Ink, NeoGbaUi.InkShadow, TextAnchor.MiddleLeft);
        Toggle fullscreen = AddToggle(panel.transform, new Vector2(366, -48));
        fullscreen.isOn = PlayerPrefs.GetInt(OptionsPrefix + "fullscreen", 1) == 1;
        fullscreen.onValueChanged.AddListener(value =>
        {
            Screen.fullScreen = value;
            PlayerPrefs.SetInt(OptionsPrefix + "fullscreen", value ? 1 : 0);
        });
        Button back = AddChoices(new Vector2(0, -168), 552, ("VOLVER", ReturnFromSubscreen))[0];
        EventSystem.current?.SetSelectedGameObject(volume.gameObject);
        back.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = fullscreen };
        fullscreen.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = volume, selectOnDown = back };
        volume.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnDown = fullscreen };
    }

    private void ReturnFromSubscreen()
    {
        if (previousScreen == "pause") ShowPause();
        else ShowMainMenu();
    }

    private void Resume()
    {
        InputBlockedUntil = Time.unscaledTime + .2f;
        ShowGameHud();
        SetControllerEnabled(true);
        SetPaused(false);
    }

    public void CheckpointReached(string id)
    {
        checkpoint = string.IsNullOrWhiteSpace(id) ? "checkpoint" : id;
        WriteSave(tutorialComplete);
        ShowToast("Punto de control guardado.");
    }

    public bool IsPuzzleComplete(string id) => completedPuzzles.Contains(id);

    public void MarkPuzzleComplete(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return;
        completedPuzzles.Add(id);
        WriteSave(tutorialComplete);
    }

    public void MarkPikachuCaptured()
    {
        pikachuCaptured = true;
        WriteSave(tutorialComplete);
    }

    public void MarkBossDefeated()
    {
        bossDefeated = true;
        WriteSave(tutorialComplete);
    }

    public void StartRangerDialogue()
    {
        if (currentScreen != "game" || tutorialComplete) return;
        SetPaused(true);
        SetControllerEnabled(false);
        string[] lines = {
            "Un desprendimiento bloqueó el paso al campamento. Al otro lado, un Electrode alterado mantiene peligrosa la zona.",
            "Te presto a Machop. Controlalo directamente para mover las rocas y despejar el sendero.",
            "Usa WASD para caminar y ESPACIO para alternar entre tu personaje y Machop. El personaje queda a salvo mientras lo controlas.",
            "La energía de Machop baja más rápido cuanto más lejos esté de ti. Al llegar a cero vuelve; recupera energía cerca tuyo y podrás elegirlo otra vez al 25 %.",
            "En combate, apunta con el mouse y haz clic para atacar. Pulsa E para interactuar con objetos y personas."
        };
        StartCoroutine(ShowDialogue(lines, () =>
        {
            tutorialComplete = true;
            saveIsInvalid = false;
            WriteSave(true);
            ShowGameHud();
            SetControllerEnabled(true);
            SetPaused(false);
            if (course != null) course.TutorialFinished();
        }));
    }

    public void ReceiveRoomCompanion(int step)
    {
        tutorialComplete = true;
        RoomTutorialStep = step;
        CheckpointReached("machop_recibido");
    }

    public void ShowRoomDialogue(string[] lines, Action completed, string speaker = "GUARDABOSQUES")
    {
        SetPaused(true);
        SetControllerEnabled(false);
        StartCoroutine(ShowDialogue(lines, () => {
            ShowGameHud();
            InputBlockedUntil = Time.unscaledTime + .2f;
            SetControllerEnabled(true);
            SetPaused(false);
            completed?.Invoke();
        }, speaker));
    }

    public void ShowToast(string message)
    {
        if (toastText == null || toastFrame == null || currentScreen != "game") return;
        toastText.text = message;
        toastFrame.gameObject.SetActive(true);
        toastUntil = Time.unscaledTime + 2.6f;
    }

    public void ShowStoryChoice(string speaker, string message, string yesLabel, Action yes, string noLabel, Action no)
    {
        SetPaused(true);
        SetControllerEnabled(false);
        ShowScreen("storyChoice");
        AddMessage(speaker, message, new Vector2(0, 180));
        bool chosen = false;
        void Choose(Action action)
        {
            if (chosen) return;
            chosen = true;
            ShowGameHud();
            InputBlockedUntil = Time.unscaledTime + .2f;
            SetControllerEnabled(true);
            SetPaused(false);
            action?.Invoke();
        }
        AddChoices(new Vector2(0, -90), 900, (yesLabel, () => Choose(yes)), (noLabel, () => Choose(no)));
    }

    public void CancelStoryPresentation()
    {
        StopAllCoroutines();
        ShowGameHud();
        SetControllerEnabled(true);
        SetPaused(false);
        InputBlockedUntil = Time.unscaledTime + .2f;
    }

    public void SaveForestStory(NeoForestStoryProgress progress)
    {
        ForestStoryProgress = progress;
        forestStoryMode = true;
        gameplayScene = NeoForestChapter.SceneName;
        if (!explorationPresentation) WriteSave(false);
    }

    public void ShowDefeat()
    {
        if (currentScreen != "game") return;
        SetPaused(true);
        SetControllerEnabled(false);
        ShowScreen("defeat");
        AddMessage("EL EQUIPO NECESITA DESCANSAR", "El punto de control conserva el avance de la aventura.", new Vector2(0, 150));
        AddChoices(new Vector2(0, -138), 552, ("REINTENTAR", RestartAtCheckpoint), ("MENÚ PRINCIPAL", ShowMainMenu));
    }

    private void RestartAtCheckpoint()
    {
        if (forest != null) forest.RestoreCheckpoint();
        else if (room != null) room.ResetRoom();
        else if (course != null) course.RestoreCheckpoint();
        ShowGameHud();
        SetControllerEnabled(true);
        SetPaused(false);
    }

    public void SetObjective(string objective)
    {
        currentObjective = objective;
        if (hudText != null) hudText.text = ObjectiveLabel(objective);
    }

    private static string ObjectiveLabel(string objective) => NeoGbaUi.Colored("OBJETIVO", NeoGbaUi.InkBlue) + "\n" + objective;

    public void ShowForestEnding()
    {
        if (!ForestStoryProgress.forestClosed) return;
        SetPaused(true);
        SetControllerEnabled(false);
        ShowScreen("forestEnding");
        NeoForestAudio.Ending();
        AddLabel("BOSQUE DEL CAUCE", new Vector2(0, 414), 2f);
        AddMessage("El estrecho", NeoForestScript.Rescue(ForestStoryProgress.rescueDecision), new Vector2(0, 192));
        AddMessage("El colgante", NeoForestScript.Medallion(ForestStoryProgress.medallionDecision), new Vector2(0, -66));
        AddHint("Al otro lado del bosque suena la primera campana de la academia.", new Vector2(0, -264), 1464);
        AddChoices(new Vector2(0, -414), 690, ("CRÉDITOS", ShowForestCredits));
    }

    private void ShowForestCredits()
    {
        ShowScreen("forestCredits");
        AddTitle("NEO", new Vector2(0, 360));
        AddLabel("Bosque del Cauce", new Vector2(0, 207));
        AddMessage("Equipo de NEO", "Diseño y desarrollo del capítulo · NEO    /    Motor · Unity", new Vector2(0, 30));
        AddLabel("Gracias por jugar", new Vector2(0, -147));
        AddChoices(new Vector2(0, -339), 810,
            ("MENÚ PRINCIPAL", ShowMainMenu), ("VOLVER A JUGAR", ShowNewGameConfirmation));
    }

    public void FinishDemo()
    {
        CheckpointReached("final");
        SetPaused(true);
        ShowScreen("ending");
        AddLabel("¡CAMINO DESPEJADO!", new Vector2(0, 390), 2f);
        AddMessage("¡Gracias por jugar!", "El campamento vuelve a estar a salvo. Gracias por jugar la demo.", new Vector2(0, 150));
        AddChoices(new Vector2(0, -138), 552, ("VOLVER A JUGAR", StartNewGame), ("MENÚ PRINCIPAL", ShowMainMenu));
    }

    public void SaveForest(NeoForestProgress progress)
    {
        gameplayScene = NeoForestChapter.SceneName;
        forestProgress = progress;
        checkpoint = progress.checkpoint;
        pikachuCaptured = progress.stage >= NeoForestStage.Captured;
        bossDefeated = progress.stage >= NeoForestStage.BossDefeated;
        WriteSave(progress.stage >= NeoForestStage.Helping);
    }

    public bool TryCollectMedallion()
    {
        if (!MedallionProgress.TryCollect()) return false;
        SaveMedallionProgress();
        return true;
    }

    public void AcceptMedallionQuest()
    {
        if (MedallionProgress.Accepted) return;
        MedallionProgress.Accept();
        SaveMedallionProgress();
    }

    public bool TryReturnMedallion()
    {
        if (!MedallionProgress.TryReturn()) return false;
        ForestStoryProgress.ReturnedMedallion();
        NeoForestAudio.Pendant();
        SaveMedallionProgress();
        return true;
    }

    private void SaveMedallionProgress()
    {
        // Direct scene previews must never overwrite the player's real save.
        if (!explorationPresentation) WriteSave(false);
    }

    private void WriteSave(bool tutorialComplete)
    {
        if (tutorialComplete) this.tutorialComplete = true;
        DemoSave save = new DemoSave
        {
            version = gameplayScene == NeoForestChapter.SceneName ? (forestStoryMode ? 5 : 4) : 3,
            scene = gameplayScene,
            forest = gameplayScene == NeoForestChapter.SceneName ? forestProgress : null,
            medallion = MedallionProgress,
            forestStory = forestStoryMode ? ForestStoryProgress : null,
            checkpoint = checkpoint,
            roomTutorialStep = RoomTutorialStep,
            tutorialComplete = this.tutorialComplete,
            completedPuzzles = new List<string>(completedPuzzles).ToArray(),
            pikachuCaptured = pikachuCaptured,
            bossDefeated = bossDefeated
        };
        string path = SavePath;
        string temporary = path + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(temporary, JsonUtility.ToJson(save, true));
            if (File.Exists(path)) File.Replace(temporary, path, null);
            else File.Move(temporary, path);
            saveIsInvalid = false;
        }
        catch (Exception exception)
        {
            Debug.LogError("No se pudo guardar la partida de la demo: " + exception.Message);
        }
    }

    private bool TryReadSave(out DemoSave save)
    {
        save = null;
        if (saveIsInvalid || !File.Exists(SavePath)) return false;
        try
        {
            save = JsonUtility.FromJson<DemoSave>(File.ReadAllText(SavePath));
            if (save == null || (save.version != 3 && save.version != 4 && save.version != 5) || string.IsNullOrWhiteSpace(save.checkpoint)) throw new InvalidDataException("El guardado anterior no es compatible con este mapa o está dañado.");
            if (save.version == 5 && (save.scene != NeoForestChapter.SceneName || save.forestStory == null || !save.forestStory.IsValid))
                throw new InvalidDataException("Progreso de historia incompatible.");
            if (save.version == 4 && (save.scene != NeoForestChapter.SceneName || save.forest == null || !save.forest.IsValid() || save.checkpoint != save.forest.checkpoint))
                throw new InvalidDataException("Progreso de capítulo incompatible.");
            if (save.version == 3 && save.checkpoint != "inicio" && save.checkpoint != "machop_recibido" && save.checkpoint != "paso01_salida") throw new InvalidDataException("Punto de control incompatible con este mapa.");
            if (save.completedPuzzles == null) save.completedPuzzles = Array.Empty<string>();
            if (save.medallion != null && !save.medallion.IsValid)
                throw new InvalidDataException("Progreso del colgante incompatible.");
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogWarning("El guardado de la demo no se pudo leer; se conserva para revisión. " + exception.Message);
            saveIsInvalid = true;
            return false;
        }
    }

    private bool HasSave() => File.Exists(SavePath) && !saveIsInvalid;
    private static string SavePath => Environment.GetEnvironmentVariable("NEO_DEMO_SAVE_PATH") ?? Path.Combine(Application.persistentDataPath, SaveFileName);

    private void SetPaused(bool paused)
    {
        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
    }

    private void SetControllerEnabled(bool enabled)
    {
        if (controller == null) controller = FindAnyObjectByType<Controller>();
        if (controller == null) return;
        controller.enabled = enabled;
        if (enabled) OnActiveChanged(controller.Active);
    }

    private string ObjectiveForSavedProgress()
    {
        if (!completedPuzzles.Contains("puzzle1")) return "Controla a Machop y coloca la primera roca sobre la placa.";
        if (!completedPuzzles.Contains("puzzle2")) return "Coloca la roca de la segunda cámara sobre la placa.";
        if (!completedPuzzles.Contains("puzzle3")) return "Coloca las dos rocas sobre sus placas.";
        if (!pikachuCaptured) return "Debilita a Pikachu y acércate para capturarlo.";
        if (!bossDefeated) return "Derrota a Electrode con Machop o Pikachu.";
        return "Llega al campamento y habla con el guardabosques.";
    }

    private void OnActiveChanged(Controllable active)
    {
        if (energyText != null) RefreshHud();
    }

    private static string Key(string key) => NeoGbaUi.Colored(key, NeoGbaUi.Gold);

    /// <summary>Big gold logo text with a dark pixel outline and drop shadow.</summary>
    private void AddTitle(string value, Vector2 position)
    {
        float pixel = NeoGbaUi.Px * 4f;
        Text title = NeoGbaUi.Label(content, value, pixel, position, new Vector2(1600, 240), NeoGbaUi.Gold, Color.clear);
        Outline outline = title.gameObject.AddComponent<Outline>();
        outline.effectColor = NeoGbaUi.Hex("203828");
        outline.effectDistance = new Vector2(NeoGbaUi.Px, -NeoGbaUi.Px);
        Shadow drop = title.gameObject.AddComponent<Shadow>();
        drop.effectColor = NeoGbaUi.Hex("142418");
        drop.effectDistance = new Vector2(NeoGbaUi.Px * 2f, -NeoGbaUi.Px * 2f);
    }

    /// <summary>White text over the menu pattern; <paramref name="scale"/> multiplies the base pixel size.</summary>
    private Text AddLabel(string value, Vector2 position, float scale = 1f)
    {
        float pixel = NeoGbaUi.Px * scale;
        return NeoGbaUi.Label(content, value, pixel, position, new Vector2(1680, 26f * pixel), NeoGbaUi.Paper, NeoGbaUi.PaperShadow);
    }

    /// <summary>Text box with a heading and a smaller body, used by confirmations, defeat and ending.</summary>
    private void AddMessage(string heading, string body, Vector2 position)
    {
        Image box = NeoGbaUi.Frame(content, "FrameDialogue", position, new Vector2(1320, 240));
        NeoGbaUi.Label(box.transform, heading, NeoGbaUi.Px, new Vector2(0, 42), new Vector2(1236, 78), NeoGbaUi.Ink, NeoGbaUi.InkShadow);
        NeoGbaUi.Label(box.transform, body, NeoGbaUi.SmallPx, new Vector2(0, -42), new Vector2(1236, 84), NeoGbaUi.InkBlue, NeoGbaUi.InkShadow);
    }

    /// <summary>Dark one or two line strip for control reminders and status notes.</summary>
    private Text AddHint(string message, Vector2 position, float width, int lines = 2)
    {
        float textHeight = lines * 13f * NeoGbaUi.SmallPx;
        Image frame = NeoGbaUi.Frame(content, "FrameDark", position, new Vector2(width, textHeight + 39f));
        return NeoGbaUi.Label(frame.transform, message, NeoGbaUi.SmallPx, Vector2.zero, new Vector2(width - 72, textHeight), NeoGbaUi.Paper, NeoGbaUi.PaperShadow);
    }

    /// <summary>
    /// GBA menu: a leaf-green frame with one option per row and a ▶ cursor on the selected one.
    /// Keyboard, gamepad and mouse all move the same cursor through the EventSystem.
    /// </summary>
    private Button[] AddChoices(Vector2 center, float width, params (string label, Action action)[] items)
    {
        const float row = 84f;
        Image frame = NeoGbaUi.Frame(content, "FrameMenu", center, new Vector2(width, items.Length * row + 60f));
        Button[] buttons = new Button[items.Length];
        float rowWidth = width - 48f;
        for (int i = 0; i < items.Length; i++)
        {
            (string label, Action action) = items[i];
            RectTransform rect = NeoGbaUi.Node(label + " Button", frame.transform, new Vector2(0, (items.Length - 1) * row / 2f - i * row), new Vector2(rowWidth, row - 6f), typeof(Image), typeof(Button));
            rect.GetComponent<Image>().color = Color.clear;
            Text text = NeoGbaUi.Label(rect, label, NeoGbaUi.Px, Vector2.zero, Vector2.zero, NeoGbaUi.Ink, NeoGbaUi.InkShadow, TextAnchor.MiddleLeft);
            text.rectTransform.anchorMin = Vector2.zero;
            text.rectTransform.anchorMax = Vector2.one;
            text.rectTransform.offsetMin = new Vector2(66, 0);
            text.rectTransform.offsetMax = Vector2.zero;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            Image cursor = NeoGbaUi.Icon(rect, "Cursor", new Vector2(-rowWidth / 2f + 30f, 0));
            Button button = rect.GetComponent<Button>();
            button.targetGraphic = text;
            ColorBlock colors = button.colors;
            colors.normalColor = colors.highlightedColor = colors.selectedColor = Color.white;
            colors.pressedColor = new Color(.75f, .75f, .75f);
            colors.disabledColor = new Color(1f, 1f, 1f, .4f);
            colors.fadeDuration = 0f;
            button.colors = colors;
            button.onClick.AddListener(() => action());
            rect.gameObject.AddComponent<NeoGbaChoice>().cursor = cursor;
            cursor.enabled = false;
            buttons[i] = button;
        }
        // Select the first option the player can use, like the cursor starting at the top of a GBA menu.
        foreach (Button button in buttons)
        {
            if (!button.interactable) continue;
            EventSystem.current?.SetSelectedGameObject(button.gameObject);
            break;
        }
        return buttons;
    }

    private Image AddSpriteImage(Transform parent, Sprite sprite, Vector2 position, Vector2 dimensions)
    {
        Image image = NeoGbaUi.Node("Artwork", parent, position, dimensions, typeof(Image)).GetComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;
        return image;
    }

    private Slider AddSlider(Transform parent, Vector2 position)
    {
        RectTransform rect = NeoGbaUi.Node("Volume Slider", parent, position, new Vector2(456, 72), typeof(Slider));
        Image fill = NeoGbaUi.Bar(rect, Vector2.zero, 384, NeoGbaUi.HpGreen);
        RectTransform fillRect = fill.rectTransform;
        RectTransform track = (RectTransform)fillRect.parent;
        // The slider drives the fill through anchors, so it spans the bar's inner area.
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = new Vector2(0f, 1f);
        fillRect.offsetMin = new Vector2(2f * NeoGbaUi.Px, 2f * NeoGbaUi.Px);
        fillRect.offsetMax = new Vector2(-2f * NeoGbaUi.Px, -2f * NeoGbaUi.Px);
        RectTransform handleArea = NeoGbaUi.Node("Handle Area", track, Vector2.zero, Vector2.zero);
        handleArea.anchorMin = Vector2.zero;
        handleArea.anchorMax = Vector2.one;
        handleArea.offsetMin = handleArea.offsetMax = Vector2.zero;
        Image handle = NeoGbaUi.Frame(handleArea, "Key", Vector2.zero, new Vector2(36, 60));
        handle.raycastTarget = true;
        Image cursor = NeoGbaUi.Icon(rect, "Cursor", new Vector2(-258, 0));
        Slider slider = rect.GetComponent<Slider>();
        slider.fillRect = fillRect;
        slider.handleRect = handle.rectTransform;
        slider.targetGraphic = handle;
        slider.minValue = 0;
        slider.maxValue = 1;
        slider.wholeNumbers = false;
        slider.direction = Slider.Direction.LeftToRight;
        rect.gameObject.AddComponent<NeoGbaChoice>().cursor = cursor;
        cursor.enabled = false;
        return slider;
    }

    private Toggle AddToggle(Transform parent, Vector2 position)
    {
        RectTransform rect = NeoGbaUi.Node("Fullscreen Toggle", parent, position, new Vector2(456, 72), typeof(Image), typeof(Toggle));
        rect.GetComponent<Image>().color = Color.clear;
        Image box = NeoGbaUi.Frame(rect, "Key", new Vector2(-162, 0), new Vector2(60, 60));
        Image check = NeoGbaUi.Node("Check", box.transform, Vector2.zero, new Vector2(24, 24), typeof(Image)).GetComponent<Image>();
        check.color = NeoGbaUi.HpGreen;
        check.raycastTarget = false;
        Text state = NeoGbaUi.Label(rect, "", NeoGbaUi.Px, new Vector2(66, 0), new Vector2(300, 78), NeoGbaUi.Ink, NeoGbaUi.InkShadow, TextAnchor.MiddleLeft);
        Image cursor = NeoGbaUi.Icon(rect, "Cursor", new Vector2(-258, 0));
        Toggle toggle = rect.GetComponent<Toggle>();
        toggle.targetGraphic = box;
        toggle.graphic = check;
        toggle.onValueChanged.AddListener(on => state.text = on ? "SÍ" : "NO");
        toggle.isOn = false;
        state.text = "NO";
        rect.gameObject.AddComponent<NeoGbaChoice>().cursor = cursor;
        cursor.enabled = false;
        return toggle;
    }
}
