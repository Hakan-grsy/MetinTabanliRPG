using System;
using System.Collections.Generic;
using System.Linq;

public abstract class PlayerCharacter : Character
{
    public int ExperiencePoints { get; protected set; }
    public int XpToNextLevel { get; protected set; }
    public int Gold { get; private set; }
    public int BaseMaxHealth { get; private set; }
    public Dictionary<string, int> Inventory { get; private set; }
    public List<Equipment> EquipmentInventory { get; private set; }

    public Weapon EquippedWeapon { get; private set; }
    public Armor EquippedArmor { get; private set; }
    public abstract CharacterClassType ClassType { get; }

    public int Strength { get; protected set; }
    public int Vitality { get; protected set; }
    public int Intelligence { get; protected set; }
    public int StatPoints { get; protected set; }

    public int TotalMinDamage => BaseMinDamage + (EquippedWeapon?.TotalMinDamageBonus ?? 0) + (Strength * 2);
    public int TotalMaxDamage => BaseMaxDamage + (EquippedWeapon?.TotalMaxDamageBonus ?? 0) + (Strength * 2);
    public int TotalMaxHealth => BaseMaxHealth + (EquippedArmor?.TotalHealthBonus ?? 0) + (Vitality * 5);

    public PlayerCharacter(string name, int health, int minDamage, int maxDamage, int level, double critChance)
        : base(name, health, minDamage, maxDamage, level, critChance)
    {
        ExperiencePoints = 0;
        XpToNextLevel = 50 * level;
        Gold = 20000;
        BaseMaxHealth = health;
        Inventory = new Dictionary<string, int>();
        EquipmentInventory = new List<Equipment>();
        Strength = 5;
        Vitality = 5;
        Intelligence = 5;
        StatPoints = 0;
        Health = TotalMaxHealth;
    }

    // GÜNCELLENDİ: Attack ve TakeDamage metotları efektleri tetikleyecek

    public override void Attack(Character target)
    {
        int damageDealt = random.Next(TotalMinDamage, TotalMaxDamage + 1) + this.Level;

        if (random.NextDouble() < CritChance)
        {
            int criticalDamage = (int)(damageDealt * 2.0);
            ColorConsole.Write("KRİTİK VURUŞ! ", ConsoleColor.Yellow);
            Console.Write($"{Name}, {target.Name}'a saldırıyor ve ");
            ColorConsole.Write($"{criticalDamage}", ConsoleColor.DarkRed);
            Console.WriteLine(" hasar veriyor!");
            target.TakeDamage(criticalDamage, this);

            // Efsanevi silah efektini tetikle
            EquippedWeapon?.SpecialEffect?.ApplyOnAttack(this, target, criticalDamage);
        }
        else
        {
            Console.Write($"{Name}, {target.Name}'a saldırıyor ve ");
            ColorConsole.Write($"{damageDealt}", ConsoleColor.Red);
            Console.WriteLine(" hasar veriyor.");
            target.TakeDamage(damageDealt, this);

            // Efsanevi silah efektini tetikle
            EquippedWeapon?.SpecialEffect?.ApplyOnAttack(this, target, damageDealt);
        }
    }

    public override void TakeDamage(int incomingDamage, Character attacker = null)
    {
        // Efsanevi zırh efektini tetikle
        EquippedArmor?.SpecialEffect?.ApplyOnBeingHit(this, attacker, ref incomingDamage);

        if (incomingDamage > 0)
        {
            base.TakeDamage(incomingDamage, attacker);
        }
    }

    // Diğer tüm metotlar aynı kalacak...
    // (IncreaseStrength, Equip, Heal, LevelUp, Defend, AddGold vb.)
    // Bunları tekrar yapıştırmaya gerek yok, sadece Attack ve TakeDamage değişti.
    // Eğer tüm dosyayı kopyala-yapıştır yapıyorsan, aşağıdaki metotlar zaten içinde olacak.

    public void IncreaseStrength() { Strength++; StatPoints--; }
    public void IncreaseVitality() { Vitality++; StatPoints--; }
    public void IncreaseIntelligence() { Intelligence++; StatPoints--; }

    public void Equip(Equipment newItem)
    {
        // Kuşanılamayan eşyayı doğrudan çantaya at
        if (!newItem.AllowedClasses.Contains(this.ClassType) && !newItem.AllowedClasses.Contains(CharacterClassType.Generic))
        {
            ColorConsole.WriteLine($"Bu eşyayı ({newItem.Name}) kuşanamazsın!", ConsoleColor.Red);
            EquipmentInventory.Add(newItem);
            ColorConsole.WriteLine($"{newItem.Name} ekipman envanterine eklendi.", ConsoleColor.DarkGray);
            return;
        }

        if (newItem is Weapon newWeapon)
        {
            // Eğer zaten bir silah kuşanılıyorsa, eskisini envantere GÖNDER
            if (EquippedWeapon != null)
            {
                EquipmentInventory.Add(EquippedWeapon);
                ColorConsole.WriteLine($"Eski silahın ({EquippedWeapon.Name}) çantaya taşındı.", ConsoleColor.DarkGray);
            }
            EquippedWeapon = newWeapon;
            Console.Write("Yeni silah kuşanıldı: ");
            ColorConsole.WriteLine(newWeapon.Name, ItemFactory.GetRarityColor(newWeapon.Rarity));
        }
        else if (newItem is Armor newArmor)
        {
            // Eğer zaten bir zırh kuşanılıyorsa, eskisini envantere GÖNDER
            if (EquippedArmor != null)
            {
                EquipmentInventory.Add(EquippedArmor);
                ColorConsole.WriteLine($"Eski zırhın ({EquippedArmor.Name}) çantaya taşındı.", ConsoleColor.DarkGray);
            }

            int oldHealthBonus = EquippedArmor?.HealthBonus ?? 0;
            EquippedArmor = newArmor;
            int healthDifference = newArmor.HealthBonus - oldHealthBonus;
            Health += healthDifference;
            if (Health > TotalMaxHealth) Health = TotalMaxHealth;

            Console.Write("Yeni zırh kuşanıldı: ");
            ColorConsole.WriteLine(newArmor.Name, ItemFactory.GetRarityColor(newArmor.Rarity));
        }
    }

    public void Heal(int amount)
    {
        int actualHeal = amount;
        if (Health + amount > TotalMaxHealth)
        {
            actualHeal = TotalMaxHealth - Health;
        }

        Health += amount;
        if (Health > TotalMaxHealth) Health = TotalMaxHealth;

        Console.Write($"{Name}, ");
        ColorConsole.Write($"+{actualHeal}", ConsoleColor.Green);
        Console.WriteLine($" can yenilendi. Mevcut Can: {Health}/{TotalMaxHealth}");
    }
    public void Respawn()
    {
        // 1. Canı tamamen doldur.
        Health = TotalMaxHealth;

        // 2. Sınıfa özel kaynakları sıfırla.
        if (this is Warrior warrior)
        {
            warrior.Rage = 0;
        }
        else if (this is Mage mage)
        {
            // Büyücünün manasını tamamen doldurmak daha mantıklı bir başlangıç olabilir.
            mage.Mana = 100;
        }

        // Diğer geçici durumları da (varsa) burada sıfırlayabiliriz.
        // Örneğin: _isBracing, _isAiming vb. (Genellikle tur içinde sıfırlandıkları için bu zorunlu değil ama garanti olur)

        ColorConsole.WriteLine("\nKasabanın güvenli atmosferinde kendini tamamen yenilenmiş hissediyorsun.", ConsoleColor.Green);
        Thread.Sleep(1500);
    }

    protected virtual void LevelUp()
    {
        Level++;
        ExperiencePoints -= XpToNextLevel;
        XpToNextLevel = 50 * Level;
        StatPoints += 2;
        Health = TotalMaxHealth;
        ColorConsole.WriteLine("\n       ***************************", ConsoleColor.Green);
        ColorConsole.WriteLine($"       * SEVİYE ATLADIN! Seviye {Level} *", ConsoleColor.Green);
        ColorConsole.WriteLine("       ***************************", ConsoleColor.Green);
        ColorConsole.WriteLine("Harcanacak 5 Yetenek Puanı kazandın!", ConsoleColor.Cyan);
    }

    public abstract void Defend();
    public void AddGold(int amount) { Gold += amount; }

    public bool SpendGold(int amount)
    {
        if (Gold >= amount)
        {
            Gold -= amount;
            return true;
        }
        return false;
    }

    public void AddItem(string itemName, int quantity = 1)
    {
        if (Inventory.ContainsKey(itemName)) Inventory[itemName] += quantity;
        else Inventory.Add(itemName, quantity);
        Console.WriteLine($"{quantity} adet {itemName} envantere eklendi.");
    }

    public bool UseHealthPotion()
    {
        if (Inventory.ContainsKey("Can İksiri") && Inventory["Can İksiri"] > 0)
        {
            Inventory["Can İksiri"]--;
            Console.WriteLine("Bir Can İksiri kullandın!");
            Heal(50);
            if (Inventory["Can İksiri"] == 0) Inventory.Remove("Can İksiri");
            return true;
        }
        else
        {
            Console.WriteLine("Hiç Can İksirin yok!");
            return false;
        }
    }

    public void GainXP(int amount)
    {
        ExperiencePoints += amount;
        Console.Write($"{Name}, ");
        ColorConsole.Write($"{amount} tecrübe puanı", ConsoleColor.Magenta);
        Console.WriteLine($" kazandı! (XP: {ExperiencePoints}/{XpToNextLevel})");
        if (ExperiencePoints >= XpToNextLevel) LevelUp();
    }

    public virtual void OnTurnStart() { }

    public virtual void DisplayTurnOptions()
    {
        ColorConsole.Write("\nNe yapacaksın? ", ConsoleColor.Yellow);
        Console.WriteLine("[1] Saldır, [2] Savunma Yap, [3] Eşya Kullan");
    }

    public virtual void HandleTurnAction(string choice, List<Monster> monsterGroup, ref int turnCounter)
    {
        switch (choice)
        {
            case "1":
                Monster target = Program.SelectTarget(monsterGroup);
                if (target != null)
                {
                    Attack(target);
                }
                else
                {
                    turnCounter--; // Seçim iptal edildi, turu geri ver
                }
                break;
            case "2":
                Defend();
                break;
            case "3":
                if (!UseHealthPotion()) turnCounter--;
                break;
            default:
                ColorConsole.WriteLine("Geçersiz komut.", ConsoleColor.DarkGray);
                turnCounter--; // Hatalı seçimde tur kaybetme
                break;
        }
    }

    public override void DisplayStats()
    {
        string title = $" {Name} - Seviye {Level} {ClassType} ";
        int width = 45;
        string border = "+" + new string('-', width - 2) + "+";
        string paddedTitle = title.PadRight(width - 2);

        Console.WriteLine(border);
        ColorConsole.WriteLine($"|{paddedTitle}|", ConsoleColor.Cyan);
        Console.WriteLine(border.Replace('-', ' '));

        // DÜZELTİLMİŞ CAN SATIRI
        string healthLabel = "| Can............: ";
        string healthValue = $"{Health}/{TotalMaxHealth}";
        Console.Write(healthLabel);
        ColorConsole.Write(healthValue, ConsoleColor.Green);
        // Kalan boşlukları hesaplayıp satırı tamamla
        Console.WriteLine("".PadRight(width - healthLabel.Length - healthValue.Length - 1) + "|");

        DisplayClassSpecificStats(width);

        Console.WriteLine(border.Replace('-', ' '));

        string damageLine = $"| Hasar..........: {TotalMinDamage}-{TotalMaxDamage}".PadRight(width - 1) + "|";
        string critLine = $"| Kritik Şansı...: %{CritChance * 100}".PadRight(width - 1) + "|";
        Console.WriteLine(damageLine);
        Console.WriteLine(critLine);

        Console.WriteLine(border.Replace('-', ' '));

        string goldLine = $"| Altın..........: {Gold} G".PadRight(width - 1) + "|";
        string xpLine = $"| Tecrübe........: {ExperiencePoints}/{XpToNextLevel} XP".PadRight(width - 1) + "|";
        Console.WriteLine(goldLine);
        Console.WriteLine(xpLine);

        Console.WriteLine(border);
    }
    protected virtual void DisplayClassSpecificStats(int width)
    {
        // Boş bırakıldı, alt sınıflar bunu ezecek (override).
    }
}