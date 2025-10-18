public class PoisonEffect : StatusEffect
{
    public override string Name => "Zehir";
    public override EffectType Type => EffectType.Poison;
    private int _damagePerTurn;

    public PoisonEffect(int duration, int damagePerTurn) : base(duration)
    {
        _damagePerTurn = damagePerTurn;
    }

    public override void ApplyEffect()
    {
        ColorConsole.WriteLine($"{Target.Name} zehirlendi!", ConsoleColor.DarkGreen);
    }

    public override void ProcessEffect()
    {
        ColorConsole.Write($"{Target.Name}, zehirden ", ConsoleColor.Green);
        ColorConsole.Write($"{_damagePerTurn}", ConsoleColor.Red);
        Console.WriteLine(" hasar alıyor!");
        Target.TakeDamage(_damagePerTurn);
    }

    public override void RemoveEffect()
    {
        ColorConsole.WriteLine($"{Target.Name}'ın üzerindeki zehir etkisi geçti.", ConsoleColor.DarkGreen);
    }
}