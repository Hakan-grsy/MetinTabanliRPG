using System;

using System;

public abstract class Character
{
    public static Random random = new Random();

    public string Name { get; set; }
    public int Health { get; protected set; }
    public int MaxHealth { get; protected set; }
    public int Level { get; protected set; }
    protected int BaseMinDamage { get; set; }
    protected int BaseMaxDamage { get; set; }
    protected double CritChance { get; set; }
    public List<StatusEffect> ActiveEffects { get; private set; } // YENİ EKLENDİ

    public Character(string name, int health, int minDamage, int maxDamage, int level, double critChance)
    {
        Name = name;
        Health = health;
        MaxHealth = health;
        Level = level;
        CritChance = critChance;

        if (minDamage > maxDamage)
        {
            BaseMinDamage = maxDamage;
            BaseMaxDamage = minDamage;
        }
        else
        {
            BaseMinDamage = minDamage;
            BaseMaxDamage = maxDamage;
        }
        ActiveEffects = new List<StatusEffect>(); // YENİ EKLENDİ
    }

    // YENİ METOT: Bir karaktere durum etkisi uygular
    public void ApplyStatusEffect(StatusEffect effect)
    {
        var existingEffect = ActiveEffects.FirstOrDefault(e => e.Type == effect.Type);
        if (existingEffect != null)
        {
            // Eğer aynı türde bir efekt zaten varsa, süresini yenile
            existingEffect.Duration = effect.Duration;
        }
        else
        {
            ActiveEffects.Add(effect);
            effect.SetTarget(this);
            effect.ApplyEffect();
        }
    }

    // YENİ METOT: Tur başı efektlerini işler
    public void ProcessTurnStartEffects()
    {
        // Liste üzerinde dönerken silme işlemi yapabilmek için kopyasını oluşturuyoruz
        var effectsToProcess = new List<StatusEffect>(ActiveEffects);
        foreach (var effect in effectsToProcess)
        {
            effect.Duration--;
            if (effect.Duration >= 0)
            {
                effect.ProcessEffect();
            }
            else
            {
                effect.RemoveEffect();
                ActiveEffects.Remove(effect);
            }
        }
    }

    public virtual void Attack(Character target)
    {
        Console.WriteLine($"\n> {this.Name}, {target.Name}'a SALDIRIYOR!");
        int damageDealt = random.Next(BaseMinDamage, BaseMaxDamage + 1) + this.Level;

        if (random.NextDouble() < CritChance)
        {
            int criticalDamage = (int)(damageDealt * 2.0);
            ColorConsole.Write("  ↳ 💥 KRİTİK VURUŞ! ", ConsoleColor.Yellow);
            ColorConsole.Write($"{criticalDamage}", ConsoleColor.Red);
            Console.WriteLine(" hasar verildi!");
            target.TakeDamage(criticalDamage, this);
        }
        else
        {
            Console.Write("  ↳ 💥 ");
            ColorConsole.Write($"{damageDealt}", ConsoleColor.Red);
            Console.WriteLine(" hasar verildi!");
            target.TakeDamage(damageDealt, this);
        }
    }

    // GÜNCELLENDİ: Artık kimin saldırdığını biliyor (attacker)
    public virtual void TakeDamage(int amount, Character attacker = null)
    {
        int oldHealth = Health;
        Health -= amount;
        if (Health < 0) Health = 0;

        // Hasar mesajını daha detaylı hale getir
        Console.Write($"    ↳ {Name}'ın canı: {oldHealth} -> ");
        ColorConsole.WriteLine($"{Health}", ConsoleColor.Green);
    }

    public virtual void DisplayStats()
    {
        Console.WriteLine("------------------------");
        ColorConsole.WriteLine($"İsim: {Name}", ConsoleColor.Cyan);
        ColorConsole.WriteLine($"Seviye: {Level}", ConsoleColor.White);
        ColorConsole.WriteLine($"Can: {Health}", ConsoleColor.Green);
    }

    public bool IsAlive()
    {
        return Health > 0;
    }
}