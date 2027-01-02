---
title: "SOAP"
weight: 19
typora-root-url: ..\..\..\..\static
description: "Connect a Kianda form to a SOAP service, choose a WSDL operation and check its input, result and error mappings."
---

A **SOAP Service** data source lets a Kianda process call a named operation in another system. For example, a buyer can enter a supplier code and check its status before placing an order. The supplier system owns the status. The form only needs to send the code and display the reply.

SOAP (Simple Object Access Protocol) carries the request and response as XML messages. The provider publishes a **WSDL** (Web Services Description Language) document that describes the operations and the data they exchange. Kianda uses that description to present the available operations and fields in the rule editor.

**Try a lookup.** [Check a supplier’s country](/platform/connectors/soap/country-lookup/) from a two-letter code. The exercise includes a local simulation and a public practice service.

## When to use

- Choose **SOAP Service** when the provider gives you a service address, a WSDL and an operation to call. Confirm what the operation does before running it. Some operations change data.
- If the provider gives you HTTP methods and paths to configure, see [REST Web Service](/platform/connectors/rest/).
- To read rows from a table or list directly, look for the appropriate [data connector](/platform/connectors/#predefined-data-connectors).

Ask the provider for both addresses for the same environment, the authentication method and one safe test input with a known result. Prefer a read-only operation for the first check.

## How to get started

1. Open **Administration > Data sources**. You need **Administrator** or **Manage datasources** access to configure a source. [Search for an existing connection](/platform/connectors/#viewing-existing-data-sources) and open its name to check the details. Before editing a shared source or using its bin icon to delete it, check which processes depend on it.
2. To register a connection, choose **Add new > SOAP Service**. On **SOAP service details**, enter a **Display name** that designers can recognise. Include the environment if you have several connections to the same system.
3. Enter both URLs from the provider or use the [example connection](#example-connection). The **Service Url** receives the operation request. **Service WSDL Url** points to the description used to discover operations. Use the addresses supplied by the provider. Only add `?wsdl` when the provider specifies it.
4. Choose **Authentication mode**. For a service on a private network, check whether you need **Use Kianda Cloud Connect?** and which [Cloud Connect machine](/platform/connectors/kianda-cloud-connect/) can reach the service and its WSDL.
5. The initial status is **incomplete**. Select **Test connection**. Look for **Connection test succeeded** and **Status ready**. Select **Save** and check for **Details saved successfully**.
6. Open **Security**. Review who can edit the source under **Connection administrators** and who can query it under **Connection users**. Follow [Setting security for data sources](/platform/connectors/#setting-security-for-data-sources) and [check access](/platform/connectors/connection-security/) with the intended user role. Select **Close** to return to the list.

### Example connection

To follow the [country lookup exercise](/platform/connectors/soap/country-lookup/#build-the-form), use the public [Testing APIs countries service](https://testingapis.com/docs/soap/countries-service/). Follow the [registration steps](#how-to-get-started) with these settings. Use only the example codes. Keep internal data and credentials out of public test services.

| Setting | Practice value |
| --- | --- |
| Display name | `PLM Country Lookup` |
| Service Url | `https://api.testingapis.com/api/soap/countries` |
| Service WSDL Url | `https://api.testingapis.com/api/soap/countries?wsdl` |
| Authentication mode | **Anonymous** |
| Use Kianda Cloud Connect? | Leave unchecked |

[![SOAP service details with two different addresses, Anonymous selected, Cloud Connect off and Status ready.](/images/soap-ready.jpg)](/images/soap-ready.jpg)

*Select the screenshot to enlarge it. Only the WSDL address in this example ends in `?wsdl`.*

### Authentication mode

| Option | When to select it |
| --- | --- |
| **Anonymous** | The service accepts a request without a user name or password. This is the initial selection on a new connection. |
| **Basic authentication** | The provider requires HTTP Basic authentication. Enter the approved **User** and **Password** and use HTTPS. |
| **Windows authentication** | The provider uses Windows authentication. Enter **User** in the format the provider requires and the corresponding **Password**. |

![Windows authentication selected with the User and Password fields empty.](/images/windows-authentication.jpg)

For an authenticated connection, the service account determines what the remote service permits. Kianda connection security determines who can use that connection. Review both before letting others run the process.

## Call an operation from a form

A ready connection is the first check. The next check is whether the rule can call the intended operation and put its answer in the right field.

1. In [Designer](/platform/designer/), open a test process. For a read-only lookup, select a separate button and choose **Add a rule > Data > Find items**.
2. Choose **Select data source**, select the connection, expand **Operations** and select the operation. Check **selected item** and confirm with **OK**.
3. For a single result, leave **Map results to table** at **No**. In **Input mapping**, pair the form value on the left with the request parameter on the right. In **Results mapping**, pick the destination on the left and the returned value on the right. Expand any parent object to reach the individual value.
4. Under **On error mapping**, add a row for a separate message field. Clear the previous result and message before each request. [See the three mappings together](/platform/connectors/soap/country-lookup/#map-the-request-and-response).
5. Save the design and select **Run**. Check a known input, an unsuccessful lookup and a corrected input in the same form. Check which values remain after each call.

## Troubleshooting

| What you see | What to check |
| --- | --- |
| The connection test fails | Check both addresses, authentication and the network route. Verify that the WSDL address returns the service description. A sign-in page at that address can prevent discovery. |
| The expected operation is missing | Check the selected connection and expand **Operations**. Compare the names with the provider’s WSDL for this environment. |
| A request runs but the result is blank | Check the input against a known example. Expand the response object and select the field that contains the value. Check the error field separately. |
| An error appears | A SOAP **Fault** is an error reply from the service. Network and authentication failures can also prevent a result. A generic message alone does not establish the cause. Check the provider’s diagnostics before retrying an operation that might change data. |
| A previous answer remains visible | Clear both outputs on input change and before the call. Check the [order of the button rules](/platform/connectors/soap/country-lookup/#clear-the-old-answer). |

### What's next  ![Idea icon](/images/18.png)

[Build and test the country lookup](/platform/connectors/soap/country-lookup/) or [use Find items with a list](/platform/rules/data/find-items/) to compare an operation parameter with a list filter.
