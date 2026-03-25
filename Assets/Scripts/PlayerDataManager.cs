using UnityEngine;

public class PlayerDataManager : MonoBehaviour
{
    // Tạo Singleton: Biến Instance giúp các code khác gọi thằng này dễ dàng
    public static PlayerDataManager Instance { get; private set; }

    [Header("=== Chỉ Số Người Chơi ===")]
    public string playerName = "Player";
    public int currentMoney = 500000; // Tiền đóng học phí, ăn uống...
    public int currentDay = 1;        // Ngày thứ mấy trong game
    
    // Bác có thể thêm HP, Năng lượng, Stress... vào đây sau

    private void Awake()
    {
        // Kiểm tra xem đã có thằng Quản lý nào tồn tại chưa
        if (Instance == null)
        {
            Instance = this;
            // Lệnh tối thượng: Bất tử khi chuyển Map!
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            // Nếu lỡ có 2 thằng thì tiêu diệt bản sao
            Destroy(gameObject); 
        }
    }

    // --- CÁC HÀM CHỨC NĂNG CƠ BẢN ---

    // Hàm tiêu tiền hoặc nhận tiền
    public void AddMoney(int amount)
    {
        currentMoney += amount;
        Debug.Log("Tiền hiện tại: " + currentMoney + " VND");
    }

    // Hàm qua ngày mới
    public void NextDay()
    {
        currentDay++;
        Debug.Log("Chuyển sang ngày: " + currentDay);
    }
}