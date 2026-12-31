---
title: "Clear table rows"
typora-root-url: ..\..\..\..\..\static
weight: 7
---

## Introduction

**Clear table rows** removes the rows that match the criteria you set on a table. Use it for a selection of rows defined by their values. If the user needs to remove the particular row they are working on, consider **Remove table row**. **Leaving the criteria empty clears the entire table.**

**Example — remove small orders**

A buyer wants to keep orders of three units or more. Set **Criteria to delete rows** to **Qty Less than 3**. Cables and Stands are removed. Lamps stays because its quantity is exactly three.

**Check the criteria before you try the button.** Use a test table with rows that should stay and rows that should be removed.

## When to use

| Buyer’s intention | Setting or rule |
| --- | --- |
| Remove every line below a quantity of three | **Clear table rows** with **Qty Less than 3** |
| Start again with an empty list | **Clear table rows** with no row criteria |
| Remove only the line the buyer clicked | [Remove table row](/platform/rules/tables/remove-table-row/) on a button in that row |
| Keep the original lines and send small orders for review | [Copy table rows](/platform/rules/tables/copy-table-rows/) to a second table |

## Before you get started

Open an isolated test process in **Administration > Designer** with **Administrator** or **Design business process** access. Disable notifications and external actions. Use the [three purchase lines](/platform/rules/tables/#try-the-same-purchase-in-each-guide) with a numeric **Qty** column. Test with disposable rows. Submitting from Designer preview can create a real record.

## How to get started

1. Select the form outside the table. Choose **Controls > Actions > [Button](/platform/controls/actions/button/)**. Set **Title** to `Remove lines below 3 units` and click **OK**.
2. Select the button, then choose **Add a rule > Tables > Clear table rows**. Set the rule **Title** to `Clear small orders`.
3. Under **Table to clear rows from**, choose **Purchase request > Purchase lines**. The **Criteria to delete rows** button appears.
4. Click **Criteria to delete rows** and choose **Add a conditions group**. In the first box, select the **Qty** field under **row1**. Choose **Less than** in the middle and type `3` on the right. Click **OK**.
5. Check that **(Qty Less than 3)** appears by **Criteria to delete rows**. Leave **Edit conditions** empty for this exercise. Click **OK** to finish the rule and save the test design.

![Clear table rows shows Edit conditions above the action and Qty Less than 3 beside Criteria to delete rows for Purchase lines.](/images/rows-clear-qty-filter.jpg)

*The lower condition selects rows for deletion. The upper **Edit conditions** button controls whether the entire rule runs.*

### Check what remains

With the three starting rows in place, click **Remove lines below 3 units** once. Inspect the remaining lines without submitting.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/rows-clear-example.gif">
  <img src="/images/rows-clear-example-still.png" alt="Cables with quantity 2 and Stands with quantity 1 meet the deletion test. Lamps with quantity 3 remains in Purchase lines." style="max-width:100%;height:auto">
</picture>

*Illustrated example. Only the matching lines disappear.* [Replay the GIF](/images/rows-clear-example.gif) · [View the still](/images/rows-clear-example-still.png)

| Starting quantities | Expected result | Why |
| --- | --- | --- |
| Lamps 3, Cables 2, Stands 1 | Lamps only | Two rows match. |
| Lamps 3 | Lamps only | Clicking again finds no match. |
| Lamps 2, Cables 2, Stands 1 | Empty table | All three rows match. |

If you configured the [request total](/platform/rules/tables/aggregate-table/), check the first test again. The amount should fall from **€104.35** to **€59.85**, the cost of the three lamps.

### Restrict when clearing is allowed

If the form has a **Status** field, use **[Edit conditions](/platform/rules/general/conditions/)** to require **Status Equals Draft**. Keep the quantity test under **Criteria to delete rows**. With the original three lines, a draft should keep only Lamps. When the status changes to a value other than Draft, the rule should leave all three starting lines untouched.

### If the wrong rows disappear

- **Every row disappeared.** Check for an empty row criterion or a condition entered only under **Edit conditions**. A true rule condition with no row filter clears every line.
- **Lamps disappeared too.** Check for **Less or equal**. That comparison includes three. Use **Less than** to keep the boundary value.
- **No rows changed.** Check that the rule ran, that it targets **Purchase lines** and that the comparison uses the row's numeric **Qty** field.

### Editing, deleting or duplicating rules

Select the button and open **Rules**. Use the switch to disable the rule while investigating. Click its name to edit it or the copy icon to duplicate it. Check the target table and row criteria on each copy. The bin beside the rule removes the rule from the design.

### What’s next ![Idea icon](/images/18.png)

Try [Copy table rows](/platform/rules/tables/copy-table-rows/) with the same filter or return to [Table rules](/platform/rules/tables/).
