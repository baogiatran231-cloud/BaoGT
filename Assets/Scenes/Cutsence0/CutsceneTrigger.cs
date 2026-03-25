using UnityEngine;

public class CutsceneTrigger : MonoBehaviour
{
    public string myCutsceneID; // Lát gõ "Contact_1" vào đây

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (CutsceneManager.Instance != null)
            {
                CutsceneManager.Instance.PlayCutscene(myCutsceneID);
                Destroy(gameObject); // Đạp bẫy 1 lần rồi hủy luôn
            }
        }
    }
}