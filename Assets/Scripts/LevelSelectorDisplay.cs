using UnityEngine;

public class LevelSelectorDisplay : MonoBehaviour
{
    public GameObject buttonLevel1;
    public GameObject buttonLevel2;
    public GameObject buttonLevel3;

    void Start()
    {
        SetLevelDisplay(1);
    }

    void Update()
    {
        // PENGGANTI SENSOR TABRAKAN (UNTUK TES):
        // Tekan tombol Angka 1, 2, atau 3 di Keyboard untuk memaksa UI berganti level
        if (Input.GetKeyDown(KeyCode.Alpha1)) SetLevelDisplay(1);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SetLevelDisplay(2);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SetLevelDisplay(3);
    }

    public void SetLevelDisplay(int levelAktif)
    {
        if (buttonLevel1 != null) buttonLevel1.SetActive(false);
        if (buttonLevel2 != null) buttonLevel2.SetActive(false);
        if (buttonLevel3 != null) buttonLevel3.SetActive(false);

        if (levelAktif == 1 && buttonLevel1 != null) buttonLevel1.SetActive(true);
        if (levelAktif == 2 && buttonLevel2 != null) buttonLevel2.SetActive(true);
        if (levelAktif == 3 && buttonLevel3 != null) buttonLevel3.SetActive(true);
    }
}