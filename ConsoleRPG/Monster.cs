using System;
using System.Collections.Generic;

public abstract class Monster : Character
{
    public int XpReward { get; protected set; }
    public int GoldDrop { get; protected set; }

    // Yavaşlatma (debuff) için özellikler
    private double _damageModifier = 1.0;
    private int _damageModifierTurns = 0;

    public Monster(string name, int health, int minDamage, int maxDamage, int level, int xpReward, int goldDrop)
        : base(name, health, minDamage, maxDamage, level, 0.0)
    {
        XpReward = xpReward;
        GoldDrop = goldDrop;
    }

    public Equipment GetLootDrop(int floor)
    {
        // %25 ihtimalle bir eşya düşür.
        if (random.NextDouble() < 0.25)
        {
            // Ne düşüreceğini ItemFactory'e sor!
            return ItemFactory.CreateRandomEquipment(floor);
        }
        // Şansı yaver gitmezse hiçbir şey düşürme.
        return null;
    }

    public void ApplyDamageModifier(double modifier, int turns)
    {
        _damageModifier = modifier;
        _damageModifierTurns = turns;
        ColorConsole.WriteLine($"{Name} yavaşladı!", ConsoleColor.Blue);
    }

    public override void Attack(Character target)
    {
        // Tur başı efektlerini burada kontrol edebiliriz
        if (_damageModifierTurns > 0)
        {
            _damageModifierTurns--;
            if (_damageModifierTurns == 0)
            {
                _damageModifier = 1.0; // Etki bittiğinde hasar çarpanını normale döndür
                ColorConsole.WriteLine($"{Name}'ın üzerindeki yavaşlatma etkisi geçti.", ConsoleColor.DarkBlue);
            }
        }

        Console.WriteLine($"Canavar {this.Name} vahşice saldırıyor!");

        // Hasarı, mevcut hasar çarpanıyla çarparak hesapla
        int originalMinDamage = BaseMinDamage;
        int originalMaxDamage = BaseMaxDamage;
        BaseMinDamage = (int)(BaseMinDamage * _damageModifier);
        BaseMaxDamage = (int)(BaseMaxDamage * _damageModifier);

        base.Attack(target);

        // Metot bittikten sonra orijinal değerleri geri yükle
        BaseMinDamage = originalMinDamage;
        BaseMaxDamage = originalMaxDamage;
    }
}