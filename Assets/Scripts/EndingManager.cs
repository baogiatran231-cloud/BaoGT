using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; // Để load lại game

public class EndingManager : MonoBehaviour
{
    public static EndingManager Instance { get; private set; }

    [Header("=== Giao diện Kết cục (Kéo UI vào đây) ===")]
    public GameObject endingPanel;       // Cái bảng đen thui che hết màn hình
    public TextMeshProUGUI titleText;    // Chữ to (VD: BAD ENDING)
    public TextMeshProUGUI descText;     // Chữ nhỏ giải thích lý do

    private void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }
    }

    // --- HÀM KIỂM TRA ĐIỀU KIỆN ENDING ---
    // Bác có thể gọi hàm này mỗi khi qua ngày mới (trong DayManager)
    public void CheckForEnding()
    {
        // Nhờ Két sắt check số dư và ngày tháng
        int currentDay = PlayerDataManager.Instance.currentDay;
        int money = PlayerDataManager.Instance.currentMoney;

        // VÍ DỤ 1: Hết ngày 7 mà cháy túi -> Cút về quê
        if (currentDay >= 7 && money < 100000)
        {
            TriggerEnding("BAD ENDING: CHÁY TÚI", "Bạn đã hết sạch tiền sinh hoạt trên đất Sài Gòn. Đành ngậm ngùi thu dọn hành lý bắt xe đò về quê với thầy u...");
        }
        // VÍ DỤ 2: Đến ngày 7 mà giàu sụ -> Good Ending
        else if (currentDay >= 7 && money >= 5000000)
        {
            TriggerEnding("GOOD ENDING: KHỞI NGHIỆP THÀNH CÔNG", "Bạn đã sống sót xuất sắc và kiếm được bộn tiền! Tương lai tươi sáng đang chờ đón.");
        }
    }

    // --- HÀM KÍCH HOẠT MÀN HÌNH ENDING ---
    public void TriggerEnding(string title, string description)
    {
        // Dừng tịt thời gian trong game lại (Player không chạy nhảy được nữa)
        Time.timeScale = 0f;

        // Bật cái bảng UI lên
        if(endingPanel != null) endingPanel.SetActive(true);
        if(titleText != null) titleText.text = title;
        if(descText != null) descText.text = description;
    }

    // --- NÚT CHƠI LẠI TỪ ĐẦU ---
    public void RestartGame()
    {
        // Khôi phục lại thời gian
        Time.timeScale = 1f;
        
        // Load lại Map đầu tiên (Bác nhớ đổi tên Map00_BenXe cho chuẩn với game bác nhé)
        SceneManager.LoadScene("Map00_BenXe"); 
    }
}