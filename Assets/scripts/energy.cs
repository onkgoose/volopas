using UnityEngine;
using TMPro;

public class energy : MonoBehaviour
{
    public static float current = 0;
    public static float max;

    [SerializeField] private float maxEnergy = 5;
    [SerializeField] private TextMeshProUGUI text;

    private void Update()
    {
        float bonus = 0;

        if (UpgradeManager.Instance != null)
            bonus = UpgradeManager.Instance.MaxEnergyBonus;

        max = maxEnergy + bonus;

        if (current > max)
            current = max;

        if (text != null)
            text.text = $"{(int)current} / {(int)max}";
    }
}