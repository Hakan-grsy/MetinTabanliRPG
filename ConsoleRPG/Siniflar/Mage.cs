using System;

public class Mage : PlayerCharacter
{
    public int Mana { get; set; }
    private int _manaShieldValue = 0;
    private int _frostArmorTurns = 0;
    public override CharacterClassType ClassType => CharacterClassType.Mage;

    public Mage(string name, int health, int minDamage, int maxDamage, int level, double critChance, int mana)
        : base(name, health, minDamage, maxDamage, level, critChance)
    {
        Mana = Math.Clamp(mana, 0, 100);
    }

    public override void Defend() // Mana Kalkanı
    {
        int manaCost = 15;
        if (Mana >= manaCost)
        {
            Mana -= manaCost;
            _manaShieldValue = 30 + (Level * 5);
            // Ana eylem anonsu
            ColorConsole.WriteLine($"\n> {Name}, {manaCost} mana harcayarak bir MANA KALKANI oluşturdu!", ConsoleColor.Cyan);
            // Etki açıklaması
            ColorConsole.WriteLine($"  ↳ ✨ Sonraki {_manaShieldValue} hasarı emecek.", ConsoleColor.DarkCyan);
        }
        else
        {
            ColorConsole.WriteLine("Mana Kalkanı oluşturmak için yeterli manan yok!", ConsoleColor.DarkGray);
        }
    }

    // GÜNCELLENDİ: Metot imzası ve base çağrısı
    public override void TakeDamage(int incomingDamage, Character attacker = null)
    {
        if (_manaShieldValue > 0)
        {
            int absorbedByShield = Math.Min(incomingDamage, _manaShieldValue);
            _manaShieldValue -= absorbedByShield;
            incomingDamage -= absorbedByShield;
            ColorConsole.WriteLine($"Mana Kalkanı {absorbedByShield} hasarı emdi!", ConsoleColor.Cyan);
            if (_manaShieldValue == 0) ColorConsole.WriteLine("Mana Kalkanı kırıldı!", ConsoleColor.DarkCyan);
        }

        if (incomingDamage > 0)
        {
            if (_frostArmorTurns > 0)
            {
                int blockedAmount = (int)(incomingDamage * 0.5 + Intelligence * 0.1);
                int finalDamage = incomingDamage - blockedAmount;
                ColorConsole.WriteLine($"Buz Zırhı {blockedAmount} hasarı emdi!", ConsoleColor.Blue);
                base.TakeDamage(finalDamage, attacker);
            }
            else
            {
                base.TakeDamage(incomingDamage, attacker);
            }
        }
    }

    public override void OnTurnStart()
    {
        if (_frostArmorTurns > 0)
        {
            _frostArmorTurns--;
            if (_frostArmorTurns == 0) ColorConsole.WriteLine("Buz Zırhı'nın etkisi geçti.", ConsoleColor.DarkCyan);
        }
    }

    public bool CastMagicMissile(Character target)
    {
        int manaCost = 10;
        if (Mana >= manaCost)
        {
            Mana -= manaCost;
            // Ana eylem anonsu
            ColorConsole.WriteLine($"\n> {Name}, {target.Name}'a SİHİRLİ OK fırlattı!", ConsoleColor.Magenta);

            int damageDealt = random.Next(TotalMinDamage, TotalMaxDamage + 1) + (Intelligence * 3);

            // Hasar sonucu
            Console.Write("  ↳ 🔮 ");
            ColorConsole.Write($"{damageDealt}", ConsoleColor.Red);
            Console.WriteLine(" büyü hasarı verildi!");
            target.TakeDamage(damageDealt, this);
            return true;
        }
        else
        {
            ColorConsole.WriteLine("Sihirli Ok için yeterli manan yok!", ConsoleColor.DarkGray);
            return false;
        }
    }
    public bool CastFireball(List<Monster> targets) // Çoklu hedef için
    {
        int manaCost = 30;
        if (Mana >= manaCost)
        {
            Mana -= manaCost;
            // Ana eylem anonsu
            ColorConsole.WriteLine($"\n> {Name}, savaş alanına dev bir ALEV TOPU yolladı!", ConsoleColor.DarkYellow);

            foreach (var target in targets)
            {
                if (target.IsAlive())
                {
                    int damageDealt = random.Next(TotalMinDamage + 10, TotalMaxDamage + 20) + (Intelligence * 2);
                    // Her hedef için ayrı etki gösterimi
                    Console.Write($"  ↳ 🔥 {target.Name} alevler içinde kaldı ve ");
                    ColorConsole.Write($"{damageDealt}", ConsoleColor.Red);
                    Console.WriteLine(" hasar aldı!");
                    target.TakeDamage(damageDealt, this);
                }
            }
            return true;
        }
        else
        {
            ColorConsole.WriteLine("Alev Topu için yeterli manan yok!", ConsoleColor.DarkGray);
            return false;
        }
    }
    public bool CastFireball(Character target) // Eski tekli hedef metodu, hata vermemesi için kalabilir.
    {
        return CastFireball(new List<Monster> { (Monster)target });
    }
    public bool CastFrostArmor()
    {
        int manaCost = 20;
        if (Mana >= manaCost)
        {
            Mana -= manaCost;
            _frostArmorTurns = 3;
            // Ana eylem anonsu
            ColorConsole.WriteLine($"\n> {Name}, kendini BUZ ZIRHI ile kapladı!", ConsoleColor.Cyan);
            // Etki açıklaması
            ColorConsole.WriteLine($"  ↳ ❄️ 3 tur boyunca gelen hasarı azaltacak.", ConsoleColor.DarkCyan);
            return true;
        }
        else
        {
            ColorConsole.WriteLine("Buz Zırhı için yeterli manan yok!", ConsoleColor.DarkGray);
            return false;
        }
    }

    public bool CanCastSpell()
    {
        return Mana >= 10;
    }
    public override void DisplayTurnOptions()
    {
        ColorConsole.Write("\nNe yapacaksın? ", ConsoleColor.Yellow);
        Console.WriteLine("[1] Asa ile Saldır, [2] Büyü Yap, [3] Mana Kalkanı, [4] Eşya Kullan");
    }
    public override void HandleTurnAction(string choice, List<Monster> monsterGroup, ref int turnCounter)
    {
        switch (choice)
        {
            case "1":
                Monster target = Program.SelectTarget(monsterGroup);
                if (target != null) Attack(target);
                else turnCounter--;
                break;
            case "2":
                if (!DisplayAndCastSpells(monsterGroup)) turnCounter--;
                break;
            case "3":
                Defend();
                break;
            case "4":
                if (!UseHealthPotion()) turnCounter--;
                break;
            default:
                ColorConsole.WriteLine("Geçersiz komut.", ConsoleColor.DarkGray);
                turnCounter--;
                break;
        }
    }
    private bool DisplayAndCastSpells(List<Monster> monsterGroup)
    {
        Console.WriteLine("\n--- BÜYÜ KİTABI ---");
        ColorConsole.WriteLine($"Mevcut Mana: {Mana}", ConsoleColor.Cyan);

        // HATA DÜZELTİLDİ: 'ColorConsole.Write' yerine 'Console.WriteLine' kullanıldı ve renk parametresi eklendi
        ColorConsole.WriteLine(Mana >= 10 ? "[1] Sihirli Ok (10 Mana)" : "[1] Sihirli Ok (10 Mana) - Yetersiz Mana", Mana >= 10 ? ConsoleColor.White : ConsoleColor.DarkGray);
        ColorConsole.WriteLine(Mana >= 30 ? "[2] Alev Topu (Tüm Düşmanlar - 30 Mana)" : "[2] Alev Topu (30 Mana) - Yetersiz Mana", Mana >= 30 ? ConsoleColor.White : ConsoleColor.DarkGray);
        ColorConsole.WriteLine(Mana >= 20 ? "[3] Buz Zırhı (20 Mana)" : "[3] Buz Zırhı (20 Mana) - Yetersiz Mana", Mana >= 20 ? ConsoleColor.White : ConsoleColor.DarkGray);
        Console.WriteLine("[4] Geri Dön");

        Console.Write("Seçim: ");
        string spellChoice = Console.ReadLine();

        switch (spellChoice)
        {
            case "1": // Sihirli Ok (Tekli Hedef)
                Monster target = Program.SelectTarget(monsterGroup);
                if (target != null) return CastMagicMissile(target);
                else return false; // Seçim iptal edildi, turu geri ver
            case "2": // Alev Topu (Alan Etkili)
                return CastFireball(monsterGroup);
            case "3": // Buz Zırhı (Kendine)
                return CastFrostArmor();
            case "4":
                ColorConsole.WriteLine("Büyü kitabını kapattın.", ConsoleColor.DarkGray);
                return false;
            default:
                ColorConsole.WriteLine("Geçersiz büyü.", ConsoleColor.Red);
                return false;
        }
    }

    public override void DisplayStats()
    {
        base.DisplayStats(); // PlayerCharacter'daki tüm ortak bilgileri (Envanter dahil) yazdırır.

        // Sadece Büyücü'ye özel olan bilgileri ve ekipmanları en sona ekler.
        ColorConsole.WriteLine($"Mana: {Mana}", ConsoleColor.Cyan);

        if (EquippedWeapon != null)
            ColorConsole.WriteLine($"Kuşanılan Silah: {EquippedWeapon.Name} (+{EquippedWeapon.MinDamageBonus}-{EquippedWeapon.MaxDamageBonus} Hasar)", ConsoleColor.DarkGray);
        else
            ColorConsole.WriteLine("Kuşanılan Silah: Yok", ConsoleColor.DarkGray);

        if (EquippedArmor != null)
            ColorConsole.WriteLine($"Kuşanılan Zırh: {EquippedArmor.Name} (+{EquippedArmor.HealthBonus} Can)", ConsoleColor.DarkGray);
        else
            ColorConsole.WriteLine("Kuşanılan Zırh: Yok", ConsoleColor.DarkGray);
    }
    protected override void DisplayClassSpecificStats(int width)
    {
        // Mana
        string manaLine = $"| Mana...........: {Mana}/100";
        Console.Write(manaLine);
        Console.SetCursorPosition(20, Console.CursorTop);
        ColorConsole.Write($"{Mana}/100", ConsoleColor.Cyan);
        Console.SetCursorPosition(width - 1, Console.CursorTop);
        Console.WriteLine("|");
    }
}