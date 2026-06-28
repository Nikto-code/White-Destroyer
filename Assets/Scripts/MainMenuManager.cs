using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;

public class MainMenuManager : MonoBehaviour
{
    private Font _serifFont;
    private GameObject mainPanel;
    private GameObject settingsPanel;
    private GameObject[] tabPanels = new GameObject[3];
    private Text[] tabTexts = new Text[3];
    private int activeTab;

    private void Awake()
    {
        _serifFont = Font.CreateDynamicFontFromOSFont("Times New Roman", 32);
        if (_serifFont == null) _serifFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        SetupCanvas();
        EnsureMainCamera();
        CreateUI();
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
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
        titleText.color = new Color(0.78f, 0.66f, 0.49f);
        titleText.supportRichText = true;

        CreateStyledButton(mainPanel.transform, "Новая игра", 0, 100, () => OnNewGame());
        CreateStyledButton(mainPanel.transform, "Загрузить", 0, 20, () => OnLoadGame());
        CreateStyledButton(mainPanel.transform, "Настройки", 0, -60, () => ShowSettings());
        CreateStyledButton(mainPanel.transform, "Выйти", 0, -140, () => OnQuit());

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

        CreateSettingsUI(settingsPanel.transform, font);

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
        CreateCenteredText(parent, "SettingsTitle", 0, 490, 500, 70, 52,
            "НАСТРОЙКИ", TextAnchor.MiddleCenter, FontStyle.Bold, font);

        string[] tabNames = { "Аудио", "Графика", "Управление" };
        for (int i = 0; i < 3; i++)
        {
            int idx = i;
            float x = (i - 1) * 260;
            GameObject btnGO = CreateCenteredTabButton(parent, tabNames[i], x, 440, () => SetActiveTab(idx));
            tabTexts[i] = btnGO.GetComponentInChildren<Text>();
        }

        for (int i = 0; i < 3; i++)
        {
            tabPanels[i] = new GameObject("TabPanel_" + tabNames[i], typeof(RectTransform));
            tabPanels[i].transform.SetParent(parent, false);
            RectTransform rtt = tabPanels[i].GetComponent<RectTransform>();
            rtt.anchorMin = Vector2.zero;
            rtt.anchorMax = Vector2.one;
            rtt.offsetMin = Vector2.zero;
            rtt.offsetMax = Vector2.zero;
            tabPanels[i].SetActive(false);
        }

        Transform audioTab = tabPanels[0].transform;
        CreateCenteredSlider(audioTab, "Master Volume", -400, 80, 400, font,
            SettingsManager.Instance != null ? SettingsManager.Instance.masterVolume : 1f,
            v => { if (SettingsManager.Instance != null) SettingsManager.Instance.SetMasterVolume(v); });
        CreateCenteredSlider(audioTab, "Music Volume", -400, 20, 400, font,
            SettingsManager.Instance != null ? SettingsManager.Instance.musicVolume : 0.8f,
            v => { if (SettingsManager.Instance != null) SettingsManager.Instance.SetMusicVolume(v); });
        CreateCenteredSlider(audioTab, "SFX Volume", -400, -40, 400, font,
            SettingsManager.Instance != null ? SettingsManager.Instance.sfxVolume : 0.8f,
            v => { if (SettingsManager.Instance != null) SettingsManager.Instance.SetSFXVolume(v); });

        Transform graphicsTab = tabPanels[1].transform;
        CreateCenteredResolutionDropdown(graphicsTab, "Resolution", -300, 80, font);
        CreateCenteredToggle(graphicsTab, "Fullscreen", -300, 20, font,
            SettingsManager.Instance != null && SettingsManager.Instance.fullscreen,
            v => { if (SettingsManager.Instance != null) SettingsManager.Instance.SetFullscreen(v); });
        CreateCenteredQualityDropdown(graphicsTab, "Quality", -300, -40, font);
        CreateCenteredToggle(graphicsTab, "VSync", -300, -100, font,
            SettingsManager.Instance != null && SettingsManager.Instance.vsyncEnabled,
            v => { if (SettingsManager.Instance != null) SettingsManager.Instance.SetVSync(v); });

        Transform controlsTab = tabPanels[2].transform;
        string[] controlLines = {
            "WASD — Передвижение",
            "Space — Атака",
            "E — Взаимодействие / Побег",
            "1-5 — Заклинания",
            "Esc — Пауза"
        };
        float lineY = 120;
        foreach (string line in controlLines)
        {
            GameObject bgLine = new GameObject("ControlBg_" + line, typeof(RectTransform), typeof(Image));
            bgLine.transform.SetParent(controlsTab, false);
            RectTransform brt = bgLine.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(0.5f, 1);
            brt.anchorMax = new Vector2(0.5f, 1);
            brt.anchoredPosition = new Vector2(0, lineY);
            brt.sizeDelta = new Vector2(620, 40);
            bgLine.GetComponent<Image>().color = new Color(0.06f, 0.03f, 0.09f, 0.5f);

            CreateCenteredText(controlsTab, "ControlLine", 0, lineY, 600, 36, 30,
                line, TextAnchor.MiddleCenter, FontStyle.Bold, font);
            lineY -= 50;
        }

        CreateStyledButton(parent, "Назад", 0, -440, () => ShowMain());

        SetActiveTab(0);
    }

    private void SetActiveTab(int index)
    {
        activeTab = index;
        for (int i = 0; i < tabPanels.Length; i++)
        {
            tabPanels[i].SetActive(i == index);
            if (tabTexts[i] != null)
                tabTexts[i].color = Color.white;
        }
    }

    // ─── Styled Button ───────────────────────────────────────────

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
        txt.color = new Color(0.91f, 0.91f, 0.91f);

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
        t.color = new Color(0.91f, 0.91f, 0.91f);
        t.supportRichText = true;
        return go;
    }

    private GameObject CreateCenteredTabButton(Transform parent, string label, float x, float y,
        UnityEngine.Events.UnityAction action)
    {
        Font font = _serifFont;

        GameObject go = new GameObject("TabBtn_" + label, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(220, 50);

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
        txt.color = new Color(0.91f, 0.91f, 0.91f);

        Button btn = go.GetComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(action);
        ColorBlock cb = btn.colors;
        cb.normalColor = new Color(0.16f, 0.16f, 0.16f, 1f);
        cb.highlightedColor = new Color(0.3f, 0.27f, 0.2f, 1f);
        cb.pressedColor = new Color(0.08f, 0.08f, 0.08f, 1f);
        btn.colors = cb;

        return go;
    }

    private void CreateCenteredSlider(Transform parent, string label, float x, float y, float width, Font font,
        float initialValue, UnityEngine.Events.UnityAction<float> onChanged)
    {
        GameObject go = new GameObject("Sld_" + label, typeof(RectTransform), typeof(Slider));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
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
        lt.fontSize = 30;
        lt.font = font;
        lt.fontStyle = FontStyle.Bold;
        lt.alignment = TextAnchor.MiddleRight;
        lt.color = new Color(0.91f, 0.91f, 0.91f);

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
        handle.GetComponent<Image>().color = new Color(0.91f, 0.91f, 0.91f);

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
        vt.fontSize = 30;
        vt.font = font;
        vt.fontStyle = FontStyle.Bold;
        vt.alignment = TextAnchor.MiddleLeft;
        vt.color = new Color(0.91f, 0.91f, 0.91f);

        slider.onValueChanged.AddListener(v =>
        {
            vt.text = Mathf.RoundToInt(v * 100) + "%";
            onChanged.Invoke(v);
        });
    }

    private void CreateCenteredResolutionDropdown(Transform parent, string label, float x, float y, Font font)
    {
        GameObject go = new GameObject("DD_Resolution", typeof(RectTransform), typeof(Dropdown));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x + 130, y);
        rt.sizeDelta = new Vector2(300, 30);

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
        capText.fontSize = 30;
        capText.font = font;
        capText.fontStyle = FontStyle.Bold;
        capText.alignment = TextAnchor.MiddleLeft;
        capText.color = new Color(0.91f, 0.91f, 0.91f);
        capText.text = options[currentIndex];
        dd.captionText = capText;

        RectTransform templ = CreateCenteredDropdownTemplate(parent, font);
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
        lt.fontSize = 30;
        lt.font = font;
        lt.fontStyle = FontStyle.Bold;
        lt.alignment = TextAnchor.MiddleRight;
        lt.color = new Color(0.91f, 0.91f, 0.91f);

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
        at.fontSize = 30;
        at.font = font;
        at.fontStyle = FontStyle.Bold;
        at.alignment = TextAnchor.MiddleCenter;
        at.color = new Color(0.91f, 0.91f, 0.91f);
    }

    private void CreateCenteredQualityDropdown(Transform parent, string label, float x, float y, Font font)
    {
        GameObject go = new GameObject("DD_Quality", typeof(RectTransform), typeof(Dropdown));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x + 130, y);
        rt.sizeDelta = new Vector2(300, 30);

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
        capText.fontSize = 30;
        capText.font = font;
        capText.fontStyle = FontStyle.Bold;
        capText.alignment = TextAnchor.MiddleLeft;
        capText.color = new Color(0.91f, 0.91f, 0.91f);
        capText.text = qualityNames[dd.value];
        dd.captionText = capText;

        RectTransform templ = CreateCenteredDropdownTemplate(parent, font);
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
        lt.fontSize = 30;
        lt.font = font;
        lt.fontStyle = FontStyle.Bold;
        lt.alignment = TextAnchor.MiddleRight;
        lt.color = new Color(0.91f, 0.91f, 0.91f);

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
        at.fontSize = 30;
        at.font = font;
        at.fontStyle = FontStyle.Bold;
        at.alignment = TextAnchor.MiddleCenter;
        at.color = new Color(0.91f, 0.91f, 0.91f);
    }

    private RectTransform CreateCenteredDropdownTemplate(Transform parent, Font font)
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
        itemText.fontSize = 28;
        itemText.font = font;
        itemText.fontStyle = FontStyle.Bold;
        itemText.alignment = TextAnchor.MiddleLeft;
        itemText.color = new Color(0.91f, 0.91f, 0.91f);

        Toggle toggle = item.GetComponent<Toggle>();
        toggle.targetGraphic = itemLabel.GetComponent<Text>();
        toggle.isOn = true;
        toggle.colors = ColorBlock.defaultColorBlock;

        return trt;
    }

    private void CreateCenteredToggle(Transform parent, string label, float x, float y, Font font,
        bool initialValue, UnityEngine.Events.UnityAction<bool> onChanged)
    {
        GameObject go = new GameObject("Tgl_" + label, typeof(RectTransform), typeof(Toggle));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x + 130, y);
        rt.sizeDelta = new Vector2(300, 30);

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
        lt.fontSize = 30;
        lt.font = font;
        lt.fontStyle = FontStyle.Bold;
        lt.alignment = TextAnchor.MiddleLeft;
        lt.color = new Color(0.91f, 0.91f, 0.91f);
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
        SetActiveTab(0);
    }

    public void ShowMain()
    {
        if (SettingsManager.Instance != null) SettingsManager.Instance.SaveSettings();
        mainPanel.SetActive(true);
        settingsPanel.SetActive(false);
    }
}
