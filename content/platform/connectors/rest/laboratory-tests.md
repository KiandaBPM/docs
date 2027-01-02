---
title: "Request a laboratory test from a Kianda form"
linkTitle: "1. Set up laboratory tests"
weight: 1
typora-root-url: ..\..\..\..\static
description: "Practise four REST calls in the browser, then configure the Kianda REST Service methods for the packaging film example using RESTful-API.dev."
---

Quality needs a tensile strength test on a proposed **55 µm packaging film**. Production still uses the approved **60 µm film**. Both share the code `MAT-00124`. How can you change the priority of one test without changing the material or ordering a second test?

Give the laboratory the **material code** and **revision number**. When the lab accepts the request, keep the **lab request ID** it returns. Use that ID to read or change the same request. The laboratory can run several tests on a single revision.

## Try it here

This exercise simulates a service in your browser. It sends nothing and uses a short fictional ID. Start with **Request test**. Watch the difference between the priority on the form and the one held by the lab.

{{< rest-laboratory >}}

## Build the example in Kianda

You can complete the first three lessons with a Kianda practice workspace and the public [RESTful-API.dev](https://restful-api.dev/) endpoints. No SQL installation or provider account is needed. The service stores example objects. It does not perform tests or make approval decisions.

1. On this page, define four REST methods on one data source.
2. [Build the form, create a request and read it back](/platform/connectors/rest/laboratory-request/).
3. [Amend the priority and remove your practice request](/platform/connectors/rest/laboratory-amend/).
4. If you have the materials app, [connect a request to one SQL revision](/platform/connectors/rest/laboratory-revision/).

> **Run in Designer calls the real service.** Use only the invented values below. Keep names, files, credentials, internal IDs and real specifications out of the public service. Change or remove only the object returned by your own create operation. The provider sets usage limits. Use the exercise above for repeat practice.

## Set up the connection

Use an **Administrator** or **Manage datasources** account. In **Administration > Data sources**, check whether a suitable training source exists. For a new one, select **Add new > REST Service**. Set **Display name** to `PLM Laboratory REST` and **REST server base URL** to `https://api.restful-api.dev`. Leave certificate authentication and Cloud Connect off. In the provider's documentation select **Public**. The authenticated collections examples use different addresses and credentials.

Choose **Add REST Method** once for each row. Enter `/objects` in **Url Path** for all four. For the last three rules, you will supply the complete path to one object through **Input mapping > urlPath**. Keep the methods separate even though their initial paths are the same.

| Display Name | HTTP Method | Path used when the rule runs | Value to read from the reply |
| --- | --- | --- | --- |
| Request test | POST | `/objects` | `id` |
| Read test | GET | `/objects/{id}` | `id`, `data.materialCode` and `data.priority` |
| Amend test | PUT | `/objects/{id}` | `updatedAt` |
| Delete practice test | DELETE | `/objects/{id}` | `message` |

Here `{id}` stands for the returned ID. Do not enter the braces in the method editor. Leave request and response headers empty for this exercise. Select **JSON** for the bodies. Use **OK** to confirm each method, then **Save** the connection. Check [Security](/platform/connectors/connection-security/) before sharing it with testers.

[![Four methods named Request test, Read test, Amend test and Delete practice test share the path /objects. Each has a different HTTP method.](/images/rest-lab-source.jpg)](/images/rest-lab-source.jpg)

*Check both columns. The path identifies the resource and the HTTP method tells the service what to do.*

## Define the bodies

[Download the five JSON examples and the mapping checklist (ZIP)](/downloads/kianda-rest-laboratory.zip). Open the files as text and copy each example into the indicated box. The files are templates for the method editor. They contain no live IDs and do not install a connector.

### Request test and Amend test

Use this **Request body** for both **POST** and **PUT**. Keep `revision` as a number. The form will supply the values for each call.

```json
{
  "name": "Material laboratory test",
  "data": {
    "materialCode": "MAT-00124",
    "revision": 2,
    "testType": "Tensile strength",
    "status": "Requested",
    "priority": "Normal"
  }
}
```

[![Request test in the REST Method editor. The JSON body contains name and a nested data object with five properties.](/images/rest-lab-method.jpg)](/images/rest-lab-method.jpg)

*Only name sits outside data. Expand data when choosing the other five inputs.*

Set the **Response body** of **Request test** to include the returned identifier. This and the other short replies below contain just the properties the rules use.

```json
{ "id": "sample-id" }
```

Set the **Response body** of **Amend test** to include the update time.

```json
{ "updatedAt": "2026-01-15T10:15:00.000Z" }
```

### Read test

Leave **Request body** empty. Use this **Response body**. This shape lets you select the returned ID and inspect the nested properties separately.

```json
{
  "id": "sample-id",
  "name": "Material laboratory test",
  "data": {
    "materialCode": "MAT-00124",
    "revision": 2,
    "testType": "Tensile strength",
    "status": "Requested",
    "priority": "Normal"
  }
}
```

### Delete practice test

Leave **Request body** empty. Put the acknowledgement in **Response body**.

```json
{ "message": "Example deletion acknowledgement" }
```

## Check the connection before you write

Reopen the saved connection. Compare all four verbs, names and paths to the table. On a test button in Designer, check that selecting **Request test** exposes **requestBody > data > priority** and **responseBody > id** in the appropriate mapping panels. If a property is missing, check the JSON and the selected method. Save the connection and reopen the rule before trying to call it.

[Next, create a request and prove which values the lab stored](/platform/connectors/rest/laboratory-request/).
