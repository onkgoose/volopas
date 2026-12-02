using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class AddEnergyButton : MonoBehaviour
{
    [SerializeField] private float amount = 10f;

    public void Add()
    {
        float bonus = 0;

        if (UpgradeManager.Instance != null)
            bonus = UpgradeManager.Instance.EnergyGainBonus;

        energy.current += amount + bonus;
    }
}
