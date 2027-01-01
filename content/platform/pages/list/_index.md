---
title: "List widget"
typora-root-url: ..\..\..\..\static
weight: 1
---

A **List** widget presents records in rows on a dashboard. In a process list, each row represents a process instance. Its columns can combine information Kianda records automatically, such as the ID and modification date, with values people enter on one or more forms. Select a record's ID to open that instance.

Use a List when someone needs to identify a particular record, compare records or act on one of them. A [Tile](/platform/pages/tile/) is useful for a total and a [Chart](/platform/pages/chart/) for a pattern. A [Link](/platform/pages/link/) can start a new instance. Opening an existing row and starting a new instance have different results, even when both open the same form.

## Decide what the list should show

Make three decisions before adding columns.

1. **Source.** Where are the records held? Choose a Kianda process, an available partner process or a connected data source.
2. **Scope.** Which records belong here? An assignment queue, a list of records the reader created and a shared register can all use one process. A [condition](/platform/pages/conditions/) can narrow any of those views further.
3. **Columns and actions.** What will help someone recognise the right row and decide what to do? Include an identifier and the few fields that distinguish similar records. Choose separately whether people can start work, view history, export data or delete records from the list.

You need permission to edit the [page](/platform/pages/), access to the source and suitable records to check the result. Check process or source permissions for the intended audience. Restricting the displayed rows or hiding a button does not revoke access granted elsewhere.

## How to get started

1. Open the dashboard and select **Edit current page** > **List**.
2. Give the widget a **Title** that describes its scope. Choose the [layout, header, audience and device settings](/platform/pages/#how-to-add-widgets-to-a-dashboard-page). A full width of 12 columns gives a table room to display several fields.
3. Select **OK** to open the List configuration. To return to it later, use **Update configuration** (pencil) on the List. The cog opens presentation settings.

## Configure your widget

Choose **Data from** first. The source determines which fields and options appear. Configure the record selection on the left and **List view fields** on the right. When changing a source, recheck every column, condition, sort field and incoming filter connection against the new source.

### Choosing data from a Process

Select **Process** and choose a **Business process**. Under **Show processes**, decide how the signed-in person relates to the records.

| Selection | Use it for |
| --- | --- |
| **Matching condition** | A shared view of accessible records that meet the specified conditions. With no further condition, this adds no user-specific filter. |
| **Matching condition and assigned to current user** | Work currently assigned to the reader. A handover can move a record out of this view. |
| **Matching condition and created by current user** | Records the reader created, including those now assigned to someone else. |
| **Matching condition and modified by current user** | Records whose **Modified by** value identifies the reader. Another person's later edit can change the result. |

![Process source with a Business process, a conditions funnel and the four Show processes choices.](/images/page-guide-list-scope.jpg)

Use the funnel beside the process to add a fixed [condition](/platform/pages/conditions/). For example, a queue limited to a particular stage needs both its assignment scope and the stage condition. Check which field holds that stage in your process.

### Choosing data from a Partner Process

Where **Partner process** is available, choose the configured **Partner**, then the **Business process** and **Show processes** scope. Check which fields the partner has made available. If this source is missing, verify the workspace's partner configuration and your access with an administrator.

![Partner process settings with the partner selector above Business process.](/images/partnerprocess_resized.png)

*The partner selection appears in workspaces that offer this source.*

### Choosing data from a Data source

Choose **Data source** > **Select data source**. Search or expand the source tree to select the required list or collection. Use **Data source filter** to limit the returned rows. Check the [connector](/platform/connectors/) and the returned fields. A row from an external system may have its own identifier and actions. Do not assume it opens a Kianda form.

[Build a SQL materials register](/build-with-sql/materials-page/) to see how to include a hidden key in **List fields**, pass it to a new form from a custom column and use a separate **Link** widget above the List for new items.

### Filter options

A designer sets the initial view. A reader can then narrow it using the tools you enable. Several controls can be active at once.

| Option | Effect |
| --- | --- |
| **Enable sorting** | Lets readers change the order using column headings. Use **Sort By** to pick an initial common or design field, then **Sort Direction** for ascending or descending order. |
| **Enable filtering** | Provides column filters on this List. For a choice that should affect several widgets, connect a [Filter](/platform/pages/filter/) to each one. |
| **Enable search** | Shows the List's search control. A search can narrow an already filtered set of rows. |
| **Enable "Load more" mode** | Offers a button for the next set of rows. Set **Load more button text** if needed. Leave this off for separate pages. |
| **Items per page** | Sets the batch size. The default is 20. A full page can be part of a larger result. |
| **Enable empty list template** | Supplies a message for an empty result. Suggest checking active filters before concluding that no records exist. |

![Sorting, filtering, search, pagination, process actions, history, export, initial sort and the empty list template are separate choices.](/images/page-guide-list-actions.jpg)

*This register shows 20 items per page with search and history enabled. Add, delete and export are off.*

#### Process actions and export

- **Show 'Add process' button?** displays a launcher. Set its text and check the **Add … by default** option for the named process. For a single-process list, the source process is the default choice. Choose **No** if the button should not default to that process. If there are several possible destinations, give each a named Link and check where it leads.
- **Show delete button?** exposes a deletion control for records. **Enable bulk delete** is a separate choice when deletion is enabled. Leave both off unless users need them. Check the underlying deletion permissions.
- **Enable show history?** makes a record's history available from the row. Page version history covers changes to the dashboard design.
- **Enable data export?** offers output formats including CSV, Excel and [OData](/how-to/exporting-odata/). Select the intended format and check the exported fields and scope with a permitted test account before sharing the page.

### List view fields

1. Expand **Common fields** for values such as **ID**, **Created by**, **Modified** and **Status**. Keep the ID when readers need to open a record.
2. Expand **Design fields** and follow the form and panel names to the required fields. Select fields to add them. A decision entered on an approval form and the record's overall status can have different values.
3. Expand **List fields** to check the selected columns. Drag them into reading order. Use the pencil beside a column to edit its settings, or its bin to remove it from this view. Removing a column leaves the stored field intact.

![List fields expanded with ID, Modified and four design fields, drag handles, individual edit controls, Add column and Add action.](/images/page-guide-fields.jpg)

*Adding a column displays a value. To limit the rows returned, use a condition.*

#### Add column

Choose **Add column** for a calculated presentation or a custom layout. Give it a title, enter the template and select **OK**. A Handlebars template receives the current row. For example, `{{row.status}}` displays its status. Use `row.properties` with the exact field name for a selected design field. Keep the required fields in the list even when the template displays them in a different column.

If you use colour to distinguish statuses, include a text label as well. See [List widget template customisation](/low-code/list-widget-template/) for the code editor and worked examples.

#### Add action

Choose **Add action** to place a button on each row. Select the field or rule to trigger in the associated process, then choose a button icon and colour. Select **OK**. Kianda generates the action code and adds the action to the list. You can edit it or reposition it in **List fields**.

![Add List Action with a field or rule to trigger, a button icon and a colour selector.](/images/add-list-action-pic.png)

For instance, a report action can generate a PDF for the selected record. A row action can run a rule with real effects. Check the selected trigger, its permissions and any later rules before testing on a practice record.

### How to move List widgets

In Edit mode, use **Move** or the widget's drag handle to reposition the whole List. To move one column, use the handle inside **List fields**.

### How to delete List widgets

Use **Remove widget** on the List and confirm **Delete widget**. This removes the view. Deleting a record from a row is a separate operation. Check any filters, tiles or charts that targeted this List.

### How to edit List widget settings

Use **Update widget settings** (cog) to change the title, header, colour, layout, container, visibility or device settings. If a normal table shows only the first column, check for a [container named Content](/platform/pages/#how-to-add-layout-containers-to-a-dashboard-page).

### Saving changes

Select **OK** to confirm each open dialog and **Save** on the page toolbar. Use **Close** to cancel a dialog. Check the saved List in View mode.

## Worked example with a supplier list

Use a practice process with two supplier records. One has **Payment terms** of `14 days` and the other `30 days`. You can use any equivalent pair of distinct values. Start with no other filters applied.

1. Add a List called **Supplier directory**. Choose **Process**, the supplier process and **Matching condition**. Keep **ID** and **Modified**, then add **Supplier name**, **Supplier code** and **Payment terms**.
2. Enable filtering. Leave Add and Delete off for this lookup. Confirm the List and save the page. Check that you see both suppliers.
3. Open the filter in the **Payment terms** column heading. Select **14 days** and choose **Apply**.
4. Check the supplier name and code. Use the ID to reopen the existing record. Return to the register, open the same column filter, select **Clear filter** (cross) and choose **Apply**.

![The Payment terms column filter has a value selector, a cross to clear it and an Apply button.](/images/page-guide-column-filter.jpg)

**Expected result.** Only the 14-day supplier matches the selection. Clearing and applying restores both records when no other restriction is active. The values in the forms stay the same.

## If records or columns are missing

- **Someone else sees different rows.** Compare the selected process, the current-user scope and the two accounts' record permissions.
- **Clearing one column leaves a short list.** Check the search text, other column filters, connected Filter widgets and the fixed condition. Check later pages as well.
- **A column is blank on only some rows.** Open a known ID. Check whether that form was completed and whether the chosen field belongs to the correct form. A field added later may be empty in older records.

<a id="whats-next--idea-icon"></a>

### What's next

Use a [Filter widget](/platform/pages/filter/) to put a frequent choice above the list, or [configure a Link](/platform/pages/link/) to give users a separate way to start a new record.
