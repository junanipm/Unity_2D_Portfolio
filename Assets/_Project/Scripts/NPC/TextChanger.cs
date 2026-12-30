using TMPro;
using UnityEngine;

public class TextChanger : MonoBehaviour
{
    public TextMeshProUGUI text;
    public TMP_Text inter;
    public GameObject speechBubbleUI;

    [Header("대사적는곳")]
    public string[] talkDialogue;

    protected PlayerController playerController;
    protected DialogueTyper typer;

    protected virtual void Awake()
    {
        playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        typer = new DialogueTyper(text, EndTalk);
    }

    protected virtual void Start()
    {
        playerController.Lock(MoveLock.Dialogue);
        if (speechBubbleUI != null) speechBubbleUI.SetActive(true);

        typer.Play(talkDialogue);
    }

    protected virtual void Update()
    {
        typer.Update();
    }

    protected virtual void EndTalk()
    {
        speechBubbleUI.SetActive(false);
        text.gameObject.SetActive(false);
        inter.gameObject.SetActive(false);
        playerController.Unlock(MoveLock.Dialogue);
    }
}
