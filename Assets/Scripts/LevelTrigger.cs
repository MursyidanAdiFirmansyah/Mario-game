using UnityEngine;

public class LevelTrigger : MonoBehaviour
{
    public int targetLevel;
    private LevelSelectorDisplay uiDisplay;

    void Start()
    {
        uiDisplay = FindFirstObjectByType<LevelSelectorDisplay>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // LOGIKA PEMUNGKAS: Kita cek apakah nama objek yang menabrak mengandung kata "Player" atau "Mario"
        // (Sistem ini mengabaikan urusan komponen/tag yang rumit)
        if (other.gameObject.name.Contains("Player") || other.gameObject.name.Contains("Mario"))
        {
            if (uiDisplay != null)
            {
                uiDisplay.SetLevelDisplay(targetLevel);

                // Matikan trigger ini agar tidak memicu eror berulang
                gameObject.SetActive(false);
            }
        }
    }
}