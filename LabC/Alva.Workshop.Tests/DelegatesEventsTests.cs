using Alva.Workshop;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Alva.Workshop.Tests;

[TestClass]
public class DelegatesEventsTests
{
    private static Workshop NewWorkshop() => new("За поворотом", new Master("Еліан"));
    private static Item NewItem(int level = 2, ItemPurpose purpose = ItemPurpose.WorkshopResale)
        => new("Годинник", level, "Старий механізм", purpose)
        { PurchasePrice = 100m, RepairCost = 25m };

    [TestMethod]
    public void ReceivedEvent_FiresOnceAndSuppliesItem()
    {
        var shop = NewWorkshop(); var item = NewItem();
        int calls = 0; Item? received = null;
        shop.ItemReceived += (_, e) => { calls++; received = e.Item; };
        shop.ReceiveItem(item);
        Assert.AreEqual(1, calls);
        Assert.AreSame(item, received);
    }

    [TestMethod]
    public void ReceivedEvent_DoesNotFireForDuplicateItem()
    {
        var shop = NewWorkshop(); var item = NewItem();
        int calls = 0;
        shop.ItemReceived += (_, _) => calls++;
        shop.ReceiveItem(item); shop.ReceiveItem(item);
        Assert.AreEqual(1, calls);
    }

    [TestMethod]
    public void ReceivedEvent_UnsubscribeStopsNotifications()
    {
        var shop = NewWorkshop(); int calls = 0;
        ItemReceivedHandler handler = (_, _) => calls++;
        shop.ItemReceived += handler;
        shop.ReceiveItem(NewItem());
        shop.ItemReceived -= handler;
        shop.ReceiveItem(new Item("Лампа", 1, "", ItemPurpose.WorkshopResale));
        Assert.AreEqual(1, calls);
    }

    [TestMethod]
    public void RepairEvent_FiresOnSuccessfulRepair()
    {
        var shop = NewWorkshop(); var item = NewItem(); shop.ReceiveItem(item);
        Item? actual = null;
        shop.RepairCompleted += (_, e) => actual = e.Item;
        Assert.IsTrue(shop.AssignRepair(item, shop.Master));
        Assert.AreSame(item, actual);
    }

    [TestMethod]
    public void RepairEvent_DoesNotFireWhenApprenticeCannotRepair()
    {
        var shop = NewWorkshop();
        var item = NewItem(5, ItemPurpose.CustomerRepair); shop.ReceiveItem(item);
        int calls = 0;
        shop.RepairCompleted += (_, _) => calls++;
        Assert.IsFalse(shop.AssignRepair(item, new Apprentice("Міра", shop.Master)));
        Assert.AreEqual(0, calls);
    }

    [TestMethod]
    public void SoldEvent_FiresOnSuccessfulSale()
    {
        var shop = NewWorkshop(); var item = NewItem(); shop.ReceiveItem(item);
        int calls = 0;
        shop.ItemSold += (_, e) => { Assert.AreSame(item, e.Item); calls++; };
        Assert.IsTrue(shop.SellItem(item, new Customer("Олена", "контакт")));
        Assert.AreEqual(1, calls);
    }

    [TestMethod]
    public void SoldEvent_DoesNotFireOnRejectedSale()
    {
        var shop = NewWorkshop();
        var item = NewItem(2, ItemPurpose.CustomerRepair); shop.ReceiveItem(item);
        int calls = 0; shop.ItemSold += (_, _) => calls++;
        Assert.IsFalse(shop.SellItem(item, new Customer("Олена", "контакт")));
        Assert.AreEqual(0, calls);
    }

    [TestMethod]
    public void Predicate_FindsOnlyMatchingItems()
    {
        var shop = NewWorkshop();
        shop.ReceiveItem(NewItem(2, ItemPurpose.WorkshopResale));
        shop.ReceiveItem(new Item("Книга", 3, "", ItemPurpose.CustomerRepair));
        Predicate<Item> predicate = item => item.Purpose == ItemPurpose.WorkshopResale;
        var selected = shop.FindItems(predicate);
        Assert.AreEqual(1, selected.Count);
        Assert.AreEqual("Годинник", selected[0].Name);
    }

    [TestMethod]
    public void Func_CalculatesTotalValue()
    {
        var shop = NewWorkshop(); shop.ReceiveItem(NewItem());
        shop.ReceiveItem(new Item("Лампа", 1, "", ItemPurpose.WorkshopResale)
        { PurchasePrice = 30m, RepairCost = 10m });
        Func<Item, decimal> selector = item => item.CalculateFinalPrice();
        Assert.AreEqual(165m, shop.CalculateTotal(selector));
    }

    [TestMethod]
    public void Action_VisitsEveryItem()
    {
        var shop = NewWorkshop(); shop.ReceiveItem(NewItem());
        shop.ReceiveItem(new Item("Лампа", 1, "", ItemPurpose.WorkshopResale));
        var names = new List<string>();
        Action<Item> action = item => names.Add(item.Name);
        shop.ForEachItem(action);
        CollectionAssert.AreEqual(new[] { "Годинник", "Лампа" }, names);
    }

    [TestMethod]
    public void DelegateMethods_RejectNullDelegate()
    {
        var shop = NewWorkshop();
        Assert.ThrowsExactly<ArgumentNullException>(() => shop.FindItems(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => shop.CalculateTotal(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => shop.ForEachItem(null!));
    }

    [TestMethod]
    public void NoSubscribers_DoesNotThrow()
    {
        var shop = NewWorkshop(); var item = NewItem();
        shop.ReceiveItem(item);
        Assert.IsTrue(shop.AssignRepair(item, shop.Master));
        Assert.IsTrue(shop.SellItem(item, new Customer("Олена", "контакт")));
    }
}
