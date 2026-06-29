using UnityEngine;

[System.Serializable]
public class DialogueNode
{
    [TextArea(3, 6)]
    public string npcText;
    public Response[] responses;
}

[System.Serializable]
public class Response
{
    public string text;
    public int nextNodeIndex = -1;
}

public class NPC : MonoBehaviour
{
    public string npcName = "NPC";
    public DialogueNode[] dialogueNodes;
    public int startNodeIndex = 0;
    public float interactionRadius = 2.5f;
}
