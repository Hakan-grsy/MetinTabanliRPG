using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public interface ILegendaryEffect
{
    string Description { get; }
    // Saldırı yapıldığında tetiklenir
    void ApplyOnAttack(Character attacker, Character target, int damageDealt);
    // Hasar alındığında tetiklenir
    void ApplyOnBeingHit(Character defender, Character attacker, ref int incomingDamage);
}