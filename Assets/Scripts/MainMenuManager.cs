using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class MainMenuManager : MonoBehaviour
{
    private Font _serifFont;
    private GameObject mainPanel;
    private GameObject settingsPanel;
    private bool _settingsCreated;
    private string _rebindingAction;
    private Text _rebindingKeyText;

    private void Awake()
    {
        _serifFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        SetupCanvas();
        EnsureMainCamera();
        CreateUI();
        ForceWhiteText();
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        ForceWhiteText();
    }

    private void SetupCanvas()
    {
        Canvas canvas = GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
    }

    private void EnsureMainCamera()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camGO = new GameObject("MainCamera");
            camGO.tag = "MainCamera";
            cam = camGO.AddComponent<Camera>();
            camGO.AddComponent<AudioListener>();
        }
        cam.backgroundColor = new Color(0.06f, 0.03f, 0.1f);
        cam.clearFlags = CameraClearFlags.SolidColor;
    }

    private void CreateUI()
    {
        Font font = _serifFont;

        GameObject bg = new GameObject("Background", typeof(RectTransform), typeof(Image));
        bg.transform.SetParent(transform, false);
        RectTransform bgRT = bg.GetComponent<RectTransform>();
        bgRT.anchorMin = Vector2.zero;
        bgRT.anchorMax = Vector2.one;
        bgRT.offsetMin = Vector2.zero;
        bgRT.offsetMax = Vector2.zero;
        bg.GetComponent<Image>().color = new Color(0.06f, 0.03f, 0.1f, 1f);

        mainPanel = new GameObject("MainPanel", typeof(RectTransform));
        mainPanel.transform.SetParent(transform, false);
        RectTransform mpRT = mainPanel.GetComponent<RectTransform>();
        mpRT.anchorMin = Vector2.zero;
        mpRT.anchorMax = Vector2.one;
        mpRT.offsetMin = Vector2.zero;
        mpRT.offsetMax = Vector2.zero;

        GameObject titleObj = new GameObject("TitleText", typeof(RectTransform), typeof(Text));
        titleObj.transform.SetParent(mainPanel.transform, false);
        RectTransform titleRT = titleObj.GetComponent<RectTransform>();
        titleRT.anchorMin = new Vector2(0.5f, 0.5f);
        titleRT.anchorMax = new Vector2(0.5f, 0.5f);
        titleRT.anchoredPosition = new Vector2(0, 300);
        titleRT.sizeDelta = new Vector2(1000, 100);
        Text titleText = titleObj.GetComponent<Text>();
        titleText.text = "WHITE DESTROYER";
        titleText.fontSize = 80;
        titleText.font = font;
        titleText.fontStyle = FontStyle.Bold;
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.color = new Color(1f, 1f, 1f, 1f);
        titleText.supportRichText = true;

        CreateStyledButton(mainPanel.transform, "Новая игра", 0, 100, () => OnNewGame());
        CreateStyledButton(mainPanel.transform, "Загрузить", 0, 20, () => OnLoadGame());
        CreateStyledButton(mainPanel.transform, "Настройки", 0, -60, () => ShowSettings());
        CreateStyledButton(mainPanel.transform, "Выйти", 0, -140, () => OnQuit());

        CreateStatsDisplay(mainPanel.transform, font);

        settingsPanel = new GameObject("SettingsPanel", typeof(RectTransform));
        settingsPanel.transform.SetParent(transform, false);
        RectTransform spRT = settingsPanel.GetComponent<RectTransform>();
        spRT.anchorMin = Vector2.zero;
        spRT.anchorMax = Vector2.one;
        spRT.offsetMin = Vector2.zero;
        spRT.offsetMax = Vector2.zero;
        Image spImg = settingsPanel.AddComponent<Image>();
        spImg.color = new Color(0.06f, 0.03f, 0.1f, 0.97f);

        settingsPanel.SetActive(false);

        if (FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }
    }

    // ─── Settings ────────────────────────────────────────────────

    private void CreateSettingsUI(Transform parent, Font font)
    {
        Canvas.ForceUpdateCanvases();
        CreateCenteredText(parent, "SettingsTitle", 0, 480, 500, 70, 48,
            "НАСТРОЙКИ", TextAnchor.MiddleCenter, FontStyle.Bold, font);

        float y = 400;

        CreateCenteredText(parent, "Section_Audio", 0, y, 300, 40, 28,
            "——— АУДИО ———", TextAnchor.MiddleCenter, FontStyle.Bold, font);
        y -= 55;

        BuildSlider(parent, "Master Volume", y, font,
            SettingsManager.Instance != null ? SettingsManager.Instance.masterVolume : 1f,
            v => { if (SettingsManager.Instance != null) SettingsManager.Instance.SetMasterVolume(v); });
        y -= 55;
        BuildSlider(parent, "Music Volume", y, font,
            SettingsManager.Instance != null ? SettingsManager.Instance.musicVolume : 0.8f,
            v => { if (SettingsManager.Instance != null) SettingsManager.Instance.SetMusicVolume(v); });
        y -= 55;
        BuildSlider(parent, "SFX Volume", y, font,
            SettingsManager.Instance != null ? SettingsManager.Instance.sfxVolume : 0.8f,
            v => { if (SettingsManager.Instance != null) SettingsManager.Instance.SetSFXVolume(v); });
        y -= 80;

        CreateCenteredText(parent, "Section_Graphics", 0, y, 300, 40, 28,
            "——— ГРАФИКА ———", TextAnchor.MiddleCenter, FontStyle.Bold, font);
        y -= 55;

        BuildDropdown(parent, "Resolution", y, font);
        y -= 55;
        BuildToggle(parent, "Fullscreen", y, font,
            SettingsManager.Instance != null && SettingsManager.Instance.fullscreen,
            v => { if (SettingsManager.Instance != null) SettingsManager.Instance.SetFullscreen(v); });
        y -= 55;
        BuildQuality(parent, "Quality", y, font);
        y -= 55;
        BuildToggle(parent, "VSync", y, font,
            SettingsManager.Instance != null && SettingsManager.Instance.vsyncEnabled,
            v => { if (SettingsManager.Instance != null) SettingsManager.Instance.SetVSync(v); });
        y -= 80;

        CreateCenteredText(parent, "Section_Controls", 0, y, 300, 40, 28,
            "——— УПРАВЛЕНИЕ ———", TextAnchor.MiddleCenter, FontStyle.Bold, font);
        y -= 55;

        var controlGroups = new (string display, string primaryAction)[]
        {
            ("WASD — Передвижение",        "MoveForward"),
            ("Space — Атака",              "Attack"),
            ("E — Взаимодействие / Побег", "Interact"),
            ("1-5 — Заклинания",           "Spell1"),
            ("Esc — Пауза",                "Pause")
        };
        foreach (var (display, primaryAction) in controlGroups)
        {
            string action = primaryAction;

            CreateCenteredText(parent, "Lbl_" + action, -240, y, 260, 30, 28,
                display, TextAnchor.MiddleRight, FontStyle.Bold, font);

            Text keyText = CreateCenteredText(parent, "Key_" + action, 0, y, 100, 30, 28,
                KeyBindings.GetKey(action).ToString(), TextAnchor.MiddleCenter, FontStyle.Bold, font).GetComponent<Text>();

            CreateCenteredButton(parent, "Change_" + action, 120, y, 120, 32,
                "Change", () =>
                {
                    _rebindingAction = action;
                    _rebindingKeyText = keyText;
                    keyText.text = "...";
                });

            y -= 50;
        }

        y -= 30;

        CreateStyledButton(parent, "Назад", 0, y, () => ShowMain());

        // DEBUG: duplicate controls at the end with size verification
        Debug.Log("=== CreateSettingsUI children check ===");
        for (int ci = 0; ci < parent.childCount; ci++)
        {
            var c = parent.GetChild(ci);
            var crt = c.GetComponent<RectTransform>();
            var txt = c.GetComponent<Text>();
            var img = c.GetComponent<Image>();
            Debug.Log(string.Format("  [{0}] {1}: pos=({2:F1},{3:F1}) size=({4:F1},{5:F1}) txt={6} img={7}",
                ci, c.name,
                crt.anchoredPosition.x, crt.anchoredPosition.y,
                crt.sizeDelta.x, crt.sizeDelta.y,
                txt != null ? "'" + txt.text + "'" : "null",
                img != null ? img.color.ToString() : "null"
            ));
        }

        CreateCenteredText(parent, "DEBUG_Lbl", -340, 345, 160, 28, 28,
            "LATE LABEL", TextAnchor.MiddleRight, FontStyle.Bold, _serifFont);
        GameObject debugTrack = new GameObject("DEBUG_Track", typeof(RectTransform), typeof(Image));
        debugTrack.transform.SetParent(parent, false);
        RectTransform debugTRT = debugTrack.GetComponent<RectTransform>();
        debugTRT.anchorMin = new Vector2(0.5f, 0.5f);
        debugTRT.anchorMax = new Vector2(0.5f, 0.5f);
        debugTRT.anchoredPosition = new Vector2(-140, 345);
        debugTRT.sizeDelta = new Vector2(200, 20);
        debugTrack.GetComponent<Image>().color = Color.yellow;

        GameObject dbg = new GameObject("DEBUG_Img", typeof(RectTransform), typeof(Image));
        dbg.transform.SetParent(parent, false);
        RectTransform drt = dbg.GetComponent<RectTransform>();
        drt.anchorMin = new Vector2(0.5f, 0.5f);
        drt.anchorMax = new Vector2(0.5f, 0.5f);
        drt.anchoredPosition = new Vector2(0, 0);
        drt.sizeDelta = new Vector2(60, 60);
        dbg.GetComponent<Image>().color = Color.magenta;

        GameObject dbt = new GameObject("DEBUG_Text", typeof(RectTransform), typeof(Text));
        dbt.transform.SetParent(parent, false);
        RectTransform dtrt = dbt.GetComponent<RectTransform>();
        dtrt.anchorMin = new Vector2(0.5f, 0.5f);
        dtrt.anchorMax = new Vector2(0.5f, 0.5f);
        dtrt.anchoredPosition = new Vector2(0, -80);
        dtrt.sizeDelta = new Vector2(300, 40);
        Text dtxt = dbt.GetComponent<Text>();
        dtxt.text = "DEBUG TEXT IN CreateSettingsUI";
        dtxt.fontSize = 28;
        dtxt.font = _serifFont;
        dtxt.color = Color.cyan;
        dtxt.alignment = TextAnchor.MiddleCenter;

        // ForceWhiteText(); // DISABLED for debugging
        Canvas.ForceUpdateCanvases();
    }

    private void BuildSlider(Transform parent, string label, float y, Font font,
        float initialValue, UnityEngine.Events.UnityAction<float> onChanged)
    {
        CreateCenteredText(parent, "Lbl_" + label, -340, y, 160, 28, 28,
            label, TextAnchor.MiddleRight, FontStyle.Bold, font);

        GameObject trackGO = new GameObject("Track_" + label, typeof(RectTransform), typeof(Image));
        trackGO.transform.SetParent(parent, false);
        RectTransform trt = trackGO.GetComponent<RectTransform>();
        trt.anchorMin = new Vector2(0.5f, 0.5f);
        trt.anchorMax = new Vector2(0.5f, 0.5f);
        trt.anchoredPosition = new Vector2(-140, y);
        trt.sizeDelta = new Vector2(200, 20);
        Image trackImg = trackGO.GetComponent<Image>();
        trackImg.color = new Color(0.15f, 0.15f, 0.15f, 1f);

        GameObject fillGO = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fillGO.transform.SetParent(trackGO.transform, false);
        RectTransform frt = fillGO.GetComponent<RectTransform>();
        frt.anchorMin = Vector2.zero;
        frt.anchorMax = new Vector2(initialValue, 1f);
        frt.offsetMin = Vector2.zero;
        frt.offsetMax = Vector2.zero;
        fillGO.GetComponent<Image>().color = new Color(0.78f, 0.66f, 0.49f, 1f);

        GameObject valGO = new GameObject("Value", typeof(RectTransform), typeof(Text));
        valGO.transform.SetParent(parent, false);
        RectTransform vrt = valGO.GetComponent<RectTransform>();
        vrt.anchorMin = new Vector2(0.5f, 0.5f);
        vrt.anchorMax = new Vector2(0.5f, 0.5f);
        vrt.anchoredPosition = new Vector2(120, y);
        vrt.sizeDelta = new Vector2(60, 28);
        Text vt = valGO.GetComponent<Text>();
        vt.text = Mathf.RoundToInt(initialValue * 100) + "%";
        vt.fontSize = 28;
        vt.font = font;
        vt.fontStyle = FontStyle.Bold;
        vt.alignment = TextAnchor.MiddleLeft;
        vt.color = Color.white;

        SliderInput si = trackGO.AddComponent<SliderInput>();
        si.fillRect = frt;
        si.valueText = vt;
        si.minValue = 0f;
        si.maxValue = 1f;
        si.onValueChanged = v => { vt.text = Mathf.RoundToInt(v * 100) + "%"; onChanged(v); };
    }

    private void BuildDropdown(Transform parent, string label, float y, Font font)
    {
        CreateCenteredText(parent, "Lbl_" + label, -340, y, 160, 28, 28,
            label, TextAnchor.MiddleRight, FontStyle.Bold, font);

        Resolution[] resolutions = Screen.resolutions;
        List<string> options = new List<string>();
        int currentIndex = 0;
        int savedW = PlayerPrefs.GetInt("ResolutionWidth", Screen.currentResolution.width);
        int savedH = PlayerPrefs.GetInt("ResolutionHeight", Screen.currentResolution.height);
        for (int i = 0; i < resolutions.Length; i++)
        {
            options.Add(resolutions[i].width + " x " + resolutions[i].height);
            if (resolutions[i].width == savedW && resolutions[i].height == savedH) currentIndex = i;
        }

        GameObject ddGO = new GameObject("DD_" + label, typeof(RectTransform), typeof(Image), typeof(Button));
        ddGO.transform.SetParent(parent, false);
        RectTransform drt = ddGO.GetComponent<RectTransform>();
        drt.anchorMin = new Vector2(0.5f, 0.5f);
        drt.anchorMax = new Vector2(0.5f, 0.5f);
        drt.anchoredPosition = new Vector2(-140, y);
        drt.sizeDelta = new Vector2(200, 30);
        ddGO.GetComponent<Image>().color = new Color(0.15f, 0.15f, 0.15f, 1f);

        GameObject capGO = new GameObject("Caption", typeof(RectTransform), typeof(Text));
        capGO.transform.SetParent(ddGO.transform, false);
        RectTransform captRT = capGO.GetComponent<RectTransform>();
        captRT.anchorMin = Vector2.zero;
        captRT.anchorMax = Vector2.one;
        captRT.offsetMin = new Vector2(10, 0);
        captRT.offsetMax = Vector2.zero;
        Text capText = capGO.GetComponent<Text>();
        capText.fontSize = 28;
        capText.font = font;
        capText.fontStyle = FontStyle.Bold;
        capText.alignment = TextAnchor.MiddleLeft;
        capText.color = Color.white;
        capText.text = options[currentIndex];

        Button btn = ddGO.GetComponent<Button>();
        int[] resW = new int[resolutions.Length];
        int[] resH = new int[resolutions.Length];
        for (int i = 0; i < resolutions.Length; i++) { resW[i] = resolutions[i].width; resH[i] = resolutions[i].height; }
        int idx = currentIndex;
        btn.onClick.AddListener(() =>
        {
            idx = (idx + 1) % options.Count;
            capText.text = options[idx];
            if (SettingsManager.Instance != null)
                SettingsManager.Instance.SetResolution(resW[idx], resH[idx]);
        });
    }

    private void BuildToggle(Transform parent, string label, float y, Font font,
        bool initialValue, UnityEngine.Events.UnityAction<bool> onChanged)
    {
        CreateCenteredText(parent, "Lbl_" + label, -340, y, 160, 28, 28,
            label, TextAnchor.MiddleRight, FontStyle.Bold, font);

        GameObject tglGO = new GameObject("Tgl_" + label, typeof(RectTransform), typeof(Image), typeof(Button));
        tglGO.transform.SetParent(parent, false);
        RectTransform trt = tglGO.GetComponent<RectTransform>();
        trt.anchorMin = new Vector2(0.5f, 0.5f);
        trt.anchorMax = new Vector2(0.5f, 0.5f);
        trt.anchoredPosition = new Vector2(-140, y);
        trt.sizeDelta = new Vector2(28, 28);
        Image bgImg = tglGO.GetComponent<Image>();
        bgImg.color = new Color(0.15f, 0.15f, 0.15f, 1f);

        GameObject checkGO = new GameObject("Checkmark", typeof(RectTransform), typeof(Image));
        checkGO.transform.SetParent(tglGO.transform, false);
        RectTransform crt = checkGO.GetComponent<RectTransform>();
        crt.anchorMin = Vector2.zero;
        crt.anchorMax = Vector2.one;
        crt.offsetMin = new Vector2(4, 4);
        crt.offsetMax = new Vector2(-4, -4);
        Image checkImg = checkGO.GetComponent<Image>();
        checkImg.color = new Color(0.78f, 0.66f, 0.49f, 1f);
        checkImg.enabled = initialValue;

        Button btn = tglGO.GetComponent<Button>();
        bool state = initialValue;
        btn.onClick.AddListener(() =>
        {
            state = !state;
            checkImg.enabled = state;
            onChanged(state);
        });
    }

    private void BuildQuality(Transform parent, string label, float y, Font font)
    {
        CreateCenteredText(parent, "Lbl_" + label, -340, y, 160, 28, 28,
            label, TextAnchor.MiddleRight, FontStyle.Bold, font);

        string[] qualityNames = { "Low", "Medium", "High", "Ultra" };
        int startingValue = SettingsManager.Instance != null ? SettingsManager.Instance.qualityLevel : 2;

        GameObject ddGO = new GameObject("DD_Quality", typeof(RectTransform), typeof(Image), typeof(Button));
        ddGO.transform.SetParent(parent, false);
        RectTransform drt = ddGO.GetComponent<RectTransform>();
        drt.anchorMin = new Vector2(0.5f, 0.5f);
        drt.anchorMax = new Vector2(0.5f, 0.5f);
        drt.anchoredPosition = new Vector2(-140, y);
        drt.sizeDelta = new Vector2(200, 30);
        ddGO.GetComponent<Image>().color = new Color(0.15f, 0.15f, 0.15f, 1f);

        GameObject capGO = new GameObject("Caption", typeof(RectTransform), typeof(Text));
        capGO.transform.SetParent(ddGO.transform, false);
        RectTransform captRT = capGO.GetComponent<RectTransform>();
        captRT.anchorMin = Vector2.zero;
        captRT.anchorMax = Vector2.one;
        captRT.offsetMin = new Vector2(10, 0);
        captRT.offsetMax = Vector2.zero;
        Text capText = capGO.GetComponent<Text>();
        capText.fontSize = 28;
        capText.font = font;
        capText.fontStyle = FontStyle.Bold;
        capText.alignment = TextAnchor.MiddleLeft;
        capText.color = Color.white;
        capText.text = qualityNames[startingValue];

        Button btn = ddGO.GetComponent<Button>();
        int qIdx = startingValue;
        btn.onClick.AddListener(() =>
        {
            qIdx = (qIdx + 1) % qualityNames.Length;
            capText.text = qualityNames[qIdx];
            if (SettingsManager.Instance != null) SettingsManager.Instance.SetQualityLevel(qIdx);
        });
    }

    private void Update()
    {
        if (_rebindingAction != null)
        {
            KeyCode? newKey = KeyBindings.ListenForKey();
            if (newKey.HasValue)
            {
                KeyBindings.SetKey(_rebindingAction, newKey.Value);
                if (_rebindingKeyText != null)
                    _rebindingKeyText.text = newKey.Value.ToString();
                _rebindingAction = null;
                _rebindingKeyText = null;
            }
        }
    }

    // ─── Styled Button ───────────────────────────────────────────

    private void CreateStatsDisplay(Transform parent, Font font)
    {
        StatsManager stats = StatsManager.Instance;
        if (stats == null) return;

        GameObject statsObj = new GameObject("StatsDisplay", typeof(RectTransform), typeof(Text));
        statsObj.transform.SetParent(parent, false);
        RectTransform srt = statsObj.GetComponent<RectTransform>();
        srt.anchorMin = new Vector2(0.5f, 0.5f);
        srt.anchorMax = new Vector2(0.5f, 0.5f);
        srt.anchoredPosition = new Vector2(300, 100);
        srt.sizeDelta = new Vector2(280, 180);

        Text t = statsObj.GetComponent<Text>();
        t.text = $"Статистика:\nПобед: {stats.wins}\nСмертей: {stats.deaths}\nЗаклинаний: {stats.totalSpellsCast}\nЛокаций пройдено: {stats.locationsCompleted}";
        t.fontSize = 18;
        t.font = font;
        t.alignment = TextAnchor.UpperLeft;
        t.color = new Color(0.7f, 0.7f, 0.7f, 1f);
        t.lineSpacing = 1.5f;
        t.supportRichText = true;
        t.resizeTextForBestFit = false;
    }

    private void CreateStyledButton(Transform parent, string label, float x, float y,
        UnityEngine.Events.UnityAction action)
    {
        Font font = _serifFont;

        GameObject border = new GameObject("Border_" + label, typeof(RectTransform), typeof(Image));
        border.transform.SetParent(parent, false);
        RectTransform bRT = border.GetComponent<RectTransform>();
        bRT.anchorMin = new Vector2(0.5f, 0.5f);
        bRT.anchorMax = new Vector2(0.5f, 0.5f);
        bRT.anchoredPosition = new Vector2(x, y);
        bRT.sizeDelta = new Vector2(300, 55);
        Image borderImg = border.GetComponent<Image>();
        borderImg.color = new Color(0.78f, 0.66f, 0.49f, 1f);

        GameObject go = new GameObject("Btn_" + label, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(border.transform, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(3, 3);
        rt.offsetMax = new Vector2(-3, -3);

        Image img = go.GetComponent<Image>();
        img.color = new Color(0.16f, 0.16f, 0.16f, 1f);

        GameObject lbl = new GameObject("Label", typeof(RectTransform), typeof(Text));
        lbl.transform.SetParent(go.transform, false);
        RectTransform lrt = lbl.GetComponent<RectTransform>();
        lrt.anchorMin = Vector2.zero;
        lrt.anchorMax = Vector2.one;
        lrt.offsetMin = Vector2.zero;
        lrt.offsetMax = Vector2.zero;

        Text txt = lbl.GetComponent<Text>();
        txt.text = label;
        txt.resizeTextForBestFit = false;
        txt.fontSize = 32;
        txt.font = font;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = new Color(1f, 1f, 1f, 1f);

        Button btn = go.GetComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(action);
        ColorBlock cb = btn.colors;
        cb.normalColor = new Color(0.16f, 0.16f, 0.16f, 1f);
        cb.highlightedColor = new Color(0.3f, 0.27f, 0.2f, 1f);
        cb.pressedColor = new Color(0.08f, 0.08f, 0.08f, 1f);
        btn.colors = cb;
    }

    // ─── Center-anchored helpers ─────────────────────────────────

    private GameObject CreateCenteredText(Transform parent, string name, float x, float y, float w, float h,
        int size, string text, TextAnchor align, FontStyle style, Font font)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(w, h);

        Text t = go.GetComponent<Text>();
        t.text = text;
        t.resizeTextForBestFit = false;
        t.fontSize = size;
        t.font = font;
        t.fontStyle = style;
        t.alignment = align;
        t.color = new Color(1f, 1f, 1f, 1f);
        t.supportRichText = true;
        return go;
    }

    private void CreateCenteredButton(Transform parent, string name, float x, float y, float w, float h,
        string text, UnityEngine.Events.UnityAction action)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(w, h);

        Image img = go.GetComponent<Image>();
        img.color = new Color(0.2f, 0.2f, 0.25f, 1f);

        GameObject lbl = new GameObject("Label", typeof(RectTransform), typeof(Text));
        lbl.transform.SetParent(go.transform, false);
        RectTransform lrt = lbl.GetComponent<RectTransform>();
        lrt.anchorMin = Vector2.zero;
        lrt.anchorMax = Vector2.one;
        lrt.offsetMin = Vector2.zero;
        lrt.offsetMax = Vector2.zero;

        Text txt = lbl.GetComponent<Text>();
        txt.text = text;
        txt.resizeTextForBestFit = false;
        txt.fontSize = 28;
        txt.font = _serifFont;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = new Color(1f, 1f, 1f, 1f);

        Button btn = go.GetComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(action);
        ColorBlock cb = btn.colors;
        cb.normalColor = new Color(0.2f, 0.2f, 0.25f, 1f);
        cb.highlightedColor = new Color(0.4f, 0.4f, 0.5f, 1f);
        cb.pressedColor = new Color(0.1f, 0.1f, 0.15f, 1f);
        btn.colors = cb;
    }

    private void ForceWhiteText()
    {
        Text[] allTexts = GetComponentsInChildren<Text>(true);
        foreach (Text t in allTexts)
        {
            t.color = new Color(1f, 1f, 1f, 1f);
        }
    }

    // ─── Public methods ──────────────────────────────────────────

    public void OnNewGame()
    {
        Time.timeScale = 1f;
        if (SaveSystem.SaveExists())
            SaveSystem.DeleteSave();
        if (LocationManager.Instance != null)
            LocationManager.Instance.currentLocationIndex = 0;
        if (AffinitySystem.Instance != null)
        {
            AffinitySystem.Instance.strengthPoints = 0;
            AffinitySystem.Instance.magicPoints = 0;
            AffinitySystem.Instance.agilityPoints = 0;
            AffinitySystem.Instance.tacticsPoints = 0;
        }
        if (GameEndingManager.Instance != null)
            GameEndingManager.Instance.ResetEnding();
        LootTracker.CollectedLootIDs.Clear();
        SceneManager.LoadScene(LocationData.SceneNames[0]);
    }

    public void OnLoadGame()
    {
        if (!SaveSystem.SaveExists()) return;
        GameData data = SaveSystem.LoadGame();
        if (data == null) return;
        Time.timeScale = 1f;
        string targetScene = data.sceneName;
        if (string.IsNullOrEmpty(targetScene) || targetScene == "BattleScene")
            targetScene = LocationData.SceneNames[0];
        SceneManager.LoadScene(targetScene);
    }

    public void OnQuit()
    {
        Debug.Log("[MainMenu] Quit");
        Application.Quit();
    }

    public void ShowSettings()
    {
        mainPanel.SetActive(false);
        settingsPanel.SetActive(true);
        if (!_settingsCreated)
        {
            _settingsCreated = true;
            CreateSettingsUI(settingsPanel.transform, _serifFont);
            settingsPanel.SetActive(false);
            settingsPanel.SetActive(true);
        }
        Canvas.ForceUpdateCanvases();
    }

    public void ShowMain()
    {
        if (SettingsManager.Instance != null) SettingsManager.Instance.SaveSettings();
        mainPanel.SetActive(true);
        settingsPanel.SetActive(false);
    }
}

public class SliderInput : MonoBehaviour, IPointerClickHandler, IDragHandler, IBeginDragHandler
{
    public RectTransform fillRect;
    public Text valueText;
    public float minValue;
    public float maxValue;
    public System.Action<float> onValueChanged;

    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void OnPointerClick(PointerEventData eventData) { SetFromPointer(eventData); }
    public void OnDrag(PointerEventData eventData) { SetFromPointer(eventData); }
    public void OnBeginDrag(PointerEventData eventData) { SetFromPointer(eventData); }

    private void SetFromPointer(PointerEventData eventData)
    {
        Vector2 localPoint;
        Camera cam = eventData.pressEventCamera;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, cam, out localPoint))
        {
            Rect r = rectTransform.rect;
            float t = Mathf.Clamp01((localPoint.x - r.xMin) / r.width);
            float val = Mathf.Lerp(minValue, maxValue, t);
            if (fillRect != null)
            {
                fillRect.anchorMax = new Vector2(t, 1f);
                fillRect.offsetMax = Vector2.zero;
            }
            if (onValueChanged != null) onValueChanged(val);
        }
    }
}
