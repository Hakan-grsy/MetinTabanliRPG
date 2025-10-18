using System.Collections.Generic;


public class Armor : Equipment
{
    public double ArmorBonus { get; private set; }
    public int HealthBonus { get; private set; }
    public double TotalArmorBonus => ArmorBonus + (UpgradeLevel * 0.02);
    public int TotalHealthBonus => HealthBonus + (UpgradeLevel * 5);

    // GÜNCELLENDİ: Efsanevi etki parametresi (effect) eklendi ve base'e gönderiliyor
    public Armor(string name, string description, int goldValue, double armorBonus, int healthBonus, List<CharacterClassType> allowedClasses, ItemRarity rarity, ILegendaryEffect effect = null)
        : base(name, description, goldValue, allowedClasses, rarity, effect)
    {
        ArmorBonus = armorBonus;
        HealthBonus = healthBonus;
    }
}