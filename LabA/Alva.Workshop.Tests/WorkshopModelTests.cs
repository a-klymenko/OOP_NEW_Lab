using Alva.Workshop;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Alva.Workshop.Tests;

// RED-етап TDD: тести задають вимоги до ще не реалізованої логіки.
// На цій лабораторній очікуються failed через NotImplementedException.
[TestClass]
[DoNotParallelize]
public class WorkshopModelTests
{
    private static Master M() => new("Еліан");
    private static Customer C() => new("Олена", "+380000000000");
    private static Item I(int level, ItemPurpose purpose = ItemPurpose.CustomerRepair)
        => new("Стара скринька", level, "Потребує відновлення", purpose, C());

    [TestMethod]
    public void Workshop_StoresNameAddressAndMaster()
    {
        var master = M();
        var w = new Workshop("Там, де шукають нове життя", master);
        Assert.AreEqual("Майстерня Альва", w.Name);
        Assert.AreEqual("Там, де шукають нове життя", w.Address);
        Assert.AreSame(master, w.Master);
    }

    [TestMethod]
    public void Workshop_RegistersApprentice()
    {
        var master = M();
        var w = new Workshop("За поворотом", master);
        w.AddApprentice(new Apprentice("Міра", master));
        Assert.AreEqual(1, w.Apprentices.Count);
    }

    [TestMethod]
    public void Workshop_RegistersCustomer()
    {
        var w = new Workshop("За поворотом", M());
        w.RegisterCustomer(C());
        Assert.AreEqual(1, w.Customers.Count);
    }

    [TestMethod]
    public void Workshop_ReceivesItemWithOwnerAssociation()
    {
        var w = new Workshop("За поворотом", M());
        var item = I(2);
        w.ReceiveItem(item);
        Assert.AreEqual(1, w.Items.Count);
        Assert.IsNotNull(w.Items[0].SourceCustomer);
    }

    [TestMethod]
    public void Item_LevelAboveFive_Throws()
        => Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => I(6));

    [TestMethod]
    public void Master_RepairsLevelFiveInFiveHours()
        => Assert.AreEqual(TimeSpan.FromHours(5), M().GetRepairDuration(5));

    [TestMethod]
    public void Master_RepairsLevelFourInThreeAndHalfHours()
        => Assert.AreEqual(TimeSpan.FromMinutes(210), M().GetRepairDuration(4));

    [TestMethod]
    public void Apprentice_CannotRepairLevelFive()
        => Assert.IsFalse(new Apprentice("Міра", M()).CanRepair(I(5)));

    [TestMethod]
    public void Apprentice_RepairsLevelFourWithThirtyMinutesOfMentorHelp()
    {
        var apprentice = new Apprentice("Міра", M());
        var item = I(4, ItemPurpose.ConsignmentSale);
        Assert.AreEqual(TimeSpan.FromMinutes(330), apprentice.GetRepairDuration(4));
        Assert.AreEqual(TimeSpan.FromMinutes(30), apprentice.GetMasterAssistanceDuration(item));
    }

    [TestMethod]
    public void Apprentice_CannotRepairCustomerItemAboveLevelThree()
        => Assert.IsFalse(new Apprentice("Міра", M()).CanRepair(I(4, ItemPurpose.CustomerRepair)));

    [TestMethod]
    public void Apprentice_AcceptsHighLevelResaleButFlagsMasterAssessment()
    {
        var apprentice = new Apprentice("Міра", M());
        var item = I(5, ItemPurpose.ConsignmentSale);
        Assert.IsTrue(apprentice.AcceptForResaleAtOwnRisk(item));
        Assert.IsTrue(item.NeedsMasterAssessment);
    }

    [TestMethod]
    public void Master_SortsLongestRepairsFirst()
    {
        var sorted = M().OrderRepairQueue(new[] { I(1), I(5), I(3) });
        CollectionAssert.AreEqual(new[] { 5, 3, 1 }, sorted.Select(x => x.Level).ToArray());
    }

    [TestMethod]
    public void Apprentice_SortsShortestRepairsFirst()
    {
        var sorted = new Apprentice("Міра", M()).OrderRepairQueue(new[] { I(3), I(1), I(2) });
        CollectionAssert.AreEqual(new[] { 1, 2, 3 }, sorted.Select(x => x.Level).ToArray());
    }

    [TestMethod]
    public void Master_LevelFiveDiscussionTakesSixtyMinutes()
        => Assert.AreEqual(TimeSpan.FromMinutes(60), M().GetDiscussionDuration(5));

    [TestMethod]
    public void Workshop_CreatesAndStoresAppointment()
    {
        var w = new Workshop("За поворотом", M());
        var appointment = w.ScheduleDiscussion(C(), I(3), new DateTime(2026, 11, 12, 12, 0, 0));
        Assert.AreSame(appointment, w.Appointments.Single());
    }

    [TestMethod]
    public void Item_FinalPriceIsPurchasePlusRepair()
    {
        var item = I(1, ItemPurpose.WorkshopResale);
        item.PurchasePrice = 100;
        item.RepairCost = 40;
        Assert.AreEqual(140m, item.CalculateFinalPrice());
    }

    [TestMethod]
    public void Workshop_SellingItemChangesItsStatus()
    {
        var w = new Workshop("За поворотом", M());
        var item = I(1, ItemPurpose.WorkshopResale);
        w.ReceiveItem(item);
        Assert.IsTrue(w.SellItem(item, C()));
        Assert.AreEqual(ItemStatus.Sold, item.Status);
    }

    [TestMethod]
    public void Staff_WorkdayAndAssessmentDurationsDiffer()
    {
        var master = M();
        var apprentice = new Apprentice("Міра", master);
        Assert.AreEqual(TimeSpan.FromHours(9), master.WorkdayDuration);
        Assert.AreEqual(TimeSpan.FromMinutes(450), apprentice.WorkdayDuration);
        Assert.AreEqual(TimeSpan.FromMinutes(15), master.AssessmentDuration);
        Assert.AreEqual(TimeSpan.FromHours(1), apprentice.AssessmentDuration);
    }
}
