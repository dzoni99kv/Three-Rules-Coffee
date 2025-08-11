using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DialogManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject dialogBox;
    public TextMeshProUGUI dialogText;
    public GameObject continueHint; 

    public bool IsOpen => dialogBox != null && dialogBox.activeInHierarchy;

    [Header("Content")]
    public string[] lines;
    private int currentLine = 0;

    [Header("Typewriter")]
    public float typingSpeed = 0.05f;
    private Coroutine typingCoroutine;
    private bool isTyping = false;

    void Start()
    {
        dialogBox.SetActive(false);
        if (continueHint) continueHint.SetActive(false);
    }

    void Update()
    {
        if (!dialogBox.activeInHierarchy) return;

        bool pressedContinue =
            Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.KeypadEnter);

        if (pressedContinue)
        {
            if (isTyping)
            {
                if (typingCoroutine != null) StopCoroutine(typingCoroutine);
                dialogText.text = lines != null && lines.Length > 0 ? lines[currentLine] : "";
                isTyping = false;
                if (continueHint) continueHint.SetActive(true);
            }
            else
            {
                ContinueDialog();
            }
        }
    }

    public void StartDialog(string[] newLines)
    {
        lines = newLines;
        currentLine = 0;
        dialogBox.SetActive(true);

        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        typingCoroutine = StartCoroutine(TypeLine(lines[currentLine]));
    }

    void ContinueDialog()
    {
        currentLine++;
        if (currentLine < (lines?.Length ?? 0))
        {
            if (typingCoroutine != null) StopCoroutine(typingCoroutine);
            typingCoroutine = StartCoroutine(TypeLine(lines[currentLine]));
        }
        else
        {
            dialogBox.SetActive(false);
            if (continueHint) continueHint.SetActive(false);
        }
    }

    IEnumerator TypeLine(string line)
    {
        if (continueHint) continueHint.SetActive(false);
        dialogText.text = "";
        isTyping = true;

        foreach (char c in line)
        {
            dialogText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
        if (continueHint) continueHint.SetActive(true);
    }
}
