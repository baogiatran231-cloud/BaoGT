using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class IntroCutscene : MonoBehaviour
{
    [Header("=== Cài Đặt Player ===")]
    public Transform player;
    public MonoBehaviour playerMovement; // Dùng MonoBehaviour để khóa di chuyển (hoặc đổi thành tên script PlayerMovement của bác)
    public float autoWalkSpeed = 2f;
    public float walkTime = 3f;

    [Header("=== Cài Đặt Dialogue UI ===")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public float typeSpeed = 0.04f;
    [TextArea(3, 5)]
    public string[] introLines; // Kho chứa lời thoại lúc mở đầu

    [Header("=== Cài Đặt Guide UI ===")]
    public GameObject guidePanel;
    public Image blackScreen; // Màn hình đen mờ (nếu có)

    [Header("=== Cài Đặt NPCs Setup ===")]
    public GameObject[] npcs;
    public Transform[] npcSpawnPoints;
    public GameObject[] exclamationMarks;

    // Các biến cờ hiệu nội bộ
    private bool isTyping = false;
    private bool waitingForInput = false;

    private void Start()
    {
        // Vừa load Scene là tự động chạy Intro luôn
        StartCoroutine(PlayIntroRoutine());
    }

    private IEnumerator PlayIntroRoutine()
    {
        // 1. Tước quyền điều khiển của Player và giấu UI đi
        if (playerMovement != null) playerMovement.enabled = false;
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        if (guidePanel != null) guidePanel.SetActive(false);
        if (blackScreen != null) blackScreen.gameObject.SetActive(true); // Bật màn đen (tùy chọn)
        
        // 2. Bắt Player tự động đi bộ (giả sử đi lên trên)
        float timer = 0;
        while (timer < walkTime)
        {
            if (player != null)
            {
                // Cho player tiến lên phía trên (Vector2.up). Nếu muốn đi ngang thì đổi thành Vector2.right
                player.Translate(Vector2.up * autoWalkSpeed * Time.deltaTime);
            }
            timer += Time.deltaTime;
            yield return null;
        }

        // 3. Tắt màn hình đen mờ (nếu có)
        if (blackScreen != null) blackScreen.gameObject.SetActive(false);

        // 4. Hiện bảng Hội thoại (Dialogue)
        if (dialoguePanel != null && introLines != null && introLines.Length > 0)
        {
            dialoguePanel.SetActive(true);
            
            for (int i = 0; i < introLines.Length; i++)
            {
                // Chạy hiệu ứng gõ chữ
                yield return StartCoroutine(TypeText(introLines[i]));
                
                // Đợi người chơi bấm phím Space, Enter hoặc Click chuột để qua câu
                waitingForInput = true;
                while (waitingForInput)
                {
                    if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
                    {
                        waitingForInput = false;
                    }
                    yield return null;
                }
            }
            dialoguePanel.SetActive(false); // Nói xong thì cất bảng UI đi
        }

        // 5. Hiện bảng Hướng Dẫn (Guide UI)
        if (guidePanel != null)
        {
            guidePanel.SetActive(true);
            
            yield return new WaitForSeconds(0.5f); // Đợi nửa giây cho đỡ bị bấm lố
            
            // Đợi người chơi đọc xong Hướng dẫn và bấm phím để tắt
            waitingForInput = true;
            while (waitingForInput)
            {
                if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
                {
                    waitingForInput = false;
                }
                yield return null;
            }
            guidePanel.SetActive(false);
        }

        // 6. Kết thúc Intro -> Trả lại quyền điều khiển cho Player
        if (playerMovement != null) playerMovement.enabled = true;
        
        // Dọn dẹp: Hủy luôn cái cục Intro này để nó không bị lặp lại nữa
        Destroy(gameObject); 
    }

    // Hàm tạo hiệu ứng gõ chữ lạch cạch
    private IEnumerator TypeText(string line)
    {
        dialogueText.text = "";
        isTyping = true;
        
        foreach (char c in line.ToCharArray())
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typeSpeed);
        }
        
        isTyping = false;
    }
}