using System;

public class Ork : Monster
{
    private int _naturalArmor = 3;

    public Ork(int level = 1)
        : base(name: "Ork Savaşçısı",
               health: 60 + (level * 15),
               minDamage: 10 + level,
               maxDamage: 18 + level,
               level: level,
               xpReward: 20 + (level * 6),
               goldDrop: random.Next(10 * level, 15 + (level * 12)))
    {
        _naturalArmor += level * 2;
    }

    // GÜNCELLENDİ: Artık attacker parametresi alıyor
    public override void TakeDamage(int incomingDamage, Character attacker = null)
    {
        int finalDamage = incomingDamage - _naturalArmor;
        if (finalDamage < 0) finalDamage = 0;

        // Doğal zırhın etkisini parantez içinde göster
        ColorConsole.WriteLine($"    (Ork'un kalın derisi {Math.Min(incomingDamage, _naturalArmor)} hasarı engelledi!)", ConsoleColor.DarkGray);

        base.TakeDamage(finalDamage, attacker);
    }
}