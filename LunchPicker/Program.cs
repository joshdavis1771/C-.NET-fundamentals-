using System.Text.Json;
using System.Xml.Serialization;
using LunchPicker;

string path = "meals.json";
List<Meal> meals;
try
{
  meals = MealStorage.Load(path);
}
catch (JsonException)
{
  Console.WriteLine($"Could not read {path}. The file is not valid JSON.");
  return;
}
while (true)
{
  Console.WriteLine();
  Console.WriteLine("1. List meals");
  Console.WriteLine("2. Add a meal");
  Console.WriteLine("3. Change availability");
  Console.WriteLine("4. Pick lunch");
  Console.WriteLine("5. Quit");
  Console.Write("Choose ");

  string? input = Console.ReadLine();
  if (input == null)
  {
    return;
  }

  switch (input.Trim())
  {
    case "1":
      for (int index = 0; index < meals.Count; index++)
      {
        Meal meal = meals[index];
        string status = meal.Available ? "available" : "unavailable";
        Console.WriteLine($"{index + 1}. {meal.Name} ({status})");
      }
      int availableCount = LunchOptions.GetAvailable(meals).Count;
      Console.WriteLine($"{availableCount} of {meals.Count} available");
      break;

    case "2":
      Console.Write("Meal name: ");
      string? nameInput = Console.ReadLine();
      if (nameInput == null)
      {
        return;
      }
      string name = nameInput.Trim();
      if (name == "")
      {
        Console.WriteLine("Meal name cannot be empty.");
        break;
      }
      meals.Add(new Meal { Name = name, Available = true });
      MealStorage.Save(path, meals);
      Console.WriteLine($"Added {name}.");
      break;

    case "3":
      if (meals.Count == 0)
      {
        Console.WriteLine("No meals yet. Add one first.");
        break;
      }
      for (int index = 0; index < meals.Count; index++)
      {
        Meal meal = meals[index];
        string status = meal.Available ? "available" : "unavailable";
        Console.WriteLine($"{index + 1}. {meal.Name} ({status})");
      }
      Console.Write("Meal number: ");
      string? numberInput = Console.ReadLine();
      if (numberInput == null)
      {
        return;
      }
      if (!int.TryParse(numberInput, out int number) || number < 1 || number > meals.Count)
      {
        Console.WriteLine($"Enter a number from 1 to {meals.Count},");
        break;
      }
      Meal chosen = meals[number - 1];
      chosen.Available = !chosen.Available;
      MealStorage.Save(path, meals);
      string newStatus = chosen.Available ? "available" : "unavailable";
      Console.WriteLine($"{chosen.Name} is now {newStatus}.");
      break;

    case "4":
      List<Meal> available = LunchOptions.GetAvailable(meals);
      if (available.Count == 0 )
      {
        Console.WriteLine("No meals available.");
        break;
      }
      int randomIndex = Random.Shared.Next(available.Count);
      Console.WriteLine($"Today's Lunch: {available[randomIndex].Name}");
      break;

    case "5":
      return;
    default:
      Console.WriteLine("Choose a number from 1 to 5.");
      break;
  }
}