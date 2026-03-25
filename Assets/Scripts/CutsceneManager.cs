using UnityEngine;
using System.Collections.Generic; // Phải có cái này để dùng List (danh sách)

// Tạo một cấu trúc để gom ID và Kịch bản lại với nhau
[System.Serializable]
public struct CutsceneData
{
    public string cutsceneID; // Ví dụ: "Contact_1"
    [TextArea(3, 5)]
    public string[] lines;    // Nội dung câu thoại
}

public class CutsceneManager : MonoBehaviour
{
    public static CutsceneManager Instance { get; private set; }

    [Header("=== KHO KỊCH BẢN TỔNG ===")]
    public List<CutsceneData> cutsceneDatabase;

    private void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }
    }

    // Hàm kích hoạt kịch bản dựa vào ID
    public void PlayCutscene(string id)
    {
        // Lục tìm trong danh sách xem có kịch bản nào trùng ID không
        foreach (CutsceneData data in cutsceneDatabase)
        {
            if (data.cutsceneID == id)
            {
                // Tìm thấy thì quăng cho DialogueManager (thằng làm ở bước trước) để nó hiện chữ
                DialogueManager.Instance.StartDialogue(data.lines);
                return;
            }
        }
        Debug.LogWarning("Báo động: Không tìm thấy kịch bản nào có ID là: " + id);
    }
}