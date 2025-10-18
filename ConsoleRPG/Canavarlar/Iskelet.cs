using System;

public class Iskelet : Monster
{
    private double _dodgeChance = 0.25;

    public Iskelet(int level = 1)
        : base(name: "İskelet Okçu",
               health: 25 + (level * 8),
               minDamage: 12 + level,
               maxDamage: 22 + level,
               level: level,
               xpReward: 15 + (level * 5),
               goldDrop: random.Next(8 * level, 15 + (level * 9)))
    {
    }

    // GÜNCELLENDİ: Metot imzası ve base çağrısı
    public override void TakeDamage(int incomingDamage, Character attacker = null)
    {
        // %25 şansla pasif olarak sıyrılır
        if (random.NextDouble() < _dodgeChance)
        {
            // Başarılı sıyrılma, turun ana olayıdır
            ColorConsole.WriteLine("  ↳ 💨 İskelet Okçu çevik bir hareketle saldırıdan sıyrıldı!", ConsoleColor.Cyan);
            // Hiç hasar almadığı için base.TakeDamage() ÇAĞRILMAZ.
        }
        else
        {
            // Sıyrılamazsa, normal hasar sürecini başlat
            base.TakeDamage(incomingDamage, attacker);
        }
    }
}