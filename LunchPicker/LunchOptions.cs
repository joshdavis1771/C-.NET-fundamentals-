namespace LunchPicker;

public static class LunchOptions
{
  public static List<Meal> GetAvailable(List<Meal> meals)
  {
    var available = new List<Meal>();

foreach (Meal meal in meals)
{
    if (meal.Available)
    {
        available.Add(meal);
    }
}

return available;
  }
}