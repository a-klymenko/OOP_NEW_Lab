using System.Text;

namespace Alva.Workshop;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        var master = new Master("Еліан");
        var workshop = new Workshop("Там, де шукають нове життя", master);
        var apprentice = new Apprentice("Міра", master);
        workshop.AddApprentice(apprentice);

        // Підписки: три події викликають два різні методи-обробники.
        workshop.ItemReceived += OnItemReceived;
        workshop.RepairCompleted += OnWorkshopEvent;
        workshop.ItemSold += OnWorkshopEvent;
        while (true)
        {
            Console.WriteLine("1 — Прийняти річ від клієнта");
            Console.WriteLine("2 — Переглянути речі");
            Console.WriteLine("3 — Оцінити річ");
            Console.WriteLine("4 — Призначити ремонт");
            Console.WriteLine("5 — Записати на обговорення");
            Console.WriteLine("6 — Продати річ");
            Console.WriteLine("7 — Поліморфізм і черги ремонту");
            Console.WriteLine("8 — Сортування та копіювання (.NET інтерфейси)");
            Console.WriteLine("9 — Демонстрація делегатів (Predicate / Func / Action)");
            Console.WriteLine("0 — Вихід");
            Console.Write("Вибір: ");
            string? choice = Console.ReadLine();
            if (choice == "0") return;
            try
            {
                switch (choice)
                {
                    case "1":
                        Console.Write("Клієнт: "); string customerName = Console.ReadLine() ?? "";
                        Console.Write("Контакт: "); string contact = Console.ReadLine() ?? "";
                        var customer = new Customer(customerName, contact);
                        Console.Write("Назва речі: "); string itemName = Console.ReadLine() ?? "";
                        int level = ReadInt("Рівень (1-5): ");
                        Console.Write("Опис: "); string description = Console.ReadLine() ?? "";
                        Console.Write("Призначення (1-ремонт, 2-продаж): "); string purpose = Console.ReadLine() ?? "";
                        var item = purpose == "2" ? customer.BringForSale(itemName, level, description) : customer.BringForRepair(itemName, level, description);
                        workshop.ReceiveItem(item);
                        Console.WriteLine("Прийнято: " + item);
                        break;
                    case "2": ShowItems(workshop); break;
                    case "3":
                        item = ChooseItem(workshop); if (item is null) break;
                        Console.Write("Оцінювач (1-майстер, 2-підмайстер): ");
                        IAppraiser appraiser = Console.ReadLine() == "2" ? apprentice : master;
                        if (!appraiser.CanAppraise(item)) { Console.WriteLine("Оцінювання недоступне — потрібен майстер."); break; }
                        Console.WriteLine($"Оцінка: {appraiser.Appraise(item)} грн; тривалість {appraiser.AssessmentDuration.TotalMinutes} хв"); break;
                    case "4":
                        item = ChooseItem(workshop); if (item is null) break;
                        Console.Write("Виконавець (1-майстер, 2-підмайстер): ");
                        IRepairer repairer = Console.ReadLine() == "2" ? apprentice : master;
                        Console.WriteLine(workshop.AssignRepair(item, repairer)
                            ? $"Ремонт виконано (модель): {repairer.GetRepairDuration(item.Level).TotalMinutes} хв. Статус: {item.Status}"
                            : "Працівник не може виконати ремонт; зверніться до майстра."); break;
                    case "5":
                        item = ChooseItem(workshop); if (item is null) break;
                        if (item.SourceCustomer is null) { Console.WriteLine("У речі немає клієнта."); break; }
                        var visit = workshop.ScheduleDiscussion(item.SourceCustomer, item, DateTime.Now.AddDays(1));
                        Console.WriteLine($"Прийом: {visit.StartsAt:g}, тривалість {visit.Duration.TotalMinutes} хв"); break;
                    case "6":
                        item = ChooseItem(workshop); if (item is null) break;
                        Console.Write("Ім'я покупця: ");
                        var buyer = new Customer(Console.ReadLine() ?? "", "не вказано");
                        Console.WriteLine(workshop.SellItem(item, buyer) ? "Продано" : "Продаж неможливий"); break;
                    case "7":
                        // Один виклик віртуального методу — дві реалізації через Staff.
                        foreach (Staff staff in new Staff[] { master, apprentice })
                        {
                            Console.WriteLine(staff.DescribeWork());
                            Console.WriteLine("Черга: " + string.Join(", ", staff.OrderRepairQueue(workshop.Items).Select(x => x.Name)));
                        }
                        break;
                    case "8":
                        var ordered = workshop.Items.OrderBy(x => x).ToList();
                        Console.WriteLine("IComparable: " + string.Join(" | ", ordered.Select(x => x.Name)));
                        if (ordered.Count > 0)
                        {
                            var clone = (Item)ordered[0].Clone();
                            Console.WriteLine($"ICloneable: {clone.Name}, копія окремий об'єкт: {!ReferenceEquals(clone, ordered[0])}");
                        }
                        break;
                    case "9":
                        // 1. Predicate<Item>: вибираємо речі для продажу.
                        Predicate<Item> saleFilter = i => i.Purpose != ItemPurpose.CustomerRepair;
                        var forSale = workshop.FindItems(saleFilter);
                        Console.WriteLine("Predicate — для продажу: " + string.Join(", ", forSale.Select(i => i.Name)));

                        // 2. Func<Item, decimal>: обчислюємо сумарну ціну речей.
                        Func<Item, decimal> priceSelector = i => i.CalculateFinalPrice();
                        Console.WriteLine($"Func — загальна вартість: {workshop.CalculateTotal(priceSelector):0.00} грн");

                        // 3. Action<Item>: показуємо речі (можна передати інший метод).
                        Action<Item> printer = i => Console.WriteLine("Action — " + i);
                        workshop.ForEachItem(printer);
                        break;
                    default: Console.WriteLine("Невідомий пункт"); break;
                }
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or FormatException or OverflowException)
            {
                Console.WriteLine("Помилка введення: " + ex.Message);
            }
        }
    }
    // Обробник власного делегата.
    private static void OnItemReceived(object sender, ItemEventArgs e)
        => Console.WriteLine("[ПОДІЯ: приймання] " + e.Message);

    // Один обробник для двох подій EventHandler<ItemEventArgs>.
    private static void OnWorkshopEvent(object? sender, ItemEventArgs e)
        => Console.WriteLine("[ПОДІЯ] " + e.Message);

    private static int ReadInt(string prompt) { Console.Write(prompt); return int.Parse(Console.ReadLine() ?? ""); }
    private static void ShowItems(Workshop w)
    {
        if (w.Items.Count == 0) { Console.WriteLine("Список порожній"); return; }
        for (int i = 0; i < w.Items.Count; i++) Console.WriteLine($"{i + 1}. {w.Items[i]}");
    }
    private static Item? ChooseItem(Workshop w)
    {
        ShowItems(w);
        if (w.Items.Count == 0) return null;
        int index = ReadInt("Номер речі: ") - 1;
        if (index < 0 || index >= w.Items.Count) { Console.WriteLine("Невірний номер"); return null; }
        return w.Items[index];
    }
}
