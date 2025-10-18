public class ExecutionerEffect : ILegendaryEffect
{
    public string Description => "Canı %20'nin altındaki hedeflere anında ölümcül vuruş yapma şansı tanır.";

    public void ApplyOnAttack(Character attacker, Character target, int damageDealt)
    {
        // Eğer hedef hayattaysa VE canı maksimum canının %20'sinden azsa...
        if (target.IsAlive() && target.Health < (target.MaxHealth * 0.20))
        {
            // %50 şansla infaz etmeyi dene
            if (Character.random.NextDouble() < 0.50)
            {
                ColorConsole.WriteLine("CELLAT'IN MÜHRÜ: Hedef anında infaz edildi!", ConsoleColor.DarkRed);
                // Hedefin kalan tüm canını hasar olarak vererek onu öldür
                target.TakeDamage(target.Health, attacker);
            }
        }
    }

    public void ApplyOnBeingHit(Character defender, Character attacker, ref int incomingDamage)
    {
        // Bu efekt hasar alınca tetiklenmez.
    }
}