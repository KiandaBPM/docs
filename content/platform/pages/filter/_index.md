---
title: "Filter widget"
typora-root-url: ..\..\..\..\static
weight: 6
---

<!-- toc_hide: true
hide_summary: true -->

## Introduction

A **Filter** widget lets a person choose which records to see on a dashboard. A **connection** tells Kianda which other widget should respond and how to compare its records with the selected value. One filter can affect a list, several summaries or just one of them.

A filter has two sides. The **input** supplies a value, such as a date, an item from a list or a property of the current user. Each **target** uses a condition to decide which records match that value. Placing two widgets next to each other on a page does not connect them.

Use a [List column filter](/platform/pages/list/#filter-options) for an occasional search in one table. Use a Filter widget for a choice people make often or one that should update several widgets together. Use a [fixed condition](/platform/pages/conditions/) when the same restriction should always apply. Control access to records through the underlying process or source permissions.

![A filter sends one value to two connected widgets. An independent total keeps its own scope.](/images/page-guide-connections.svg)

*Illustration. The designer chooses each target. A total can stay constant while a list and chart change together.*

## How to get started

You need permission to edit the [page](/platform/pages/), a target widget with data and a field whose values you understand. Check the target in View mode first. Record how many rows or which total you expect before and after a selection.

1. Add and configure the target widget first. Give it a distinct title so you can recognise it in the connection list.
2. Select **Edit current page** > **Filter**. Enter a title that describes the choice. Set the width, header, audience and device visibility. If you hide the header, make the purpose clear through a nearby label or placeholder.
3. Select **OK** to open **Filter settings**. Choose the input that matches the information you need.

| Filter type | Suitable input |
| --- | --- |
| [Dropdown list or Radio list](#choose-a-manual-list-or-data-source) | A known set of values. Use a dropdown for many choices or radio buttons to show a few choices together. |
| [Date range](#how-to-create-a-date-range-filter) | A start and end for the same date or time field. |
| [Free text](#how-to-create-a-free-text-filter) | Words or part of a reference that the reader types. |
| [Current user](#how-to-create-a-current-user-filter) | A property of the signed-in user's profile. |

<a id="how-to-create-a-manualdatasource-filter"></a>

### Choose a manual list or data source

Choose **Dropdown list** or **Radio list** and decide where the options come from.

- **Manual entries** suits a short, stable set. Enter each choice on its own line. For an equality test use the value stored on the record, including any units.
- **Data source** suits a changing set. Select the [data source](/platform/connectors/) and the list or collection it should read. Use **Edit conditions** to limit the choices it offers. The **Display field** is the label people see. The **Value field** supplies the value sent to the connected widget.

![Data source options include a source selector, Edit conditions, Display field and Value field.](/images/filter-widget-datasource2.png)

For example, readers might choose a site by name while a record stores its site code. Show the name and return the code. Compare the returned code with the record's code field. A condition on the source limits the available choices. A condition on the connection filters the results.

For a dropdown, **Filter mode** controls whether typing matches the beginning of a choice (**Starts With**) or text within it (**Contains**). Choose a **Control placeholder** to prompt the reader. The connection has its own comparison operator.

Under **Default value**, use **Manual** to specify an initial choice or leave it empty for no initial selection. Where available, **First Item** selects the first option. Use it only when the order of the choices is meaningful. A radio list has no built-in **All** option. Adding a line called `All` makes it another value in an equality comparison.

### How to create a Date range filter

1. Choose **Date range**. Under **Date format**, choose **Date** for calendar input or **Date and time** when the user needs to enter times.
2. Add a connection. Choose a date field on the target, such as **Modified date**. Use the date the reader cares about. A modification can occur long after creation.
3. For an inclusive pair of comparisons, use the same field on both rows. Set **Greater or equal** to **Filter value 1**, then **And**, then **Less or equal** to **Filter value 2**.

![Two conditions compare Modified date with Filter value 1 and Filter value 2, joined by And.](/images/between-date-range.jpg)

Kianda converts the range using the reader's time zone. Test records on both boundaries and just outside them. If time matters, include a record later on the final day and check it with the chosen date format.

<a id="how-to-create-free-text-filter"></a>

### How to create a free text filter

Choose **Free text**. Enter a **Default value** if the initial search should already be applied. Use a placeholder for a hint that leaves the input empty. Add a connection and compare the target field with **Filter value**. Choose **Contains** for part of a name, **Starts with** for a prefix or **Equals** for a complete reference.

<a id="how-to-create-current-user-filter"></a>

### How to create a current user filter

Choose **Current user**, then select the **Current user property** that corresponds to the stored field. Add a connection that compares compatible values. Check the [profile attributes](/platform/users-groups/#modify-profile-attributes) for the intended accounts. An email address and a displayed name can describe the same person but compare differently.

For a queue of assigned records, first consider the List's [assigned to current user](/platform/pages/list/#choosing-data-from-a-process) scope. For a profile-based choice, test two users with distinct property values and check what happens if the property is missing.

## Connect a filter to a widget

1. In **Filter settings**, select **Add connection**. Select the target under **Widget**. For a process target, check the **Associated process** so the correct fields are available.
2. Open **Add filter conditions**. For a data source, use the filter control offered for that source. Add a conditions group.
3. Select the field from the **target**, choose an operator, then pick **Filter value** from the value menu. For a date range, use the two numbered values. Typing the words `Filter value` as ordinary text makes the comparison look for those words.
4. Confirm the condition and review the expression under the connection. Confirm the connection and repeat for each intended target. A second widget using the same process needs its own connection.
5. Confirm the Filter and save the page. Select a value in View mode. Check each connected widget and one that should remain unchanged.

![The Supplier directory connection identifies the target widget, its associated process and Payment terms Equals Filter value.](/images/page-guide-connection.jpg)

*A connection can use a field even when the displayed column has a different title. Check the field itself.*

A connection can also limit the options of another supported filter. For example, a country selection can narrow the available sites. When changing the first selection, check that the second selection is still valid. A chart or tile that opens matching rows in a List uses its own connection settings.

## Default values and query strings

Select **Enable query string?** to read an initial selection from a page address. Give it a **Parameter name** such as `stage`. **Auto update URL** updates the address when a reader changes the selection. Use distinct names for independent filters.

![Enable query string reveals Parameter name and Auto update URL below the default value.](/images/filter-query-strings2.png)

Kianda applies the configured default first. A supplied query value for that parameter takes precedence when the page loads. For example, if the default is `Open` and the address ends in `?stage=Closed`, the starting choice is `Closed` when that value exists. A [Link widget](/platform/pages/link/#pass-values-to-a-destination) can supply the same parameter.

Clearing a selection removes that filter's contribution to its connected widgets. Other conditions still apply. Reloading can apply an initial value again. Check the URL as well as the default. Keep confidential values out of addresses.

### How to edit Filter widgets

In Edit mode, use **Update configuration** (pencil) to edit the input, options and defaults. Under **Widget connections**, select an existing target to inspect its comparison. The bin beside a connection removes that connection.

### How to move Filter widgets

Use **Move** or the drag handle to position the Filter near the results it affects. Check the order when the layout stacks on a phone. Moving the widget preserves its configured targets.

### How to delete Filter widgets

Select **Remove widget** on the Filter and confirm the widget deletion. Check how the target widgets look without the selection, particularly if users previously arrived through a parameterised link.

### How to edit Filter widget settings

Use **Update widget settings** (cog) to change layout, header, colour, visibility and **Custom class**. In the default styling, `widget-filter-tabs` presents a radio list as tabs and `widget-filter-compact` reduces padding. You can enter both classes separated by a space. They change the appearance while the radio list keeps its selection behaviour.

### Saving changes

Select **OK** in every open configuration dialog, then **Save** on the page toolbar. Use **Close** to cancel a dialog. Verify the saved page in View mode.

## Worked example — filter suppliers by payment terms

Use a [supplier List](/platform/pages/list/#worked-example-with-a-supplier-list) with two records, one on `14 days` and one on `30 days`. Leave column filters clear. If you also have a total tile, leave it disconnected so that it counts the full directory.

1. Add **Filter by payment terms** above the List. Choose **Radio list** and **Manual entries**. Enter `14 days` and `30 days` on separate lines.
2. Leave the manual default empty and **Enable query string?** off. Optionally add `widget-filter-tabs widget-filter-compact` in the widget settings.
3. Add a connection to **Supplier directory**. In the condition choose **Payment terms**, **Equals** and the **Filter value** option. Save the dialogs and the page.

![Radio list with two manual entries, a blank manual default and query strings turned off.](/images/page-guide-radio.jpg)

| Try this in View mode | Expected result |
| --- | --- |
| Open the saved page with no selection | Both records appear. |
| Select **14 days**, then **30 days** | Each choice shows just its matching record. The unconnected total stays at two. |
| Select **30 days** again | The radio choice stays selected. |
| Reload this page with no default or URL value | Both records appear again. |

![Three independent tiles show two suppliers, one for each payment term. The 30 days radio tab is selected.](/images/page-guide-terms.jpg)

![The connected list shows a single supplier with payment terms of 30 days.](/images/page-guide-supplier.jpg)

*The tiles still describe all suppliers. Only the connected List follows the selected tab.*

## If a selection has the wrong effect

- **Nothing changes.** Check the target name, the associated process and the right-hand value in the condition. Confirm that you saved the whole page.
- **No rows match.** Compare the returned value with a known record. Look for an existing column filter, search text or a fixed condition on the target.
- **A value returns on reload.** Check the manual default, **First Item** and any parameter in the page address. Test the plain address separately.

<a id="whats-next--idea-icon"></a>

## What's next

See [Conditions](/platform/pages/conditions/) to combine comparisons, or [Pages](/platform/pages/#dashboard-widgets) to choose which widgets should respond.
