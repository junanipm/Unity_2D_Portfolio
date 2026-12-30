using System;
using TMPro;
using UnityEngine;

// 대사를 한 글자씩 보여 주고 F키로 넘긴다. NPC와 보스 대화가 같이 쓴다
public class DialogueTyper
{
    private const float TypingTime = 1f;   // 대사 한 줄이 다 나오는 시간

    private readonly TMP_Text text;
    private readonly Action onFinished;

    private string[] lines;
    private int lineIndex;
    private float elapsed;

    public bool IsPlaying { get; private set; }

    public DialogueTyper(TMP_Text text, Action onFinished)
    {
        this.text = text;
        this.onFinished = onFinished;
    }

    public void Play(string[] lines)
    {
        this.lines = lines;
        IsPlaying = true;
        ShowLine(0);
    }

    // 대화 중에 매 프레임 부른다
    public void Update()
    {
        if (!IsPlaying || Time.timeScale == 0f) return;

        elapsed += Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.F)) Advance();
        if (IsPlaying) ShowLetters();
    }

    // 글자가 나오는 중이면 전부 보여 주고, 다 나왔으면 다음 대사로 넘어간다
    private void Advance()
    {
        if (elapsed < TypingTime) elapsed = TypingTime;
        else if (lineIndex + 1 < lines.Length) ShowLine(lineIndex + 1);
        else Finish();
    }

    private void ShowLine(int index)
    {
        lineIndex = index;
        elapsed = 0f;
        text.text = lines[index].Replace("  ", "\n");   // 공백 두 칸은 줄바꿈
        ShowLetters();
    }

    private void ShowLetters()
    {
        float t = Mathf.Clamp01(elapsed / TypingTime);
        t = t * (2f - t);   // 빠르게 시작해서 천천히 끝난다
        text.maxVisibleCharacters = (int)(text.text.Length * t);
    }

    private void Finish()
    {
        IsPlaying = false;
        text.text = null;
        onFinished();
    }
}
