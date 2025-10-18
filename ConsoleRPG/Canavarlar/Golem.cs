using System;

public class Golem : Monster
{
    public Golem(int level = 1)
        : base(name: "Taş Golem",
               health: 80 + (level * 20), // Çok yüksek can
               minDamage: 8 + level,      // Düşük hasar
               maxDamage: 15 + level,
               level: level,
               xpReward: 25 + (level * 7),
               goldDrop: random.Next(15 * level, 25 + (level * 15)))
    {
    }

    // Golemin özel yeteneği: Doğal hasar azaltma ve sersemletilemez olması
    public override void TakeDamage(int incomingDamage, Character attacker = null)
    {
        int blockedAmount = 5 + this.Level;
        int finalDamage = Math.Max(0, incomingDamage - blockedAmount);

        // GÜNCELLENMİŞ FORMAT: Olayı parantez içinde bir detay olarak göster
        ColorConsole.WriteLine($"    (Golemin taş derisi {blockedAmount} hasarı engelledi.)", ConsoleColor.DarkGray);

        base.TakeDamage(finalDamage, attacker);
    }
}