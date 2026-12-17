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
    case "5":
      return;
    default:
      Console.WriteLine("Choose a number from 1 to 5.");
      break;
  }
}