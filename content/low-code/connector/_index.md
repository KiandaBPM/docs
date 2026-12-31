---
title: "Custom Connector Development"
linkTitle: "Connector development"
description: Learn about custom connectors, what they are and why they are used
weight: 13

typora-root-url: ..\..\..\..\static
---

## What are Custom Connectors?

A **connector** tells Kianda how to work with a kind of external system. A **data source** is a named connection made with that connector. A process designer selects a data source, chooses what to read or change and maps the results to the form.

Start with [the available data connectors](/platform/connectors/). If the service already works with a supported connector, such as SharePoint, SQL Server or [REST Web Service](/platform/connectors/rest/), configure a data source and test it first. Build a custom connector when several designs need a service-specific configuration screen, a menu of unfamiliar objects or a translation between Kianda queries and the service.

## What are Custom Connectors used for?

A custom connector combines three parts.

- A **microservice** talks to the external system. It checks the connection, describes the available data and answers requests.
- **Developer** holds the connector definition. Handlebars and JavaScript provide the settings interface. Query Code can adapt the metadata, the outgoing query or a successful result.
- **Connector credentials** associate the implementation with its service. Keep the secret in protected service configuration. A user's authorisation to read external data is a separate concern.

![The microservice handles requests. Developer defines the connector. Administration holds a named data source. Designer selects and maps the data.](/images/connector-guide-parts.svg)

**Worked example — list the cities in a country.** A designer wants to select **Cities**, filter by **Country Name** and fill a table. The service expects a single country string, while the designer configures a condition that refers to a form field. The connector can translate that condition into a filter and expose consistent names for the returned columns.

## Custom Connector VS Datasource

One connector can support more than one named connection. Keep the location of each change clear.

| What changes | Where to make the change | What to retest |
| --- | --- | --- |
| The service adds a new field | Microservice metadata and returned rows, then any connector transformation | Existing mappings and the newly available field |
| Connection settings need an extra input | **Settings UI** and any required **Settings Code**, plus the service that reads it | Existing connections with no value for the new setting |
| A team needs a different authorised connection | **Administration** > **Data sources** | Connection test, access and allowed results for that team |
| One form should display City Name | The rule or control in **Designer** | Destination fields, empty results and repeated searches |

A connector update can affect every connection that uses it. A change to a table mapping belongs to the design using that table.

## How to get started

Use a test workspace, an account with permission to manage the relevant resources, and a service owner who can configure a test endpoint. For the local example, you can start without a workspace or any credentials.

1. **Agree on the data.** Compare the [sample schemas](/low-code/connector/sample-schemas/) with the [local C# example](/low-code/connector/sample-code/). The **Cities** collection exposes `cityName`, `countryName` and `ISOCode`. Ask for `Ireland` and check for **Dublin** and **Cork**.
2. **Implement and register.** Prepare [Test, Metadata and Query](/low-code/connector/create-microservice/). [Register the connector](/low-code/connector/steps-to-create/#register-a-new-connector) in Developer, supply the service with its credentials and configure the three addresses. Coordinate these steps before the first live test.
3. **Make a connection.** In **Data sources**, create a named data source, configure its settings and run **Test connection**. Check its access settings with an intended user.
4. **Use it in a process.** Follow the [table exercise](/low-code/connector/steps-to-create/#show-the-matching-cities-on-a-form) to read several rows. For a single choice, use a [List control](/platform/controls/input/list/) and choose its display and value fields separately.

If **Test connection** succeeds but **Cities** is absent, investigate **Metadata**. If the columns are available but the wrong rows arrive, check **Query** and its filter. If two rows arrive but only one appears, inspect the table mapping and row limit.

## What's next ![Idea icon](/images/18.png)

For an existing service, start with [Steps to create a custom connector](/low-code/connector/steps-to-create/). For a new service, start with [Microservice Creation](/low-code/connector/create-microservice/) and compare the example request and response with the contract used by your workspace.
