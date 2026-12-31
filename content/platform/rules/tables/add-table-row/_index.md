---
title: "Add table row"
typora-root-url: ..\..\..\..\..\static
weight: 2
---

## Introduction

**Add table row** inserts one row into an existing Table control. Map each starting value to a column in that row. You can supply fixed values or take them from fields on the form. Check the trigger, since running the rule again adds another row.

**Example — prefill a purchase line**

Give a buyer an **Add cables** button that creates one purchase line with **Cables**, **2** and **7.25** already filled in. Use **Add table row** once and map all three values to the same new row.

## When to use

Use the table's built-in **Add row** button when the buyer will enter the values. Use a rule when you want to supply a starting value, read another field or add a line only when a condition is met. To create a row for each matching line in another table, use [Copy table rows](/platform/rules/tables/copy-table-rows/).

## How to get started

Open an isolated test process in **Administration > Designer** with **Administrator** or **Design business process** access. Disable external actions and notifications. Set up [Purchase lines](/platform/controls/input/table/#build-the-purchase-columns) with **Description** as text, **Qty** as a number and **Unit price** as a number with two decimal places.

1. Select the purchase form outside the table. Choose **Controls > Actions > [Button](/platform/controls/actions/button/)**. Set its **Title** to `Add cables` and click **OK**.
2. Select **Add cables**, then choose **Add a rule > Tables > Add table row**. Give the rule the **Title** `Add a pair of cables`. Leave **[Edit conditions](/platform/rules/general/conditions/)** empty for this test.
3. Under **Select a table**, choose **Purchase request > Purchase lines**. Expand **New row mapping** if needed.
4. Choose **Description** under **Table row field** on the left. Type `Cables` under **Form field or text** on the right. Click **Add mapping** twice to add **Qty** and **Unit price**.

| Table row field | Form field or text |
| --- | --- |
| Description | `Cables` |
| Qty | `2` |
| Unit price | `7.25` |

![New row mapping for Purchase lines with Cables, 2 and 7.25 entered beside Description, Qty and Unit price.](/images/rows-add-cables.jpg)

*Each mapping supplies one value in the same row. The red bin at the right removes a mapping.*

5. Check the three pairs, click **OK** and save the design. In a test form, enter **Lamps**, **3** and **19.95** on the first line. If you already have a blank first row, use it for Lamps.
6. Click **Add cables** once. Check that Lamps is unchanged and that you have exactly two rows.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/rows-add-example.gif">
  <img src="/images/rows-add-example-still.png" alt="The starting Lamps row remains. One click creates a Cables row with quantity 2 and unit price 7.25." style="max-width:100%;height:auto">
</picture>

*Illustrated example. Three mappings create one new line.* [Replay the GIF](/images/rows-add-example.gif) · [View the still](/images/rows-add-example-still.png)

### Use a value entered on the form

If the buyer chooses the quantity, add a [Number](/platform/controls/input/number/) field called **Cable quantity** outside the table. Reopen the rule. In the **Qty** mapping, remove the `2` and select **Cable quantity** from the field picker. Check that it appears as a selected field. Typing its name as plain text gives a fixed value.

Enter `4` in **Cable quantity** and click **Add cables** once. The new row should contain **4** in **Qty**. If it still contains **2**, check the mapping and that you edited the rule attached to this button.

### Add a row without supplying values

In **New row mapping**, use the red bin beside **each** mapping, including the initial pair. Stop when only the headings and **Add mapping** remain. Click **OK** and save. This lets the user fill the new line. Check any column defaults and required fields separately.

![New row mapping showing the column headings and Add mapping with no mapping pairs remaining.](/images/rows-add-unmapped.jpg)

*Remove the mapping pair itself. Clearing the two boxes leaves an unfinished pair.*

### Check unexpected results

- **An extra blank line appears.** Check **Add first row onload** and the number of rows before clicking. An initial blank line and a new line are separate rows.
- **Two Cables lines appear after one click.** Check **Rules** for duplicate actions. Adding another mapping only adds another column value.
- **The amounts do not change.** The mappings supply the purchase inputs. With calculations in place, the new line should contribute **€14.50** and bring the total to **€74.35**. Check the [line calculation](/platform/controls/input/table/#calculate-the-edited-row) and [request total](/platform/rules/tables/aggregate-table/) separately.

### Editing, deleting or duplicating rules

Select **Add cables** and open **Rules**. Click the name to edit the rule, use its switch to disable it or use the copy icon to duplicate it. Review the destination and values before enabling a copy. The bin beside the rule deletes the entire rule. The bins in **New row mapping** remove individual assignments.

### What’s next ![Idea icon](/images/18.png)

Let the buyer [remove a particular line](/platform/rules/tables/remove-table-row/) or choose another [Table rule](/platform/rules/tables/).
