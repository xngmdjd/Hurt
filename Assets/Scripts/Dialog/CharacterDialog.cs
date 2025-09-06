using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class CharacterDialog : MonoBehaviour
{
    [System.Serializable]
    public class DialogLine
    {
        public bool isLeftCharacter;
        public Sprite characterIcon;
        public string characterName;
        [TextArea(3, 10)]
        public string dialogText;
        public float textSpeed = 0.05f;
    }

    [Header("UI References")]
    public GameObject leftSide;
    public Image leftIcon;
    public TMP_Text leftName;
    public TMP_Text leftText;

    public GameObject rightSide;
    public Image rightIcon;
    public TMP_Text rightName;
    public TMP_Text rightText;

    public Button nextButton; // Thay đổi từ GameObject sang Button
    public GameObject dialogPanel;

    [Header("Dialog Settings")]
    public List<DialogLine> dialogLines;

    private int currentLine = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;
    private bool skipRequested = false;

    void Start()
    {
        // Thiết lập sự kiện click
        nextButton.onClick.AddListener(SkipDialogue);
        ShowDialogLine(0);
    }

    void Update()
    {
        // Xử lý click chuột
        if (Input.GetMouseButtonDown(0))
        {
            if (isTyping)
            {
                // Nếu đang gõ chữ thì hiển thị ngay toàn bộ text
                StopCoroutine(typingCoroutine);
                if (dialogLines[currentLine].isLeftCharacter)
                    leftText.text = dialogLines[currentLine].dialogText;
                else
                    rightText.text = dialogLines[currentLine].dialogText;
                isTyping = false;
            }
            else
            {
                // Nếu đã hiển thị hết text thì chuyển sang dòng tiếp theo
                NextLine();
            }
        }
    }

    void ShowDialogLine(int index)
    {
        if (index < 0 || index >= dialogLines.Count) return;

        DialogLine line = dialogLines[index];

        leftSide.SetActive(line.isLeftCharacter);
        rightSide.SetActive(!line.isLeftCharacter);

        if (line.isLeftCharacter)
        {
            leftIcon.sprite = line.characterIcon;
            leftName.text = line.characterName;
            typingCoroutine = StartCoroutine(TypeText(leftText, line.dialogText, line.textSpeed));
        }
        else
        {
            rightIcon.sprite = line.characterIcon;
            rightName.text = line.characterName;
            typingCoroutine = StartCoroutine(TypeText(rightText, line.dialogText, line.textSpeed));
        }
    }

    IEnumerator TypeText(TMP_Text textElement, string text, float speed)
    {
        isTyping = true;
        textElement.text = "";

        foreach (char letter in text.ToCharArray())
        {
            if (skipRequested) break; // Nếu có yêu cầu skip thì dừng ngay

            textElement.text += letter;
            yield return new WaitForSeconds(speed);
        }

        textElement.text = text; // Đảm bảo hiển thị đầy đủ text khi skip
        isTyping = false;
        skipRequested = false;
    }

    void NextLine()
    {
        currentLine++;
        if (currentLine < dialogLines.Count)
        {
            ShowDialogLine(currentLine);
        }
        else
        {
            EndDialogue();
        }
    }

    void SkipDialogue()
    {
        skipRequested = true;
        EndDialogue();
    }

    void EndDialogue()
    {
        StopAllCoroutines();
        dialogPanel.SetActive(false);
        currentLine = 0;
        isTyping = false;

        // Gọi sự kiện kết thúc hội thoại nếu cần
        // OnDialogueEnd?.Invoke();
    }
}