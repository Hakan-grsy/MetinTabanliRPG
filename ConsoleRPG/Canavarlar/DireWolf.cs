using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

public class DireWolf : Monster
{
    public DireWolf(int level = 1)
        : base(name: "Vahşi Kurt",
               health: 35 + (level * 10),
               minDamage: 4 + level,
               maxDamage: 8 + level,
               level: level,
               xpReward: 12 + (level * 4),
               goldDrop: random.Next(5 * level, 10 + (level * 6)))
    {
    }

    // Vahşi Kurt'un özel yeteneği iki kere saldırmasıdır.
    public override void Attack(Character target)
    {
        // Ana eylem anonsu
        ColorConsole.WriteLine($"\n> {Name}, {target.Name}'a inanılmaz bir hızla saldırıyor!", ConsoleColor.Gray);

        // İlk saldırı (base.Attack'ı çağırmadan, hasarı manuel hesaplayıp gösteriyoruz)
        int damageDealt1 = random.Next(BaseMinDamage, BaseMaxDamage + 1) + this.Level;
        Console.Write("  ↳ 💥 1. Pençe: ");
        ColorConsole.Write($"{damageDealt1}", ConsoleColor.Red);
        Console.WriteLine(" hasar verildi!");
        target.TakeDamage(damageDealt1, this);

        // Hedef hala hayattaysa ikinci kez saldırır
        if (target.IsAlive())
        {
            int damageDealt2 = random.Next(BaseMinDamage, BaseMaxDamage + 1) + this.Level;
            Console.Write("  ↳ 💥 2. Pençe: ");
            ColorConsole.Write($"{damageDealt2}", ConsoleColor.Red);
            Console.WriteLine(" hasar verildi!");
            target.TakeDamage(damageDealt2, this);
        }
    }
}