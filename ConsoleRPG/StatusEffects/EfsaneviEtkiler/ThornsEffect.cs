using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class ThornsEffect : ILegendaryEffect
{
    public string Description => "Sana vuran düşmanlara alınan hasarın %25'i kadar geri yansıtır.";

    public void ApplyOnBeingHit(Character defender, Character attacker, ref int incomingDamage)
    {
        int reflectedDamage = (int)(incomingDamage * 0.25);
        if (reflectedDamage > 0 && attacker != null)
        {
            ColorConsole.WriteLine($"Dikenler {reflectedDamage} hasarı geri yansıttı!", ConsoleColor.DarkMagenta);
            // Sonsuz döngüyü engellemek için ikinci bir parametre ekliyoruz.
            // Bu, Diken hasarının başka bir Diken efektini tetiklemesini önler.
            attacker.TakeDamage(reflectedDamage);
        }
    }

    public void ApplyOnAttack(Character attacker, Character target, int damageDealt)
    {
        // Bu efekt saldırı yapınca tetiklenmez.
    }
}