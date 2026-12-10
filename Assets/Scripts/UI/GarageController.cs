using UnityEngine;

[DisallowMultipleComponent]
public class GarageController : MonoBehaviour
{
    private const string SelectedCarKey = "SpeedLegends_SelectedCarIndex";
    private const string PaintIndexKey = "SpeedLegends_PaintIndex";
    private const string UpgradeLevelKey = "SpeedLegends_UpgradeLevel";

    [Header("Garage Preview")]
    [SerializeField] private GameObject[] carModels;
    [SerializeField] private Material[] paintMaterials;
    [SerializeField] private Renderer[] paintTargetRenderers;

    public int SelectedCarIndex { get; private set; }
    public int PaintIndex { get; private set; }
    public int UpgradeLevel { get; private set; }

    private void Awake()
    {
        SelectedCarIndex = PlayerPrefs.GetInt(SelectedCarKey, 0);
        PaintIndex = PlayerPrefs.GetInt(PaintIndexKey, 0);
        UpgradeLevel = PlayerPrefs.GetInt(UpgradeLevelKey, 1);
        ApplyGarageVisuals();
    }

    public void SelectCar(int index)
    {
        if (carModels == null || carModels.Length == 0) return;
        SelectedCarIndex = Mathf.Clamp(index, 0, carModels.Length - 1);
        PlayerPrefs.SetInt(SelectedCarKey, SelectedCarIndex);
        PlayerPrefs.Save();
        ApplyGarageVisuals();
    }

    public void SelectPaint(int index)
    {
        if (paintMaterials == null || paintMaterials.Length == 0) return;
        PaintIndex = Mathf.Clamp(index, 0, paintMaterials.Length - 1);
        PlayerPrefs.SetInt(PaintIndexKey, PaintIndex);
        PlayerPrefs.Save();
        ApplyGarageVisuals();
    }

    public void UpgradePerformance()
    {
        UpgradeLevel = Mathf.Clamp(UpgradeLevel + 1, 1, 5);
        PlayerPrefs.SetInt(UpgradeLevelKey, UpgradeLevel);
        PlayerPrefs.Save();
    }

    private void ApplyGarageVisuals()
    {
        if (carModels != null)
        {
            for (int i = 0; i < carModels.Length; i++)
            {
                if (carModels[i] != null)
                {
                    carModels[i].SetActive(i == SelectedCarIndex);
                }
            }
        }

        if (paintMaterials != null && paintTargetRenderers != null && PaintIndex < paintMaterials.Length)
        {
            Material chosen = paintMaterials[PaintIndex];
            for (int i = 0; i < paintTargetRenderers.Length; i++)
            {
                if (paintTargetRenderers[i] != null && chosen != null)
                {
                    paintTargetRenderers[i].sharedMaterial = chosen;
                }
            }
        }
    }
}
