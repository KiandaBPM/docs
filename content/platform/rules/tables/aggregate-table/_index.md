---
title: "Aggregate table"
typora-root-url: ..\..\..\..\..\static
weight: 11
---

## Introduction

**Aggregate table** summarises rows in a Table and places one result in a field. **Sum** adds the values of a numeric column. **Average** returns their mean. **Count** counts rows. Decide whether all rows contribute or only those that meet a filter.

If the result drives a later decision, check that it updates when a row is added, edited or removed.

**Example — calculate a purchase total**

A purchase has two lines. Four lamps cost €79.80 and two cables cost €14.50. Use **Aggregate table** to add the two line totals and put **€94.30** in **Estimated cost (EUR)** on the form.

![For the same two lines, Sum gives 94.30, Average gives 47.15 and Count gives two rows.](/images/aggregate-three-operations.svg)

## When to use

| Question | Operation | What to select |
| --- | --- | --- |
| What is the total cost? | **Sum** | The numeric **Line total** column |
| What is the average cost per line? | **Average** | The numeric **Line total** column |
| How many lines qualify? | **Count** | The table and any row filter |
| How many individual units are on order? | **Sum** | The numeric **Qty** column |

Four lamps and two cables make **six units** on **two rows**. To count only lines that need correction, you can [mark invalid lines with 1 and valid lines with 0](/platform/controls/input/number/#check-every-purchase-line), then sum that column.

Attach the rule where the calculation needs to run. The purchase example uses field rules so the buyer can see changes while editing. A form rule runs on submission. A process rule runs on load.

## Before you get started

Open an isolated test process in **Administration > Designer** with **Administrator** or **Design business process** access.

- Set up a [Table](/platform/controls/input/table/) called **Purchase lines** with a numeric **Line total** column. To calculate each line, [multiply quantity by unit price](/platform/controls/input/table/#calculate-the-edited-row).
- Outside the table, add a [Number](/platform/controls/input/number/) called **Estimated cost (EUR)**. Set **Decimal places** to `2`. Clear **Enabled** so the buyer cannot overwrite the result. Reuse this field if you already created it in the Table guide.

## How to get started

If you followed [Add the request total](/platform/controls/input/table/#add-the-request-total), you already have this rule. Select **Purchase lines**, open **Rules** and check **Sum purchase lines** against the settings below. Add it only if it is missing.

1. Select the **Purchase lines** table itself. Choose **Add a rule > Tables > Aggregate table**. Check that the dialog names **Purchase lines (field)**.
2. Enter **Sum purchase lines** as the **Title**. Leave **Edit conditions** empty for this exercise.
3. Under **Select a table field**, choose **Purchase lines**. Select **Sum** and leave **Table aggregate conditions** empty to include all lines.
4. Under **Select a number field to aggregate**, choose **Line total**. Under **Result field**, select **Estimated cost (EUR)** on the purchase form.
5. Check **Auto update result?** and click **OK**. Save the design. Add a row and remove it again to check that the amount updates.

![Aggregate table with Purchase lines selected, Sum applied to Line total, Estimated cost (EUR) as the result and Auto update result checked.](/images/table-sum-purchase-lines.jpg)

*Read the rule from top to bottom. The table supplies the rows, the column supplies the amounts and the field outside the table receives the result.*

### Choose when the rule runs and which rows it uses

Use **[Edit conditions](/platform/rules/general/conditions/)** to decide **when** to run the rule. Use **Table aggregate conditions** to decide **which rows** contribute. For example, to sum only lines with a quantity of at least three, filter **Qty Greater or equal 3**. In the example above, only the four lamps qualify, so the sum should be €79.80. Clear the filter before testing the full total.

### Update the total when a saved line changes

On a returned purchase, a buyer can change a price without adding or removing a row. Check that both the line and the request total change. In the worked example, the table rule handled changes to the rows, but an existing line could change while the total stayed at its previous value.

Keep the table rule. Select a **Line total** cell and check **Rules**. If **Sum purchase lines** is already there, skip to step 4. Otherwise, copy the rule from the table.

For the optional correction count, follow the same steps using **Count invalid lines** as the rule, **Invalid line** as the destination column and **Lines needing correction** as the result.

1. Select **Purchase lines** and open **Rules**. Beside **Sum purchase lines**, select the icon with two overlapping sheets.

![The Rules panel shows the copy icon between the switch and the bin beside Sum purchase lines.](/images/aggregate-rules.jpg)

*Use the copy icon beside the rule name. **Clone** in the field toolbar applies to the field. The second rule shown here is only needed for the optional [line checks](/platform/controls/input/number/#check-every-purchase-line).*

2. In **Duplicate Rule**, set **Clone Mode** to **Copy To Another Field**.

![The Duplicate Rule dialog has Copy To Another Field selected and still shows the original Purchase lines table in the destination box.](/images/aggregate-copy-target.jpg)

*Check the destination before confirming. This example still points to the original table.*

3. Remove the preselected **Purchase lines** token using its **×**. In the field picker, select **Purchase lines > row1 > Line total**. Confirm that the selection ends in **Line total**, then click **OK**.
4. Select a **Line total** cell and open **Rules**. Confirm that the copy reads the same table and writes to **Estimated cost (EUR)**. Keep the original on **Purchase lines**. Save the design.

### Check where each rule belongs

Select the table and then each calculated column in turn. Each rule belongs on **Purchase lines**, with one copy on the column it sums. Check that the original and its copy use **Sum** and write to the same result field.

| Rule on Purchase lines | Column for the copy | Result outside the table |
| --- | --- | --- |
| Sum purchase lines | Line total | Estimated cost (EUR) |
| Count invalid lines (optional) | Invalid line | Lines needing correction |

Despite its name, **Count invalid lines** adds the `1` or `0` on each row. With one valid and one invalid line, **Sum** gives one correction. An unfiltered **Count** gives two rows.

### Test a revised purchase

In an isolated test process with notifications and external actions disabled, use two lines with a quantity of one each. Set their unit prices to €900 and €100.01. Save the test request and reopen it for editing. Keep the same two rows throughout. Submitting from Designer preview can create a real record.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/aggregate-revision-example.gif">
  <img src="/images/aggregate-revision-example-still.png" alt="A €900 first line stays fixed. Changing the other line from €100.01 to minus €5 and then €95 changes the total from €1,000.01 to €895 and then €995." style="max-width:100%;height:auto">
</picture>

*Illustrated example. Change an existing line without adding or removing a row.* [Replay the GIF](/images/aggregate-revision-example.gif) · [View the still](/images/aggregate-revision-example-still.png)

| Change | Expected total | What to check |
| --- | ---: | --- |
| Start with €900 and €100.01 | €1,000.01 | Both lines contribute. |
| Change the second price to −€5 | €895.00 | The total changes. A [positive-price check](/platform/controls/input/number/#check-every-purchase-line) should flag that line if configured. |
| Change the second price to €95 | €995.00 | The total reflects the correction. Recheck any [supplier threshold](/platform/rules/workflow/make-required/). |

If the line stays unchanged, inspect the rules on **Qty** and **Unit price**. If the line changes but the total stays the same, inspect the copy on **Line total**, the selected column, the result field and both condition settings. If you also sum **Invalid line**, copy that rule to **Invalid line** and test the correction count separately.

### Editing, deleting or duplicating rules

Select the field, form or process that owns the rule. Under **Rules**, click the rule name to edit it or use its switch to disable it. Use the copy icon and choose **Duplicate** to make a copy on the same target. Before using the bin, check which calculations and decisions depend on the result.

### What’s next ![Idea icon](/images/18.png)

Explore [Table rules](/platform/rules/tables/) or return to [Rules](/platform/rules/).
