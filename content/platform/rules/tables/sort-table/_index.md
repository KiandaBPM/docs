---
title: "Sort table"
typora-root-url: ..\..\..\..\..\static
weight: 10
---

## Introduction

**Sort table** orders the rows by the values in a column you select. Choose **Asc** for ascending order or **Desc** for descending order. With a numeric column, ascending puts the smallest value first. All the other values on each row move with it.

**Example — show the highest unit price first**

A buyer wants the highest price per unit first. Sort **Unit price** in descending order. The **Stands** row moves from last to first with its quantity of one and its €30.00 price.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/lines-sort-example.gif">
  <img src="/images/lines-sort-example-still.png" alt="The starting order is Lamps, Cables, Stands. Sorting by descending unit price moves Stands first, then Lamps and Cables. The quantities stay with the items and the amount stays at €104.35." style="max-width:100%;height:auto">
</picture>

*Illustrated example. Follow Stands through the sort. The whole row moves together.* [Replay the GIF](/images/lines-sort-example.gif) · [View the still](/images/lines-sort-example-still.png)

## When to use

Choose the column that answers the buyer’s question. The highest unit price and the largest line total can belong to different items.

| Question | Column to sort | Sort order | First item in this example |
| --- | --- | --- | --- |
| Which item costs most per unit? | Unit price | **Desc** | Stands at €30.00 |
| Which line costs most overall? | Line total | **Desc** | Lamps at €59.85 |
| Which item is cheapest per unit? | Unit price | **Asc** | Cables at €7.25 |
| Which description comes first alphabetically? | Description | **Asc** | Cables |

Use **Asc** for low to high or A to Z. Use **Desc** for high to low or Z to A. For a [User picker](/platform/controls/input/user-picker/) column, check the displayed names and confirm the other values stay with the same person.

## Before you get started

Open an isolated test process in **Administration > Designer** with **Administrator** or **Design business process** access. Disable notifications and external actions. Use the [three purchase lines](/platform/rules/tables/#try-the-same-purchase-in-each-guide) with **Unit price** as a [Number](/platform/controls/input/number/) and **Description** as text. For the line total comparison, add the [line calculation](/platform/controls/input/table/#calculate-the-edited-row).

## How to get started

1. Select the form outside the table and choose **Controls > Actions > [Button](/platform/controls/actions/button/)**. Set **Title** to `Highest unit price first` and click **OK**.
2. Select the button and choose **Add a rule > Tables > Sort table**. Set **Title** to `Sort purchase lines by unit price`.
3. Under **Select a table**, choose **Purchase request > Purchase lines**. Click **Add Sort**.
4. Under **Column to sort**, select **row1 > Unit price** from the picker. Check that the selected field is **Unit price**. Under **Sort order**, choose **Desc**.
5. Leave **[Edit conditions](/platform/rules/general/conditions/)** empty for the test. Click **OK** and save the design.

![The sort rule targets Purchase lines and has one sort entry for Unit price with Desc selected.](/images/lines-sort-price.jpg)

*Select the number field itself. The picker can also show rules attached to that field.*

### Check that the rows stay together

Start with Lamps, Cables and Stands in that order. Click **Highest unit price first** once. Check all three columns.

| Description | Qty | Unit price (€) |
| --- | ---: | ---: |
| Stands | 1 | 30.00 |
| Lamps | 3 | 19.95 |
| Cables | 2 | 7.25 |

All three lines remain, and the [purchase total](/platform/rules/tables/aggregate-table/) should still be **€104.35**. Change the rule to **Asc**, save and retest. The order should be **Cables, Lamps, Stands**.

### Break a tie with a second column

When two prices match, use **Description** to order those two rows.

1. Return the first entry to **Unit price > Desc**. Click **Add Sort** again.
2. In the second entry, choose **Description** and leave **Asc** selected. Click **OK** and save.

![The first entry sorts Unit price descending and the second sorts Description ascending.](/images/lines-sort-ties.jpg)

*Use a second entry in the same rule to handle equal prices.*

3. In a fresh test, set Cables to **19.95** so it ties with Lamps. Keep Stands at **30.00**. Run the rule. Check for **Stands, Cables, Lamps**. Stands has the highest price. Cables comes before Lamps within the tie.

### Let the buyer choose the order

For two choices, add a [List](/platform/controls/input/list/) called **Sort by** with options **Highest price** and **Item name**. Add one **Sort table** rule per choice on the list. Use **Edit conditions** to run the price rule only for **Highest price** and the **Description > Asc** rule only for **Item name**. Check both choices with the original three lines.

If prices appear in text order, check the column’s field type. If the sort seems to have no effect, start with deliberately unsorted rows and check for a later rule that sorts the same table again.

### Editing, deleting or duplicating rules

Select the button or list and open **Rules**. Use the rule name to edit, the switch to disable or the copy icon to duplicate the rule. The bin beside a sort entry removes that key. The bin beside the rule removes the entire sort.

### What’s next ![Idea icon](/images/18.png)

Try [Hide / Show column](/platform/rules/tables/hide-show-column/) for a shorter view. If another rule uses the [first matching row](/platform/rules/tables/lookup-value-from-table/), test that lookup after sorting.
