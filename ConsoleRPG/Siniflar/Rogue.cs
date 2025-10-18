using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

public class Rogue : PlayerCharacter
{
    private bool _isEvading = false;
    public override CharacterClassType ClassType => CharacterClassType.Rogue;

    public Rogue(string name, int health, int minDamage, int maxDamage, int level, double critChance)
        : base(name, health, minDamage, maxDamage, level, critChance)
    {
    }

    public override void Defend()
    {
        ColorConsole.WriteLine($"{Name} gölgelere çekiliyor ve bir sonraki saldırıdan kaçınmaya hazırlanıyor!", ConsoleColor.DarkGray);
        _isEvading = true;
    }

    // GÜNCELLENDİ: Metot imzası ve base çağrısı
    public override void TakeDamage(int incomingDamage, Character attacker = null)
    {
        // Eğer Hırsız "Kaçınma" modundaysa...
        if (_isEvading)
        {
            _isEvading = false; // Kaçınma denemesi yapıldı, durumu sıfırla

            // %75 şansla başarılı olur
            if (random.NextDouble() < 0.75)
            {
                // Başarılı kaçınma, turun ana olayıdır. Hasar mesajı gösterilmez.
                ColorConsole.WriteLine("  ↳ 💨 İnanılmaz bir çeviklikle saldırıdan tamamen kaçındı!", ConsoleColor.Cyan);
                // Hiç hasar almadığı için base.TakeDamage() ÇAĞRILMAZ.
            }
            else
            {
                // Başarısız kaçınma anını belirt
                ColorConsole.WriteLine("  ↳ 💨 Kaçınma denemesi BAŞARISIZ OLDU!", ConsoleColor.Red);
                // Normal hasar sürecini başlat
                base.TakeDamage(incomingDamage, attacker);
            }
        }
        else // Hırsız savunma yapmıyorsa, normal hasar alır
        {
            base.TakeDamage(incomingDamage, attacker);
        }
    }
    public override void DisplayTurnOptions()
    {
        ColorConsole.Write("\nNe yapacaksın? ", ConsoleColor.Yellow);
        Console.Write("[1] Hızlı Saldırı, ");
        ColorConsole.Write("[2] Fırsatçı Saldırı (%70 Kritik Şansı)", ConsoleColor.Red);
        Console.Write(", [3] Kaçınma (Savunma), [4] Eşya Kullan\n");
    }
    public override void HandleTurnAction(string choice, List<Monster> monsterGroup, ref int turnCounter)
    {
        Monster target; // Hedefi saklamak için bir değişken
        switch (choice)
        {
            case "1": // Hızlı Saldırı
                target = Program.SelectTarget(monsterGroup);
                if (target != null)
                {
                    Attack(target);
                }
                else
                {
                    turnCounter--; // Oyuncu hedef seçmekten vazgeçti, turu geri ver
                }
                break;
            case "2": // Fırsatçı Saldırı
                target = Program.SelectTarget(monsterGroup);
                if (target != null)
                {
                    OpportunisticStrike(target);
                }
                else
                {
                    turnCounter--; // Oyuncu hedef seçmekten vazgeçti, turu geri ver
                }
                break;
            case "3": // Kaçınma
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

    // Yeni özel saldırı metodu
    public void OpportunisticStrike(Character target)
    {
        ColorConsole.WriteLine($"{Name} düşmanın bir anlık zayıflığından faydalanıyor!", ConsoleColor.DarkCyan);

        int damageDealt = random.Next(TotalMinDamage, TotalMaxDamage + 1) + this.Level;

        // Normal kritik şansının üzerine ek olarak, bu saldırının kendine özel %70 kritik şansı var.
        if (random.NextDouble() < (CritChance + 0.70))
        {
            int criticalDamage = (int)(damageDealt * 2.0);
            ColorConsole.Write("FIRSATÇI KRİTİK VURUŞ! ", ConsoleColor.Yellow);
            Console.Write($"{Name}, {target.Name}'a acımasızca saldırıyor ve ");
            ColorConsole.Write($"{criticalDamage}", ConsoleColor.DarkRed);
            Console.WriteLine(" hasar veriyor!");
            target.TakeDamage(criticalDamage);
        }
        else
        {
            Console.Write($"{Name}, {target.Name}'a saldırıyor ve ");
            ColorConsole.Write($"{damageDealt}", ConsoleColor.Red);
            Console.WriteLine(" hasar veriyor.");
            target.TakeDamage(damageDealt);
        }
    }

    
}