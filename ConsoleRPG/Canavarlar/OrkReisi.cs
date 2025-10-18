
using System;

public class OrkReisi : Monster
{
    private int _turnForSpecialAttack = 3;

    public OrkReisi(int level)
        : base(name: "Ork Reisi",
               health: 150 + (level * 25),
               minDamage: 15 + level,
               maxDamage: 25 + level,
               level: level,
               xpReward: 100 + (level * 10),
               goldDrop: random.Next(50 * level, 100 * level))
    {
    }

    public override void Attack(Character target)
    {
        _turnForSpecialAttack--;
        if (_turnForSpecialAttack <= 0)
        {
            SpecialAttack(target);
            _turnForSpecialAttack = 3;
        }
        else
        {
            ColorConsole.WriteLine($"Ork Reisi dev baltasını savuruyor!", ConsoleColor.DarkYellow);
            base.Attack(target);
        }
    }

    private void SpecialAttack(Character target)
    {
        // Ana eylem anonsu
        ColorConsole.WriteLine($"\n> {Name}, 'ZIRH KIRAN' narası atarak saldırıyor!", ConsoleColor.Red);
        int specialDamage = random.Next(BaseMinDamage + 10, BaseMaxDamage + 20) + this.Level;

        if (target is Warrior warrior)
        {
            // Etki açıklaması
            ColorConsole.WriteLine("  ↳ 💥 Saldırı zırhını tamamen delip geçiyor!", ConsoleColor.DarkRed);
            warrior.CharacterTakeDamage(specialDamage, this);
        }
        else
        {
            target.TakeDamage(specialDamage, this);
        }
    }
}