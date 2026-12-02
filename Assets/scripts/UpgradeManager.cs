
using UnityEngine;
public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance { get; private set; }
    private readonly int[] upgradeCosts = { 5, 7, 11 };
    private readonly float[] maxEnergyBonuses = { 3f, 5f, 10f };
    private readonly float[] energyGainBonuses = { 0.5f, 1f, 1.5f };
    private int maxEnergyLevel = 0;
    private int energyGainLevel = 0;
    public float MaxEnergyBonus => GetBonus(maxEnergyBonuses, maxEnergyLevel);
    public float EnergyGainBonus => GetBonus(energyGainBonuses, energyGainLevel);
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    private float GetBonus(float[] bonuses, int level)
    {
        float total = 0;
        for (int i = 0; i < level; i++)
        {
            total += bonuses[i];
        }
        return total;
    }
    public void BuyMaxEnergyUpgrade()
    {
        BuyUpgrade(ref maxEnergyLevel, "Запас энергии");
    }
    public void BuyEnergyGainUpgrade()
    {
        BuyUpgrade(ref energyGainLevel, "Получение энергии");
    }
    private void BuyUpgrade(ref int level, string upgradeName)
    {
        if (level >= upgradeCosts.Length)
        {
            Debug.Log($"{upgradeName}: максимальный уровень уже достигнут!");
            return;
        }
        int cost = upgradeCosts[level];
        if (thingsOnClick.points < cost)
        {
            Debug.Log("Недостаточно очков исследования!");
            return;
        }
        thingsOnClick.points -= cost;
        level++;
        Debug.Log($"{upgradeName}: куплен уровень {level}!");
    }
}