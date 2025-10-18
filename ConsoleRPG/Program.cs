using System;
using System.Collections.Generic;
using System.Threading;

public class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        ColorConsole.WriteLine("METİN TABANLI RPG OYUNUNA HOŞ GELDİNİZ!", ConsoleColor.Cyan);
        Console.WriteLine("---------------------------------------");
        Thread.Sleep(1500);

        // 1. Oyuncu karakterini oyunun en başında, SADECE BİR KEZ oluştur.
        PlayerCharacter player = (PlayerCharacter)CreatePlayerCharacter();
        Console.WriteLine("\nMaceran başlıyor...");
        Thread.Sleep(2000);

        // 2. Oyun, artık kasabada geçen bir döngüye sahip.
        while (true)
        {
            // Kasaba menüsünü göster ve oyuncunun seçimini bekle.
            // Eğer oyuncu oyundan çıkmayı seçerse, bu metot 'false' döndürecek ve döngü kırılacak.
            bool continuePlaying = ShowTownMenu(player);
            if (!continuePlaying)
            {
                break;
            }
        }

        Console.WriteLine("\nOynadığınız için teşekkürler!");
    }
    public static bool ShowTownMenu(PlayerCharacter player)
    {
        Console.Clear();
        ColorConsole.WriteLine("--- GÜVENLİ KASABA ---", ConsoleColor.Green);
        Console.WriteLine("Kasabanın sakin atmosferinde dinleniyorsun. Ne yapmak istersin?");

        Console.WriteLine("\n[1] Zindana Gir (Maceraya Devam Et)");
        ColorConsole.WriteLine("[2] Demirci'yi Ziyaret Et (Ekipman Yükselt)", ConsoleColor.Yellow);
        Console.WriteLine("[3] Karakter Bilgilerini Görüntüle");
        Console.WriteLine("[4] Oyundan Çık");

        Console.Write("\nSeçiminiz: ");
        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                StartDungeonCrawlMode(player); // Zindana başla
                player.Respawn();
                return true; // Oyuna devam
            case "2":
                VisitBlacksmith(player); // Demirci'ye git
                return true; // Oyuna devam
            case "3":
                ManageInventory(player); // Tam envanter ekranını aç
                return true;
            case "4":
                Console.WriteLine("Macerana bir sonraki sefere kadar ara veriyorsun...");
                Thread.Sleep(1500);
                return false; // Oyundan çık
            default:
                ColorConsole.WriteLine("Geçersiz seçim.", ConsoleColor.Red);
                Thread.Sleep(1000);
                return true; // Oyuna devam
        }
    }
    public static void VisitBlacksmith(PlayerCharacter player)
    {
        while (true)
        {
            Console.Clear();
            ColorConsole.WriteLine("--- DEMİRCİ DÜKKANI ---", ConsoleColor.DarkYellow);
            Console.WriteLine("'Hoş geldin maceracı! Örsüm ve çekicim emrindedir.'");
            ColorConsole.WriteLine($"Altının: {player.Gold} G", ConsoleColor.Yellow);

            Console.WriteLine("\nYükseltmek istediğin ekipmanı seç (Geri dönmek için 'G'):");

            // Kuşanılmış ve çantadaki tüm ekipmanları birleştirip listele
            var allEquipment = new List<Equipment>();
            if (player.EquippedWeapon != null) allEquipment.Add(player.EquippedWeapon);
            if (player.EquippedArmor != null) allEquipment.Add(player.EquippedArmor);
            allEquipment.AddRange(player.EquipmentInventory);

            if (allEquipment.Count == 0)
            {
                Console.WriteLine("\nYükseltilecek hiçbir ekipmanın yok.");
            }
            else
            {
                for (int i = 0; i < allEquipment.Count; i++)
                {
                    var item = allEquipment[i];
                    // Yükseltme bedelini hesapla (seviye arttıkça artar)
                    int upgradeCost = 100 * (item.UpgradeLevel + 1);

                    Console.Write($"[{i + 1}] ");
                    ColorConsole.Write(item.Name, ItemFactory.GetRarityColor(item.Rarity));
                    Console.WriteLine($" - Bedel: {upgradeCost} G");
                }
            }

            Console.Write("\nSeçiminiz: ");
            string choice = Console.ReadLine();

            if (choice.Equals("g", StringComparison.OrdinalIgnoreCase))
            {
                return; // Kasaba menüsüne geri dön
            }

            if (int.TryParse(choice, out int itemIndex) && itemIndex > 0 && itemIndex <= allEquipment.Count)
            {
                var itemToUpgrade = allEquipment[itemIndex - 1];
                int upgradeCost = 100 * (itemToUpgrade.UpgradeLevel + 1);

                if (player.SpendGold(upgradeCost))
                {
                    itemToUpgrade.Upgrade();
                    ColorConsole.WriteLine($"\n{itemToUpgrade.OriginalName} başarıyla yükseltildi!", ConsoleColor.Green);
                    Console.WriteLine($"Yeni adı: {itemToUpgrade.Name}");
                }
                else
                {
                    ColorConsole.WriteLine("\nYeterli altının yok!", ConsoleColor.Red);
                }
            }
            else
            {
                ColorConsole.WriteLine("Geçersiz seçim.", ConsoleColor.Red);
            }
            Thread.Sleep(2000);
        }
    }
    public static void StartDungeonCrawlMode(PlayerCharacter player)
    {
        Console.Clear();
        ColorConsole.WriteLine("\n--- ZİNDAN MODU BAŞLIYOR ---", ConsoleColor.Green);

        int floor = 1;
        while (player.IsAlive())
        {
            Console.Clear();
            ColorConsole.WriteLine($"--- ZİNDAN KATI {floor} ---", ConsoleColor.DarkYellow);
            player.DisplayStats();
            DisplayEquippedGear(player); // YENİ EKLENDİ

            // Her 10. katta Boss ile savaş
            if (floor > 0 && floor % 10 == 0)
            {
                FightBoss(player, floor);
            }
            // Her 4. katta (ama 5'in katı olmayan) Tüccar ile karşılaş
            else if (floor > 1 && floor % 4 == 0)
            {
                MeetMerchant(player, floor);
            }
            // Diğer katlarda %5 ihtimalle özel bir olay yaşa
            else if (Character.random.NextDouble() < 0.05)
            {
                HandleRandomEvent(player, floor);
            }
            // Geri kalan zamanlarda normal bir canavarla savaş
            else
            {
                FightRandomMonster(player, floor);
            }

            if (player.IsAlive())
            {
                if (player.StatPoints > 0) HandleStatAllocation(player);
                ManageInventory(player);
                floor++;
                Console.WriteLine("\nDaha derine inmek için bir tuşa bas...");
                Console.ReadKey();
            }
            else
            {
                ColorConsole.WriteLine("\nZindanda yenildin. Maceran burada sona erdi...", ConsoleColor.Red);
                Console.WriteLine($"Ulaştığın en derin kat: {floor}");
                Console.WriteLine("Ana menüye dönmek için bir tuşa bas...");
                Console.ReadKey();
                break;
            }
        }
    }
    public static void ManageInventory(PlayerCharacter player)
    {
        while (true)
        {
            Console.Clear();

            // --- YENİ PENCERE TASARIMI ---
            int width = 55; // Panelin genişliğini belirle
            string topBorder = "+=" + new string('=', width - 4) + "=+";
            string sectionBorder = "+-" + new string('-', width - 4) + "-+";
            string emptyLine = "| " + new string(' ', width - 4) + " |";

            // Ana Başlık
            Console.WriteLine(topBorder);
            string title = "ENVANTER";
            int padding = (width - title.Length) / 2;
            Console.WriteLine(title.PadLeft(padding + title.Length).PadRight(width));
            Console.WriteLine(topBorder);

            // Karakter Bilgileri Penceresi
            Console.WriteLine("| KARAKTER BİLGİLERİ".PadRight(width - 1) + "|");
            Console.WriteLine(sectionBorder);
            // Zaten tasarladığımız harika stat panelini doğrudan çağırıyoruz!
            player.DisplayStats();
            Console.WriteLine(sectionBorder);

            // Kuşanılan Ekipmanlar Penceresi
            Console.WriteLine("| KUŞANILAN EKİPMANLAR".PadRight(width - 1) + "|");
            Console.WriteLine(sectionBorder);

            var equippedWeapon = player.EquippedWeapon;
            Console.Write("| Silah: ");
            if (equippedWeapon != null) ColorConsole.Write(equippedWeapon.Name, ItemFactory.GetRarityColor(equippedWeapon.Rarity));
            else Console.Write("Yok");
            Console.WriteLine("".PadRight(width - Console.CursorLeft - 1) + "|");

            var equippedArmor = player.EquippedArmor;
            Console.Write("| Zırh.: ");
            if (equippedArmor != null) ColorConsole.Write(equippedArmor.Name, ItemFactory.GetRarityColor(equippedArmor.Rarity));
            else Console.Write("Yok");
            Console.WriteLine("".PadRight(width - Console.CursorLeft - 1) + "|");
            Console.WriteLine(sectionBorder);

            // Çanta (Ekipman) Penceresi
            Console.WriteLine("| ÇANTA (EKİPMAN)".PadRight(width - 1) + "|");
            Console.WriteLine(sectionBorder);
            if (player.EquipmentInventory.Count == 0) Console.WriteLine("| (Boş)".PadRight(width - 1) + "|");
            else
            {
                for (int i = 0; i < player.EquipmentInventory.Count; i++)
                {
                    var item = player.EquipmentInventory[i];
                    Console.Write($"| [{i + 1}] ");
                    ColorConsole.Write(item.Name, ItemFactory.GetRarityColor(item.Rarity));
                    Console.WriteLine("".PadRight(width - Console.CursorLeft - 1) + "|");
                }
            }
            Console.WriteLine(sectionBorder);

            Console.WriteLine("| ÇANTA (EŞYALAR)".PadRight(width - 1) + "|");
            Console.WriteLine(sectionBorder);
            if (player.Inventory.Count == 0)
            {
                Console.WriteLine("| (Boş)".PadRight(width - 1) + "|");
            }
            else
            {
                foreach (var item in player.Inventory)
                {
                    string itemLine = $"| {item.Value}x {item.Key}";
                    Console.Write(itemLine);
                    Console.WriteLine("".PadRight(width - Console.CursorLeft - 1) + "|");
                }
            }
            Console.WriteLine(sectionBorder);


            // Seçenekler
            Console.WriteLine("\n-----------------------------------------------------");
            // Tüm seçenekleri tek bir satırda, net bir şekilde göster
            Console.WriteLine("[No] İncele/Kuşan | [S] Silahı İncele | [Z] Zırhı İncele | [C] İksir Kullan | [Ç] Devam Et");
            Console.Write("Seçiminiz: ");
            string choice = Console.ReadLine();

            if (choice.Equals("ç", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }
            else if (choice.Equals("c", StringComparison.OrdinalIgnoreCase))
            {
                if (player.UseHealthPotion()) ColorConsole.WriteLine("Canın yenilendi!", ConsoleColor.Green);
                Thread.Sleep(1500);
            }
            else if (choice.Equals("s", StringComparison.OrdinalIgnoreCase))
            {
                if (player.EquippedWeapon != null) InspectAndEquipItem(player, player.EquippedWeapon);
                else { ColorConsole.WriteLine("Kuşanılmış bir silahın yok.", ConsoleColor.DarkGray); Thread.Sleep(1000); }
            }
            else if (choice.Equals("z", StringComparison.OrdinalIgnoreCase))
            {
                if (player.EquippedArmor != null) InspectAndEquipItem(player, player.EquippedArmor);
                else { ColorConsole.WriteLine("Kuşanılmış bir zırhın yok.", ConsoleColor.DarkGray); Thread.Sleep(1000); }
            }
            else if (int.TryParse(choice, out int itemIndex) && itemIndex > 0 && itemIndex <= player.EquipmentInventory.Count)
            {
                InspectAndEquipItem(player, player.EquipmentInventory[itemIndex - 1]);
            }
            else
            {
                ColorConsole.WriteLine("Geçersiz seçim.", ConsoleColor.Red);
                Thread.Sleep(1000);
            }
        }
    }
    public static void DisplayEquippedGear(PlayerCharacter player)
    {
        Console.WriteLine("\n--- KUŞANILAN EKİPMANLAR ---");

        var equippedWeapon = player.EquippedWeapon;
        Console.Write("Silah: ");
        if (equippedWeapon != null)
            ColorConsole.WriteLine(equippedWeapon.Name, ItemFactory.GetRarityColor(equippedWeapon.Rarity));
        else
            Console.WriteLine("Yok");

        var equippedArmor = player.EquippedArmor;
        Console.Write("Zırh.: ");
        if (equippedArmor != null)
            ColorConsole.WriteLine(equippedArmor.Name, ItemFactory.GetRarityColor(equippedArmor.Rarity));
        else
            Console.WriteLine("Yok");
    }
    public static void InspectAndEquipItem(PlayerCharacter player, Equipment item)
    {
        Console.Clear();
        ColorConsole.WriteLine("--- EŞYA DETAYLARI ---", ConsoleColor.Cyan);

        Console.Write("İsim: ");
        ColorConsole.WriteLine(item.Name, ItemFactory.GetRarityColor(item.Rarity));
        Console.WriteLine($"Açıklama: {item.Description}");
        Console.WriteLine($"Değer: {item.GoldValue} Altın");

        // YENİ: Efsanevi etkiyi göster
        if (item.SpecialEffect != null)
        {
            ColorConsole.Write("Efsanevi Etki: ", ConsoleColor.DarkYellow);
            Console.WriteLine(item.SpecialEffect.Description);
        }

        if (item is Weapon selectedWeapon)
        {
            Console.WriteLine($"Hasar Bonusu: +{selectedWeapon.MinDamageBonus}-{selectedWeapon.MaxDamageBonus}");
            var current = player.EquippedWeapon;
            if (current != null)
                Console.WriteLine($"Mevcut Silah: +{current.MinDamageBonus}-{current.MaxDamageBonus} Hasar");
        }
        else if (item is Armor selectedArmor)
        {
            Console.WriteLine($"Can Bonusu: +{selectedArmor.HealthBonus}");
            Console.WriteLine($"Zırh Bonusu: +%{selectedArmor.ArmorBonus * 100}");
            var current = player.EquippedArmor;
            if (current != null)
                Console.WriteLine($"Mevcut Zırh: +{current.HealthBonus} Can, +%{current.ArmorBonus * 100} Zırh");
        }

        bool isEquipped = item == player.EquippedWeapon || item == player.EquippedArmor;

        if (!isEquipped)
        {
            Console.WriteLine("\n[1] Kuşan");
            Console.WriteLine("[2] Geri Dön");
            string choice = Console.ReadLine();
            if (choice == "1")
            {
                player.EquipmentInventory.Remove(item);
                player.Equip(item);
                ColorConsole.WriteLine("\nEşya kuşanıldı!", ConsoleColor.Green);
                Thread.Sleep(1500);
            }
        }
        else // Eğer eşya zaten kuşanılmışsa, sadece geri dönme seçeneği sun.
        {
            Console.WriteLine("\n(Bu eşyayı zaten kuşanıyorsun)");
            Console.WriteLine("\nGeri dönmek için bir tuşa bas...");
            Console.ReadKey();
        }
    }

    // --- Yardımcı Oyun Döngüsü Metotları ---

    private static void FightRandomMonster(PlayerCharacter player, int floor)
    {
        var monsterGroup = new List<Monster>();
        int monsterCount;

        // --- YENİ AŞAMALI ZORLUK MANTIĞI ---
        if (floor == 1)
        {
            // 1. Kat HER ZAMAN tek bir canavar barındırır.
            monsterCount = 1;
        }
        else if (floor >= 2 && floor <= 4)
        {
            // 2-4. Katlar arası 1 veya 2 canavar olabilir.
            monsterCount = Character.random.Next(1, 3);
        }
        else // 5. Kat ve sonrası (Boss katları hariç)
        {
            // Derinlerde 1, 2 veya 3 canavar olabilir.
            monsterCount = Character.random.Next(1, 4);
        }
        // ------------------------------------

        for (int i = 0; i < monsterCount; i++)
        {
            // ... (metodun geri kalanı, canavar yaratma ve listeye ekleme kısmı, aynı kalacak)
            Monster monster;
            int monsterType = Character.random.Next(0, 7);
            switch (monsterType)
            {
                case 0: monster = new Goblin(level: floor); break;
                case 1: monster = new Ork(level: floor); break;
                case 2: monster = new Iskelet(level: floor); break;
                case 3: monster = new GoblinShaman(level: floor); break;
                case 4: monster = new DireWolf(level: floor); break;
                case 5: monster = new Spider(level: floor); break;
                case 6: monster = new Golem(level: floor); break;
                default: monster = new Goblin(level: floor); break;
            }
            monsterGroup.Add(monster);
        }

        ColorConsole.WriteLine($"\nKarşına {monsterCount} canavardan oluşan bir grup çıktı!", ConsoleColor.DarkRed);
        Thread.Sleep(1500);

        ProcessCombatResult(player, monsterGroup, floor);
    }

    private static void FightBoss(PlayerCharacter player, int floor)
    {
        ColorConsole.WriteLine("\nBu katın koridorları uğursuz bir sessizliğe bürünmüş...", ConsoleColor.DarkMagenta);
        Thread.Sleep(2000);
        Monster boss = new OrkReisi(level: floor);
        var bossGroup = new List<Monster> { boss };

        ColorConsole.WriteLine($"Zindanın derinliklerinden {boss.Name} (Seviye {floor}) kükreyerek üzerine geliyor!", ConsoleColor.Red);
        Thread.Sleep(1500);

        // HATA DÜZELTİLDİ: Parametreler doğru sırada ve doğru sayıda
        ProcessCombatResult(player, bossGroup, floor, true);
    }

    // Program.cs

    private static void ProcessCombatResult(PlayerCharacter player, List<Monster> monsterGroup, int floor, bool isBoss = false)
    {
        bool playerWon = RunCombatLoop(player, monsterGroup);
        if (playerWon)
        {
            Console.WriteLine("\n---------------------------------");
            ColorConsole.WriteLine("Zafer! Tüm düşmanlar yenildi.", ConsoleColor.Green);

            int totalGold = 0;
            int totalXp = 0;

            // Yenilen tüm canavarların ödüllerini topla
            foreach (var monster in monsterGroup)
            {
                totalGold += monster.GoldDrop;
                totalXp += monster.XpReward;
            }

            player.AddGold(totalGold);
            ColorConsole.Write($"{totalGold} altın", ConsoleColor.Yellow);
            Console.WriteLine($" kazandın! (Toplam: {player.Gold})");
            player.GainXP(totalXp);

            Equipment loot = null;
            if (isBoss)
            {
                ColorConsole.WriteLine("Reis'in özel hazinesi ortaya çıkıyor!", ConsoleColor.DarkMagenta);
                Thread.Sleep(1000);

                // Oyuncunun sınıfına göre özel, Epik bir eşya yarat!
                switch (player.ClassType)
                {
                    case CharacterClassType.Warrior:
                        loot = new Armor("Reis'in Kalesi Zırhı", "Yenilmez bir ork reisi tarafından dövülmüş, aşılmaz bir zırh.", 250, 0.25, 50, new List<CharacterClassType> { CharacterClassType.Warrior }, ItemRarity.Epic);
                        break;
                    case CharacterClassType.Mage:
                        loot = new Weapon("Reis'in Rünlü Asası", "Kadim gücü içinde barındırır, büyüleri inanılmaz güçlendirir.", 250, 15, 25, new List<CharacterClassType> { CharacterClassType.Mage }, ItemRarity.Epic);
                        break;
                    case CharacterClassType.Archer:
                        loot = new Weapon("Reis'in Omurgakıran Yayı", "Dev bir canavarın kemiğinden yapılmış, her oku hedefi delip geçen bir yay.", 250, 20, 35, new List<CharacterClassType> { CharacterClassType.Archer }, ItemRarity.Epic);
                        break;
                    case CharacterClassType.Rogue:
                        loot = new Weapon("Reis'in Diş Hançeri", "Zehirle kaplı olduğu söylenir, her vuruşu zayıf noktaları bulur.", 250, 18, 28, new List<CharacterClassType> { CharacterClassType.Rogue }, ItemRarity.Epic);
                        break;
                    default:
                        loot = new Armor("Reis'in Mirası", "Tüm maceracılar için değerli bir hatıra.", 200, 0.15, 30, new List<CharacterClassType> { CharacterClassType.Generic }, ItemRarity.Rare);
                        break;
                }
                // Boss ganimetini çantaya ekle
                player.EquipmentInventory.Add(loot);
                Console.Write($"\nBoss bir ganimet düşürdü: ");
                ColorConsole.Write(loot.Name, ItemFactory.GetRarityColor(loot.Rarity));
                Console.WriteLine("!");
                ColorConsole.WriteLine($"{loot.Name} çantana eklendi.", ConsoleColor.DarkGray);
                Thread.Sleep(1500);
            }
            else
            {
                // Her normal canavar için ayrı ganimet şansını kontrol et
                foreach (var monster in monsterGroup)
                {
                    loot = monster.GetLootDrop(floor);
                    if (loot != null)
                    {
                        Console.Write($"\n{monster.Name} bir ganimet düşürdü: ");
                        ColorConsole.Write(loot.Name, ItemFactory.GetRarityColor(loot.Rarity));
                        Console.WriteLine("!");
                        player.EquipmentInventory.Add(loot);
                        ColorConsole.WriteLine($"{loot.Name} çantana eklendi.", ConsoleColor.DarkGray);
                        Thread.Sleep(1500);
                    }
                }
            }

            Console.WriteLine("\nEnvanterini düzenlemek ve bir sonraki kata hazırlanmak için bir tuşa bas...");
            Console.ReadKey();
        }
    }


    // --- Diğer Yardımcı Metotlar ---

    public static void MeetMerchant(PlayerCharacter player, int floor)
    {
        ColorConsole.WriteLine("\nGizemli bir tüccarla karşılaştın!", ConsoleColor.Cyan);
        Console.WriteLine("'Biraz soluklan ve mallarıma bir göz at,' diyor.");
        Thread.Sleep(1500);

        // Tüccarın o anki rastgele stoğunu ItemFactory kullanarak oluştur
        var stock = new List<Equipment>();
        int itemCount = Character.random.Next(2, 4); // 2 veya 3 rastgele eşya satacak
        for (int i = 0; i < itemCount; i++)
        {
            stock.Add(ItemFactory.CreateRandomEquipment(floor));
        }

        while (true)
        {
            Console.Clear(); // YENİ EKLENDİ: Her döngüde ekranı temizle
            Console.WriteLine($"\n--- TÜCCAR --- (Altının: {player.Gold})");
            Console.WriteLine("[1] Can İksiri - 25 Altın");

            for (int i = 0; i < stock.Count; i++)
            {
                var item = stock[i];
                Console.Write($"[{i + 2}] ");
                ColorConsole.Write(item.Name, ItemFactory.GetRarityColor(item.Rarity));
                Console.WriteLine($" (Satın Al) - {item.GoldValue} Altın");
            }

            int sellChoiceIndex = stock.Count + 2;
            ColorConsole.WriteLine($"[{sellChoiceIndex}] Ekipman Sat", ConsoleColor.Yellow);

            int leaveChoice = stock.Count + 3;
            Console.WriteLine($"[{leaveChoice}] Ayrıl");

            Console.Write("\nSeçiminiz: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                if (player.SpendGold(25)) player.AddItem("Can İksiri");
                else ColorConsole.WriteLine("Yeterli altının yok!", ConsoleColor.Red);
            }
            else if (choice == sellChoiceIndex.ToString()) // SATIŞ SEÇENEĞİ
            {
                HandleSellMenu(player); // Yeni satış menüsü metodunu çağır
            }
            else if (int.TryParse(choice, out int itemIndex) && itemIndex > 1 && itemIndex < sellChoiceIndex)
            {
                var selectedItem = stock[itemIndex - 2];
                if (player.SpendGold(selectedItem.GoldValue))
                {
                    player.EquipmentInventory.Add(selectedItem);
                    ColorConsole.WriteLine($"{selectedItem.Name} çantana eklendi.", ConsoleColor.DarkGray);
                    stock.Remove(selectedItem);
                    ColorConsole.WriteLine("İyi bir seçim!", ConsoleColor.Cyan);
                }
                else ColorConsole.WriteLine("Yeterli altının yok!", ConsoleColor.Red);
            }
            else if (choice == leaveChoice.ToString())
            {
                Console.WriteLine("Tüccarla vedalaşıp yoluna devam ediyorsun.");
                Thread.Sleep(1500);
                return;
            }
            else ColorConsole.WriteLine("Geçersiz seçim.", ConsoleColor.DarkGray);

            Thread.Sleep(1000);
        }
    }
    public static void HandleSellMenu(PlayerCharacter player)
    {
        if (player.EquipmentInventory.Count == 0)
        {
            ColorConsole.WriteLine("\nSatacak hiçbir ekipmanın yok.", ConsoleColor.DarkGray);
            Thread.Sleep(1200);
            return;
        }

        while (true)
        {
            Console.WriteLine("\n--- EKİPMAN SAT --- (Geri dönmek için 'G' yaz)");
            for (int i = 0; i < player.EquipmentInventory.Count; i++)
            {
                var item = player.EquipmentInventory[i];
                int sellValue = item.GoldValue / 2; // Eşyaları değerinin yarısına sat
                Console.Write($"[{i + 1}] ");
                ColorConsole.Write(item.Name, ItemFactory.GetRarityColor(item.Rarity));
                Console.WriteLine($" - {sellValue} Altın kazanırsın.");
            }

            Console.Write("\nHangi eşyayı satmak istersin? ");
            string choice = Console.ReadLine();

            if (choice.Equals("g", StringComparison.OrdinalIgnoreCase))
            {
                return; // Ana tüccar menüsüne geri dön
            }

            if (int.TryParse(choice, out int itemIndex) && itemIndex > 0 && itemIndex <= player.EquipmentInventory.Count)
            {
                var itemToSell = player.EquipmentInventory[itemIndex - 1];
                int sellValue = itemToSell.GoldValue / 2;

                // Onay isteyelim
                Console.Write($"Emin misin? ");
                ColorConsole.Write(itemToSell.Name, ItemFactory.GetRarityColor(itemToSell.Rarity));
                Console.Write($" satılacak. (E/H): ");
                string confirm = Console.ReadLine();

                if (confirm.Equals("e", StringComparison.OrdinalIgnoreCase))
                {
                    player.AddGold(sellValue);
                    player.EquipmentInventory.RemoveAt(itemIndex - 1); // Listeden kaldır
                    ColorConsole.WriteLine($"\n{itemToSell.Name} satıldı. +{sellValue} altın kazandın!", ConsoleColor.Green);
                    Thread.Sleep(1500);
                    // Bir eşya satıldıktan sonra menüden çıkmak daha akıcı bir deneyim sunar.
                    return;
                }
                else
                {
                    ColorConsole.WriteLine("Satış iptal edildi.", ConsoleColor.DarkGray);
                }
            }
            else
            {
                ColorConsole.WriteLine("Geçersiz seçim.", ConsoleColor.Red);
            }
            Thread.Sleep(1000);
        }
    }

    public static void HandleRandomEvent(PlayerCharacter player, int floor)
    {
        Console.WriteLine("\nKoridorun ilerisinde tuhaf bir şey fark ediyorsun...");
        Thread.Sleep(2000); // Merak ve gerilim için bir anlık duraklama

        int eventType = Character.random.Next(0, 4);

        switch (eventType)
        {
            case 0: // Şifa Pınarı
                ColorConsole.WriteLine("Duvarlardan sızan, parıldayan bir su birikintisi buldun. Bir Şifa Pınarı!", ConsoleColor.Cyan);
                Console.WriteLine("Su, yaralarını anında iyileştiriyor.");
                // Heal metodu zaten canı TotalMaxHealth ile sınırladığı için bu güvenli bir kullanım.
                player.Heal(player.TotalMaxHealth);
                break;

            case 1: // Gizli Hazine
                ColorConsole.WriteLine("Döşeme taşlarından birinin gevşek olduğunu fark ettin. Altında gizli bir bölme var!", ConsoleColor.Yellow);
                if (Character.random.NextDouble() < 0.70) // %70 ihtimalle altın
                {
                    int goldFound = Character.random.Next(15 + floor * 10, 41 + floor * 15); // 15 ile 40 arası rastgele altın
                    Console.Write("Bölmede bir kese dolusu altın buldun! ");
                    ColorConsole.WriteLine($"+{goldFound} Altın", ConsoleColor.Yellow);
                    player.AddGold(goldFound);
                }
                else // %30 ihtimalle iksir
                {
                    Console.WriteLine("Bölmede unutulmuş bir Can İksiri buldun!");
                    player.AddItem("Can İksiri");
                }
                break;

            case 2: // Tuzak
                ColorConsole.WriteLine("Dikkatsizce bir tuzağa bastın!", ConsoleColor.Red);
                int trapDamage = 5 + (player.Level * 2); // Seviyeye göre hasarı artan bir tuzak
                Console.WriteLine("Zeminden fırlayan oklar sana isabet ediyor!");
                player.TakeDamage(trapDamage);
                if (!player.IsAlive())
                {
                    Console.WriteLine("Bu son hatandı..."); // Oyuncu tuzakta ölürse diye bir mesaj
                }
                break;

            case 3: // Kadim Anıt
                ColorConsole.WriteLine("Yosunlarla kaplı, üzerinde garip rünler olan kadim bir anıt buldun.", ConsoleColor.DarkMagenta);
                Console.WriteLine("Dokunduğunda, kendini yenilenmiş ve enerji dolu hissediyorsun.");
                // Anıt, oyuncuya hem canını hem de sınıfına özel kaynağını yenileyen güçlü bir bonus verir.
                player.Heal(player.TotalMaxHealth);

                // Oyuncunun sınıfına göre özel kaynağını da dolduralım
                if (player is Mage mage)
                {
                    mage.Mana = 100; // Manayı tamamen doldur
                    ColorConsole.WriteLine("Manan tamamen yenilendi!", ConsoleColor.Cyan);
                }
                else if (player is Warrior warrior)
                {
                    warrior.Rage = 100; // Öfkeyi tamamen doldur
                    ColorConsole.WriteLine("Öfken doruklara ulaştı!", ConsoleColor.Red);
                }
                break;
        }
        Thread.Sleep(2500); // Oyuncunun olayın sonucunu görmesi için bekleme
    }
    public static void HandleStatAllocation(PlayerCharacter player)
    {
        Console.Clear();
        ColorConsole.WriteLine("--- YETENEK PUANI DAĞITIMI ---", ConsoleColor.Yellow);
        Console.WriteLine($"Tebrikler! Harcanacak {player.StatPoints} yetenek puanın var.");
        Thread.Sleep(1500); // Oyuncunun mesajı okuması için kısa bir bekleme

        while (player.StatPoints > 0)
        {
            Console.Clear();
            ColorConsole.WriteLine($"Kalan Puan: {player.StatPoints}", ConsoleColor.Yellow);
            Console.WriteLine("-----------------------------");

            // Oyuncunun mevcut statlarını görmesi karar vermesini kolaylaştırır
            ColorConsole.Write("Mevcut Yetenekler: ", ConsoleColor.Gray);
            Console.WriteLine($"Güç: {player.Strength}, Canlılık: {player.Vitality}, Zeka: {player.Intelligence}");
            Console.WriteLine("\nHangi yeteneği artırmak istersin?");

            // Seçenekleri ve ne işe yaradıklarını açıklayan bir menü
            Console.WriteLine("[1] Güç (Fiziksel hasarı artırır)");
            Console.WriteLine("[2] Canlılık (Maksimum canı artırır)");
            Console.WriteLine("[3] Zeka (Büyü hasarını ve etkilerini artırır)");
            ColorConsole.WriteLine("[4] Daha Sonra Dağıt", ConsoleColor.DarkGray);

            Console.Write("\nSeçiminiz: ");
            string choice = Console.ReadLine();
            Console.WriteLine(); // Boşluk bırak

            switch (choice)
            {
                case "1":
                    player.IncreaseStrength();
                    ColorConsole.WriteLine("Güç 1 arttı!", ConsoleColor.Green);
                    break;
                case "2":
                    player.IncreaseVitality();
                    ColorConsole.WriteLine("Canlılık 1 arttı!", ConsoleColor.Green);
                    break;
                case "3":
                    player.IncreaseIntelligence();
                    ColorConsole.WriteLine("Zeka 1 arttı!", ConsoleColor.Green);
                    break;
                case "4":
                    ColorConsole.WriteLine("Puanlarını daha sonra kullanmak üzere sakladın.", ConsoleColor.DarkGray);
                    Thread.Sleep(1500);
                    return; // Metottan tamamen çık
                default:
                    ColorConsole.WriteLine("Geçersiz seçim. Lütfen 1-4 arası bir sayı gir.", ConsoleColor.Red);
                    break;
            }
            Thread.Sleep(1200); // Oyuncunun sonucu görmesi için kısa bir bekleme
        }

        ColorConsole.WriteLine("\nTüm yetenek puanlarını dağıttın!", ConsoleColor.Green);
        Thread.Sleep(1500);
    }

    public static bool RunCombatLoop(PlayerCharacter player, List<Monster> monsterGroup)
    {
        int turnCounter = 1;
        while (player.IsAlive() && monsterGroup.Any(m => m.IsAlive()))
        {
            ColorConsole.WriteLine($"---------- TUR {turnCounter}: SENİN SIRAN ----------", ConsoleColor.Gray);

            player.ProcessTurnStartEffects();
            if (!player.IsAlive()) break;

            foreach (var monster in new List<Monster>(monsterGroup)) { monster.ProcessTurnStartEffects(); }
            monsterGroup.RemoveAll(m => !m.IsAlive());
            if (!monsterGroup.Any()) break;

            player.OnTurnStart();
            Console.WriteLine();
            player.DisplayStats();
            Console.WriteLine();

            Console.WriteLine("DÜŞMANLAR:", ConsoleColor.Red);
            for (int i = 0; i < monsterGroup.Count; i++)
            {
                var monster = monsterGroup[i];
                Console.WriteLine($"  [{i + 1}] {monster.Name} - {monster.Health}/{monster.MaxHealth} Can");
            }

            player.DisplayTurnOptions();

            string choice = Console.ReadLine();
            player.HandleTurnAction(choice, monsterGroup, ref turnCounter);

            monsterGroup.RemoveAll(m => !m.IsAlive());
            if (!monsterGroup.Any()) break;

            ColorConsole.WriteLine($"\n---------- TUR {turnCounter}: DÜŞMAN SIRASI ----------", ConsoleColor.DarkGray);
            Thread.Sleep(500);
            foreach (var monster in monsterGroup)
            {
                if (player.IsAlive())
                {
                    monster.Attack(player);
                    Thread.Sleep(1000);
                }
            }

            Console.WriteLine();
            turnCounter++;
            Thread.Sleep(2000);
        }

        return player.IsAlive() && !monsterGroup.Any(m => m.IsAlive());
    }
    public static Monster SelectTarget(List<Monster> monsterGroup)
    {
        if (monsterGroup.Count == 1)
        {
            // Eğer sadece 1 düşman varsa, otomatik olarak onu seç.
            return monsterGroup[0];
        }

        while (true)
        {
            Console.Write("\nHangi hedefe? (Geri dönmek için 'G'): ");
            string choice = Console.ReadLine();

            if (choice.Equals("g", StringComparison.OrdinalIgnoreCase))
            {
                return null; // Oyuncu seçimden vazgeçti
            }

            if (int.TryParse(choice, out int targetIndex) && targetIndex > 0 && targetIndex <= monsterGroup.Count)
            {
                // Seçilen hedefi döndür (index'i ayarla)
                return monsterGroup[targetIndex - 1];
            }
            else
            {
                ColorConsole.WriteLine("Geçersiz hedef.", ConsoleColor.Red);
            }
        }
    }

    public static Character CreatePlayerCharacter()
    {
        ColorConsole.WriteLine("Bir sınıf seç:", ConsoleColor.Cyan);
        Console.WriteLine("[1] Savaşçı, [2] Büyücü, [3] Okçu, [4] Hırsız");
        string choice;
        while (true)
        {
            choice = Console.ReadLine();
            if (choice == "1" || choice == "2" || choice == "3" || choice == "4") break;
            ColorConsole.WriteLine("Geçersiz seçim, lütfen 1-4 arası bir sayı giriniz.", ConsoleColor.Red);
        }

        Console.Write("Karakterine bir isim ver: ");
        string name = Console.ReadLine();

        switch (choice)
        {
            case "1":
                ColorConsole.WriteLine("Bir Savaşçı seçtin!", ConsoleColor.Green);
                return new Warrior(name, 120, 15, 25, 1, 0.20, 0.30);
            case "2":
                ColorConsole.WriteLine("Bir Büyücü seçtin!", ConsoleColor.Green);
                return new Mage(name, 80, 10, 18, 1, 0.25, 100);
            case "3":
                ColorConsole.WriteLine("Bir Okçu seçtin!", ConsoleColor.Green);
                return new Archer(name, 90, 18, 28, 1, 0.30);
            case "4":
                ColorConsole.WriteLine("Bir Hırsız seçtin!", ConsoleColor.Green);
                return new Rogue(name, 85, 12, 20, 1, 0.40);
            default: // Bu aslında hiç çalışmayacak ama bir default olması iyidir.
                return new Warrior(name, 120, 15, 25, 1, 0.20, 0.30);
        }
    }
}