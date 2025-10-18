    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;




public class Weapon : Equipment
{
    public int MinDamageBonus { get; private set; }
    public int MaxDamageBonus { get; private set; }
    public int TotalMinDamageBonus => MinDamageBonus + (UpgradeLevel * 2);
    public int TotalMaxDamageBonus => MaxDamageBonus + (UpgradeLevel * 2);

    // GÜNCELLENDİ: Efsanevi etki parametresi (effect) eklendi ve base'e gönderiliyor
    public Weapon(string name, string description, int goldValue, int minDamageBonus, int maxDamageBonus, List<CharacterClassType> allowedClasses, ItemRarity rarity, ILegendaryEffect effect = null)
        : base(name, description, goldValue, allowedClasses, rarity, effect)
    {
        MinDamageBonus = minDamageBonus;
        MaxDamageBonus = maxDamageBonus;
    }
}