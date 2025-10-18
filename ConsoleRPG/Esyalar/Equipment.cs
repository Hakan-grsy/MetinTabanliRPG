using System;
using System.Collections.Generic;

public abstract class Equipment
{
    public string Name { get; protected set; }
    public string OriginalName { get; protected set; } // YENİ: Eşyanın temel adını saklar
    public string Description { get; protected set; }
    public int GoldValue { get; protected set; }
    public List<CharacterClassType> AllowedClasses { get; private set; }
    public ItemRarity Rarity { get; protected set; }
    public ILegendaryEffect SpecialEffect { get; protected set; }
    public int UpgradeLevel { get; protected set; } // YENİ: Yükseltme seviyesi

    public Equipment(string name, string description, int goldValue, List<CharacterClassType> allowedClasses, ItemRarity rarity, ILegendaryEffect specialEffect = null)
    {
        OriginalName = name; // YENİ
        Name = name;
        Description = description;
        GoldValue = goldValue;
        AllowedClasses = allowedClasses;
        Rarity = rarity;
        SpecialEffect = specialEffect;
        UpgradeLevel = 0; // YENİ
    }

    // YENİ METOT: Eşyayı yükseltir
    public void Upgrade()
    {
        UpgradeLevel++;
        // Yükseltme sonrası ismini güncelle, örn: "Demir Kılıç +1"
        Name = $"{OriginalName} +{UpgradeLevel}";
        // Değerini artır
        GoldValue = (int)(GoldValue * 1.5);
    }
}