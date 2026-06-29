using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    private Font _serifFont;

    [Header("Player Stats")]
    public Text hpText;
    public Text staminaText;
    public Image hpBarFill;
    public Image staminaBarFill;

    [Header("Combat UI")]
    public GameObject combatPanel;
    public Text enemyHpText;

    public bool IsDialogueActive => DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive;

    [Header("Ending Choice UI")]
    public GameObject endingChoicePanel;
    public Button endingChoiceBtn1;
    public Button endingChoiceBtn2;

    public Text messageText;
    public Text strengthArmorText;
    private Text _victoryDefeatText;

    private HealthSystem _playerHealth;
    private HealthSystem _enemyHealth;
    private Canvas _canvas;
    private bool _eventsSubscribed;

    private static readonly string[] AffinityNames = { "Strength", "Magic", "Agility", "Tactics" };
    private static readonly Color[] AffinityColors =
    {
        new Color(0.85f, 0.25f, 0.25f),
        new Color(0.25f, 0.45f, 0.95f),
        new Color(0.25f, 0.85f, 0.35f),
        new Color(0.65f, 0.35f, 0.85f)
    };
    private static readonly string[] AffinityIcons = { "\u2694", "\u2727", "\u279E", "\u25C6" };

    private GameObject _affinityWindow;
    private bool _affinityWindowOpen;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;

        _serifFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        _canvas = GetComponent<Canvas>();
        _canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = GetComponent<CanvasScaler>();
        if (scaler == null) scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        transform.SetAsLastSibling();
    }

    private void Start()
    {
        CreateUIElements();
        TryFindPlayerAndSubscribe();
        ForceUpdateUI();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            _affinityWindowOpen = !_affinityWindowOpen;
            if (_affinityWindow != null)
                _affinityWindow.SetActive(_affinityWindowOpen);
        }

        if (_affinityWindowOpen)
            RefreshAffinityWindow();
    }

    private void TryFindPlayerAndSubscribe()
    {
        if (_playerHealth != null && _eventsSubscribed) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        HealthSystem hs = player.GetComponent<HealthSystem>();
        if (hs == null) return;

        if (_playerHealth != null)
        {
            _playerHealth.OnHealthChanged -= UpdateHealthText;
            _playerHealth.OnStaminaChanged -= UpdateStaminaText;
            _playerHealth.OnDeath -= OnPlayerDeath;
        }

        _playerHealth = hs;
        _playerHealth.OnHealthChanged += UpdateHealthText;
        _playerHealth.OnStaminaChanged += UpdateStaminaText;
        _playerHealth.OnDeath += OnPlayerDeath;
        _eventsSubscribed = true;
    }

    private void CreateUIElements()
    {
        CreateHPBar();
        CreateStaminaBar();

        if (combatPanel == null)
        {
            combatPanel = new GameObject("CombatPanel", typeof(RectTransform), typeof(Image));
            combatPanel.transform.SetParent(transform, false);
            RectTransform cprt = combatPanel.GetComponent<RectTransform>();
            cprt.anchorMin = Vector2.zero;
            cprt.anchorMax = Vector2.one;
            cprt.offsetMin = Vector2.zero;
            cprt.offsetMax = Vector2.zero;
            Image cpImg = combatPanel.GetComponent<Image>();
            cpImg.color = Color.clear;
            cpImg.raycastTarget = false;
            combatPanel.SetActive(false);
        }

        if (enemyHpText == null)
            enemyHpText = CreateUIText("EnemyHPText", new Vector2(1, 1), new Vector2(-20, -30), new Vector2(320, 40),
                "HP: 100 / 100", 26, _serifFont, TextAnchor.MiddleRight, new Color(0.91f, 0.91f, 0.91f));

        CreateVictoryDefeatText();
        CreateEndingChoiceUI();
        CreateMessageText();
        CreateAffinityWindow();
        CreateStrengthArmorText();
    }

    private void CreateAffinityWindow()
    {
        _affinityWindow = new GameObject("AffinityWindow", typeof(RectTransform), typeof(Image));
        _affinityWindow.transform.SetParent(transform, false);
        RectTransform wrt = _affinityWindow.GetComponent<RectTransform>();
        wrt.pivot = new Vector2(0, 1);
        wrt.anchorMin = new Vector2(0, 1);
        wrt.anchorMax = new Vector2(0, 1);
        wrt.anchoredPosition = new Vector2(10, -10);
        wrt.sizeDelta = new Vector2(440, 330);

        Image bg = _affinityWindow.GetComponent<Image>();
        bg.color = new Color(0.07f, 0.07f, 0.07f, 1f);
        bg.raycastTarget = false;

        Font smallFont = Font.CreateDynamicFontFromOSFont("Times New Roman", 18);
        if (smallFont == null) smallFont = _serifFont;

        float startY = -10;
        float rowHeight = 75;

        for (int i = 0; i < 4; i++)
        {
            float yPos = startY - i * rowHeight;

            GameObject row = new GameObject($"AffRow_{i}", typeof(RectTransform));
            row.transform.SetParent(_affinityWindow.transform, false);
            RectTransform rrt = row.GetComponent<RectTransform>();
            rrt.pivot = new Vector2(0, 1);
            rrt.anchorMin = new Vector2(0, 1);
            rrt.anchorMax = new Vector2(0, 1);
            rrt.anchoredPosition = new Vector2(10, yPos);
            rrt.sizeDelta = new Vector2(420, rowHeight);

            GameObject iconObj = new GameObject($"Icon_{i}", typeof(RectTransform), typeof(Text));
            iconObj.transform.SetParent(row.transform, false);
            RectTransform irt = iconObj.GetComponent<RectTransform>();
            irt.pivot = new Vector2(0, 1);
            irt.anchorMin = new Vector2(0, 1);
            irt.anchorMax = new Vector2(0, 1);
            irt.anchoredPosition = new Vector2(0, -4);
            irt.sizeDelta = new Vector2(24, 24);
            Text iconText = iconObj.GetComponent<Text>();
            iconText.text = AffinityIcons[i];
            iconText.font = _serifFont;
            iconText.fontSize = 18;
            iconText.alignment = TextAnchor.MiddleCenter;
            iconText.color = AffinityColors[i];
            iconText.supportRichText = true;

            GameObject nameObj = new GameObject($"Name_{i}", typeof(RectTransform), typeof(Text));
            nameObj.transform.SetParent(row.transform, false);
            RectTransform nrt = nameObj.GetComponent<RectTransform>();
            nrt.pivot = new Vector2(0, 1);
            nrt.anchorMin = new Vector2(0, 1);
            nrt.anchorMax = new Vector2(0, 1);
            nrt.anchoredPosition = new Vector2(28, -4);
            nrt.sizeDelta = new Vector2(80, 24);
            Text nameText = nameObj.GetComponent<Text>();
            nameText.text = AffinityNames[i];
            nameText.font = _serifFont;
            nameText.fontSize = 16;
            nameText.alignment = TextAnchor.MiddleLeft;
            nameText.color = new Color(0.91f, 0.91f, 0.91f);
            nameText.fontStyle = FontStyle.Bold;
            nameText.supportRichText = true;

            GameObject barBg = new GameObject($"BarBg_{i}", typeof(RectTransform), typeof(Image));
            barBg.transform.SetParent(row.transform, false);
            RectTransform bbrt = barBg.GetComponent<RectTransform>();
            bbrt.pivot = new Vector2(0, 1);
            bbrt.anchorMin = new Vector2(0, 1);
            bbrt.anchorMax = new Vector2(0, 1);
            bbrt.anchoredPosition = new Vector2(115, -32);
            bbrt.sizeDelta = new Vector2(170, 10);
            Image barBgImg = barBg.GetComponent<Image>();
            barBgImg.color = new Color(0.2f, 0.2f, 0.2f, 1f);

            GameObject barFill = new GameObject($"BarFill_{i}", typeof(RectTransform), typeof(Image));
            barFill.transform.SetParent(barBg.transform, false);
            RectTransform bfrt = barFill.GetComponent<RectTransform>();
            bfrt.anchorMin = Vector2.zero;
            bfrt.anchorMax = new Vector2(0, 1);
            bfrt.pivot = new Vector2(0, 0.5f);
            bfrt.offsetMin = Vector2.zero;
            bfrt.offsetMax = Vector2.zero;
            Image barFillImg = barFill.GetComponent<Image>();
            barFillImg.name = $"BarFillImg_{i}";
            barFillImg.color = AffinityColors[i];
            barFillImg.type = Image.Type.Filled;
            barFillImg.fillMethod = Image.FillMethod.Horizontal;
            barFillImg.fillAmount = 0f;

            GameObject lvlObj = new GameObject($"Level_{i}", typeof(RectTransform), typeof(Text));
            lvlObj.transform.SetParent(row.transform, false);
            RectTransform lrt = lvlObj.GetComponent<RectTransform>();
            lrt.pivot = new Vector2(0, 1);
            lrt.anchorMin = new Vector2(0, 1);
            lrt.anchorMax = new Vector2(0, 1);
            lrt.anchoredPosition = new Vector2(295, -4);
            lrt.sizeDelta = new Vector2(44, 24);
            Text lvlText = lvlObj.GetComponent<Text>();
            lvlText.name = $"LevelText_{i}";
            lvlText.text = "Lv.0";
            lvlText.font = smallFont;
            lvlText.fontSize = 14;
            lvlText.alignment = TextAnchor.MiddleLeft;
            lvlText.color = AffinityColors[i];
            lvlText.fontStyle = FontStyle.Bold;
            lvlText.supportRichText = true;

            GameObject xpObj = new GameObject($"XP_{i}", typeof(RectTransform), typeof(Text));
            xpObj.transform.SetParent(row.transform, false);
            RectTransform xrt = xpObj.GetComponent<RectTransform>();
            xrt.pivot = new Vector2(0, 1);
            xrt.anchorMin = new Vector2(0, 1);
            xrt.anchorMax = new Vector2(0, 1);
            xrt.anchoredPosition = new Vector2(340, -4);
            xrt.sizeDelta = new Vector2(80, 24);
            Text xpText = xpObj.GetComponent<Text>();
            xpText.name = $"XPText_{i}";
            xpText.text = "XP: 0 / 3";
            xpText.font = smallFont;
            xpText.fontSize = 13;
            xpText.alignment = TextAnchor.MiddleLeft;
            xpText.color = new Color(0.7f, 0.7f, 0.7f);
            xpText.supportRichText = true;
        }

        _affinityWindow.SetActive(false);
    }

    private void RefreshAffinityWindow()
    {
        AffinitySystem aff = AffinitySystem.Instance;
        if (aff == null) return;

        for (int i = 0; i < 4; i++)
        {
            AffinityType type = (AffinityType)i;
            int points = aff.GetPointsForType(type);
            int level = aff.GetLevelForType(type);
            int[] thresholds = aff.levelThresholds;
            int nextThreshold = level < thresholds.Length ? thresholds[level] : thresholds[thresholds.Length - 1];
            int prevThreshold = level > 0 ? thresholds[level - 1] : 0;
            int progress = points - prevThreshold;
            int needed = nextThreshold - prevThreshold;

            Text lvlText = _affinityWindow.transform.Find($"AffRow_{i}/LevelText_{i}")?.GetComponent<Text>();
            if (lvlText != null) lvlText.text = $"Lv.{level}";

            Text xpText = _affinityWindow.transform.Find($"AffRow_{i}/XPText_{i}")?.GetComponent<Text>();
            if (xpText != null) xpText.text = $"XP: {progress} / {needed}";

            Image barFill = _affinityWindow.transform.Find($"AffRow_{i}/BarBg_{i}/BarFillImg_{i}")?.GetComponent<Image>();
            if (barFill != null) barFill.fillAmount = needed > 0 ? (float)progress / needed : 1f;
        }
    }

    private void CreateHPBar()
    {
        GameObject bgObj = new GameObject("HPBarBG", typeof(RectTransform), typeof(Image));
        bgObj.transform.SetParent(transform, false);
        RectTransform bgRT = bgObj.GetComponent<RectTransform>();
        bgRT.anchorMin = new Vector2(0, 0);
        bgRT.anchorMax = new Vector2(0, 0);
        bgRT.anchoredPosition = new Vector2(20, 70);
        bgRT.sizeDelta = new Vector2(260, 26);

        Image bgImg = bgObj.GetComponent<Image>();
        bgImg.color = new Color(0.2f, 0.03f, 0.03f, 0.9f);

        GameObject fillObj = new GameObject("HPBarFill", typeof(RectTransform), typeof(Image));
        fillObj.transform.SetParent(bgObj.transform, false);
        RectTransform fillRT = fillObj.GetComponent<RectTransform>();
        fillRT.anchorMin = Vector2.zero;
        fillRT.anchorMax = new Vector2(1, 1);
        fillRT.offsetMin = new Vector2(2, 2);
        fillRT.offsetMax = new Vector2(-2, -2);

        Image fillImg = fillObj.GetComponent<Image>();
        fillImg.color = new Color(0.85f, 0.15f, 0.15f, 1f);
        fillImg.type = Image.Type.Filled;
        fillImg.fillMethod = Image.FillMethod.Horizontal;
        fillImg.fillAmount = 1f;
        hpBarFill = fillImg;

        GameObject txtObj = new GameObject("HPText", typeof(RectTransform), typeof(Text));
        txtObj.transform.SetParent(bgObj.transform, false);
        RectTransform tRT = txtObj.GetComponent<RectTransform>();
        tRT.anchorMin = Vector2.zero;
        tRT.anchorMax = Vector2.one;
        tRT.offsetMin = Vector2.zero;
        tRT.offsetMax = Vector2.zero;

        Text t = txtObj.GetComponent<Text>();
        t.text = "HP: 100 / 100";
        t.font = _serifFont;
        t.fontSize = 22;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.white;
        t.fontStyle = FontStyle.Bold;
        t.supportRichText = true;
        t.resizeTextForBestFit = false;
        hpText = t;
    }

    private void CreateStaminaBar()
    {
        GameObject bgObj = new GameObject("StaminaBarBG", typeof(RectTransform), typeof(Image));
        bgObj.transform.SetParent(transform, false);
        RectTransform bgRT = bgObj.GetComponent<RectTransform>();
        bgRT.anchorMin = new Vector2(0, 0);
        bgRT.anchorMax = new Vector2(0, 0);
        bgRT.anchoredPosition = new Vector2(20, 35);
        bgRT.sizeDelta = new Vector2(260, 26);

        Image bgImg = bgObj.GetComponent<Image>();
        bgImg.color = new Color(0.03f, 0.05f, 0.25f, 0.9f);

        GameObject fillObj = new GameObject("StaminaBarFill", typeof(RectTransform), typeof(Image));
        fillObj.transform.SetParent(bgObj.transform, false);
        RectTransform fillRT = fillObj.GetComponent<RectTransform>();
        fillRT.anchorMin = Vector2.zero;
        fillRT.anchorMax = new Vector2(1, 1);
        fillRT.offsetMin = new Vector2(2, 2);
        fillRT.offsetMax = new Vector2(-2, -2);

        Image fillImg = fillObj.GetComponent<Image>();
        fillImg.color = new Color(0.2f, 0.5f, 0.9f, 1f);
        fillImg.type = Image.Type.Filled;
        fillImg.fillMethod = Image.FillMethod.Horizontal;
        fillImg.fillAmount = 1f;
        staminaBarFill = fillImg;

        GameObject txtObj = new GameObject("StaminaText", typeof(RectTransform), typeof(Text));
        txtObj.transform.SetParent(bgObj.transform, false);
        RectTransform tRT = txtObj.GetComponent<RectTransform>();
        tRT.anchorMin = Vector2.zero;
        tRT.anchorMax = Vector2.one;
        tRT.offsetMin = Vector2.zero;
        tRT.offsetMax = Vector2.zero;

        Text t = txtObj.GetComponent<Text>();
        t.text = "Stamina: 100 / 100";
        t.font = _serifFont;
        t.fontSize = 22;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.white;
        t.fontStyle = FontStyle.Bold;
        t.supportRichText = true;
        t.resizeTextForBestFit = false;
        staminaText = t;
    }

    private Text CreateUIText(string name, Vector2 anchor, Vector2 anchorPos, Vector2 sizeDelta,
        string text, int fontSize, Font font, TextAnchor alignment, Color color, Transform parent = null)
    {
        if (parent == null) parent = transform;
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.anchoredPosition = anchorPos;
        rt.sizeDelta = sizeDelta;
        Text t = go.GetComponent<Text>();
        t.text = text;
        t.fontSize = fontSize;
        t.font = font;
        t.alignment = alignment;
        t.color = color;
        t.supportRichText = true;
        t.resizeTextForBestFit = false;
        return t;
    }

    private void ApplyFontToAllTexts()
    {
        Text[] allTexts = GetComponentsInChildren<Text>(true);
        foreach (Text t in allTexts)
            t.font = _serifFont;
    }

    private void OnDestroy()
    {
        if (_playerHealth != null)
        {
            _playerHealth.OnHealthChanged -= UpdateHealthText;
            _playerHealth.OnStaminaChanged -= UpdateStaminaText;
            _playerHealth.OnDeath -= OnPlayerDeath;
        }
        if (Instance == this) Instance = null;
    }

    private void OnPlayerDeath()
    {
        ForceUpdateUI();
        ShowVictoryDefeat("ПОРАЖЕНИЕ!", new Color(0.83f, 0.18f, 0.18f));
    }

    public void ForceUpdateUI()
    {
        TryFindPlayerAndSubscribe();

        ApplyFontToAllTexts();

        if (_playerHealth == null) return;

        bool inCombat = CombatManager.Instance != null && CombatManager.Instance.IsCombatActive();

        if (inCombat)
        {
            _enemyHealth = CombatManager.Instance.GetEnemyHealth();
            if (combatPanel != null) combatPanel.SetActive(true);
            UpdateEnemyHP();
        }
        else
        {
            _enemyHealth = null;
            if (combatPanel != null) combatPanel.SetActive(false);
        }

        UpdateHealthText(_playerHealth.Health);
        UpdateStaminaText(_playerHealth.Stamina);
        UpdateStrengthArmorText();
    }

    private void UpdateHealthText(int currentHealth)
    {
        if (hpText == null || hpBarFill == null || _playerHealth == null) return;
        int maxHp = _playerHealth.MaxHealth;
        hpText.text = $"HP: {currentHealth} / {maxHp}";
        hpText.font = _serifFont;
        hpText.fontSize = 22;
        hpText.color = currentHealth <= 30
            ? new Color(0.83f, 0.35f, 0.35f, 1f)
            : Color.white;
        hpText.supportRichText = true;
        hpText.resizeTextForBestFit = false;
        hpBarFill.fillAmount = (float)currentHealth / maxHp;
    }

    private void UpdateStaminaText(int currentStamina)
    {
        if (staminaText == null || staminaBarFill == null || _playerHealth == null) return;
        int maxStamina = _playerHealth.MaxStamina;
        staminaText.text = $"Stamina: {currentStamina} / {maxStamina}";
        staminaText.font = _serifFont;
        staminaText.fontSize = 22;
        staminaText.color = Color.white;
        staminaText.supportRichText = true;
        staminaText.resizeTextForBestFit = false;
        staminaBarFill.fillAmount = (float)currentStamina / maxStamina;
    }

    private void UpdateEnemyHP()
    {
        if (enemyHpText == null || _enemyHealth == null) return;
        enemyHpText.text = $"HP: {_enemyHealth.Health} / {_enemyHealth.MaxHealth}";
        enemyHpText.font = _serifFont;
        enemyHpText.fontSize = 26;
        enemyHpText.color = Color.white;
        enemyHpText.supportRichText = true;
        enemyHpText.resizeTextForBestFit = false;
    }

    private void CreateVictoryDefeatText()
    {
        if (_victoryDefeatText != null) return;
        _victoryDefeatText = CreateUIText("VictoryDefeatText", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(600, 80),
            "", 72, _serifFont, TextAnchor.MiddleCenter, Color.white);
        _victoryDefeatText.gameObject.SetActive(false);
    }

    public void ShowVictoryDefeat(string message, Color color)
    {
        if (_victoryDefeatText == null) return;
        _victoryDefeatText.text = message;
        _victoryDefeatText.color = color;
        _victoryDefeatText.gameObject.SetActive(true);
        CancelInvoke(nameof(HideVictoryDefeat));
        Invoke(nameof(HideVictoryDefeat), 2f);
    }

    private void CreateStrengthArmorText()
    {
        if (strengthArmorText != null) return;
        strengthArmorText = CreateUIText("StrengthArmorText",
            new Vector2(0, 0), new Vector2(20, 5), new Vector2(260, 24),
            "STR Lv.0 | Armor: +0",
            18, _serifFont, TextAnchor.MiddleLeft, Color.white);
    }

    private void UpdateStrengthArmorText()
    {
        if (strengthArmorText == null) return;
        AffinitySystem aff = AffinitySystem.Instance;
        int strLv = aff != null ? aff.StrengthLevel : 0;
        int armor = _playerHealth != null ? _playerHealth.GetArmor() : 0;
        string weapon = WeaponSystem.Instance != null ? WeaponSystem.Instance.GetWeaponName() : "—";
        string armorName = ArmorSystem.Instance != null ? ArmorSystem.Instance.GetArmorName() : "—";
        strengthArmorText.text = $"STR Lv.{strLv} | {weapon} | {armorName} [+{armor}]";
        strengthArmorText.font = _serifFont;
        strengthArmorText.fontSize = 18;
        strengthArmorText.color = Color.white;
        strengthArmorText.supportRichText = true;
        strengthArmorText.resizeTextForBestFit = false;
    }

    private void HideVictoryDefeat()
    {
        if (_victoryDefeatText != null)
            _victoryDefeatText.gameObject.SetActive(false);
    }

    private void CreateMessageText()
    {
        if (messageText != null) return;
        messageText = CreateUIText("MessageText", new Vector2(0.5f, 0), new Vector2(0, 200), new Vector2(450, 60),
            "", 32, _serifFont, TextAnchor.MiddleCenter, new Color(0.91f, 0.91f, 0.91f));
        messageText.gameObject.SetActive(false);
    }

    public void ShowMessage(string msg, float duration = 3f)
    {
        if (messageText == null) return;
        messageText.text = msg;
        messageText.gameObject.SetActive(true);
        CancelInvoke(nameof(HideMessage));
        Invoke(nameof(HideMessage), duration);
    }

    public void HideMessage()
    {
        if (messageText == null) return;
        messageText.gameObject.SetActive(false);
    }

    private void CreateEndingChoiceUI()
    {
        if (endingChoicePanel != null) return;

        endingChoicePanel = new GameObject("EndingChoicePanel", typeof(RectTransform), typeof(Image));
        endingChoicePanel.transform.SetParent(transform, false);
        RectTransform prt = endingChoicePanel.GetComponent<RectTransform>();
        prt.anchorMin = Vector2.zero; prt.anchorMax = Vector2.one;
        prt.offsetMin = Vector2.zero; prt.offsetMax = Vector2.zero;
        endingChoicePanel.GetComponent<Image>().color = new Color(0, 0, 0, 0.85f);
        endingChoicePanel.SetActive(false);

        Font font = _serifFont;

        GameObject titleGO = new GameObject("EndingTitle", typeof(RectTransform), typeof(Text));
        titleGO.transform.SetParent(endingChoicePanel.transform, false);
        RectTransform trt = titleGO.GetComponent<RectTransform>();
        trt.anchorMin = new Vector2(0.5f, 0.5f); trt.anchorMax = new Vector2(0.5f, 0.5f);
        trt.anchoredPosition = new Vector2(0, 120); trt.sizeDelta = new Vector2(600, 60);
        Text titleText = titleGO.GetComponent<Text>();
        titleText.text = "THE ANGEL FALLS";
        titleText.fontSize = 48; titleText.font = font;
        titleText.alignment = TextAnchor.MiddleCenter; titleText.color = new Color(0.78f, 0.66f, 0.49f);
        titleText.fontStyle = FontStyle.Bold;

        GameObject descGO = new GameObject("EndingDesc", typeof(RectTransform), typeof(Text));
        descGO.transform.SetParent(endingChoicePanel.transform, false);
        RectTransform drt = descGO.GetComponent<RectTransform>();
        drt.anchorMin = new Vector2(0.5f, 0.5f); drt.anchorMax = new Vector2(0.5f, 0.5f);
        drt.anchoredPosition = new Vector2(0, 50); drt.sizeDelta = new Vector2(600, 50);
        Text descText = descGO.GetComponent<Text>();
        descText.text = "Choose your fate:";
        descText.fontSize = 32; descText.font = font;
        descText.alignment = TextAnchor.MiddleCenter; descText.color = new Color(0.7f, 0.7f, 0.7f);

        endingChoiceBtn1 = CreateChoiceButton(endingChoicePanel.transform, "Take Black Armor",
            new Vector2(0, -30), "Embrace power and destroy the body.", font,
            () => { OnEndingChosen(EndingType.BlackArmor); });

        endingChoiceBtn2 = CreateChoiceButton(endingChoicePanel.transform, "Become Vessel",
            new Vector2(0, -130), "Let the world perish.", font,
            () => { OnEndingChosen(EndingType.BecomeVessel); });
    }

    private Button CreateChoiceButton(Transform parent, string label, Vector2 pos, string desc, Font font,
        UnityEngine.Events.UnityAction action)
    {
        GameObject go = new GameObject("Btn_" + label, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f); rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(520, 70);

        Image img = go.GetComponent<Image>();
        img.color = new Color(0.16f, 0.16f, 0.16f, 1f);

        GameObject lbl = new GameObject("Label", typeof(RectTransform), typeof(Text));
        lbl.transform.SetParent(go.transform, false);
        RectTransform lrt = lbl.GetComponent<RectTransform>();
        lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one;
        lrt.offsetMin = new Vector2(0, 20); lrt.offsetMax = Vector2.zero;
        Text txt = lbl.GetComponent<Text>();
        txt.text = label; txt.fontSize = 36; txt.font = font;
        txt.alignment = TextAnchor.MiddleCenter; txt.color = new Color(0.91f, 0.91f, 0.91f);
        txt.fontStyle = FontStyle.Bold;

        GameObject descGO = new GameObject("Desc", typeof(RectTransform), typeof(Text));
        descGO.transform.SetParent(go.transform, false);
        RectTransform drt = descGO.GetComponent<RectTransform>();
        drt.anchorMin = new Vector2(0, 0); drt.anchorMax = new Vector2(1, 0);
        drt.anchoredPosition = new Vector2(0, -25); drt.sizeDelta = new Vector2(0, 25);
        Text dt = descGO.GetComponent<Text>();
        dt.text = desc; dt.fontSize = 22; dt.font = font;
        dt.alignment = TextAnchor.MiddleCenter; dt.color = new Color(0.6f, 0.6f, 0.6f);

        Button btn = go.GetComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(action);
        ColorBlock cb = btn.colors;
        cb.normalColor = new Color(0.16f, 0.16f, 0.16f, 1f);
        cb.highlightedColor = new Color(0.3f, 0.27f, 0.2f, 1f);
        cb.pressedColor = new Color(0.1f, 0.1f, 0.1f, 1f);
        btn.colors = cb;

        return btn;
    }

    public void ShowEndingChoice()
    {
        if (endingChoicePanel != null)
        {
            endingChoicePanel.SetActive(true);
            if (CombatManager.Instance != null)
                CombatManager.Instance.state = CombatState.Idle;
        }
    }

    private void OnEndingChosen(EndingType ending)
    {
        endingChoicePanel.SetActive(false);
        GameEndingManager.Instance.TriggerEnding(ending);
        Debug.Log($"[Ending] Player chose: {ending}");
    }
}
