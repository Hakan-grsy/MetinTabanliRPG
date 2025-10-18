using System;
using System.Collections.Generic;

public class Warrior : PlayerCharacter
{
    private double BaseArmor { get; set; }
    private bool _isBracing = false;
    public int Rage { get; set; }
    public override CharacterClassType ClassType => CharacterClassType.Warrior;

    public double TotalArmor => BaseArmor + (EquippedArmor?.TotalArmorBonus ?? 0);

    public Warrior(string name, int health, int minDamage, int maxDamage, int level, double critChance, double armor)
        : base(name, health, minDamage, maxDamage, level, critChance)
    {
        BaseArmor = Math.Clamp(armor, 0.0, 1.0);
        Rage = 0;
    }

    public void CharacterTakeDamage(int amount, Character attacker)
    {
        base.TakeDamage(amount, attacker);
    }

    public void TakeDamageWithArmorMultiplier(int incomingDamage, double armorMultiplier, Character attacker)
    {
        double currentArmor = TotalArmor * armorMultiplier;
        int blockedAmount = (int)(incomingDamage * currentArmor);
        int finalDamage = incomingDamage - blockedAmount;

        if (blockedAmount > 0)
        {
            ColorConsole.Write("Azaltılmış Zırh ", ConsoleColor.Gray);
            ColorConsole.Write($"{blockedAmount}", ConsoleColor.Blue);
            Console.WriteLine(" hasarı engelledi!", ConsoleColor.Gray);
        }

        base.TakeDamage(finalDamage, attacker);
        GainRage(10);
    }

    public override void TakeDamage(int incomingDamage, Character attacker = null)
    {
        double currentArmor = TotalArmor;
        if (_isBracing)
        {
            // Siper alma mesajını ana bir olay gibi göster
            ColorConsole.WriteLine("  ↳ 🛡️ Siper pozisyonu zırhı güçlendirdi!", ConsoleColor.DarkBlue);
            currentArmor *= 2;
            _isBracing = false;
        }

        int blockedAmount = (int)(incomingDamage * currentArmor);
        int finalDamage = incomingDamage - blockedAmount;

        if (blockedAmount > 0)
        {
            // Zırhın etkisini parantez içinde, bir detay olarak göster
            ColorConsole.WriteLine($"    (🛡️ Zırhın {blockedAmount} hasarı engelledi.)", ConsoleColor.Gray);
        }

        base.TakeDamage(finalDamage, attacker); // Bu, canın X -> Y değişimini gösterecek
        GainRage(10);
    }

    private void GainRage(int amount)
    {
        Rage += amount;
        if (Rage > 100) Rage = 100;
        ColorConsole.WriteLine($"{Name}, {amount} öfke kazandı! (Öfke: {Rage}/100)", ConsoleColor.DarkRed);
    }

    public override void Attack(Character target)
    {
        base.Attack(target);
        GainRage(15);
    }

    public bool PowerAttack(Character target)
    {
        int rageCost = 50;
        if (Rage >= rageCost)
        {
            Rage -= rageCost;
            // Saldırı anonsunu yeni formata uydur
            ColorConsole.WriteLine($"\n> {Name}, {rageCost} öfke harcayarak GÜÇLÜ BİR SALDIRI yapıyor!", ConsoleColor.Red);

            int damageDealt = random.Next(TotalMinDamage + 10, TotalMaxDamage + 20) + this.Level;

            // Hasar detayını girintili olarak göster
            Console.Write("  ↳ 💥 ");
            ColorConsole.Write($"{damageDealt}", ConsoleColor.Red);
            Console.WriteLine(" hasar verildi!");
            target.TakeDamage(damageDealt, this);
            return true;
        }
        else
        {
            ColorConsole.WriteLine("Güçlü Saldırı için yeterli öfken yok! (Gereken: 50)", ConsoleColor.DarkGray);
            return false;
        }
    }

    public override void DisplayTurnOptions()
    {
        ColorConsole.Write("\nNe yapacaksın? ", ConsoleColor.Yellow);
        Console.Write("[1] Normal Saldırı (Öfke Kazandırır), ");
        if (Rage >= 50) ColorConsole.Write("[2] Güçlü Saldırı (50 Öfke)", ConsoleColor.Red);
        else Console.Write("[2] Güçlü Saldırı (Yetersiz Öfke)", ConsoleColor.DarkGray);
        Console.Write(", [3] Siper Al (Savunma), [4] Eşya Kullan\n");
    }

    public override void HandleTurnAction(string choice, List<Monster> monsterGroup, ref int turnCounter)
    {
        Monster target; // Hedefi saklamak için bir değişken
        switch (choice)
        {
            case "1": // Normal Saldırı
                target = Program.SelectTarget(monsterGroup);
                if (target != null) Attack(target);
                else turnCounter--;
                break;
            case "2": // Güçlü Saldırı
                target = Program.SelectTarget(monsterGroup);
                if (target != null)
                {
                    if (!PowerAttack(target)) turnCounter--; // Yetersiz öfke varsa turu geri ver
                }
                else turnCounter--;
                break;
            case "3": // Siper Al
                Defend();
                break;
            case "4": // Eşya Kullan
                if (!UseHealthPotion()) turnCounter--;
                break;
            default:
                ColorConsole.WriteLine("Geçersiz komut.", ConsoleColor.DarkGray);
                turnCounter--;
                break;
        }
    }
    protected override void DisplayClassSpecificStats(int width)
    {
        // Öfke satırını, üst üste yazma hatası vermeyecek şekilde yeniden yazıyoruz.
        string rageLabel = "| Öfke...........: ";
        string rageValue = $"{Rage}/100";
        Console.Write(rageLabel);
        ColorConsole.Write(rageValue, ConsoleColor.Red);
        // Kalan boşlukları hesaplayıp satırı tamamla
        Console.WriteLine("".PadRight(width - rageLabel.Length - rageValue.Length - 1) + "|");

        // Zırh satırı
        string armorLine = $"| Zırh...........: %{TotalArmor * 100}".PadRight(width - 1) + "|";
        Console.WriteLine(armorLine);
    }

    public override void Defend()
    {
        ColorConsole.WriteLine($"{Name} siper alıyor ve bir sonraki saldırıya karşı savunmasını güçlendiriyor!", ConsoleColor.Blue);
        _isBracing = true;
    }
}