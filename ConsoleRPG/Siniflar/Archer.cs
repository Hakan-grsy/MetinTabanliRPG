using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

public class Archer : PlayerCharacter
{
    private bool _isAiming = false; // "Odaklanma" durumunu takip eder
    public override CharacterClassType ClassType => CharacterClassType.Archer;

    public Archer(string name, int health, int minDamage, int maxDamage, int level, double critChance)
        : base(name, health, minDamage, maxDamage, level, critChance)
    {
    }

    public override void Defend() // Nişan Al
    {
        // Ana eylem anonsu
        ColorConsole.WriteLine($"\n> {Name} dikkatlice NİŞAN ALIYOR...", ConsoleColor.DarkYellow);
        // Etki açıklaması
        ColorConsole.WriteLine("  ↳ 🎯 Bir sonraki atışı ölümcül olacak!", ConsoleColor.Yellow);
        _isAiming = true;
    }

    // Okçunun saldırısı, nişan alma durumunu kontrol eder
    public override void Attack(Character target)
    {
        if (_isAiming)
        {
            _isAiming = false; // Bonus kullanıldı
                               // Ana eylem anonsu
            ColorConsole.WriteLine($"\n> {Name}, {target.Name}'a ODAKLANMIŞ BİR ATIŞ yapıyor!", ConsoleColor.Yellow);

            int damageDealt = random.Next(TotalMinDamage, TotalMaxDamage + 1) + this.Level;
            int criticalDamage = (int)(damageDealt * 2.5); // Güçlendirilmiş kritik

            // Hasar sonucu
            Console.Write("  ↳ 💥💥 MÜKEMMEL VURUŞ! ");
            ColorConsole.Write($"{criticalDamage}", ConsoleColor.Red);
            Console.WriteLine(" hasar verildi!");
            target.TakeDamage(criticalDamage, this);
        }
        else
        {
            // Normal saldırı için base.Attack() çağırılıyor, o zaten yeni formatta.
            base.Attack(target);
        }
    }
    public override void DisplayTurnOptions()
    {
        ColorConsole.Write("\nNe yapacaksın? ", ConsoleColor.Yellow);
        Console.Write("[1] Hızlı Atış, ");
        ColorConsole.Write("[2] Engelleyici Atış (Düşmanı Yavaşlatır)", ConsoleColor.Blue);
        Console.Write(", [3] Nişan Al (Savunma), [4] Eşya Kullan\n");
    }

    public override void HandleTurnAction(string choice, List<Monster> monsterGroup, ref int turnCounter)
    {
        Monster target; // Hedefi saklamak için bir değişken
        switch (choice)
        {
            case "1": // Hızlı Atış
                target = Program.SelectTarget(monsterGroup);
                if (target != null)
                {
                    Attack(target); // Bu metot zaten nişan alma durumunu kontrol ediyor
                }
                else
                {
                    turnCounter--;
                }
                break;
            case "2": // Engelleyici Atış
                target = Program.SelectTarget(monsterGroup);
                if (target != null)
                {
                    PinningShot(target);
                }
                else
                {
                    turnCounter--;
                }
                break;
            case "3": // Nişan Al
                Defend();
                break;
            case "4": // Eşya Kullan
                if (!UseHealthPotion())
                {
                    turnCounter--;
                }
                break;
            default:
                ColorConsole.WriteLine("Geçersiz komut.", ConsoleColor.DarkGray);
                turnCounter--;
                break;
        }
    }

    // Yeni özel kontrol yeteneği
    public void PinningShot(Monster target)
    {
        // Ana eylem anonsu
        ColorConsole.WriteLine($"\n> {Name}, {target.Name}'ı yavaşlatmak için ENGELLEYİCİ ATIŞ yapıyor!", ConsoleColor.DarkBlue);

        base.Attack(target); // Önce normal hasarı ver

        if (target.IsAlive())
        {
            // Etki açıklaması
            ColorConsole.WriteLine($"  ↳ ❄️ {target.Name} 2 tur boyunca yavaşladı!", ConsoleColor.Blue);
            target.ApplyDamageModifier(0.5, 2);
        }
    }

}