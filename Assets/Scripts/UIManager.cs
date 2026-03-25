using UnityEngine;
using TMPro; // Bắt buộc phải có để chỉnh chữ UI

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("=== Kéo thả chữ UI vào đây ===")]
    public TextMeshProUGUI moneyText;   // Chữ hiển thị Tiền
    public TextMeshProUGUI dayText;     // Chữ hiển thị Ngày
    public TextMeshProUGUI statusText;  // Chữ hiện thông báo (VD: "Bạn vừa nhận 50k")

    private void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }
    }

    private void Start()
    {
        // Vừa vào game là update số liệu luôn
        UpdateAllUI();
        
        // Ẩn cái thông báo đi, khi nào cần mới bật
        if(statusText != null) statusText.gameObject.SetActive(false);
    }

    // Gộp chung 1 hàm để gọi cho tiện
    public void UpdateAllUI()
    {
        UpdateMoneyUI();
        UpdateDayUI();
    }

    // --- CẬP NHẬT TIỀN ---
    public void UpdateMoneyUI()
    {
        if (moneyText != null && PlayerDataManager.Instance != null)
        {
            // Lấy tiền từ két sắt. Thêm chữ "N0" để nó có dấu phẩy cho đẹp (VD: 500,000 VNĐ)
            moneyText.text = PlayerDataManager.Instance.currentMoney.ToString("N0") + " VNĐ";
        }
    }

    // --- CẬP NHẬT NGÀY ---
    public void UpdateDayUI()
    {
        if (dayText != null && PlayerDataManager.Instance != null)
        {
            dayText.text = "Ngày " + PlayerDataManager.Instance.currentDay;
        }
    }

    // --- HIỆN THÔNG BÁO TẠM THỜI (POPUP) ---
    public void ShowStatus(string message)
    {
        if (statusText != null)
        {
            statusText.text = message;
            statusText.gameObject.SetActive(true);
            
            // Lệnh Hủy: Tự động tắt dòng thông báo sau 2 giây
            CancelInvoke("HideStatus"); 
            Invoke("HideStatus", 2f);
        }
    }

    private void HideStatus()
    {
        if (statusText != null) statusText.gameObject.SetActive(false);
    }
}
