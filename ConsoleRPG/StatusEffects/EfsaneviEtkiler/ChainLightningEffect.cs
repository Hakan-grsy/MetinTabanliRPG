public class ChainLightningEffect : ILegendaryEffect
{
    public string Description => "Saldırılarının %30 şansla yakındaki bir hedefe sıçrayan bir yıldırım oluşturmasını sağlar.";

    // NOT: Bu efekt, "Birden Fazla Düşmanla Savaş" sistemini eklediğimizde tam işlevsel olacaktır.
    // Şimdilik, tek hedefe ekstra hasar olarak çalışacak şekilde bir temel atıyoruz.

    public void ApplyOnAttack(Character attacker, Character target, int damageDealt)
    {
        if (Character.random.NextDouble() < 0.30)
        {
            int lightningDamage = (int)(damageDealt * 0.50); // Ana hasarın yarısı kadar ek hasar
            ColorConsole.Write("ZİNCİRLEME YILDIRIM! ", ConsoleColor.Yellow);
            ColorConsole.Write($"{lightningDamage}", ConsoleColor.Red);
            Console.WriteLine(" ek elektrik hasarı verildi!");
            target.TakeDamage(lightningDamage, attacker);
        }
    }

    public void ApplyOnBeingHit(Character defender, Character attacker, ref int incomingDamage)
    {
        // Bu efekt hasar alınca tetiklenmez.
    }
}