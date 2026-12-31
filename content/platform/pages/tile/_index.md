---
title: "Tile widget"
typora-root-url: ..\..\..\..\static
weight: 2
---

A **Tile** puts one number on a dashboard. Use it when readers need to know how much work is waiting, how much has been requested or what a typical request costs. The number can be a count of records, a total or an average. Give the tile a title that tells readers what the number measures and whose records it covers.

A record is one instance of a process. If each request contains several items, counting requests answers a different question from counting items. Decide what one record represents before choosing an expression. Use a [Chart](/platform/pages/chart/) to compare groups and a [List](/platform/pages/list/) to let people inspect individual records.

## Choose what to measure

Kianda first finds the records in scope, then calculates a value. A condition on the data can change the number. A key performance indicator (KPI) can change how the resulting number looks.

| Tile expression | What the tile shows | What you need |
| --- | --- | --- |
| **Count** | How many records match | A source and a scope. No measure field is required. |
| **Sum** | The total of a numeric field across matching records | Select the number field in **Expression field**. Check that the values use the same unit. |
| **Average** | The mean of the values in a numeric field | Select the number field and decide whether readers need decimals. |

![Three requests for 2, 3 and 7 hours give a count of 3 requests, a sum of 12 hours and an average of 4 hours per request.](/images/widget-guide-measures.svg)

*Illustration. The records stay the same. Changing the expression changes the question.*

## How to get started

You need permission to edit the [dashboard](/platform/pages/) and access to the data. Check a few known records first. If readers should be able to inspect the result, add a List for the same source and give it a recognisable title.

1. Select **Edit current page** and choose **Tile**. Enter a **Title** that includes the unit for a total or average.
2. Set **Layout columns** on the 12-column grid. Use four columns for each of three equal tiles. Choose a **Colour scheme**, decide whether to **Show header** and select a **Layout container** if you use one.
3. Check **Visible to** for users and groups. **Device visibility** initially includes Desktop, Tablet, Mobile, Online and Offline. Keep the options that suit the tile and its data. The page audience limits who can see the widget. [Record permissions](/security/process-level-security/) determine what data the reader can access.
4. Select **OK** to open **Edit Tile**. To return to it later, use the tile's **Update configuration** pencil.

## Configure your widget

Choose **Data from** first. The available sources depend on the workspace. Use the funnel to set [conditions](/platform/pages/conditions/) that should always apply to this tile.

### Choosing data from a Process

Select **Process** and choose the **Business process**. Set a specific process when you want its fields or a total for that process alone. A blank process selection can include records from multiple processes.

Under **Show processes**, choose the scope that matches the title.

- **Matching condition** includes accessible records that meet the conditions.
- **Matching condition and assigned to current user** narrows that set to the reader's assignments.
- **Matching condition and created by current user** narrows it to records the reader created. A reader can create work that someone else handles.

![Edit Tile with Process, Matching condition and Count selected. Show decimals and Connect to List Widget are both set to No.](/images/widget-guide-tile.jpg)

*Count is the starting expression. Check the source and scope before you change the calculation.*

### Choosing data from a Partner Process

If **Partner process** is available, choose the configured **Partner**, then the shared **Business process**. Check **Show processes** and the fields available from that partner before applying a condition.

### Choosing data from a Data source

Choose **Data source**, then **Select data source**. Search or expand the source tree, choose the relevant data and confirm with **OK**. Check what each row represents and which numeric fields the [connector](/platform/connectors/) supplies.

### Tile view fields

Choose the **Tile expression** and, for **Sum** or **Average**, set **Expression field**. If the field contains digits stored as text, choose a number field in the source for arithmetic. Set **Show decimals** to **Yes** when a fraction matters. Choose a **Tile icon** that reinforces the title.

![Selecting Sum reveals the Expression field beneath the tile expression.](/images/widget-guide-measure.jpg)

### Let readers inspect the records

Set **Connect to List Widget** to **Yes** and select a **List Widget** on this page. In View mode, select the tile to inspect the matching records. Compare the List's own conditions with the tile's scope.

A [Filter](/platform/pages/filter/#connect-a-filter-to-a-widget) has its own connections. To make a reader's selection change the tile, connect the Filter directly to the tile. Leave the tile independent if readers need a constant total for comparison.

### Highlight a threshold

1. Under **Change color or text of tile based on condition/s**, select **+** to open **Add Tile KPI**.
2. Choose **greater than**, **less than**, **equal to** or **between** and enter the comparison value or values. The KPI tests the calculated tile value.
3. Choose a **Tile title**, **Tile icon** or **Tile colour** for the matching state. Use **Close** to cancel the KPI edit. Give the reader a text cue as well as a colour. Select **OK**. Use the pencil or bin beside a KPI to edit or remove that rule.
4. Test values below, at and above the threshold. Avoid overlapping rules so each value has a clear meaning.

![Add Tile KPI with a greater than 1 condition and the title Multiple suppliers.](/images/widget-guide-kpi.jpg)

*With this optional rule, a count of one keeps the ordinary title. A count of two meets the condition.*

### Saving changes

Select **OK** in **Edit Tile**, then **Save changes** in the page toolbar. **Close** leaves the dialog without confirming the edit. Reopen the saved page in View mode and check the number as an intended reader.

## Worked example — compare a directory with two subsets

Use a directory with one record per supplier. One record has **Payment terms** of `14 days` and the other has `30 days`. Both are visible to the reader.

1. Add **Total suppliers**. Choose **Supplier Directory**, **Matching condition** and **Count**. Leave the conditions empty.
2. Add **14-day terms** with the same source and expression. Open the funnel, choose **Supplier details** > **Payment terms** and set **Equals** to the fixed value `14 days`.
3. Add **30-day terms** using `30 days`. Save the page and compare each tile with the records in the List.

![A fixed condition selects records with Payment terms equal to 14 days.](/images/page-guide-condition.jpg)

![The three tiles display 2 total suppliers, 1 on 14-day terms and 1 on 30-day terms.](/images/widget-guide-totals.jpg)

**Expected result.** The counts are **2**, **1** and **1**. A Filter connected only to the List can narrow it to one row while the tiles stay at those values. If a third record has different terms, the total will exceed the two subset counts combined.

## If the number looks wrong

| Symptom | Check |
| --- | --- |
| The tile counts more records than expected | Check the selected process, the current-user scope and the funnel conditions. Compare all matching rows across List pages. |
| A total looks like a row count | Check **Sum**, the selected number field and its units. Add a few source values by hand. |
| Two people see different totals | Check their record access, assignments and who created the records. |
| The tile stays the same when the List changes | Check the Filter's targets. Decide whether this is an independent total. |

### How to edit Tile widget settings

Use **Edit current page** and the widget's **Update widget settings** cog for the title, colour, header, width and visibility. Select **OK** and save the page.

### How to move Tile widgets

Use the drag handle or **Move** in Edit mode. Keep related totals together, check their order on a narrow screen and save.

### How to delete Tile widgets

Check incoming Filter connections first. Use **Remove widget** on the tile, confirm **Delete widget** with **OK** or choose **Cancel**, then save the page. The bin beside a KPI removes only that rule.

<a id="whats-next--idea-icon"></a>

### What's next

Use a [Chart](/platform/pages/chart/) to compare many categories, [Chart v2](/platform/pages/chartv2/) for multiple datasets or [Rich Text](/platform/pages/richtext/) to explain a measure. See [Dashboard widgets](/platform/pages/#dashboard-widgets) for other choices.
