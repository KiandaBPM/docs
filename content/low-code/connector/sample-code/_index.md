---
title: "Sample code for a microservice"
linkTitle: "Sample code for a microservice"
weight: 9
toc_hide: true
hide_summary: true
typora-root-url: ..\..\..\..\..\static

---

## Sample code

This C# example separates the three jobs of a custom connector. **Test** checks a dataset, **Metadata** describes the available collections and **Query** returns matching rows. Use the local exercise to compare these results with the [objects used by the connector hooks](/low-code/connector/sample-schemas/) before connecting a form.

**Run the example locally.** Download [CitiesExample.cs](/downloads/connector/CitiesExample.cs) to a new folder. It contains the complete example, including the types, data and checks used by the method excerpts below. With the [.NET 10 SDK](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps) installed, open a terminal in that folder and run the following command.

```shell
dotnet run --file CitiesExample.cs
```

Expect a JSON tree, a second JSON object containing **Dublin** and **Cork**, and `17 checks passed.` If a check fails, the program stops at the named check. If the command does not recognise `--file`, check the selected SDK with `dotnet --version`. In a separate console project targeting a recent .NET version, you can also replace the generated `Program.cs` with the file contents and run `dotnet run`.

The local program has no web endpoint and needs no Kianda credentials. It demonstrates the data operations. A deployed connector also needs a host, authorised access, the [request and response models](/low-code/connector/create-microservice/#schemas-required-for-custom-connectors) and the protection required by the service contract. You can skip directly to [Test](#test-sample-code) for the local exercise.

### Encryption and Decryption sample code

**Service integration only.** The following helpers illustrate the message conventions used in the C# connector example. They are separate from the local program. They use `System`, `System.Text` and `System.Security.Cryptography`. Put them inside a service class. Read the connector key from protected server configuration and keep it out of source, client code and logs.

```csharp
private static string GetSecretKey()
{
    var value = Environment.GetEnvironmentVariable("CONNECTOR_SECRET");
    if (string.IsNullOrWhiteSpace(value))
        throw new InvalidOperationException("Connector secret is unavailable.");
    return value;
}

private static string HashWithHMACSHA256(string key, string value)
{
    using var hmac = new HMACSHA256(Convert.FromBase64String(key));
    return Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(value)));
}

private static Aes CreateCipher(string key)
{
    byte[] bytes = Convert.FromBase64String(key);
    if (bytes.Length != 32)
        throw new InvalidOperationException("Expected a 256-bit connector key.");
    var aes = Aes.Create();
    aes.Mode = CipherMode.CBC;
    aes.Padding = PaddingMode.PKCS7;
    aes.Key = bytes;
    return aes;
}

private static string AESEncrypt(string key, string settings, out byte[] iv)
{
    using var aes = CreateCipher(key);
    aes.GenerateIV();
    iv = aes.IV;
    using var encrypt = aes.CreateEncryptor();
    var plain = Encoding.UTF8.GetBytes(settings);
    return Convert.ToBase64String(encrypt.TransformFinalBlock(plain, 0, plain.Length));
}

private static string AESDecrypt(string key, string encoded, byte[] iv)
{
    using var aes = CreateCipher(key);
    aes.IV = iv;
    using var decrypt = aes.CreateDecryptor();
    var bytes = Convert.FromBase64String(encoded);
    return Encoding.UTF8.GetString(decrypt.TransformFinalBlock(bytes, 0, bytes.Length));
}
```

In this example `CONNECTOR_SECRET` is a configuration name chosen by the service author. The connector and service must use the corresponding provisioned key. Generating a different key inside the service would break that agreement.

These functions illustrate encoding, protection of the settings and calculation of a tag. They do not authenticate an incoming HTTP request or define a complete protocol. Use the verification and authorisation steps required for your deployment before processing a request. Confirm the exact signed inputs and settings format with the service owner before using these helpers.

### Test sample code

The local dataset has a single valid name. The **Use example dataset** button in [Settings Code](/low-code/connector/steps-to-create/#settings-code) sets that name. Try `cities-demo` and then `unknown`. The second call should return a failure with an empty list.

```csharp
public static Result Test(string? dataset)
{
    if (dataset != "cities-demo")
        return Fail("Choose the cities-demo dataset.");
    return new Result(true, "Example dataset ready.", Array.Empty<object>());
}
```

In a real connection, replace this check with a permitted provider operation. For example, a provider requiring OAuth may need an authorisation exchange and a check of the resulting access. Building a token request in memory does not demonstrate that the provider accepted it.

### Metadata sample code

The metadata root groups the collections. Under **Cities**, include the country even when only the city name and code will be displayed. The designer needs it for filtering. Reuse the same spelling and data type for each key in metadata and rows.

```csharp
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
```

Compare the first item with the [tree schema](/low-code/connector/sample-schemas/#tree-schema). Check for **Country Name** under **Cities** before trying to configure the filter. If your connector adapter expects extra labels, icons or type information, supply them in the adapter.

### Query sample code

The following read-only example supports `select`, a positive limit and two named collections. It expects the [query hook](/low-code/connector/steps-to-create/#query-hook) to pass one country in `filter` for Cities. The comparison trims outside spaces and ignores case. Countries returns the distinct country and code pairs. An unrecognised collection returns an error.

```csharp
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
```

**Check the boundary cases.** A search for `Ireland` with a limit of one should return only Dublin. With a limit of ten it should return both cities. `Spain` returns zero rows successfully. An empty filter, an unsupported operation or an unknown dataset returns a failure. The simple example reads a small array. A provider implementation also needs to enforce access, page limits and the set of supported query options.

#### Connect the result to the service response

An HTTP handler reads and verifies the request, obtains the permitted settings and calls the appropriate operation. For a query, pass the dataset, `query.action`, `query.info.name`, `query.filter` and `query.rowLimit` after validation. If the requested operation or limit is missing, handle it explicitly.

The following service-side excerpt uses the [C# message models](/low-code/connector/create-microservice/#custom-connector-request), the helpers above and `Newtonsoft.Json.Linq`. It illustrates how a verified request and an operation result can be wrapped. The request ID is the input to the tag in this example. Follow the [security notes](/low-code/connector/create-microservice/#security) for the actual exchange.

```csharp
private static CustomConnectorResponse Wrap(
    CustomConnectorRequest request, CitiesExample.Result outcome, string settingsJson)
{
    var key = GetSecretKey();
    var encoded = AESEncrypt(key, settingsJson, out var iv);
    return new CustomConnectorResponse
    {
        requestId = request.requestId,
        encryptedSettingsPropertyBag = encoded,
        iv = iv,
        signature = HashWithHMACSHA256(key, request.requestId),
        queryResult = new QueryResult
        {
            success = outcome.success,
            message = outcome.message,
            items = outcome.items.Select(item => JObject.FromObject(item)).ToList()
        }
    };
}
```

Import `System.Linq` for `Select` and `ToList`. If an operation fails, set a safe message and initialise the result on the object you actually return. Do not copy raw exception messages or protected settings into the rows. If the request itself cannot be verified or protected, use the service's agreed failure response.

## What's next ![Idea icon](/images/18.png)

[Configure the connector and its named data source](/low-code/connector/steps-to-create/). Compare the local JSON with the real service's operation result. Check the service response first, then the rule mapping and finally the table a user sees.
