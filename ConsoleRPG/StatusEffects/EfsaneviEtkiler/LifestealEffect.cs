using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class LifestealEffect : ILegendaryEffect
{
    public string Description => "Verilen hasarın %20'si kadar can yeniler.";

    public void ApplyOnAttack(Character attacker, Character target, int damageDealt)
    {
        int healedAmount = (int)(damageDealt * 0.20);
        if (healedAmount > 0 && attacker is PlayerCharacter player)
        {
            player.Heal(healedAmount);
        }
    }

    public void ApplyOnBeingHit(Character defender, Character attacker, ref int incomingDamage)
    {
        // Bu efekt hasar alınca tetiklenmez.
    }
}