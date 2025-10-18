using System;

public class GoblinShaman : Monster
{
    public GoblinShaman(int level = 1)
        : base(name: "Goblin Şamanı",
               health: 40 + (level * 12),
               minDamage: 8 + level,
               maxDamage: 15 + level,
               level: level,
               xpReward: 18 + (level * 6),
               goldDrop: random.Next(12 * level, 18 + (level * 14)))
    {
    }

    public override void Attack(Character target)
    {
        // %40 ihtimalle normal saldırı yapar
        if (random.NextDouble() < 0.40)
        {
            base.Attack(target); // Bu zaten yeni formatta
        }
        else // %60 ihtimalle özel büyü yapar
        {
            // Ana eylem anonsu
            ColorConsole.WriteLine($"\n> {Name}, {target.Name}'a ZAYIFLATMA BÜYÜSÜ yapıyor!", ConsoleColor.DarkMagenta);

            if (target is Warrior warrior)
            {
                int specialDamage = random.Next(BaseMinDamage, BaseMaxDamage + 1);
                // Etki açıklaması
                ColorConsole.WriteLine("  ↳ ✨ Büyü, zırhının bir kısmını delip geçiyor!", ConsoleColor.Magenta);

                // Hasar sonucu
                Console.Write("  ↳ 🔮 ");
                ColorConsole.Write($"{specialDamage}", ConsoleColor.Red);
                Console.WriteLine(" büyü hasarı verildi!");
                warrior.TakeDamageWithArmorMultiplier(specialDamage, 0.5, this);
            }
            else
            {
                // Hedef Savaşçı değilse, normal bir büyü hasarı ver
                base.Attack(target);
            }
        }
    }
}