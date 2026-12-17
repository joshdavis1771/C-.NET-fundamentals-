using System.Text.Json;

namespace LunchPicker;

public static class MealStorage
{
    public static void Save(string path, List<Meal> meals)
    {
        string json = JsonSerializer.Serialize(meals);
        File.WriteAllText(path, json);
    }

    public static List<Meal> Load(string path)
    {
        string json;
        try
        {
            json = File.ReadAllText(path);
        }
        catch (FileNotFoundException)
        {
            return new List<Meal>();
        }

        List<Meal>? meals = JsonSerializer.Deserialize<List<Meal>>(json);
        if (meals == null)
        {
            throw new JsonException($"{path} does not contain a meal list.");
        }

        return meals;
    }
}