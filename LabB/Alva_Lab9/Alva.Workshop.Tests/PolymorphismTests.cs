using Alva.Workshop;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Alva.Workshop.Tests;

[TestClass]
public class PolymorphismTests
{
    [TestMethod]
    public void Staff_AbstractClass_HasTwoImplementations()
    {
        Assert.IsTrue(typeof(Staff).IsAbstract);
        var master = new Master("Еліан");
        Staff[] staff = { master, new Apprentice("Міра", master) };
        Assert.AreEqual(2, staff.Length);
        Assert.IsTrue(staff.All(x => x is IRepairer && x is IAppraiser));
    }
    [TestMethod]
    public void Polymorphism_VirtualDescription_Differs()
    {
        var master = new Master("Еліан");
        Staff a = master;
        Staff b = new Apprentice("Міра", master);
        StringAssert.Contains(a.DescribeWork(), "Майстер");
        StringAssert.Contains(b.DescribeWork(), "Підмайстер");
    }
    [TestMethod]
    public void Polymorphism_InterfaceRepair_DifferentPermission()
    {
        var master = new Master("Еліан");
        var item = new Item("Годинник", 5, "", ItemPurpose.CustomerRepair);
        IRepairer[] repairers = { master, new Apprentice("Міра", master) };
        Assert.IsTrue(repairers[0].CanRepair(item));
        Assert.IsFalse(repairers[1].CanRepair(item));
    }
    [TestMethod]
    public void Polymorphism_InterfaceAppraisal_DifferentTime()
    {
        var master = new Master("Еліан");
        IAppraiser[] staff = { master, new Apprentice("Міра", master) };
        Assert.AreEqual(15, staff[0].AssessmentDuration.TotalMinutes);
        Assert.AreEqual(60, staff[1].AssessmentDuration.TotalMinutes);
    }
    [TestMethod]
    public void Comparable_SortsByLevelThenName()
    {
        var items = new[] {
            new Item("Z", 3, "", ItemPurpose.WorkshopResale),
            new Item("B", 1, "", ItemPurpose.WorkshopResale),
            new Item("A", 3, "", ItemPurpose.WorkshopResale) };
        Array.Sort(items);
        CollectionAssert.AreEqual(new[] { "B", "A", "Z" }, items.Select(x => x.Name).ToArray());
    }
    [TestMethod]
    public void Clone_CreatesDistinctItemWithSameState()
    {
        var item = new Item("Скринька", 2, "стара", ItemPurpose.WorkshopResale);
        var copy = (Item)item.Clone();
        Assert.AreNotSame(item, copy);
        Assert.AreEqual(item.Name, copy.Name);
        copy.Name = "Копія";
        Assert.AreEqual("Скринька", item.Name);
    }
    [TestMethod]
    public void Workshop_ImplementsEnumerable()
    {
        var w = new Workshop("За поворотом", new Master("Еліан"));
        w.ReceiveItem(new Item("Лампа", 1, "", ItemPurpose.WorkshopResale));
        Assert.AreEqual(1, w.Count());
        Assert.AreEqual("Лампа", w.First().Name);
    }
    [TestMethod]
    public void Workshop_InterfaceDynamicDispatchWorks()
    {
        var master = new Master("Еліан");
        var w = new Workshop("За поворотом", master);
        var item = new Item("Часи", 2, "", ItemPurpose.WorkshopResale);
        w.ReceiveItem(item);
        IRepairer repairer = new Apprentice("Міра", master);
        Assert.IsTrue(w.AssignRepair(item, repairer));
        Assert.AreEqual(ItemStatus.ForSale, item.Status);
    }
}
