using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;

public class PauseMenuManager : MonoBehaviour
{
    public static PauseMenuManager Instance { get; private set; }

    private Font _serifFont;
    private bool isPaused;
    private GameObject overlayPanel;
    private GameObject pausePanel;
    private GameObject settingsPanel;
    private string _rebindingAction;
    private Text _rebindingKeyText;
    private static readonly string[] RebindActions = {
        "MoveForward", "MoveBack", "MoveLeft", "MoveRight",
        "Attack", "Interact", "Pause",
        "Spell1", "Spell2", "Spell3", "Spell4", "Spell5"
    };

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;

        _serifFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        ForceWhiteText();
    }

    private void Start()
    {
        SetupCanvas();
        CreateUI();
        ForceWhiteText();
    }

    private void SetupCanvas()
    {
        Canvas canvas = GetComponent<Canvas>();
        if (canvas == null)
        {
            canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = true;
            gameObject.AddComponent<CanvasScaler>();
            gameObject.AddComponent<GraphicRaycaster>();
        }
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
    }

    private void CreateUI()
    {
        Transform root = transform;
        Font font = _serifFont;

        overlayPanel = new GameObject("PauseOverlay", typeof(RectTransform), typeof(Image));
        overlayPanel.transform.SetParent(root, false);
        RectTransform rt = overlayPanel.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        overlayPanel.GetComponent<Image>().color = new Color(0, 0, 0, 0.6f);
        overlayPanel.SetActive(false);

        pausePanel = new GameObject("PauseMenu", typeof(RectTransform));
        pausePanel.transform.SetParent(overlayPanel.transform, false);
        RectTransform pRT = pausePanel.GetComponent<RectTransform>();
        pRT.anchorMin = new Vector2(0.5f, 0.5f);
        pRT.anchorMax = new Vector2(0.5f, 0.5f);
        pRT.anchoredPosition = Vector2.zero;
        pRT.sizeDelta = new Vector2(500, 520);

        Image pImg = pausePanel.AddComponent<Image>();
        pImg.color = new Color(0.06f, 0.03f, 0.08f, 0.95f);

        CreateText(pausePanel.transform, "Title", 0, 200, 400, 80, 56,
            "ПАУЗА", TextAnchor.MiddleCenter, FontStyle.Bold, font);

        CreatePauseStyledButton(pausePanel.transform, "Продолжить", 0, 100, () => Resume());
        CreatePauseStyledButton(pausePanel.transform, "Настройки", 0, 20, () => ShowSettings());
        CreatePauseStyledButton(pausePanel.transform, "Сохранить", 0, -60, () => SaveGame());
        CreatePauseStyledButton(pausePanel.transform, "Загрузить", 0, -140, () => LoadGame());
        CreatePauseStyledButton(pausePanel.transform, "Выйти в меню", 0, -220, () => QuitToMenu());

        settingsPanel = new GameObject("SettingsPanel", typeof(RectTransform));
        settingsPanel.transform.SetParent(overlayPanel.transform, false);
        RectTransform sRT = settingsPanel.GetComponent<RectTransform>();
        sRT.anchorMin = new Vector2(0.5f, 0.5f);
        sRT.anchorMax = new Vector2(0.5f, 0.5f);
        sRT.anchoredPosition = Vector2.zero;
        sRT.sizeDelta = new Vector2(1000, 700);

        Image sImg = settingsPanel.AddComponent<Image>();
        sImg.color = new Color(0.06f, 0.03f, 0.08f, 0.95f);
        settingsPanel.SetActive(false);

        CreateSettingsUI(settingsPanel.transform, font);
    }

    private void CreateSettingsUI(Transform parent, Font font)
    {
        CreateText(parent, "SettingsTitle", 0, 300, 500, 70, 48,
            "НАСТРОЙКИ", TextAnchor.MiddleCenter, FontStyle.Bold, font);

        CreateLabel(parent, "--- АУДИО ---", 28, -100, 230, font);
        CreateSlider(parent, "Master Volume", -100, 180, 280, font,
            SettingsManager.Instance != null ? SettingsManager.Instance.masterVolume : 1f,
            v => { if (SettingsManager.Instance != null) SettingsManager.Instance.SetMasterVolume(v); });
        CreateSlider(parent, "Music Volume", -100, 130, 280, font,
            SettingsManager.Instance != null ? SettingsManager.Instance.musicVolume : 0.8f,
            v => { if (SettingsManager.Instance != null) SettingsManager.Instance.SetMusicVolume(v); });
        CreateSlider(parent, "SFX Volume", -100, 80, 280, font,
            SettingsManager.Instance != null ? SettingsManager.Instance.sfxVolume : 0.8f,
            v => { if (SettingsManager.Instance != null) SettingsManager.Instance.SetSFXVolume(v); });

        CreateLabel(parent, "--- ГРАФИКА ---", 28, 100, 230, font);
        CreateResolutionDropdown(parent, "Resolution", 100, 180, font);
        CreateToggle(parent, "Fullscreen", 100, 130, font,
            SettingsManager.Instance != null && SettingsManager.Instance.fullscreen,
            v => { if (SettingsManager.Instance != null) SettingsManager.Instance.SetFullscreen(v); });
        CreateQualityDropdown(parent, "Quality", 100, 80, font);
        CreateToggle(parent, "VSync", 100, 30, font,
            SettingsManager.Instance != null && SettingsManager.Instance.vsyncEnabled,
            v => { if (SettingsManager.Instance != null) SettingsManager.Instance.SetVSync(v); });

        CreateLabel(parent, "--- УПРАВЛЕНИЕ ---", 28, -150, -60, font);
        var controlGroups = new (string display, string primaryAction)[]
        {
            ("WASD — Передвижение",        "MoveForward"),
            ("Space — Атака",              "Attack"),
            ("E — Взаимодействие / Побег", "Interact"),
            ("1-5 — Заклинания",           "Spell1"),
            ("Esc — Пауза",                "Pause")
        };
        float y = 60;
        foreach (var (display, primaryAction) in controlGroups)
        {
            string action = primaryAction;
            string currentKey = KeyBindings.GetKey(action).ToString();

            CreateText(parent, "Lbl_" + action, -260, y, 280, 30, 28,
                display, TextAnchor.MiddleRight, FontStyle.Bold, _serifFont);

            Text keyText = CreateText(parent, "Key_" + action, 40, y, 120, 30, 28,
                currentKey, TextAnchor.MiddleCenter, FontStyle.Bold, _serifFont).GetComponent<Text>();
            keyText.color = new Color(1f, 1f, 1f, 1f);

            CreateSettingsButton(parent, "Change_" + action, 180, y, 130, 32,
                "Change", () =>
                {
                    _rebindingAction = action;
                    _rebindingKeyText = keyText;
                    keyText.text = "...";
                });

            y -= 50;
        }

        CreatePauseStyledButton(parent, "Назад", 0, -320, () => ShowPause());
        ForceWhiteText();
    }

    private void CreateLabel(Transform parent, string text, int size, float x, float y, Font font)
    {
        GameObject go = new GameObject("Lbl_" + text, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1);
        rt.anchorMax = new Vector2(0.5f, 1);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(300, 30);

        Text t = go.GetComponent<Text>();
        t.text = text;
        t.resizeTextForBestFit = false;
        t.fontSize = size;
        t.font = font;
        t.fontStyle = FontStyle.Bold;
        t.alignment = TextAnchor.MiddleLeft;
        t.color = new Color(1f, 1f, 1f, 1f);
    }

    private void CreatePauseStyledButton(Transform parent, string label, int x, int y,
        UnityEngine.Events.UnityAction action)
    {
        Font font = _serifFont;

        GameObject border = new GameObject("Border_" + label, typeof(RectTransform), typeof(Image));
        border.transform.SetParent(parent, false);
        RectTransform bRT = border.GetComponent<RectTransform>();
        bRT.anchorMin = new Vector2(0.5f, 0.5f);
        bRT.anchorMax = new Vector2(0.5f, 0.5f);
        bRT.anchoredPosition = new Vector2(x, y);
        bRT.sizeDelta = new Vector2(320, 55);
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

    private GameObject CreateText(Transform parent, string name, float x, float y, float w, float h,
        int size, string text, TextAnchor align, FontStyle style, Font font)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1);
        rt.anchorMax = new Vector2(0.5f, 1);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(w, h);

        Text t = go.GetComponent<Text>();
        t.text = text;
        t.resizeTextForBestFit = false;
        t.fontSize = size;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontStyle = style;
        t.alignment = align;
        t.color = new Color(1f, 1f, 1f, 1f);
        t.supportRichText = true;
        return go;
    }

    private void CreateSlider(Transform parent, string label, float x, float y, float width, Font font,
        float initialValue, UnityEngine.Events.UnityAction<float> onChanged)
    {
        GameObject go = new GameObject("Sld_" + label, typeof(RectTransform), typeof(Slider));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1);
        rt.anchorMax = new Vector2(0.5f, 1);
        rt.anchoredPosition = new Vector2(x + 130, y);
        rt.sizeDelta = new Vector2(width, 24);

        Slider slider = go.GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
        slider.value = initialValue;

        GameObject lbl = new GameObject("Label", typeof(RectTransform), typeof(Text));
        lbl.transform.SetParent(go.transform, false);
        RectTransform lrt = lbl.GetComponent<RectTransform>();
        lrt.anchorMin = new Vector2(0, 0.5f);
        lrt.anchorMax = new Vector2(0, 0.5f);
        lrt.anchoredPosition = new Vector2(-130, 0);
        lrt.sizeDelta = new Vector2(120, 24);

        Text lt = lbl.GetComponent<Text>();
        lt.text = label;
        lt.resizeTextForBestFit = false;
        lt.fontSize = 28;
        lt.font = font;
        lt.alignment = TextAnchor.MiddleRight;
        lt.color = new Color(1f, 1f, 1f, 1f);

        GameObject fillArea = new GameObject("FillArea", typeof(RectTransform));
        fillArea.transform.SetParent(go.transform, false);
        RectTransform fart = fillArea.GetComponent<RectTransform>();
        fart.anchorMin = new Vector2(0, 0.25f);
        fart.anchorMax = new Vector2(1, 0.75f);
        fart.offsetMin = Vector2.zero;
        fart.offsetMax = Vector2.zero;

        GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fill.transform.SetParent(fillArea.transform, false);
        RectTransform frt = fill.GetComponent<RectTransform>();
        frt.anchorMin = Vector2.zero;
        frt.anchorMax = Vector2.one;
        frt.offsetMin = Vector2.zero;
        frt.offsetMax = Vector2.zero;
        fill.GetComponent<Image>().color = new Color(0.78f, 0.66f, 0.49f, 1f);
        slider.fillRect = frt;

        GameObject handle = new GameObject("Handle", typeof(RectTransform), typeof(Image));
        handle.transform.SetParent(go.transform, false);
        RectTransform hrt = handle.GetComponent<RectTransform>();
        hrt.sizeDelta = new Vector2(20, 20);
        slider.handleRect = hrt;
        handle.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);

        GameObject valGO = new GameObject("Value", typeof(RectTransform), typeof(Text));
        valGO.transform.SetParent(go.transform, false);
        RectTransform vrt = valGO.GetComponent<RectTransform>();
        vrt.anchorMin = new Vector2(1, 0.5f);
        vrt.anchorMax = new Vector2(1, 0.5f);
        vrt.anchoredPosition = new Vector2(60, 0);
        vrt.sizeDelta = new Vector2(80, 24);

        Text vt = valGO.GetComponent<Text>();
        vt.text = Mathf.RoundToInt(initialValue * 100) + "%";
        vt.resizeTextForBestFit = false;
        vt.fontSize = 28;
        vt.font = font;
        vt.alignment = TextAnchor.MiddleLeft;
        vt.color = new Color(1f, 1f, 1f, 1f);

        slider.onValueChanged.AddListener(v =>
        {
            vt.text = Mathf.RoundToInt(v * 100) + "%";
            onChanged.Invoke(v);
        });
    }

    private void CreateResolutionDropdown(Transform parent, string label, float x, float y, Font font)
    {
        GameObject go = new GameObject("DD_Resolution", typeof(RectTransform), typeof(Dropdown));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1);
        rt.anchorMax = new Vector2(0.5f, 1);
        rt.anchoredPosition = new Vector2(x + 130, y);
        rt.sizeDelta = new Vector2(260, 30);

        Dropdown dd = go.GetComponent<Dropdown>();
        Resolution[] resolutions = Screen.resolutions;

        List<string> options = new List<string>();
        int currentIndex = 0;
        int savedW = PlayerPrefs.GetInt("ResolutionWidth", Screen.currentResolution.width);
        int savedH = PlayerPrefs.GetInt("ResolutionHeight", Screen.currentResolution.height);

        for (int i = 0; i < resolutions.Length; i++)
        {
            options.Add(resolutions[i].width + " x " + resolutions[i].height);
            if (resolutions[i].width == savedW && resolutions[i].height == savedH)
                currentIndex = i;
        }
        dd.ClearOptions();
        dd.AddOptions(options);
        dd.value = currentIndex;

        GameObject capGO = new GameObject("Caption", typeof(RectTransform), typeof(Text));
        capGO.transform.SetParent(go.transform, false);
        RectTransform captRT = capGO.GetComponent<RectTransform>();
        captRT.anchorMin = Vector2.zero;
        captRT.anchorMax = Vector2.one;
        captRT.offsetMin = new Vector2(10, 0);
        captRT.offsetMax = new Vector2(-30, 0);

        Text capText = capGO.GetComponent<Text>();
        capText.resizeTextForBestFit = false;
        capText.fontSize = 28;
        capText.font = font;
        capText.alignment = TextAnchor.MiddleLeft;
        capText.color = new Color(1f, 1f, 1f, 1f);
        capText.text = options[currentIndex];
        dd.captionText = capText;

        RectTransform templ = CreateDropdownTemplate(parent, font);
        dd.template = templ;

        dd.onValueChanged.AddListener(idx =>
        {
            if (idx >= 0 && idx < resolutions.Length && SettingsManager.Instance != null)
                SettingsManager.Instance.SetResolution(resolutions[idx].width, resolutions[idx].height);
        });

        GameObject lbl = new GameObject("Label", typeof(RectTransform), typeof(Text));
        lbl.transform.SetParent(go.transform, false);
        RectTransform lrt = lbl.GetComponent<RectTransform>();
        lrt.anchorMin = new Vector2(0, 0.5f);
        lrt.anchorMax = new Vector2(0, 0.5f);
        lrt.anchoredPosition = new Vector2(-140, 0);
        lrt.sizeDelta = new Vector2(130, 24);

        Text lt = lbl.GetComponent<Text>();
        lt.text = label;
        lt.resizeTextForBestFit = false;
        lt.fontSize = 28;
        lt.font = font;
        lt.alignment = TextAnchor.MiddleRight;
        lt.color = new Color(1f, 1f, 1f, 1f);

        GameObject arrow = new GameObject("Arrow", typeof(RectTransform), typeof(Text));
        arrow.transform.SetParent(go.transform, false);
        RectTransform art = arrow.GetComponent<RectTransform>();
        art.anchorMin = new Vector2(1, 0);
        art.anchorMax = new Vector2(1, 1);
        art.offsetMin = new Vector2(-25, 0);
        art.offsetMax = Vector2.zero;

        Text at = arrow.GetComponent<Text>();
        at.text = "▼";
        at.resizeTextForBestFit = false;
        at.fontSize = 28;
        at.font = font;
        at.alignment = TextAnchor.MiddleCenter;
        at.color = new Color(1f, 1f, 1f, 1f);
    }

    private void CreateQualityDropdown(Transform parent, string label, float x, float y, Font font)
    {
        GameObject go = new GameObject("DD_Quality", typeof(RectTransform), typeof(Dropdown));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1);
        rt.anchorMax = new Vector2(0.5f, 1);
        rt.anchoredPosition = new Vector2(x + 130, y);
        rt.sizeDelta = new Vector2(260, 30);

        Dropdown dd = go.GetComponent<Dropdown>();
        string[] qualityNames = { "Low", "Medium", "High", "Ultra" };
        dd.ClearOptions();
        dd.AddOptions(new List<string>(qualityNames));
        dd.value = SettingsManager.Instance != null ? SettingsManager.Instance.qualityLevel : 2;

        GameObject capGO = new GameObject("Caption", typeof(RectTransform), typeof(Text));
        capGO.transform.SetParent(go.transform, false);
        RectTransform captRT = capGO.GetComponent<RectTransform>();
        captRT.anchorMin = Vector2.zero;
        captRT.anchorMax = Vector2.one;
        captRT.offsetMin = new Vector2(10, 0);
        captRT.offsetMax = new Vector2(-30, 0);

        Text capText = capGO.GetComponent<Text>();
        capText.resizeTextForBestFit = false;
        capText.fontSize = 28;
        capText.font = font;
        capText.alignment = TextAnchor.MiddleLeft;
        capText.color = new Color(1f, 1f, 1f, 1f);
        capText.text = qualityNames[dd.value];
        dd.captionText = capText;

        RectTransform templ = CreateDropdownTemplate(parent, font);
        dd.template = templ;

        dd.onValueChanged.AddListener(idx =>
        {
            if (SettingsManager.Instance != null) SettingsManager.Instance.SetQualityLevel(idx);
        });

        GameObject lbl = new GameObject("Label", typeof(RectTransform), typeof(Text));
        lbl.transform.SetParent(go.transform, false);
        RectTransform lrt = lbl.GetComponent<RectTransform>();
        lrt.anchorMin = new Vector2(0, 0.5f);
        lrt.anchorMax = new Vector2(0, 0.5f);
        lrt.anchoredPosition = new Vector2(-140, 0);
        lrt.sizeDelta = new Vector2(130, 24);

        Text lt = lbl.GetComponent<Text>();
        lt.text = label;
        lt.resizeTextForBestFit = false;
        lt.fontSize = 28;
        lt.font = font;
        lt.alignment = TextAnchor.MiddleRight;
        lt.color = new Color(1f, 1f, 1f, 1f);

        GameObject arrow = new GameObject("Arrow", typeof(RectTransform), typeof(Text));
        arrow.transform.SetParent(go.transform, false);
        RectTransform art = arrow.GetComponent<RectTransform>();
        art.anchorMin = new Vector2(1, 0);
        art.anchorMax = new Vector2(1, 1);
        art.offsetMin = new Vector2(-25, 0);
        art.offsetMax = Vector2.zero;

        Text at = arrow.GetComponent<Text>();
        at.text = "▼";
        at.resizeTextForBestFit = false;
        at.fontSize = 28;
        at.font = font;
        at.alignment = TextAnchor.MiddleCenter;
        at.color = new Color(1f, 1f, 1f, 1f);
    }

    private RectTransform CreateDropdownTemplate(Transform parent, Font font)
    {
        GameObject templ = new GameObject("DropdownTemplate", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        templ.transform.SetParent(parent, false);
        templ.SetActive(false);
        RectTransform trt = templ.GetComponent<RectTransform>();
        trt.anchorMin = new Vector2(0, 0);
        trt.anchorMax = new Vector2(1, 0);
        trt.anchoredPosition = new Vector2(0, 0);
        trt.sizeDelta = new Vector2(0, 150);

        GameObject vp = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
        vp.transform.SetParent(templ.transform, false);
        RectTransform vprt = vp.GetComponent<RectTransform>();
        vprt.anchorMin = Vector2.zero;
        vprt.anchorMax = Vector2.one;
        vprt.sizeDelta = Vector2.zero;
        vprt.offsetMin = new Vector2(5, 0);
        vprt.offsetMax = new Vector2(-5, 0);
        vp.GetComponent<Image>().color = new Color(0.16f, 0.16f, 0.16f, 1f);

        GameObject content = new GameObject("Content", typeof(RectTransform));
        content.transform.SetParent(vp.transform, false);
        RectTransform crt = content.GetComponent<RectTransform>();
        crt.anchorMin = new Vector2(0, 1);
        crt.anchorMax = new Vector2(1, 1);
        crt.sizeDelta = new Vector2(0, 36);
        crt.anchoredPosition = Vector2.zero;

        GameObject item = new GameObject("Item", typeof(RectTransform), typeof(Toggle));
        item.transform.SetParent(content.transform, false);
        RectTransform irt = item.GetComponent<RectTransform>();
        irt.anchorMin = new Vector2(0, 0.5f);
        irt.anchorMax = new Vector2(1, 0.5f);
        irt.sizeDelta = new Vector2(0, 36);
        irt.anchoredPosition = Vector2.zero;

        GameObject itemLabel = new GameObject("ItemLabel", typeof(RectTransform), typeof(Text));
        itemLabel.transform.SetParent(item.transform, false);
        RectTransform ilrt = itemLabel.GetComponent<RectTransform>();
        ilrt.anchorMin = Vector2.zero;
        ilrt.anchorMax = Vector2.one;
        ilrt.offsetMin = new Vector2(10, 0);
        ilrt.offsetMax = Vector2.zero;

        Text itemText = itemLabel.GetComponent<Text>();
        itemText.resizeTextForBestFit = false;
        itemText.fontSize = 26;
        itemText.font = font;
        itemText.alignment = TextAnchor.MiddleLeft;
        itemText.color = new Color(1f, 1f, 1f, 1f);

        Toggle toggle = item.GetComponent<Toggle>();
        toggle.targetGraphic = itemLabel.GetComponent<Text>();
        toggle.isOn = true;
        toggle.colors = ColorBlock.defaultColorBlock;

        return trt;
    }

    private void CreateToggle(Transform parent, string label, float x, float y, Font font,
        bool initialValue, UnityEngine.Events.UnityAction<bool> onChanged)
    {
        GameObject go = new GameObject("Tgl_" + label, typeof(RectTransform), typeof(Toggle));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1);
        rt.anchorMax = new Vector2(0.5f, 1);
        rt.anchoredPosition = new Vector2(x + 130, y);
        rt.sizeDelta = new Vector2(260, 30);

        Toggle tgl = go.GetComponent<Toggle>();

        GameObject bgGO = new GameObject("Background", typeof(RectTransform), typeof(Image));
        bgGO.transform.SetParent(go.transform, false);
        RectTransform brt = bgGO.GetComponent<RectTransform>();
        brt.anchorMin = new Vector2(0, 0.5f);
        brt.anchorMax = new Vector2(0, 0.5f);
        brt.sizeDelta = new Vector2(28, 28);
        brt.anchoredPosition = new Vector2(5, 0);
        Image bgImg = bgGO.GetComponent<Image>();
        bgImg.color = new Color(0.15f, 0.15f, 0.15f, 1f);

        GameObject checkGO = new GameObject("Checkmark", typeof(RectTransform), typeof(Image));
        checkGO.transform.SetParent(bgGO.transform, false);
        RectTransform crt = checkGO.GetComponent<RectTransform>();
        crt.anchorMin = Vector2.zero;
        crt.anchorMax = Vector2.one;
        crt.offsetMin = new Vector2(4, 4);
        crt.offsetMax = new Vector2(-4, -4);
        checkGO.GetComponent<Image>().color = new Color(0.78f, 0.66f, 0.49f, 1f);

        tgl.graphic = checkGO.GetComponent<Image>();
        tgl.targetGraphic = bgImg;
        tgl.isOn = initialValue;
        tgl.onValueChanged.AddListener(onChanged);

        GameObject lbl = new GameObject("Label", typeof(RectTransform), typeof(Text));
        lbl.transform.SetParent(go.transform, false);
        RectTransform lrt = lbl.GetComponent<RectTransform>();
        lrt.anchorMin = new Vector2(0, 0.5f);
        lrt.anchorMax = new Vector2(1, 0.5f);
        lrt.anchoredPosition = new Vector2(40, 0);
        lrt.sizeDelta = new Vector2(-50, 24);

        Text lt = lbl.GetComponent<Text>();
        lt.text = label;
        lt.resizeTextForBestFit = false;
        lt.fontSize = 28;
        lt.font = font;
        lt.alignment = TextAnchor.MiddleLeft;
        lt.color = new Color(1f, 1f, 1f, 1f);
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
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive) return;
            TogglePause();
        }
    }

    private void CreateSettingsButton(Transform parent, string name, float x, float y, float w, float h,
        string text, UnityEngine.Events.UnityAction action)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1);
        rt.anchorMax = new Vector2(0.5f, 1);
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
        txt.fontSize = 20;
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
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = 28;
            t.resizeTextForBestFit = false;
        }
    }

    public void TogglePause()
    {
        if (isPaused) Resume();
        else Pause();
    }

    public void Pause()
    {
        if (overlayPanel == null) return;
        isPaused = true;
        Time.timeScale = 0f;
        overlayPanel.SetActive(true);
        ShowPause();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        if (overlayPanel == null) return;
        isPaused = false;
        Time.timeScale = 1f;
        overlayPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void ShowPause()
    {
        if (pausePanel != null) pausePanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    private void ShowSettings()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    public void SaveGame()
    {
        GameData data = new GameData();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            data.playerX = player.transform.position.x;
            data.playerY = player.transform.position.y;
            data.playerZ = player.transform.position.z;
            HealthSystem hs = player.GetComponent<HealthSystem>();
            if (hs != null)
            {
                data.playerHP = hs.Health;
                data.playerStamina = hs.Stamina;
            }
        }

        data.sceneName = SceneManager.GetActiveScene().name;
        data.locationProgress = LocationManager.Instance != null ? LocationManager.Instance.currentLocationIndex : 0;
        data.defeatedMinibosses = LocationManager.Instance != null ? LocationManager.Instance.defeatedMinibossesMask : 0;

        if (CombatManager.Instance != null && CombatManager.Instance.IsCombatActive())
        {
            data.combatState = CombatManager.Instance.state.ToString();
            HealthSystem enemyHealth = CombatManager.Instance.GetEnemyHealth();
            if (enemyHealth != null)
            {
                data.enemyHP = enemyHealth.Health;
                data.enemyExists = true;
                data.enemyAlive = enemyHealth.Health > 0;
            }
            GameObject enemy = GameObject.Find("Enemy");
            if (enemy != null)
            {
                data.enemyX = enemy.transform.position.x;
                data.enemyY = enemy.transform.position.y;
                data.enemyZ = enemy.transform.position.z;
            }
        }

        if (AffinitySystem.Instance != null)
        {
            data.affinityStrength = AffinitySystem.Instance.StrengthPoints;
            data.affinityMagic = AffinitySystem.Instance.MagicPoints;
            data.affinityAgility = AffinitySystem.Instance.AgilityPoints;
            data.affinityTactics = AffinitySystem.Instance.TacticsPoints;
        }

        if (GameEndingManager.Instance != null)
        {
            data.endingType = GameEndingManager.Instance.currentEnding.ToString();
            data.angelDefeated = GameEndingManager.Instance.angelDefeated;
        }

        LootTracker.SaveToGameData(data);
        SaveSystem.SaveGame(data);
        Debug.Log("[Pause] Game saved.");
    }

    public void LoadGame()
    {
        if (!SaveSystem.SaveExists()) return;
        GameData data = SaveSystem.LoadGame();
        if (data == null) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            player.transform.position = new Vector3(data.playerX, data.playerY, data.playerZ);
            HealthSystem hs = player.GetComponent<HealthSystem>();
            if (hs != null)
            {
                hs.SetHealthDirect(data.playerHP);
                hs.SetStaminaDirect(data.playerStamina);
            }
            PlayerController pc = player.GetComponent<PlayerController>();
            if (pc != null)
            {
                pc.SnapToGrid();
                pc.ReassignAnimator();
            }
        }

        if (AffinitySystem.Instance != null)
        {
            AffinitySystem.Instance.strengthPoints = data.affinityStrength;
            AffinitySystem.Instance.magicPoints = data.affinityMagic;
            AffinitySystem.Instance.agilityPoints = data.affinityAgility;
            AffinitySystem.Instance.tacticsPoints = data.affinityTactics;
        }

        if (GameEndingManager.Instance != null)
        {
            if (!string.IsNullOrEmpty(data.endingType))
            {
                if (System.Enum.TryParse<EndingType>(data.endingType, out EndingType et))
                    GameEndingManager.Instance.currentEnding = et;
            }
            GameEndingManager.Instance.angelDefeated = data.angelDefeated;
        }

        if (LocationManager.Instance != null)
        {
            LocationManager.Instance.defeatedMinibossesMask = data.defeatedMinibosses;
            LocationManager.Instance.currentLocationIndex = data.locationProgress;
        }

        LootTracker.LoadFromGameData(data);
        Debug.Log("[Pause] Game loaded.");
    }

    public void QuitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public bool IsPaused()
    {
        return isPaused;
    }

    private void OnDestroy()
    {
        if (isPaused) Time.timeScale = 1f;
        if (Instance == this) Instance = null;
    }
}
