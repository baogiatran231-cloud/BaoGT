using UnityEngine;

public class NPCSpawnManager : MonoBehaviour
{
    [Header("=== Kho NPC (Kéo Prefab vào đây) ===")]
    public GameObject[] npcPrefabs;

    [Header("=== Các vị trí đứng trên Map ===")]
    public Transform[] spawnPoints;

    private void Start()
    {
        // Vừa load Map xong là hô biến gọi NPC ra luôn
        SpawnNPCsForToday();
    }

    public void SpawnNPCsForToday()
    {
        // Kiểm tra xem bác đã nhét đủ đồ nghề vào chưa
        if (npcPrefabs.Length == 0 || spawnPoints.Length == 0)
        {
            Debug.LogWarning("Chưa có NPC hoặc Điểm đứng nào trong Manager!");
            return;
        }

        // Lấy ngày hiện tại từ Két Sắt (PlayerDataManager)
        int today = 1;
        if (PlayerDataManager.Instance != null)
        {
            today = PlayerDataManager.Instance.currentDay;
        }

        // Công thức tính số lượng NPC: Ngày càng cao, NPC ra càng đông. 
        // VD: Ngày 1 ra 2 người, Ngày 2 ra 3 người...
        int npcCount = today + 1; 

        // Khóa mỏm: Không được gọi ra nhiều NPC hơn số chỗ đứng quy định
        if (npcCount > spawnPoints.Length) 
        {
            npcCount = spawnPoints.Length;
        }

        // Bắt đầu thả NPC xuống Map
        for (int i = 0; i < npcCount; i++)
        {
            // Bốc thăm ngẫu nhiên 1 loại NPC trong kho
            int randomIndex = Random.Range(0, npcPrefabs.Length);
            GameObject randomNPC = npcPrefabs[randomIndex];
            
            // "Đẻ" NPC đó ra ngay tại vị trí số i
            Instantiate(randomNPC, spawnPoints[i].position, Quaternion.identity);
        }
    }
}