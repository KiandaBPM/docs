---
title: "Chart widget"
typora-root-url: ..\..\..\..\static
weight: 4
---

A **Chart** groups dashboard records so readers can compare categories, spot a trend or see how a total is divided. A [Tile](/platform/pages/tile/) gives you one number. A chart shows how a measure varies across groups. Use a [List](/platform/pages/list/) alongside the chart when readers need exact values or want to open individual records.

Start by writing down the comparison. Decide which records belong in the chart, what each group represents and what you want to measure within it. Those decisions determine the data source, the **Labels field** and the **Values field**.

## Choose a chart for the question

| Chart type | When it helps | What to check |
| --- | --- | --- |
| **Bar chart** | Compare quantities across categories. Each bar starts from a common baseline. | Can readers identify each category and compare the heights? |
| **Line chart** | Follow a measure through an ordered sequence, often dates. | Do adjacent points belong next to each other? Check dates across month and year boundaries. |
| **Pie chart** | Show how a few categories contribute to one whole. | Do the categories cover the whole without overlap? Check that a total makes sense for the measure. |

Choose [Chart v2](/platform/pages/chartv2/) for a dataset wizard, a comparison between separately configured datasets or a radar, doughnut or polar area chart.

## How to get started

You need permission to edit the [dashboard](/platform/pages/) and access to a source with enough records to compare. Identify one category whose answer you can calculate from the rows. If the chart should open a related List, configure that List on the page first.

1. Choose **Edit current page** > **Chart**. Enter a **Title** that names the measure and grouping. Include the unit for amounts or durations.
2. Set **Layout columns** on the 12-column grid. Leave room for the category names. Choose a **Colour scheme**, **Show header** and a **Layout container** if available.
3. Review **Visible to** for users and groups, and **Device visibility**. All device and connection options are initially selected. The reader needs access to the page and the underlying records. [Widget visibility](/security/process-level-security/#widget-security) only controls who sees the widget on the page.
4. Select **OK** to open **Edit chart**. Use **Update configuration** (the pencil) to reopen this dialog later.

## How to edit Chart widgets

Under **Data Source**, choose where the records come from. Set the scope before choosing fields. If you change source later, recheck every field and condition against the new source.

### Choosing data from a Process

Select **Process** and a **Business process**. Under **Show processes**, **Matching condition** includes accessible records that meet your criteria. Choose the assigned-to-current-user option to show the reader's work, or the created-by-current-user option to show records they started.

Use the funnel for [conditions](/platform/pages/conditions/) that apply each time the chart loads. A chart restricted to completed work and a List containing every stage can give different totals even with the same source.

### Choosing data from a Partner Process

Where **Partner process** is available, choose the configured **Partner**, then the shared **Business process**. Set **Show processes** for the intended audience. Confirm which fields the partner process supplies.

![Partner process adds a Partner selector above Business process and the three record scopes.](/images/partnerprocess_resized.png)

*The partner option appears in workspaces that offer a shared source.*

### Choosing data from a Data source

Choose **Data source**, then **Select data source**. Search or expand the source tree, choose the data and confirm with **OK**. Check what each row represents. A source with a row per item can give several counts for the same order.

### Chart view fields

Under **Chart Type & Fields**, choose the chart type. Open the field pickers to browse **Common fields**, such as status or creation date, or expand the form and any containing panel to reach a process field.

| Setting | How it affects the result |
| --- | --- |
| **Labels field** | Sets the groups. Repeated values belong together. A unique record ID gives a separate category for each record. |
| **Values field 1** | Supplies the value to measure in each group. Choose **Count** for occurrences of a populated field, **Sum** for a numeric total or **Avg** for the arithmetic mean of a number field. |
| **Values field 2** | Where appropriate, choose a second field and calculation using the same groups. Compare measures with compatible units and make each series clear in the legend. |

If one department has two requests for 2 and 6 hours, counting their populated request IDs gives **2**. Summing **Hours** gives **8**. Averaging **Hours** gives **4**. Check a group with several rows so a count of one cannot disguise an incorrect calculation.

### Size, labels and legend

**Chart Sizing** controls the plot inside the widget. With **Full Width**, the chart follows the available widget width. With **Fixed**, enter the size. For **Chart Height**, choose **Fixed** or **Viewport**. A viewport height of 40 uses 40% of the browser window height. Check the result in the space where it will be read.

In **Display Settings**, check these options.

- **Limit label names?** shortens long text. Two labels can become indistinguishable if the differing words are at the end.
- **Show values?** controls the numbers drawn on the chart. Turn it on when readers need to compare close values and there is room.
- **Legend Visibility** shows or hides the key. Use **Sort legend?** to choose **Asc**, **Desc** or **Default**. Check the plotted order separately.
- **Labels Data Type** offers **Text**, **Date US (MM/DD)** or **Date EU (DD/MM)**. Match the source format. Verify an unambiguous date, such as 23 April.
- **Empty Label Value** gives an unnamed group a readable label. Investigate missing source values if a category should always be present.

### Connect a chart to a List

Under **Interactivity**, set **Connect to List Widget** to **Enable** and select the target List. A reader can then select a chart group to investigate its records. Compare the source and conditions on both widgets. If a separate [Filter](/platform/pages/filter/) should update both, give it a connection to each.

![Enable under Connect to List Widget reveals the Select Widget menu.](/images/widget-guide-drill.jpg)

### Saving changes

Select **OK** to confirm the chart, then **Save changes** in the page toolbar. If you use **Close**, recheck the chart configuration before saving the page. Check the saved chart in View mode with the intended reader's access.

## Worked example — count suppliers by payment terms

Suppose each supplier has one record with a **Supplier code** and **Payment terms**. Two suppliers are visible, one on `14 days` and one on `30 days`. You want to compare the number of suppliers on each term.

1. Add **Chart** and enter **Suppliers by payment terms**. Choose **Supplier Directory**, **Matching condition** and **Bar chart**.
2. In **Labels field**, expand **Supplier record** > **Supplier details** and select **Payment terms**. Suppliers with the same terms will share a bar.
3. For **Values field 1**, choose **Count** and select **Supplier code** from the same panel. Each record in this example has a code. Leave the second field empty.
4. Choose **Full Width**, a fixed height of **300** and **Text** labels. Keep the legend visible. Confirm the configuration and save the page.

![Bar chart with Payment terms as the Labels field and Count of Supplier code as Values field 1.](/images/widget-guide-chart.jpg)

*Payment terms defines the categories. Supplier code supplies the value counted within each category.*

![Two equal bars reach one for 30 days and 14 days. The legend reads Count of Supplier code.](/images/widget-guide-chart-bars.jpg)

**Expected result.** Each bar reaches **1**. The two counts add up to **2**, matching the full List. Another supplier on `14 days` would raise that bar to **2** and leave the other at **1**.

## If the chart is hard to interpret

| Symptom | Check |
| --- | --- |
| There is a bar for every record | Look for a unique ID in **Labels field**. Choose a shared category. |
| Values disagree with a Tile | Compare the process, scope, conditions and Filter connections. Check the field being counted for blanks and repeated rows. |
| Dates look out of order | Check **Labels Data Type** against the stored dates. Use a bar chart for unordered labels. |
| Selecting a group gives an unexpected List | Verify the selected List, its own conditions and any active search or column filters. |

### How to edit Chart widget settings

In Edit mode use **Update widget settings** (the cog) to change the title, header, colour, layout or audience. Select **OK** and save. Use the pencil for the data, plot and legend.

### How to move Chart widgets

Use the drag handle or **Move**, then save. Check the axis labels at the new width and keep the related List easy to find.

### How to delete Chart widgets

Check Filter connections. Use **Remove widget** on the chart, confirm **Delete widget** with **OK** or choose **Cancel**, then save the page.

<a id="whats-next--idea-icon"></a>

## What's next

Use [Chart v2](/platform/pages/chartv2/) for more chart types, add [Rich Text](/platform/pages/richtext/) to explain a measure or see [Dashboard widgets](/platform/pages/#dashboard-widgets) for other choices.
