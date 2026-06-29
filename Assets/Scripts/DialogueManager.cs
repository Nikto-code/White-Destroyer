using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    private static DialogueManager instance;
    public static DialogueManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindAnyObjectByType<DialogueManager>();
                if (instance == null)
                {
                    GameObject go = new GameObject("DialogueManager");
                    instance = go.AddComponent<DialogueManager>();
                }
            }
            return instance;
        }
    }

    public bool IsDialogueActive { get; private set; }

    private Canvas canvas;
    private GameObject overlay;
    private GameObject panel;
    private Text npcNameText;
    private Text dialogueText;
    private GameObject responseContainer;

    private NPC currentNPC;
    private int currentNodeIndex;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this);
            return;
        }
        instance = this;
        CreateUI();
    }

    private void CreateUI()
    {
        GameObject canvasGO = new GameObject("DialogueCanvas");
        canvasGO.transform.SetParent(transform);
        canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        overlay = new GameObject("Overlay", typeof(RectTransform), typeof(Image));
        overlay.transform.SetParent(canvas.transform, false);
        RectTransform oRT = overlay.GetComponent<RectTransform>();
        oRT.anchorMin = Vector2.zero;
        oRT.anchorMax = Vector2.one;
        oRT.sizeDelta = Vector2.zero;
        Image oImg = overlay.GetComponent<Image>();
        oImg.color = new Color(0, 0, 0, 0.4f);
        oImg.raycastTarget = true;

        panel = new GameObject("DialoguePanel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvas.transform, false);
        RectTransform pRT = panel.GetComponent<RectTransform>();
        pRT.anchorMin = new Vector2(0.2f, 0.3f);
        pRT.anchorMax = new Vector2(0.8f, 0.7f);
        pRT.sizeDelta = Vector2.zero;
        Image pImg = panel.GetComponent<Image>();
        pImg.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        GameObject nameGO = new GameObject("NPCName", typeof(RectTransform), typeof(Text));
        nameGO.transform.SetParent(panel.transform, false);
        RectTransform nRT = nameGO.GetComponent<RectTransform>();
        nRT.anchorMin = new Vector2(0, 0.85f);
        nRT.anchorMax = new Vector2(1, 1);
        nRT.sizeDelta = Vector2.zero;
        npcNameText = nameGO.GetComponent<Text>();
        npcNameText.font = font;
        npcNameText.fontSize = 24;
        npcNameText.fontStyle = FontStyle.Bold;
        npcNameText.color = new Color(0.8f, 0.7f, 0.5f);
        npcNameText.alignment = TextAnchor.MiddleCenter;

        GameObject textGO = new GameObject("DialogueText", typeof(RectTransform), typeof(Text));
        textGO.transform.SetParent(panel.transform, false);
        RectTransform tRT = textGO.GetComponent<RectTransform>();
        tRT.anchorMin = new Vector2(0.05f, 0.2f);
        tRT.anchorMax = new Vector2(0.95f, 0.8f);
        tRT.sizeDelta = Vector2.zero;
        dialogueText = textGO.GetComponent<Text>();
        dialogueText.font = font;
        dialogueText.fontSize = 18;
        dialogueText.color = Color.white;
        dialogueText.alignment = TextAnchor.MiddleCenter;
        dialogueText.horizontalOverflow = HorizontalWrapMode.Wrap;

        responseContainer = new GameObject("ResponseContainer", typeof(RectTransform));
        responseContainer.transform.SetParent(panel.transform, false);
        RectTransform rRT = responseContainer.GetComponent<RectTransform>();
        rRT.anchorMin = new Vector2(0, 0);
        rRT.anchorMax = new Vector2(1, 0.15f);
        rRT.sizeDelta = Vector2.zero;
        VerticalLayoutGroup vlg = responseContainer.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 6;
        vlg.padding = new RectOffset(20, 20, 5, 5);
        vlg.childAlignment = TextAnchor.MiddleCenter;
        ContentSizeFitter csf = responseContainer.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        canvas.gameObject.SetActive(false);
    }

    public void StartDialogue(NPC npc)
    {
        if (npc == null || npc.dialogueNodes == null || npc.dialogueNodes.Length == 0) return;
        if (IsDialogueActive) return;

        currentNPC = npc;
        currentNodeIndex = npc.startNodeIndex;
        IsDialogueActive = true;
        canvas.gameObject.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        ShowNode();
    }

    public void EndDialogue()
    {
        if (!IsDialogueActive) return;
        IsDialogueActive = false;
        currentNPC = null;
        canvas.gameObject.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void ShowNode()
    {
        if (currentNPC == null || currentNodeIndex < 0 || currentNodeIndex >= currentNPC.dialogueNodes.Length)
        {
            EndDialogue();
            return;
        }

        DialogueNode node = currentNPC.dialogueNodes[currentNodeIndex];
        npcNameText.text = currentNPC.npcName;
        dialogueText.text = node.npcText;

        foreach (Transform child in responseContainer.transform)
            Destroy(child.gameObject);

        if (node.responses != null && node.responses.Length > 0)
        {
            for (int i = 0; i < node.responses.Length; i++)
                CreateResponseButton(i, node.responses[i].text);
        }
        else
        {
            CreateContinueButton();
        }
    }

    private void CreateResponseButton(int index, string text)
    {
        int capturedIndex = index;
        Font font = npcNameText.font;

        GameObject btnGO = new GameObject("Response", typeof(RectTransform), typeof(Image), typeof(Button));
        btnGO.transform.SetParent(responseContainer.transform, false);
        RectTransform rt = btnGO.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(0, 36);

        Image img = btnGO.GetComponent<Image>();
        img.color = new Color(0.2f, 0.2f, 0.3f, 0.8f);

        GameObject lblGO = new GameObject("Label", typeof(RectTransform), typeof(Text));
        lblGO.transform.SetParent(btnGO.transform, false);
        RectTransform lrt = lblGO.GetComponent<RectTransform>();
        lrt.anchorMin = Vector2.zero;
        lrt.anchorMax = Vector2.one;
        lrt.sizeDelta = Vector2.zero;
        Text lbl = lblGO.GetComponent<Text>();
        lbl.text = text;
        lbl.font = font;
        lbl.fontSize = 16;
        lbl.color = Color.white;
        lbl.alignment = TextAnchor.MiddleCenter;

        Button btn = btnGO.GetComponent<Button>();
        btn.targetGraphic = img;
        ColorBlock cb = btn.colors;
        cb.highlightedColor = new Color(0.4f, 0.4f, 0.6f);
        cb.normalColor = new Color(0.2f, 0.2f, 0.3f, 0.8f);
        btn.colors = cb;
        btn.onClick.AddListener(() => OnResponseSelected(capturedIndex));
    }

    private void CreateContinueButton()
    {
        Font font = npcNameText.font;

        GameObject btnGO = new GameObject("Continue", typeof(RectTransform), typeof(Image), typeof(Button));
        btnGO.transform.SetParent(responseContainer.transform, false);
        RectTransform rt = btnGO.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(0, 36);

        Image img = btnGO.GetComponent<Image>();
        img.color = new Color(0.2f, 0.2f, 0.3f, 0.8f);

        GameObject lblGO = new GameObject("Label", typeof(RectTransform), typeof(Text));
        lblGO.transform.SetParent(btnGO.transform, false);
        RectTransform lrt = lblGO.GetComponent<RectTransform>();
        lrt.anchorMin = Vector2.zero;
        lrt.anchorMax = Vector2.one;
        lrt.sizeDelta = Vector2.zero;
        Text lbl = lblGO.GetComponent<Text>();
        lbl.text = "Continue";
        lbl.font = font;
        lbl.fontSize = 16;
        lbl.color = Color.white;
        lbl.alignment = TextAnchor.MiddleCenter;

        Button btn = btnGO.GetComponent<Button>();
        btn.targetGraphic = img;
        ColorBlock cb = btn.colors;
        cb.highlightedColor = new Color(0.4f, 0.4f, 0.6f);
        cb.normalColor = new Color(0.2f, 0.2f, 0.3f, 0.8f);
        btn.colors = cb;
        btn.onClick.AddListener(EndDialogue);
    }

    private void OnResponseSelected(int responseIndex)
    {
        if (currentNPC == null) return;
        DialogueNode node = currentNPC.dialogueNodes[currentNodeIndex];
        if (node.responses == null || responseIndex < 0 || responseIndex >= node.responses.Length) return;

        int nextIndex = node.responses[responseIndex].nextNodeIndex;
        if (nextIndex < 0)
        {
            EndDialogue();
        }
        else
        {
            currentNodeIndex = nextIndex;
            ShowNode();
        }
    }

    private void Update()
    {
        if (!IsDialogueActive) return;
        if (Input.GetKeyDown(KeyCode.Escape))
            EndDialogue();
    }
}
