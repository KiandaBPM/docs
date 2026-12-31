// Local exercise for the Kianda custom connector guide.
// .NET 10 SDK: dotnet run --file CitiesExample.cs
// No HTTP listener, external data, service credentials or Kianda connection.
using System;
using System.Linq;
using System.Text.Json;

public static class CitiesExample
{
    public sealed record Result(bool success, string message, object[] items);
    public sealed record City(string cityName, string countryName, string ISOCode);
    public sealed record Country(string countryName, string ISOCode);

    private static readonly City[] Cities =
    {
        new City("Dublin", "Ireland", "IE"),
        new City("Cork", "Ireland", "IE"),
        new City("Lisbon", "Portugal", "PT"),
        new City("Porto", "Portugal", "PT")
    };

    private static Result Fail(string message) =>
        new Result(false, message, Array.Empty<object>());

    // Test
    public static Result Test(string? dataset)
    {
        if (dataset != "cities-demo")
            return Fail("Choose the cities-demo dataset.");
        return new Result(true, "Example dataset ready.", Array.Empty<object>());
    }

    // Metadata
    public static Result Metadata(string? dataset)
    {
        var test = Test(dataset);
        if (!test.success) return test;

        object Field(string name, string text) => new { name, text, type = "string" };
        var country = Field("countryName", "Country Name");
        var code = Field("ISOCode", "ISO Country Code");
        var city = Field("cityName", "City Name");
        var root = new
        {
            name = "CountriesAndCities", text = "Countries and Cities",
            selectable = false,
            nodes = new[]
            {
                new { name = "Countries", text = "Countries",
                      type = "STRUCTURE", nodes = new[] { country, code } },
                new { name = "Cities", text = "Cities",
                      type = "STRUCTURE", nodes = new[] { city, country, code } }
            }
        };
        return new Result(true, "Collections ready.", new object[] { root });
    }

    // Query
    public static Result Query(string? dataset, string? action,
                               string? collection, string? filter, int limit)
    {
        var test = Test(dataset);
        if (!test.success) return test;
        if (action != "select" || limit < 1)
            return Fail("Use select with a positive row limit.");

        if (collection == "Countries")
        {
            if (!string.IsNullOrWhiteSpace(filter))
                return Fail("Countries does not support a filter in this example.");
            var rows = Cities.Select(c => new Country(c.countryName, c.ISOCode))
                             .Distinct().Take(limit).Cast<object>().ToArray();
            return new Result(true, "Countries read.", rows);
        }

        if (collection != "Cities")
            return Fail("Choose Countries or Cities.");
        if (string.IsNullOrWhiteSpace(filter))
            return Fail("Enter a country.");

        var matches = Cities.Where(c => string.Equals(c.countryName, filter.Trim(),
                                                      StringComparison.OrdinalIgnoreCase))
                            .Take(limit).Cast<object>().ToArray();
        return new Result(true, "Cities read.", matches);
    }

    // Local checks
    public static void Main()
    {
        const string dataset = "cities-demo";
        int checks = 0;
        void Check(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
            checks++;
        }
        Result Lookup(string? filter, int limit = 10) =>
            Query(dataset, "select", "Cities", filter, limit);
        Check(Test(dataset).success, "Dataset test");
        Check(!Test("unknown").success, "Invalid dataset");
        var tree = Metadata(dataset);
        Check(tree.success && tree.items.Length == 1, "Metadata");
        Check(!Metadata("unknown").success, "Invalid metadata request");
        var countries = Query(dataset, "select", "Countries", null, 10);
        Check(countries.success && countries.items.Length == 2, "Countries");
        var ireland = Lookup("Ireland");
        Check(ireland.success && ireland.items.Cast<City>().Select(c => c.cityName)
              .SequenceEqual(new[] { "Dublin", "Cork" }), "Ireland result");
        Check(ireland.items.Cast<City>().All(c => c.ISOCode == "IE"), "Codes");
        Check(Lookup(" ireland ").items.Length == 2, "Normalisation");
        Check(Lookup("Portugal").items.Cast<City>().Select(c => c.cityName)
              .SequenceEqual(new[] { "Lisbon", "Porto" }), "Portugal result");
        var empty = Lookup("Spain");
        Check(empty.success && empty.items.Length == 0, "Empty success");
        Check(!Lookup("  ").success, "Blank filter");
        Check(!Lookup(null).success, "Missing filter");
        Check(Lookup("Ireland", 1).items.Length == 1, "Row limit");
        Check(!Lookup("Ireland", 0).success, "Invalid limit");
        Check(!Query(dataset, "select", "Unknown", "Ireland", 1).success, "Collection");
        Check(!Query(dataset, "update", "Cities", "Ireland", 1).success, "Action");
        Check(!Query("unknown", "select", "Cities", "Ireland", 1).success, "Dataset");
        Console.WriteLine(JsonSerializer.Serialize(tree));
        Console.WriteLine(JsonSerializer.Serialize(ireland));
        Console.WriteLine($"{checks} checks passed.");
    }
}
