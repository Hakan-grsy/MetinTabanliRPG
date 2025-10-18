using System;

public class Spider : Monster
{
    public Spider(int level = 1)
        : base(name: "Dev Örümcek",
               health: 30 + (level * 9),
               minDamage: 5 + level,
               maxDamage: 10 + level,
               level: level,
               xpReward: 14 + (level * 5),
               goldDrop: random.Next(7 * level, 12 + (level * 8)))
    {
    }

    public override void Attack(Character target)
    {
        // Önce normal saldırıyı yap (base.Attack'ı çağırıyoruz)
        base.Attack(target);

        // Zehirleme etkisini, saldırının bir sonucu olarak ekle
        if (random.NextDouble() < 0.40 && target.IsAlive())
        {
            int poisonDamage = 2 + this.Level;
            // Etki açıklaması
            ColorConsole.WriteLine($"  ↳ ☠️ {target.Name} zehirlendi!", ConsoleColor.DarkGreen);
            target.ApplyStatusEffect(new PoisonEffect(2, poisonDamage));
        }
    }
}