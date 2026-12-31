---
title: "Steps to create a custom connector"
linkTitle: "Steps to create a custom connector"
weight: 2
toc_hide: true
hide_summary: true
typora-root-url: ..\..\..\..\static
---

Use **Developer** to define a connector that several data sources can use. Use **Data sources** to name and test a connection. A designer can then use that connection in a process. These are separate changes with different effects.

**Worked example — Countries and Cities.** We will expose a read-only list of cities. Entering `Ireland` on a form should give two rows, **Dublin** and **Cork**. The steps show where each part belongs and how to find the cause if one of the checks fails.

## Before you begin

- Check whether a [standard connector](/platform/connectors/) meets the need. To register a custom one you need Administrator or Developer access to **Developer**. For the connection, use an account with **Administrator** or **Manage data sources** access. Confirm you can also edit a test process.
- Arrange a [microservice](/low-code/connector/create-microservice/) with separate **Test**, **Metadata** and **Query** addresses reachable by the intended Kianda environment. Have the service owner ready to store the connector credentials.
- Review the [example data](/low-code/connector/sample-schemas/) and decide how to handle a missing country, no matches and an unavailable service. Use fictional test data and a dedicated result table. Do not send live requests from a practice form.

## Register a new connector

1. Open **Administration** > **Developer** > **Connectors**. Select **New connector**.

![The Connectors page in Developer with the New connector button on the right.](/images/connector-developer-start.jpg)

2. In **Create connector**, enter `Countries and Cities` for **Title**. Check the generated **Connector unique ID**. Supply an **Icon URL** if needed.

![Connector details with Countries and Cities in the required Title field.](/images/connector-title-example.jpg)

3. In **Connector credentials**, use **Download TXT** or **Copy key** to store the secret in your organisation's approved secret store before closing the dialog. Arrange for the microservice to read it from protected configuration. Keep it out of the browser code, screenshots, logs and source repository.
4. Complete registration using the dialog's prompts. Return to the connector list and check the title before opening the definition. If it is missing, verify registration before creating another copy.

The connector ID identifies the definition. A named data source created later has its own identity. An external system may also require a separate client ID or user authorisation.

### Connector Settings tab

Check the title and icon, then match the service owner's addresses to their jobs. Do not interchange the endpoints just because the same function app hosts them.

| Setting | What the service should do | How to check it |
| --- | --- | --- |
| Test URL | Verify the configured connection | **Test connection** reports a meaningful result |
| Metadata URL | Describe collections and fields | The designer sees **Countries** and **Cities** |
| Query URL | Execute the requested read | The country filter changes the returned rows |

Use **Update** to save changes to the definition and **Close** to return to the list. Reopen the definition and check the settings before using it. See [how to choose the service addresses](/low-code/connector/create-microservice/#retrieving-urls-for-custom-connector-settings).

### Settings UI tab

This Handlebars template controls the settings that an administrator sees when configuring **one data source**. Kianda provides the surrounding data source screen and its test and save actions. Define the inputs your service needs. For the local example, use a single dataset name.

```handlebars
<div class="form-group">
  <label>
    Dataset
    {{input type="text" value=datasource.settings.dataset class="form-control"}}
  </label>
  <button type="button" class="btn btn-default" {{action "useExample"}}>
    Use example dataset
  </button>
</div>
```

The input and the action below both use `datasource.settings.dataset`. A saved value of `cities-demo` selects the example data. The label **Dataset** can change without changing the property the service reads. A setting name is part of the agreement between UI and service.

### Settings Code

Settings Code supplies the JavaScript for the settings screen. Add the action to the existing `actions` object in your generated template, preserving any other actions. The following object shows the relevant part.

```javascript
{
  actions: {
    useExample() {
      this.set("datasource.settings.dataset", "cities-demo");
    }
  }
}
```

Select **Use example dataset** on the data source screen and check for `cities-demo` in **Dataset**. This changes the input. The administrator still needs to test and save the connection.

For a service that requires authorisation, the equivalent action might start a supported sign-in flow. The provider and the service must complete that flow before a connection test can report success. Keep access tokens and secret handling in the supported service integration. A button label or a local flag cannot establish authorisation.

### Query Code

The hooks adapt the interaction with the microservice. Keep the function names and parameter order supplied by the editor. Start with the generated behaviour, record one small result, then change one hook at a time.

| Hook | What it receives or transforms |
| --- | --- |
| `metaData` | The tree presented to the designer |
| `query` | The outgoing request for an object such as Cities |
| `querySuccess` | The successful result before the consuming rule finishes |

#### Metadata hook

For this exercise the service already supplies the [tree](/low-code/connector/sample-schemas/#tree-schema). Return it unchanged. The example is a method inside the generated object.

```javascript
metaData(tree, datasource) {
  return tree;
}
```

A hook can change display labels or icons. Keep field names stable. In the example, **Cities** must expose `countryName` for filtering and `cityName` and `ISOCode` for mapping. If you see the collection but cannot select Country Name, compare its child nodes with the actual response keys.

#### Query Hook

The following example supports **one equality condition** on Country Name for Cities. It deliberately rejects a missing, blank or more complex filter so that a mistake cannot request the entire city list. Other collections pass through for the service to validate. Retain the generated object around the method.

```javascript
query(datasource, query, rule, process) {
  if (!query || !query.info) {
    throw new Error("Select a collection.");
  }
  if (query.info.name !== "Cities") {
    return query;
  }

  const groups = query.conditions;
  const terms = Array.isArray(groups) && groups.length === 1 &&
    groups[0] && groups[0].conditions;
  const term = Array.isArray(terms) && terms.length === 1 && terms[0];
  if (!term || term.operator !== "eq" || !term.arg1 ||
      term.arg1.name !== "countryName") {
    throw new Error("Use one Country Name equality condition.");
  }

  const country = term.arg2 && term.arg2.value;
  if (typeof country !== "string" || !country.trim()) {
    throw new Error("Enter a country.");
  }
  query.filter = country.trim();
  return query;
}
```

Compare your [query object](/low-code/connector/sample-schemas/#query-schema) before using this code. It assumes the right operand already has a resolved string value and the collection uses `info.name`. A field title or an unresolved field reference is insufficient. Support any additional operators, groups and access restrictions in the service before enabling them. A client-side filter alone cannot restrict access.

#### QuerySuccess hook

Use the generated `querySuccess` hook unchanged for this flat result. Confirm that its result object has `success` and an `items` array containing the two expected objects. For a nested provider response, translate it to the [result shape](/low-code/connector/sample-schemas/#result-schema) before mapping.

When customising the hook, identify the result parameter in the template generated for your connector. Preserve the order of the parameters and the template's mapping behaviour. Check whether it already uses `mapSuccess` before adding a call. Duplicating the mapping can produce repeated rows. Check a fresh table with exactly two known results.

## Create and test the data source

1. Open **Administration** > **Data sources** and choose **Add new**. In **Register a new datasource**, choose the registered connector. If it is missing, check the connector definition and your access.
2. Name the connection `Practice cities`. Select **Use example dataset**. Check for `cities-demo`.
3. Run **Test connection** against the approved test service. Resolve any error, then save the data source. Reopen it and check the stored dataset. Review [who can use the connection](/platform/connectors/#setting-security-for-data-sources).

![Data sources toolbar showing Add new, which creates a named connection.](/images/connector-datasource-start.jpg)

## Show the matching cities on a form

1. In a test process, add a text field named **Country**, a button named **Find cities** and a [Table](/platform/controls/input/table/) with two text columns, **City** and **Code**. Save the design before configuring references.
2. On **Find cities**, add [Find items](/platform/rules/data/find-items/). Choose **Practice cities** and **Cities**. Filter **Country Name** using **Equals** and the **Country** field. A separate [execution condition](/platform/rules/general/conditions/) can require a populated Country before the rule runs.
3. Set **Map results to table** to **Yes**, select the table and choose **Override** for this dedicated result table. Map **City** on the left to **City Name** on the right, and **Code** to **ISO Country Code**. Set **Max rows** to at least two.
4. Save the test design. Choose **Run** and try the inputs below. Clear previous result rows when starting a new search and check the empty case explicitly. Keep user-entered rows in a separate table.

![One equality condition for Ireland becomes a filter. The service returns Dublin and Cork, and their cityName values populate separate City cells.](/images/connector-guide-results.svg)

| Input | Service result | Check on the form |
| --- | --- | --- |
| `Ireland` | Two items | Dublin and Cork, each with IE |
| `Portugal` | Two different items | Lisbon and Porto, each with PT. No Irish rows left. |
| `Spain` | Success with an empty list | No previous city shown as a new match |
| Blank | Skip the search or reject the missing filter | No unrestricted query |
| Failed service call | Failure | Show an error separately from “no matches” |

If the response has two rows and the table is empty, compare the [output mapping](/platform/rules/general/mappings/), property names and the successful result hook. If a previous answer remains after no match, check the reset step and rule order. Confirm that a second user can see only the data they are entitled to read.
