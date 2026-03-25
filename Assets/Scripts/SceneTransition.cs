using UnityEngine;
using UnityEngine.SceneManagement; // Thư viện BẮT BUỘC để chuyển Map

public class SceneTransition : MonoBehaviour
{
    [Header("Tên Map muốn bay tới:")]
    public string sceneToLoad; // Chỗ này để gõ tên Map (VD: Map_ThuDuc)

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kiểm tra xem có đúng là Player bước vào cổng không
        if (other.CompareTag("Player"))
        {
            Debug.Log("Đang dịch chuyển tới Map: " + sceneToLoad);
            // Lệnh tối thượng: Chuyển cảnh!
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}