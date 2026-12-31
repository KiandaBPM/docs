---
title: "Update table values"
typora-root-url: ..\..\..\..\..\static
weight: 9
---

## Introduction

**Update table values** changes fields on existing rows. Choose which rows qualify and which columns receive a new value. The change can affect several rows at once and can trigger other rules. Check dependent calculations before adding any further loop.

**Example — apply a minimum quantity**

A supplier now sells each item in quantities of at least three. Use **Update table values** to raise **Qty** to **3** on the Cables and Stands lines. Lamps already has three units, so its quantity stays the same.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/lines-update-example.gif">
  <img src="/images/lines-update-example-still.png" alt="Cables changes from 2 units to 3 and Stands from 1 to 3. Lamps stays at 3. With the calculation rules in place, the purchase total changes from €104.35 to €171.60." style="max-width:100%;height:auto">
</picture>

*Illustrated example. The filter selects the two quantities below three. The mapping sets each selected quantity to three.* [Replay the GIF](/images/lines-update-example.gif) · [View the still](/images/lines-update-example-still.png)

## When to use

Use this rule to change one or more columns on existing rows. **Table lookup conditions** determines which rows to change. **Update table rows** determines which fields to write and the value for each one.

**An empty row filter updates every row when the rule runs.** If the intention is to read a price without changing the table, use [Lookup value from table](/platform/rules/tables/lookup-value-from-table/).

## Before you get started

Open an isolated test process in **Administration > Designer** with **Administrator** or **Design business process** access. Disable notifications and external actions. Use [Purchase lines](/platform/rules/tables/#try-the-same-purchase-in-each-guide) with **Qty** as an integer.

To check the amounts as well as the quantities, set up the [line calculation on Qty](/platform/controls/input/table/#calculate-the-edited-row) and the [purchase total](/platform/rules/tables/aggregate-table/). When Kianda changes a quantity, it also runs the rules attached to **Qty**.

> **Warning.** Kianda does not currently prevent infinite loops. If **Qty** updates **Line total** and a rule on **Line total** keeps changing **Qty**, the two rules can trigger each other indefinitely. Before applying the update, [check for a cycle](/platform/rules/general/multiple-rules/#prevent-infinite-loops). In this example, let the total change without writing back to **Qty**.

## How to get started

1. Select the form outside the table and choose **Controls > Actions > [Button](/platform/controls/actions/button/)**. Set **Title** to `Apply minimum quantity` and click **OK**.
2. Select the button. Choose **Add a rule > Tables > Update table values** and give the rule the title `Raise quantities below three`.
3. Under **Table to update**, choose **Purchase request > Purchase lines**.
4. Open **Table lookup conditions**. Click **Add a conditions group**, choose **row1 > Qty**, select **Less than** and type `3`. Click **OK**. Check for **(Qty Less than 3)** beside the filter.
5. Under **Update table rows**, click **Add mapping**. Choose **Qty** on the left under **Table row field**. Type `3` on the right under **Form field or text**.
6. Leave **[Edit conditions](/platform/rules/general/conditions/)** empty for this exercise. Check the filter and mapping, then click **OK** and save the test design.

![Table to update is Purchase lines. Table lookup conditions shows Qty Less than 3. Under Update table rows, Qty is mapped to the value 3.](/images/lines-update-qty.jpg)

*The first 3 is the upper limit for selecting rows. The second 3 is the replacement quantity. A quantity of 1 becomes 3.*

### Choose when and where to update

| Setting | Question it answers | Example |
| --- | --- | --- |
| **Edit conditions** | Should the action run at all? | Only while a form’s Status field equals Draft. |
| **Table lookup conditions** | Which rows qualify? | Each row with Qty below 3. |
| **Table row field** | Which column changes? | Qty. |
| **Form field or text** | What replaces its value? | The fixed number 3 or a selected form field. |

If the buyer enters a minimum on the form, create a numeric **Minimum quantity** field. Select that field in both the comparison and the mapping. Check the field selections and test a different minimum. Use **Add mapping** again only if another column should also change on the same matching rows.

### Check the quantities and calculations

Enter the three starting lines. Click **Apply minimum quantity** once. Check the quantities first, then compare the calculated amounts.

| Description | Qty before | Qty after | Unit price (€) | New line total (€) |
| --- | ---: | ---: | ---: | ---: |
| Lamps | 3 | 3 | 19.95 | 59.85 |
| Cables | 2 | 3 | 7.25 | 21.75 |
| Stands | 1 | 3 | 30.00 | 90.00 |

With the calculation rules in place, the purchase total rises from **€104.35** to **€171.60**. Kianda runs rules in a cascade. Updating **Qty** triggers its calculation on the changed rows. You do not need a second **Loop table** rule to trigger those calculations.

Click the button again. No quantity is below three, so the amounts should stay the same. For a stronger check, change Lamps to **5** and Cables to **2**. Run the button again. Lamps should stay at **5** and Cables should return to **3**. If Lamps drops to three, check the row filter before using the rule again.

### If the result is unexpected

- **No quantity changes.** Check the button’s rule switch, its conditions and the numeric **Qty** column selected in the row filter.
- **The quantities change but the lines do not.** Open **Rules** on **Qty**. Check the calculation is enabled and targets **row1 > Line total**. A rule attached only to **Unit price** will miss a quantity change.
- **The lines change but the purchase total stays at €104.35.** Check the [aggregate rule on Line total](/platform/rules/tables/aggregate-table/#update-the-total-when-a-saved-line-changes).
- **Other fields change too.** Check both the additional mappings and the rules attached to each updated column.

### Editing, deleting or duplicating rules

Select the button and open **Rules**. Use the switch to disable the rule while you investigate. Click the rule name to edit it or the copy icon to duplicate it. Check the filter on the copy. A bin beside a mapping removes one assignment. The bin beside the rule removes the entire update.

### What’s next ![Idea icon](/images/18.png)

Use [Loop table](/platform/rules/tables/loop-table/) to run an action on demand for every line, or [Sort table](/platform/rules/tables/sort-table/) to change the order of the rows.
