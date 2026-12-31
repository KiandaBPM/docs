---
title: "Chart v2 widget"
typora-root-url: ..\..\..\..\static
weight: 5
---

A **Chart v2** widget lets you build a chart in four stages. Choose a chart type, add one or more datasets, organise the labels and decide how to display the result. In the dashboard toolbar this widget is called **Chart v2 (beta)**.

<!--toc_hide: true
hide_summary: true -->

Use the standard [Chart](/platform/pages/chart/) for a pie, bar or line chart with a single source and scope. Choose Chart v2 when you want to configure datasets separately or use a radar, doughnut or polar area chart. For a single figure, a [Tile](/platform/pages/tile/) is easier to read.

## Understand datasets and labels

A **dataset** is a set of results calculated from a source. The **dataset label** names the series. The **Labels field** supplies the categories within that series. The **Values field** and calculation determine the number for each category.

One dataset can produce many bars or slices. To compare the number of requests across departments, use Department as the Labels field. Kianda can then group all the requests in a department together. To compare two periods across those same departments, add two datasets with different date conditions and give each period its own name.

When comparing datasets, use the same category meanings, measurement units and calculation. Check that the time periods are comparable. If a category is absent from one dataset, check the records before interpreting the gap as zero.

## How to get started

You need permission to edit the [page](/platform/pages/) and access to the underlying data. Identify a few records you can use to check the arithmetic. For drill-down, create a [List](/platform/pages/list/) on this page that can show the records behind a chart selection.

1. Choose **Edit current page** > **Chart v2 (beta)**. Give the widget a **Title** that names the comparison.
2. Choose **Layout columns** on the 12-column grid, a **Colour scheme** and whether to **Show header**. Choose a **Layout container** if you have one. Allow room for the legend.
3. Check **Visible to** for users and groups, and **Device visibility**. All devices and connection modes are initially selected. The page audience, widget visibility and [record access](/security/process-level-security/) are separate. Check what each intended audience can see.
4. Select **OK** to open **Edit chart**. To revise an existing chart, use **Update configuration** (the pencil).

## How to create a chart from the wizard

### 1. Choose a chart type

Select a type to see its illustration and suggested uses. The preview here illustrates the chart shape. Your data comes in the next step.

![The chart type selector offers Pie, Bar, Line, Radar, Doughnut and Polar area.](/images/widget-guide-types.jpg)

| What the reader needs | Choose |
| --- | --- |
| Compare category sizes | [Bar](#how-to-create-a-bar-chart) |
| Follow a sequence over time | [Line](#how-to-create-a-line-chart) |
| See shares of a whole | [Pie](#how-to-create-a-pie-chart) or [Doughnut](#how-to-create-a-doughnut-chart) |
| Compare profiles across the same categories | [Radar](#how-to-create-a-radar-chart) |
| Compare magnitudes on equal-angle sectors | [Polar area](#how-to-create-a-polar-area-chart) |

Select **Continue 1/4**.

### 2. Add chart data

Select **Add your first chart dataset**. In **Add or edit dataset**, enter a short dataset name. Make it meaningful when readers see it in the legend or hover over a value. Choose **Data from** for this dataset.

#### Choosing data from a Process

Select **Process** and a **Business process**. Under **Show processes**, start with **Matching condition** for accessible records that meet your criteria. Choose the assigned-to-current-user or created-by-current-user scope for a personal view. Use the funnel to set [conditions](/platform/pages/conditions/) for this dataset.

#### Choosing data from a Partner Process

If **Partner process** is available, choose the configured **Partner**, then the shared **Business process**. Check **Show processes** and confirm that the fields and units correspond to any other datasets.

#### Choosing data from a Data source

Choose **Data source**, then **Select data source**. Search or expand the available sources and confirm the selection with **OK**. Check whether a row represents a whole record or one of its items.

#### Choose the fields and calculation

1. Set **Labels field** to the category or period. Expand the form and panel to find a process field.
2. In **Values field 1**, choose **Count** for occurrences of a populated field. For a number field, choose **Sum** to add the values in each group or **Average** for their mean. A stored quantity of five in one record contributes five to a sum but only one occurrence to a count.
3. Select **OK**. Check the dataset name under **Chart data**. Select the name to edit it or **Add new dataset** to introduce another series. Give each series a distinct name. Use the bin on the dataset row to remove an unwanted series.
4. Select **Continue 2/4**.

### 3. Check the chart labels

**Chart labels** lets you inspect the groups returned by the datasets. Check for unexpected spelling, missing categories or the names of individual records where you intended groups. Use **Back** to correct the source, fields or conditions.

- Choose **Default**, **Ascending** or **Descending** for **Labels sorting**.
- Set **Labels Data Type** to **Text**, **Date US (MM/DD)** or **Date EU (DD/MM)**. Check dates that cross a month boundary before relying on a trend.
- Under **Labels color**, keep **Auto** or use the pencil to choose colours. Use a consistent colour for the same category across related charts. Keep the labels visible so readers can identify each category without colour.

Select **Continue 3/4**.

### 4. Set the chart options

| Area | How to choose |
| --- | --- |
| **Chart Sizing** | Choose **Full Width** to follow the widget width or **Fixed (px)** for a specific width. Choose a fixed height or **Viewport (vh)** to scale the height with the browser window. |
| **Limit label names?** | Shortens long text. It can obscure the difference between similar names. To limit the records included, change the dataset conditions. |
| **Show data values?** | Shows numbers on supported plots such as bars and lines. Check legibility with the actual number of points. |
| **Legend Visibility** | Choose **Show** to reveal **Position**. Place the legend at **Top**, **Bottom**, **Left** or **Right**. Keep the key when colours distinguish groups or series. |
| **Chart Title** | Show or hide the title inside the chart. The surrounding widget has a separate header. |
| **Connect to List Widget** | Choose **Enable** and select the target List to investigate a selection. Check that its records match the scope of the selected dataset. |

A separate [Filter](/platform/pages/filter/) needs its own connections to the widgets that should respond. Test the selection with both a full List and a narrowed List.

### Saving changes

Select **Finish Configuration**, then **Save changes** on the dashboard. Use **Back** to revisit a wizard step before finishing. Open the saved page in View mode. Check a category against the source records, then repeat for each dataset.

## Choose fields for each chart type

These recipes use the same four wizard steps. Substitute fields from your process and check what a single record contributes.

### How to create a Pie Chart

Choose **Pie chart**. To show the share of jobs by project, use **Project** for labels and **Count** of a populated **Job ID** when each record is one job. Each distinct project supplies a slice. Compare the sum of the slice counts with the total number of jobs. Averages across projects rarely form a meaningful whole.

### How to create a Bar Chart

Choose **Bar chart**. To compare workloads, group by **Team** and use **Sum** of **Hours**. Use **Count** of a request ID if you want the number of requests instead. A team with fewer requests can still have more hours.

### How to create a Line Chart

Choose **Line chart**. Put the **Period** in **Labels field** and the numeric **Amount** in **Values field 1**. Choose **Sum** for the total in each period. Set the label type and sorting to put periods in chronological order. Check for missing periods before treating a line as continuous.

### How to create a Radar Chart

Choose **Radar chart**. Use the same dimensions and scale for every profile. For a comparison of sites, set **Category** as the label, **Average** of **Score** as the value and a site condition on each dataset. Add a dataset per site. Verify that every site uses the same scoring scale and covers the same categories.

### How to create a Doughnut Chart

Choose **Doughnut chart**. Use a shared category and a measure that adds up to a whole. A single dataset can show several categories in one ring. Show the legend to identify each segment. Start with one ring and check the category totals before adding a comparison.

### How to create a Polar area Chart

Choose **Polar area chart**. Set **Category** as the label and **Count** of a populated identifier as the value. Each sector has the same angle. The distance from the centre represents magnitude. Use a bar chart if small differences need to be read precisely.

![Polar area chart selected in the wizard, with an illustration of equal angles and different radii.](/images/widget-guide-polar.jpg)

*The wizard illustration helps you choose a type before you supply records.*

## Worked example — show the share of suppliers on each payment term

Use two supplier records with populated codes. One has **Payment terms** of `14 days`, the other `30 days`. You want one ring showing the share on each term.

1. Add **Supplier mix**, select **Doughnut chart** and continue. Add one dataset named **Suppliers**.
2. Select **Supplier Directory** and **Matching condition**. Under **Supplier record** > **Supplier details**, choose **Payment terms** for labels and **Supplier code** for **Values field 1**. Select **Count**, then **OK**.

![The Suppliers dataset groups by Payment terms and counts Supplier code.](/images/widget-guide-dataset.jpg)

3. Continue to **Chart labels**. Check that **14 days** and **30 days** are both present under the one dataset. Keep **Text** and **Auto**.

![Chart labels shows two rows, 14 days and 30 days, in the same Suppliers dataset.](/images/widget-guide-labels.jpg)

4. Continue to **Chart Options**. Choose **Full Width**, a fixed height of **300** and **Show** for the legend. Choose **Bottom**, finish the configuration and save the page.

![Chart Options with full width, a fixed height of 300, legend at the bottom and Finish Configuration.](/images/widget-guide-options.jpg)

**Expected result.** The two records contribute one count each, so the two segments should be equal. With three suppliers on one term and one on the other, the shares would be three quarters and one quarter. You can check the proportions from the counts even when percentages are absent.

## If the result is unexpected

| Symptom | Check |
| --- | --- |
| A category is missing | Look at **Chart labels**. Check the scope and conditions of each dataset, then confirm the record is visible to the reader. |
| Each slice has its own dataset | Put the category in **Labels field** and use one dataset for a single distribution. |
| A series dominates the comparison | Compare units, what each row represents and the selected calculation. Check whether a sum was compared with an average. |
| The chart area is blank | Verify the returned labels, a positive height and the available width. Finish the wizard and check in View mode. Compare a single dataset against a List before adding others. |

### How to edit Chart widget settings

Use **Edit current page** > **Update widget settings** (the cog) for the header, width, colour and visibility. Select **OK** and save. Use the pencil for the wizard.

### How to move Chart widgets

Use the drag handle or **Move**. Check the chart width and legend after repositioning, then save.

### How to delete Chart widgets

The bin beside a dataset removes that series. To remove the whole chart, check its connections and choose **Remove widget** on the widget. Confirm **Delete widget** with **OK** or select **Cancel**, then save the page.

<a id="whats-next--idea-icon"></a>

## What's next

Compare the same groups using a [standard Chart](/platform/pages/chart/), a [List](/platform/pages/list/) or a [Tile](/platform/pages/tile/). See [Dashboard widgets](/platform/pages/#dashboard-widgets) for navigation and guidance options.
