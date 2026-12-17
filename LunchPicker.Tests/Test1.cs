using LunchPicker;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LunchPicker.Tests;

[TestClass]
public class LunchOptionsTests
{
    [TestMethod]
    public void GetAvailableReturnsOnlyMealsWithIngredients()
    {
        var meals = new List<Meal>
        {
            new Meal { Name = "Tomato soup", Available = true },
            new Meal { Name = "Avocado toast" }
        };

        List<Meal> available = LunchOptions.GetAvailable(meals);

        Assert.AreEqual(1, available.Count);
        Assert.AreEqual("Tomato soup", available[0].Name);
    }

    [TestMethod]
    public void GetAvailableReturnsEmptyListForEmptyInput()
    {
        var meals = new List<Meal>();

        List<Meal> available = LunchOptions.GetAvailable(meals);

        Assert.AreEqual(0, available.Count);
    }

    [TestMethod]
    public void GetAvailableReturnsEmptyListWhenNoMealsAreAvailable()
    {
        var meals = new List<Meal>
        {
            new Meal { Name = "Tomato soup" },
            new Meal { Name = "Avocado toast" }
        };

        List<Meal> available = LunchOptions.GetAvailable(meals);

        Assert.AreEqual(0, available.Count);
    }
}
