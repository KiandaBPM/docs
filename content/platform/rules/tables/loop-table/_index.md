---
title: "Loop table"
typora-root-url: ..\..\..\..\..\static
weight: 1
---

## Introduction

**Loop table** runs a selected rule for each row in a table. Use it when the same calculation or check should run independently on each row. For one summary value across rows, consider **Aggregate table**.

Check the full chain of rule triggers before running a loop. A calculation that triggers the same loop again can run indefinitely.

**Example — recalculate each line**

A buyer wants to check every line of a purchase with one click. Use **Loop table** to run the existing **Calculate line from quantity** rule on each row. Each calculation reads that row’s quantity and unit price and writes its own line total.

![One Recalculate lines button runs the selected calculation once for each row. Lamps gives 59.85, Cables gives 14.50 and Stands gives 30.00.](/images/lines-loop-sequence.svg)

*Illustrated example. The button starts one loop. Three purchase lines give three separate calculations.*

## When to use

| Task | Rule to choose |
| --- | --- |
| Repeat an action already defined on a column or row button | **Loop table** |
| Set a quantity on every line that passes a test | [Update table values](/platform/rules/tables/update-table-values/) |
| Combine the line totals into a single purchase total | [Aggregate table](/platform/rules/tables/aggregate-table/) |

Use a separate button for an on-demand calculation across the whole table. If **Update table values** changes **Qty**, Kianda already runs the rules attached to **Qty** on the changed rows. An extra loop would repeat work and could repeat other actions attached to the trigger.

> **Warning.** A loop over three rows can still run indefinitely if a rule it triggers starts the same loop again. Kianda does not currently prevent infinite loops. Before testing, [trace the rules that run next](/platform/rules/general/multiple-rules/#prevent-infinite-loops). Keep **Recalculate lines** as the only action that starts this loop.

## Before you get started

Open an isolated test process in **Administration > Designer** with **Administrator** or **Design business process** access. Disable notifications and external actions. Use the [Purchase lines table](/platform/controls/input/table/#build-the-purchase-columns) with **Description**, **Qty**, **Unit price** and **Line total**.

Select a **Qty** cell and open **Rules**. Look for **Calculate line from quantity**. If it already exists, check its target and expression below. If you need to create it, follow [Calculate the edited row](/platform/controls/input/table/#calculate-the-edited-row).

- The rule type is **Data > [Set form field](/platform/rules/data/set-form-field/)**.
- **Form field to set** is **Purchase lines > row1 > Line total**.
- Under **Value or expression**, use the [Expression builder](/platform/rules/general/expression-builder/) to insert the quantity and unit price fields from the same row. This example uses the field names `qty` and `unitPrice`.

`Math.round((Number([qty]) || 0) * (Number([unitPrice]) || 0) * 100) / 100`

Check one line first. A quantity of **2** at **7.25** should give **14.50**. Resolve any error in the individual calculation before repeating it across the table.

## How to get started

1. Select the purchase form **outside** the table. Choose **Controls > Actions > [Button](/platform/controls/actions/button/)**. Set **Title** to `Recalculate lines` and click **OK**.
2. Select **Recalculate lines**, then **Add a rule > Tables > Loop table**. Check that the dialog names the button. Give the rule the title `Recalculate all purchase lines`.
3. Under **Select a table**, choose **Purchase request > Purchase lines**.
4. In **Select a column field or rule to trigger**, type `Calculate` to narrow the list. Expand **row1 > Qty > Rules** and choose **Calculate line from quantity**.

![The Loop picker shows Calculate line from quantity below row1, Qty and Rules.](/images/lines-loop-picker.jpg)

*Select the named rule under **Qty**. The table’s own rules appear in a different branch.*

5. Set **Enable start action** and **Enable end action** to **No**. Leave **[Edit conditions](/platform/rules/general/conditions/)** empty for this exercise. Click **OK** and save the test design.

![Purchase lines is selected. The trigger ends in Qty, Rules, Calculate line from quantity. Start and end actions are both set to No.](/images/lines-loop-target.jpg)

*Check the whole selection. A similarly named rule under Unit price may also appear in search results.*

### Choose when each action runs

| Timing | Setting | Example |
| --- | --- | --- |
| Once before processing the rows | **Enable start action > Yes** and select a field to trigger | Run a separate action that clears a previous summary. |
| Once per row | **Select a column field or rule to trigger** | Calculate the current line total. |
| Once after processing the rows | **Enable end action > Yes** and select a field to trigger | Run an action that refreshes the summary. |

To reuse an existing **Calculate total** button in a table column, select that button under **row1** as the trigger instead. Check every rule attached to the button first. Keep actions meant to happen once outside the repeated step.

### Check the result on three lines

Enter the [three purchase lines](/platform/rules/tables/#try-the-same-purchase-in-each-guide) and click **Recalculate lines** once. Check each amount before checking any summary.

| Description | Qty | Unit price (€) | Line total (€) |
| --- | ---: | ---: | ---: |
| Lamps | 3 | 19.95 | 59.85 |
| Cables | 2 | 7.25 | 14.50 |
| Stands | 1 | 30.00 | 30.00 |

If you already [sum the line totals](/platform/rules/tables/aggregate-table/), the purchase should show **€104.35**. Run the button again. The amounts and the number of rows should stay the same.

If totals are already correct before you click, use the [rule debugger](/troubleshooting/rule-debugger/) in the isolated test process to check which action runs. If every line takes the same value, inspect both row tokens and the result path. If each line is correct but the purchase total is stale, check the [aggregate rule on Line total](/platform/rules/tables/aggregate-table/#update-the-total-when-a-saved-line-changes).

### Editing, deleting or duplicating rules

Select **Recalculate lines** and open **Rules**. Use the rule name to edit, the switch to disable, the copy icon to duplicate or the bin to delete the loop. Check the selected trigger after copying. To change the arithmetic, edit the rule on **Qty**.

### What’s next ![Idea icon](/images/18.png)

Try [Lookup value from table](/platform/rules/tables/lookup-value-from-table/) to read a single matching line or compare [Table rules](/platform/rules/tables/).
