---
title: "Find items data rule"
linkTitle: "Find items"
typora-root-url: ..\..\..\..\..\static
weight: 2
---

## Introduction

Use **Find items** to read records from a connected source into form fields or a table. Two maintenance tasks can both be called `Inspect pump`. Use the ID from the purchase request to read the intended task before you change it.

## When to use

This is the **read** operation in create, read, update and delete (CRUD). Use ordinary fields for a single task and a table to show several. Attach the rule to a field, form or process according to when the query should run. A process rule runs on load.

For a service operation, check what the operation does before running it. A [SOAP lookup](/platform/connectors/soap/country-lookup/#map-the-request-and-response) can use **Input mapping** to send a parameter such as a country code. The SharePoint example below uses **Data source filter** to select a list item by ID.

For this exercise, use a separate **Find task** [Button](/platform/controls/actions/button/). Start with a [SharePoint connection](/platform/connectors/sharepoint/) that can read **Tasks**. Use **Task ID** from [Create item](/platform/rules/data/create-item/) or the ID of an existing test task. Add **Matched ID**, **Current title** and **Lookup message** as read-only output fields.

## How to get started

1. In **Administration > Designer**, select **Find task**. Add [Set form field](/platform/rules/data/set-form-field/) first. Under **Field value mapping**, select each output field and leave **Value or expression** empty. Clear the outputs whenever **Task ID** changes too. Leave **Task ID** itself intact.
2. On the same button, choose **Add a rule > Data > Find items**. Name the rule `Read task by ID`. Use [Edit conditions](/platform/rules/general/conditions/) to require a populated **Task ID**. Keep the reset unconditional and first.
3. Under **Select data source**, choose **SharePoint > Tasks**. Open **Data source filter** and choose **Add a conditions group**. On the left choose the list column **ID**, select **Equals**, then choose the form field **Task ID** on the right. Confirm with **OK**.

![SharePoint filter showing ID Equals 42 and the control for adding a conditions group.](/images/sp-guide-filter.jpg)

*The screenshot uses a fixed example ID. For a reusable rule select Task ID on the right. Edit conditions decides when the rule runs. Data source filter decides which records it reads.*

### Read one task into fields

Set **Map results to table** to **No**. Under **Results mapping**, select the destination on the left and the returned value on the right. Use **Add mapping** for the second pair.

| Form field | Data source field or text |
| --- | --- |
| Matched ID | ID |
| Current title | Title |

![The Tasks list is selected. Map results to table is set to No and Results mapping is open.](/images/sp-guide-tasks.jpg)

*Keep the requested ID separate from the returned ID so you can compare them.*

1. Set **Max rows** to `1`. A limit of one cannot make a title unique. Keep the ID filter. Leave **Enable offline cache** set to **No** for this online check.
2. Under **On error mapping**, map `Task lookup unavailable` to **Lookup message**. Select **OK** and save the design.
3. Choose **Find task** for your test ID. Check that **Matched ID** equals **Task ID** and **Current title** shows `Inspect pump`. Then try an ID known to be absent in an isolated test. Neither previous value should remain.

A search can finish with no row to map. If old details remain, check the reset rule and rule order. If a known task is missing, verify the site, list, stored ID, filter and read access. Check reported errors separately. Stop before updating or deleting if you cannot verify the result.

### Read several tasks into a table

Use a separate search button and a [Table](/platform/controls/input/table/) with columns for **Matched ID** and **Current title**. Try a read-only query for **Title Equals Inspect pump** on a test list with two tasks of that name.

1. Set **Map results to table** to **Yes**, then **Select a table**. Map **ID** and **Title** to the corresponding table columns.
2. Under **Existing rows behaviour**, choose **Override** for a fresh result set or **Append** to add results to existing rows. Try a second search against a table with a sample row and check the IDs before relying on how repeated results are handled.
3. Set **Max rows** high enough to see both tasks. Choose **Sort By** to order the results. Review **Enable server paging** for larger queries.

![Map results to table is Yes. Select a table, Override, Append and Enable server paging are available.](/images/sp-guide-maptable.jpg)

*This view shows the table options while the single-ID filter is still selected. Change the filter to find both tasks by title. Check for two different IDs in the result.*

### Editing, deleting or duplicating rules

In **Rules**, select the rule name to edit it. Use the slider to disable it, **Duplicate** ![Duplicate rule](/images/duplicate-button.jpg) to copy it or the bin ![Delete rule](/images/bin.png) to remove it from the design. Check the trigger, connection and mappings on a copy before enabling it. Removing a rule leaves earlier changes to the data source in place.

### What’s next ![Idea icon](/images/18.png)

[Update a single task](/platform/rules/data/update-item/) using the verified ID.

See [Data rules](/platform/rules/data/) for related actions and [Mappings](/platform/rules/general/mappings/) for the direction of each field pair.
