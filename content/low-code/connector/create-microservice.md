---
title: "Microservice Creation"
linkTitle: "Creating a microservice"
weight: 2
toc_hide: true
hide_summary: true
typora-root-url: ..\..\..\..\static
---

## What is a Microservice

A **microservice** is the part of a custom Kianda connector that runs on a server. It takes a request from Kianda, talks to the external system and returns a response in a form Kianda can use. The connector editor defines what administrators and designers see. The service is responsible for connecting to the provider and enforcing the operations and data access it permits.

For example, the service behind a directory can expose **Cities** and **Countries** without requiring each form designer to learn the directory API. If an [existing connector](/platform/connectors/) already supplies the objects and actions you need, configure a data source first.

## Prerequisites

- Agree on the permitted operations, the data each user may access and the field names and types a designer can select. Start with read-only test data.
- Have the service owner confirm the request and response contract for your connector version, its authentication requirements and how protected settings are exchanged. Arrange managed storage for the connector secret.
- Confirm [access to Developer and Data sources](/platform/users-groups/) and permission to deploy a test service. For local practice, use the [downloadable C# example](/low-code/connector/sample-code/) without a Kianda connection.
- Use a language and host that support the required HTTP and JSON handling. The example uses C#. Azure Functions is one possible host. Visual Studio or another editor with the appropriate SDK is sufficient.

### Microservice Requirements

The three operations have distinct responsibilities. Keeping their responses separate makes it easier to find the first broken step.

| Operation | Input to check | Successful outcome |
| --- | --- | --- |
| [Test](#test) | Connection settings and access | The intended connection can perform a permitted check |
| [Metadata](#metadata) | Which collections and fields the connection can expose | A tree of selectable objects and fields |
| [Query](#query) | Selected object, action, filter and limits | The matching rows, including an empty list for a successful search with no matches |

Implement the [security requirements](#security) around each operation. In particular, keep the protected settings and the public result rows separate.

## Microservice Development

Start with ordinary functions that produce a result for a known input. Then add the hosting layer that reads the HTTP request, enforces the connector contract and returns the response. This lets you check the names, types and empty cases before deploying an endpoint.

For Azure Functions, use a supported [isolated worker project](https://learn.microsoft.com/en-us/azure/azure-functions/dotnet-isolated-process-guide) and create an HTTP handler for each operation. The message models below use Newtonsoft.Json for `JObject` and `JArray`. The [local exercise](/low-code/connector/sample-code/) uses standard .NET JSON serialization so it can run on its own.

For each handler, read the [request](#custom-connector-request), perform the checks required by your deployed contract, read the protected settings and dispatch only permitted operations. Build the [result](#response-queryresult), apply the required response protection and return the [response](#custom-connector-response). Handle malformed input, denied access and provider failures explicitly. Give the user a short message and keep sensitive details out of diagnostics.

### Test

**Test connection** asks whether the service can use a particular connection. A reachable HTTP endpoint alone is insufficient. Verify the required settings and perform the smallest authorised check against the intended provider. If the provider requires an authorisation flow, complete it using the provider's supported integration. Protect any updated settings before returning them.

In the local exercise, the dataset must equal `cities-demo`. Try an unknown dataset and expect failure. This tests routing to a fixture only. For a live integration also check an account with no access and a temporarily unavailable provider. See [Test sample code](/low-code/connector/sample-code/#test-sample-code).

### Metadata

When a designer selects a data source, the metadata describes what can be selected. A root groups collections. Each collection exposes field names, readable labels and types. A label such as **City Name** helps the designer. Its key, `cityName`, is what the returned row and mapping use.

The example exposes **Countries** and **Cities**. Include `countryName` under Cities because the form filters that collection by country. Return `ISOCode` as a string on both collections. A field in the result alone may be unavailable to a designer who uses the tree to build a condition.

Compare the [tree example](/low-code/connector/sample-schemas/#tree-schema) with [Metadata sample code](/low-code/connector/sample-code/#metadata-sample-code). Check the tree under the intended user's permissions before testing a query.

### Query

1. Read the selected object and requested action. Reject an unknown object or an unsupported operation before calling the provider.
2. Resolve and validate the filter. Apply the user's permitted scope on the service. Translate supported filters, sorts, projections and page limits to the provider's API.
3. Return only permitted rows. Match the names and types exposed by Metadata. Handle pagination explicitly for a larger source.
4. Distinguish an empty successful result from a failed request. A failed operation needs an error result with a useful message.

**Worked example.** Read `Cities` with `filter` set to `Ireland`. Expect Dublin and Cork. Send `Spain` and expect a successful empty array for this dataset. Send an empty filter and expect the example service to reject the search. These are choices made by our sample service. Define the appropriate blank-filter behaviour for your own data. See [Query sample code](/low-code/connector/sample-code/#query-sample-code).

## Security

Treat connector credentials, user authorisation and access to provider data as separate requirements. Use authenticated HTTPS in deployment. Keep secrets in [protected application settings](https://learn.microsoft.com/en-us/azure/app-service/app-service-key-vault-references) and exclude settings, tokens and request bodies from shared logs and examples.

### AES256

AES is symmetric encryption. In the C# connector example, a 256-bit key protects the settings payload. The encoded encrypted settings and their initialisation vector travel together. The receiving service needs the corresponding key and the same encoding and encryption conventions to read them.

Use the protocol the Kianda integration expects. Check compatibility with an approved test pair before deployment. An encryption step by itself does not establish who sent a request.

### HMAC

[HMAC-SHA256](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.hmacsha256) is a keyed message authentication code. It lets a party with the shared key check the authenticity and integrity of the specific bytes used to compute the tag. It provides no confidentiality.

The [C# example](/low-code/connector/sample-code/#encryption-and-decryption-sample-code) illustrates a response tag computed over the request ID. That example alone establishes no full-message verification procedure. Confirm the required inputs, encodings and checks on both sides with the service owner. Use the supported integration to verify incoming requests and protect outgoing replies. Keep real credentials out of sample runs.

### Schemas required for Custom Connectors

These are the C# message models used by the connector example. They explain the shape of the exchange. They do not specify which properties are mandatory for every version or action. The service's objects differ from the [JavaScript objects passed to hooks](/low-code/connector/sample-schemas/).

The declarations use `System.Collections.Generic` and `Newtonsoft.Json.Linq`. Preserve property names and casing when translating them to a different language.

#### Custom Connector Request

The request carries context, a request identifier, the action and the protected settings. Only read the query when the operation supplies one. A submitted user or subscription identifier alone is insufficient to authorise access.

```csharp
public class CustomConnectorRequest
{
    public string subscriptionId { get; set; }
    public string userId { get; set; }
    public string requestId { get; set; }
    public string action { get; set; }
    public string encryptedSettingsPropertyBag { get; set; }
    public byte[] iv { get; set; }
    public Query query { get; set; }
}
```

##### Request Query Object

The example uses `info` to identify the collection and `filter` for the country. The connector's [query hook](/low-code/connector/steps-to-create/#query-hook) translates a nested condition into the simpler filter the service expects. The service still needs to enforce its own limits.

```csharp
public class Query
{
    public string id { get; set; }
    public string action { get; set; }
    public JObject info { get; set; }
    public string orderBy { get; set; }
    public bool orderAscending { get; set; }
    public string paging { get; set; }
    public int rowLimit { get; set; }
    public List<string> fields { get; set; }
    public Dictionary<string, object> mappings { get; set; }
    public string filter { get; set; }
    public string filterBy { get; set; }
    public string filterMode { get; set; }
    public string signature { get; set; }
}
```

#### Custom Connector Response

Associate the response with the request according to the agreed service contract. Put the operation's status and returned data in `queryResult`. Keep protected connection settings outside the business rows.

```csharp
public class CustomConnectorResponse
{
    public string requestId { get; set; }
    public string signature { get; set; }
    public string encryptedSettingsPropertyBag { get; set; }
    public byte[] iv { get; set; }
    public QueryResult queryResult { get; set; }
}
```

##### Response QueryResult

Use `success` to distinguish a completed operation from an error. For this example, `items` contains the metadata roots or matching rows. Initialise both the result and its list before assigning fields, including on an error path. The example declares `resultCount` as a string. Check the agreed representation before converting it.

```csharp
public class QueryResult
{
    public bool success { get; set; }
    public string message { get; set; }
    public JObject data { set; get; }
    public List<JObject> items { get; set; }
    public string resultCount { get; set; }
    public string signature { get; set; }
}
```

### Retrieving URLs for Custom Connector settings

Copy each deployed handler's address from your hosting environment into its corresponding [Connector Settings field](/low-code/connector/steps-to-create/#connector-settings-tab). For example, an app might expose paths ending in `/api/connectorTest`, `/api/connectorMetadata` and `/api/connectorQuery`. Use the actual routes for your deployment.

An address printed by a local development server may only work on that machine. Verify reachability from the environment making the calls. If the endpoint requires protected credentials, use your approved configuration mechanism. Keep credential-bearing URLs out of documentation and screenshots.

## What's next ![Idea icon](/images/18.png)

[Register the connector](/low-code/connector/steps-to-create/), configure a named test connection, inspect the tree and compare the rows with a known filter. A connection test, a correct tree and a correct query are three separate checks.
