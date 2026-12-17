# .NET Fundamentals with C#

Learn C# by building a random lunch picker that runs in your terminal. You'll create and run a .NET project, write C# code, test it with MSTest, and save lunch ideas to a JSON file.

The course takes its structure from Dev Academy Aotearoa's Foundations curriculum. You can start here with no programming experience. [Dev Academy Foundations curriculum](https://student-handbook.devacademy.life/foundations/curriculum/)

## Set up

C# is the language you'll write. The .NET SDK includes the compiler, libraries, and command-line tools you'll use to build and run it.

Install the **.NET 10 SDK**. On an Apple Silicon Mac, choose the macOS Arm64 installer. Open a new terminal in the `daily-dare` repository and check that `dotnet --list-sdks` shows a `10.0.x` SDK. [Download the .NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)

```bash
cd dotnet-fundamentals
dotnet --list-sdks
dotnet new console --framework net10.0 --output LunchPicker
dotnet run --project LunchPicker
```

You should see `Hello, World!`. Keep running commands from `dotnet-fundamentals`. Edit the files inside `LunchPicker` with your text editor. `Program.cs` is where your program starts, and `LunchPicker.csproj` tells .NET how to build it. [dotnet new reference](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-new)

### How to work through a sprint

1. Predict what the primer will print, then type it out and run it.
2. Write down the challenge in plain English. Implement one step, run it, and check the result.
3. If you're stuck for about 20 minutes, read the first error and record what you expected and what happened. Ask for a hint with the smallest example you can share.
4. Tick off the sprint when you can demonstrate the checks and explain your code. Try the stretch for extra practice.

### Progress checklist

- [x] Sprint 1. Make an interactive greeting. [Run C#](#sprint-1-run-c)
- [x] Sprint 2. Sort lunch ideas by prep time. [Make decisions](#sprint-2-make-decisions)
- [x] Sprint 3. Model meals and list what's available. [Work with classes and lists](#sprint-3-work-with-classes-and-lists)
- [x] Sprint 4. Test how the app filters meals. [Write and test methods](#sprint-4-write-and-test-methods)
- [x] Sprint 5. Keep your lunch ideas after restarting. [Save and load JSON](#sprint-5-save-and-load-json)
- [x] Sprint 6. Put the pieces together. [Build the lunch picker](#sprint-6-build-the-lunch-picker)

## Sprint 1. Run C#

**Primer.** A `string` holds text. `Console.ReadLine()` reads a line from the terminal and can return `null` if the input ends. The `??` operator supplies a fallback if that happens. A string beginning with `$` inserts values between braces.

Replace `LunchPicker/Program.cs` with this code and run `dotnet run --project LunchPicker`.

```csharp
Console.Write("What's your name? ");
string name = (Console.ReadLine() ?? "").Trim();
Console.WriteLine($"Kia ora, {name}!");
```

**Challenge.** Ask what the user likes to eat for lunch and print the greeting and meal in one line. Save and run it again. Use `git status --short -- LunchPicker/Program.cs` to see how Git reports your practice file.

**Check.** Enter `Mia` and `Tomato soup`. The final line should be `Kia ora, Mia! Tomato soup is on your lunch list.`

**Stretch.** Use `friend` when the user enters a blank name. **Reflect.** What does `Trim()` do, and when is the fallback from `??` used?

## Sprint 2. Make decisions

**Primer.** An `int` holds a whole number. `int.TryParse` returns `true` if the input can be read as an `int`. The `out` argument gives you the parsed number. Braces group the code that runs in each branch.

Replace `LunchPicker/Program.cs` with this example. Run it twice with different inputs.

```csharp
Console.Write("How many minutes does lunch take to make? ");
if (int.TryParse(Console.ReadLine(), out int minutes))
{
    Console.WriteLine($"You entered {minutes} minutes.");
}
else
{
    Console.WriteLine("Enter a whole number.");
}
```

**Challenge.** Label a meal `Quick lunch` if it takes up to 15 minutes, `Standard lunch` if it takes 16 to 30 minutes, or `Slow lunch` if it takes longer. Treat zero as a ready-to-eat meal. Reject negative minutes.

| Input | Expected final line             |
| ----- | ------------------------------- |
| `0`   | `Quick lunch`                   |
| `15`  | `Quick lunch`                   |
| `16`  | `Standard lunch`                |
| `30`  | `Standard lunch`                |
| `31`  | `Slow lunch`                    |
| `-3`  | `Minutes must be zero or more.` |
| `ten` | `Enter a whole number.`         |

**Stretch.** Use a `while` loop to ask again after invalid input. Exit when `Console.ReadLine()` returns `null`. **Reflect.** Which inputs test exactly where one category changes to another?

## Sprint 3. Work with classes and lists

**Primer.** A class describes a kind of object. Each `Meal` object has a `Name` and an `Available` property. A `bool` holds `true` or `false`. A `List<Meal>` keeps meal objects in order and lets you add more.

Create `LunchPicker/Meal.cs`.

```csharp
namespace LunchPicker;

public class Meal
{
    public string Name { get; set; } = "";
    public bool Available { get; set; }
}
```

Replace `LunchPicker/Program.cs` with this example. The `using` line brings in the namespace that contains `Meal`.

```csharp
using LunchPicker;

var meals = new List<Meal>
{
    new Meal { Name = "Tomato soup", Available = true },
    new Meal { Name = "Avocado toast" }
};

for (int index = 0; index < meals.Count; index++)
{
    Meal meal = meals[index];
    Console.WriteLine($"{index + 1}. {meal.Name}");
}
```

**Challenge.** Label each meal `available` or `unavailable` based on whether you have the ingredients. Increment a counter when `meal.Available` is true. Print the available count and the total after the loop.

**Check.** The sample prints two numbered meals and ends with `1 of 2 available`. An empty list ends with `0 of 0 available`. Keep your display loop for Sprint 6.

**Stretch.** Add a view that displays only available meals and keeps their original numbers. **Reflect.** Why does the second item display as number 2 when its list index is 1?

## Sprint 4. Write and test methods

**Primer.** A method gives a piece of behaviour a name. `GetAvailable` takes a list and returns a new list containing only available meals. `static` lets you call it on the class directly, as in `LunchOptions.GetAvailable(meals)`.

Create `LunchPicker/LunchOptions.cs` with a starter method that you can improve after writing your first test.

```csharp
namespace LunchPicker;

public static class LunchOptions
{
    public static List<Meal> GetAvailable(List<Meal> meals)
    {
        return new List<Meal>();
    }
}
```

From `dotnet-fundamentals`, create an MSTest project and give it a reference to the console project. The test template downloads its dependencies from NuGet on the first run. [MSTest tutorial](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-csharp-with-mstest)

```bash
dotnet new mstest --framework net10.0 --output LunchPicker.Tests
dotnet reference add LunchPicker/LunchPicker.csproj --project LunchPicker.Tests/LunchPicker.Tests.csproj
```

In `LunchPicker.Tests`, replace the contents of `Test1.cs`, or whichever generated file contains the sample `[TestMethod]`. The attributes in brackets tell MSTest which class and method contain a test.

```csharp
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
}
```

Run `dotnet test LunchPicker.Tests`. The first run should report one failed test because the method returns an empty list.

**Challenge.** Loop through the meals in `GetAvailable` and add each available meal to your result list. Use the result's `Count` to print the summary in `Program.cs`. Add a test for an empty input list and another for a list with meals that are all unavailable.

**Check.** `dotnet test LunchPicker.Tests` reports three passing tests. Running the app still shows `1 of 2 available` for the sample list.

**Stretch.** Add a test that checks whether the filter keeps available meals in their original order. **Reflect.** How does deliberately seeing a test fail help you trust it?

## Sprint 5. Save and load JSON

**Primer.** JSON is a text format for structured data. `JsonSerializer.Serialize` converts objects to JSON text. `JsonSerializer.Deserialize<List<Meal>>` reads it back into a typed list. [System.Text.Json guide](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/how-to)

Keep the example from Sprint 3 handy. Try this short experiment in `LunchPicker/Program.cs`.

```csharp
using System.Text.Json;
using LunchPicker;

var meals = new List<Meal> { new Meal { Name = "Kūmara soup", Available = true } };
string path = "sample-meals.json";
string json = JsonSerializer.Serialize(meals);
File.WriteAllText(path, json);

List<Meal>? loaded = JsonSerializer.Deserialize<List<Meal>>(File.ReadAllText(path));
if (loaded != null && loaded.Count > 0)
{
    Console.WriteLine(loaded[0].Name);
}
```

Run `dotnet run --project LunchPicker`. It writes `sample-meals.json` to the working directory and prints `Kūmara soup`. The `?` in `List<Meal>?` means the result may be null, and the `if` checks that there is a list with at least one item.

**Challenge.** Create a `MealStorage` class in `LunchPicker/MealStorage.cs` with two static methods, `Save(string path, List<Meal> meals)` and `Load(string path)`. Have `Load` return a `List<Meal>`. Catch `FileNotFoundException` when reading and return an empty list. Let `JsonException` reach the caller if the text is invalid. Treat a deserialized `null` as invalid too by throwing a `JsonException`.

**Check.** Call your methods from `Program.cs` with scratch filenames. Loading a missing file gives an empty list. After saving and reloading two meals, check both names and both `Available` values. A scratch file containing only `{` should throw `JsonException`.

**Stretch.** Test save and load with a temporary directory. **Reflect.** Why return an empty list for a missing file, but stop and report an error for broken JSON?

## Sprint 6. Build the lunch picker

**Primer.** Load the list on startup, then use a `while` loop and a `switch` to handle the menu. To pick a random meal, ask `GetAvailable` for the choices. If that list has items, use `Random.Shared.Next(available.Count)` as its index. The upper bound is excluded, so the index is always in range.

**Challenge.** Replace the experiment in `LunchPicker/Program.cs` with the menu below. Store your data in `meals.json` and save after a successful add or availability change. If loading throws `JsonException`, report the filename and exit before the menu runs. If terminal input ends, exit the app.

| Choice | Behaviour                                                                                                                                                                     |
| ------ | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `1`    | List numbered meals, their availability, and how many are available.                                                                                                          |
| `2`    | Ask for a meal name. Trim it, reject a blank name, and save the meal as available.                                                                                            |
| `3`    | Show the list and ask for a number. Use `TryParse` and accept only numbers from 1 through `meals.Count`. Subtract 1 to get the index, flip the meal's availability, and save. |
| `4`    | Pick an available meal at random and print its name. If there are none, show `No meals available.`                                                                            |
| `5`    | Quit.                                                                                                                                                                         |

**Check your work**

1. Run `dotnet run --project LunchPicker` with no `meals.json`. Choose `4` and see `No meals available.`
2. Add `Tomato soup` and `Avocado toast`. Try adding a name made of spaces. The list should show two meals.
3. Toggle meal `2` so it's unavailable. Try `0`, `-1`, `3`, and `banana`. The list should still show `1 of 2 available`.
4. Pick lunch several times. Every pick should be `Tomato soup` because it is the only available meal. Quit and reopen the app. Both meals and their availability should survive the restart.
5. In a scratch working directory, create an invalid `meals.json` containing only `{`. Run the app with `--project` pointing to the full path of `LunchPicker.csproj`. Confirm it names the file, exits, and leaves the scratch file untouched.
6. From `dotnet-fundamentals`, run `dotnet test LunchPicker.Tests` and confirm that your tests pass.

**Stretch.** Store each meal's prep time and add a command that picks an available lunch within a time limit. Reuse what you learned in Sprint 2. **Reflect.** Show how a meal moves from a terminal prompt to the JSON file and how the picker decides whether it can be chosen.
