using System;

public class Goblin : Monster
{
    public Goblin(int level = 1)
        : base(name: "Goblin",
               health: 30 + (level * 10),
               minDamage: 5 + level,
               maxDamage: 10 + level,
               level: level,
               xpReward: 10 + (level * 5),

               // --- DÜZELTİLMİŞ FORMÜL BURADA ---
               // Bu yeni formülde maxValue, minValue'dan her zaman daha büyük olacaktır.
               goldDrop: random.Next(5 * level, 10 + (level * 6)))
    {
    }
}