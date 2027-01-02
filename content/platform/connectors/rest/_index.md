---
title: "REST Web Service"
linkTitle: "REST Web Service"
typora-root-url: ..\..\..\..\..\static
description: "Connect a Kianda form to another system. Define REST methods, send form values and map a response back to the right fields."
---

A **REST Service** data source lets a Kianda process call another system over HTTP. A form can look up an order, send a laboratory request or change its priority. You can define several **REST Methods** on one connection and call each one separately.

Three settings work together. The **data source** identifies the server. A **method** describes one operation, including the path and the shape of the data. A **Data rule** decides when to call that method and which form fields supply or receive values.

**Try it first.** [Send a practice test to a laboratory](/platform/connectors/rest/laboratory-tests/). Change a value on the form, read the saved value back and see why the next call needs the ID from the first one. The simulation runs in your browser without an account.

## When to use

| Who starts the request? | Where to start |
| --- | --- |
| A person selects **Check stock** on a Kianda form | Use **REST Service** and a **Find items** rule to call the stock service. |
| Another system needs to create or read a Kianda record | Use the [Kianda APIs](/apis/), including [Instances](/apis/instances/) and [Summaries](/apis/summaries/). |
| Another system needs to trigger a prepared action in Kianda | Consider an [on-demand scheduled task](/platform/automation/scheduled-tasks/#run-a-task-on-demand). |
| A form needs rows in an existing database | Check the [database connectors](/platform/connectors/#predefined-data-connectors) and the [materials app](/build-with-sql/). |

For an outbound call, get the provider's test address, supported operations, authentication requirements and sample requests and responses. Decide what to do if a call fails or returns no data. A provider can accept a change before a user closes the form.

## How to get started

1. Open **Administration > Data sources** with **Administrator** or **Manage datasources** access. [Check for an existing connection](/platform/connectors/#viewing-existing-data-sources) by name. Check where its methods are used before editing or removing them.
2. For a new connection, select **Add new > REST Service**. Enter a **Display name** that distinguishes the service and environment. Designers select this name in their rules.
3. In **REST server base URL**, enter the common address, for example `https://api.restful-api.dev`. End it before the leading slash of the method path. Using `/objects/7` as the path gives `https://api.restful-api.dev/objects/7`.
4. Leave **Enable Certificate Authentication** at **No** for the public exercise. If your provider requires a client certificate, choose **Yes** and use the approved [Certificate (.pfx) and Certificate password fields](/images/rest-cert-authentication.jpg). Handle both through your organisation's credential procedures.
5. [Define the methods](#how-to-add-a-new-rest-method). Use **Kianda Cloud Connect** if the service requires a route through your network. Follow the [gateway setup](/platform/connectors/kianda-cloud-connect/) for the machine that can reach it. The public example uses a direct connection.
6. Select **Test connection**, review any error and select **Save**. Open **Security**, review **Connection administrators** and **Connection users**, and [check access](/platform/connectors/connection-security/) with the intended user. Reopen the source to check the saved methods.

[![REST Service details showing the base URL, four methods and the Test connection, Save and Security controls.](/images/rest-lab-source.jpg)](/images/rest-lab-source.jpg)

*All four methods share one server. In this example the process supplies the path to one object when it needs an existing request.*

A successful connection test is a starting point. Run a read with a known result from a test form. Check each write separately against a disposable record. If the connection fails, check the address, network route, certificate requirements and service access before changing a rule.

## REST Methods

The list shows **Name**, **Path** and **HTTP Method**. Use the pencil to inspect a method. The bin beside it removes its definition. A call to an HTTP `DELETE` method can remove data at the provider. Check the target carefully before either action.

| HTTP method | Typical use | Check with the provider |
| --- | --- | --- |
| `GET` | Read one item or a collection | Does the response contain an object, an array or a page of results? |
| `POST` | Create a request or start an operation | Which value identifies the new request? Can a retry create a duplicate? |
| `PUT` | Replace the representation at a known address | Which properties must you send again to preserve them? |
| `PATCH` | Change part of a resource | Does the endpoint support it, and which patch format does it expect? |
| `DELETE` | Remove one resource | How do you identify the target and confirm removal? |

### How to add a new REST Method

1. Select **Add REST Method**. In the **REST Method editor**, enter a **Display Name** such as **Read test**. Choose the **HTTP Method** and enter the **Url Path** relative to the base URL.
2. Under **Request headers**, use **Add header** for any header the provider expects. A method can supply a fixed value or expose an input for the rule. Keep credentials out of examples, screenshots and ordinary form fields.
3. If the method sends a **Request body**, select the correct **Content type**. Check **JSON** or **Form Data** against the provider's requirements. Enter representative fields, including any nested objects. For a read that takes only a path, leave the body empty.
4. Add any **Response headers** you want to capture. Under **Response body**, describe the returned fields the rule needs. Use the spelling, nesting and value types in the provider's response. A sample here makes fields available to map. Running the method supplies their values.
5. Select **OK** to return to the methods list, then **Save** the data source. Use **Close** to leave the editor without confirming an edit. If you change a field name, check the existing mappings in every rule that uses the method.

[![REST Method editor with separate request and response sections and a content type selector.](/images/rest-method-editor.jpg)](/images/rest-method-editor.jpg)

*The two bodies can differ. A create request can send a name and receive a new ID.*

### Example of REST Method use in Kianda

Try a **read-only lookup** before adding write operations. In [RESTful-API.dev](https://restful-api.dev/), choose **Public** and inspect the example for one object. Use the base URL above. Add **Read sample**, choose **GET** and set **Url Path** to `/objects/7`. Leave request inputs empty. Include these two fields in **Response body**.

```json
{
  "id": "7",
  "name": "Apple MacBook Pro 16"
}
```

Save the method and the source. The provider may also return a `data` object. You can omit it from this mapping exercise. Keep the provider's sample read-only.

### Using a REST Method in a Kianda process

1. With process design access, open **Administration > Designer** and create a test process. Add two [Text boxes](/platform/controls/input/textbox/) called **Returned ID** and **Product name**. Clear **Enabled** on both so the user can read the results.
2. Add **Controls > Actions > Button** called **Read sample**. Set **Show in form body** to **No** to put it in the footer. Select the button and choose **Add a rule > Data > Find items**.
3. Under **Select data source**, choose your connection and **Read sample**. Set **Map results to table** to **No**. This method has a fixed path and needs no **Input mapping**. Remove any unused empty input row.
4. Under **Results mapping**, select **Returned ID** on the left and **responseBody > id** on the right. Add **Product name** from **responseBody > name**. Use [On error mapping](/platform/rules/general/mappings/) to show a suitable message in a separate field.
5. Select **OK**, save the design and choose **Run**. Select **Read sample**. Expect `7` and the name for object 7. Compare with the provider's current example. If a picker is missing a value, check the selected method and its saved **Response body**.

When the identifier varies, [calculate the path on the form](/platform/connectors/rest/laboratory-request/#calculate-the-path) and map it to `urlPath`. Keep a request ID separate from the ID returned by a read. Reset old outputs before a new search.

### What's next  ![Idea icon](/images/18.png)

[Build the four laboratory methods](/platform/connectors/rest/laboratory-tests/#set-up-the-connection) or [plan token refresh](/platform/connectors/rest/rest-access-token/) for a protected service. See [Data rules](/platform/rules/data/) for other operations on connected records.
