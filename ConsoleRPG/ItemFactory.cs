using System;
using System.Collections.Generic;
using System.Linq;

public static class ItemFactory
{
    private static List<string> weaponBases = new List<string> { "Kılıç", "Balta", "Hançer", "Yay", "Asa" };
    private static List<string> armorBases = new List<string> { "Zırh", "Miğfer", "Eldiven", "Çizme" };
    private static Dictionary<string, (int min, int max)> prefixes = new Dictionary<string, (int, int)>
    {
        { "Paslı", (-2, -1) }, { "Sağlam", (1, 2) }, { "Keskin", (2, 4) }, { "Usta İşi", (4, 6) }
    };
    private static Dictionary<string, int> suffixes = new Dictionary<string, int>
    {
        { "Dayanıklılık", 10 }, { "Canlılık", 20 }, { "Koruma", 35 }
    };

    private static List<ILegendaryEffect> legendaryWeaponEffects = new List<ILegendaryEffect>
    {
        new LifestealEffect(),
        new ExecutionerEffect(),
        new ChainLightningEffect()
    };
    private static List<ILegendaryEffect> legendaryArmorEffects = new List<ILegendaryEffect> { new ThornsEffect() };

    public static ConsoleColor GetRarityColor(ItemRarity rarity)
    {
        switch (rarity)
        {
            case ItemRarity.Uncommon: return ConsoleColor.Green;
            case ItemRarity.Rare: return ConsoleColor.Blue;
            case ItemRarity.Epic: return ConsoleColor.DarkMagenta;
            case ItemRarity.Legendary: return ConsoleColor.DarkYellow;
            default: return ConsoleColor.White;
        }
    }

    public static Equipment CreateRandomEquipment(int floor)
    {
        ItemRarity rarity = GetRandomRarity(floor);
        bool isWeapon = Character.random.Next(0, 2) == 0;
        return isWeapon ? CreateRandomWeapon(floor, rarity) : CreateRandomArmor(floor, rarity);
    }

    private static Weapon CreateRandomWeapon(int floor, ItemRarity rarity)
    {
        string baseName = weaponBases[Character.random.Next(weaponBases.Count)];
        string prefix = prefixes.Keys.ElementAt(Character.random.Next(prefixes.Count));

        int minDmg = 5 + (floor * 2) + prefixes[prefix].min;
        int maxDmg = 10 + (floor * 2) + prefixes[prefix].max;

        double rarityMultiplier = 1.0 + (int)rarity * 0.25;
        minDmg = (int)(minDmg * rarityMultiplier);
        maxDmg = (int)(maxDmg * rarityMultiplier);

        string finalName = $"{prefix} {baseName}";
        string description = "Rastgele üretilmiş bir silah.";
        int goldValue = (minDmg + maxDmg) * 5 * (1 + (int)rarity);

        ILegendaryEffect effect = null;
        if (rarity == ItemRarity.Legendary)
        {
            effect = legendaryWeaponEffects[Character.random.Next(legendaryWeaponEffects.Count)];
            finalName = $"EFSANEVİ: {baseName}";
            description = effect.Description;
        }

        return new Weapon(finalName, description, goldValue, minDmg, maxDmg, new List<CharacterClassType> { CharacterClassType.Generic }, rarity, effect);
    }

    private static Armor CreateRandomArmor(int floor, ItemRarity rarity)
    {
        string baseName = armorBases[Character.random.Next(armorBases.Count)];
        string suffixKey = suffixes.Keys.ElementAt(Character.random.Next(suffixes.Count));

        double armorBonus = 0.05 + (floor * 0.01);
        int healthBonus = suffixes[suffixKey] + (floor * 5);

        double rarityMultiplier = 1.0 + (int)rarity * 0.30;
        armorBonus *= rarityMultiplier;
        healthBonus = (int)(healthBonus * rarityMultiplier);

        string finalName = $"{baseName} of {suffixKey}";
        string description = "Rastgele üretilmiş bir zırh.";
        int goldValue = (int)(healthBonus + armorBonus * 200) * (1 + (int)rarity);

        ILegendaryEffect effect = null;
        if (rarity == ItemRarity.Legendary)
        {
            effect = legendaryArmorEffects[Character.random.Next(legendaryArmorEffects.Count)];
            finalName = $"EFSANEVİ: {baseName}";
            description = effect.Description;
        }

        return new Armor(finalName, description, goldValue, armorBonus, healthBonus, new List<CharacterClassType> { CharacterClassType.Generic }, rarity, effect);
    }

    // YAZIM HATASI BURADA DÜZELTİLDİ
    private static ItemRarity GetRandomRarity(int floor)
    {
        double roll = Character.random.NextDouble();
        double legendaryChance = 0.01 + (floor * 0.001);
        double epicChance = 0.03 + (floor * 0.002);
        double rareChance = 0.10 + (floor * 0.005);
        double uncommonChance = 0.25 + (floor * 0.01);

        if (roll < legendaryChance) return ItemRarity.Legendary;
        if (roll < epicChance) return ItemRarity.Epic;
        if (roll < rareChance) return ItemRarity.Rare;
        if (roll < uncommonChance) return ItemRarity.Uncommon;
        return ItemRarity.Common;
    }
}