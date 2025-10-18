using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public abstract class StatusEffect
{
    public abstract string Name { get; }
    public abstract EffectType Type { get; }
    public int Duration { get; set; }
    protected Character Target { get; private set; }

    public StatusEffect(int duration)
    {
        Duration = duration;
    }

    public void SetTarget(Character target)
    {
        Target = target;
    }

    // Efekt ilk uygulandığında çalışır
    public abstract void ApplyEffect();
    // Efektin her tur başında ne yapacağını belirler
    public abstract void ProcessEffect();
    // Efekt bittiğinde çalışır
    public abstract void RemoveEffect();
}