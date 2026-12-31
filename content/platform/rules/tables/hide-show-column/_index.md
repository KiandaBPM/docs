---
title: "Hide or Show table column"
typora-root-url: ..\..\..\..\..\static
weight: 12
---

## Introduction

**Hide / Show column** changes the visibility of one or more columns across a table. Use it when the user needs a simpler view of the same rows. The values remain in the table. Use the appropriate access settings for confidential information.

**Example — simplify the view on a phone**

A buyer checking quantities on a small screen wants to put prices out of the way. Use **Hide / Show column** to hide **Unit price** and **Line total** together. A second button can bring both back so the buyer can check the amounts.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/lines-column-example.gif">
  <img src="/images/lines-column-example-still.png" alt="All three purchase lines first show quantities, unit prices and totals. The compact view keeps Description and Qty. Showing the two price columns restores the full view." style="max-width:100%;height:auto">
</picture>

*Illustrated example. The compact view shows just Description and Qty. Show prices restores both amount columns.* [Replay the GIF](/images/lines-column-example.gif) · [View the still](/images/lines-column-example-still.png)

## When to use

Choose a fixed action when a button promises a specific view. Use **Toggle visible** when one button should switch a column back and forth.

| Action | If the column starts visible | If the column starts hidden |
| --- | --- | --- |
| **Hide** | Becomes hidden | Stays hidden |
| **Show** | Stays visible | Becomes visible |
| **Toggle visible** | Becomes hidden | Becomes visible |

Use this rule to change the layout. For confidential data, configure [access permissions](/security/process-level-security/) separately and test with the intended user roles. Hiding a column alone is insufficient to restrict access.

## Before you get started

Open an isolated test process in **Administration > Designer** with **Administrator** or **Design business process** access. Disable notifications and external actions. Start with **Description**, **Qty**, **Unit price** and **Line total** visible in the [Purchase lines table](/platform/controls/input/table/#build-the-purchase-columns).

Select the form outside the table. Use **Controls > Actions > [Button](/platform/controls/actions/button/)** to add two buttons, **Check quantities** and **Show prices**. Keep the buttons outside the columns that will disappear.

## How to get started

### Hide two columns together

1. Select **Check quantities** and choose **Add a rule > Tables > Hide / Show column**. Give the rule the **Title** `Hide purchase amounts`.
2. Under **Select a table to hide / show columns from**, choose **Purchase request > Purchase lines**. Click **Add**.
3. In the left box, choose **row1 > Unit price**. In the dropdown beside it, choose **Hide**.
4. Click **Add** again. Choose **Line total** and **Hide** on the second line. Leave **[Edit conditions](/platform/rules/general/conditions/)** empty for the exercise. Click **OK**.

![Purchase lines is selected. Unit price and Line total each have a separate Hide setting.](/images/lines-column-hide.jpg)

*Each entry targets an entire column. Select both amounts so the compact view shows just the item and quantity.*

### Bring the columns back

1. Select **Show prices**. Add another **Hide / Show column** rule and name it `Show purchase amounts`.
2. Select the same table and add the same two columns. Choose **Show** for **both** entries. Click **OK** and save the test design.
3. Enter the [three purchase lines](/platform/rules/tables/#try-the-same-purchase-in-each-guide). Click **Check quantities** twice. Only **Description** and **Qty** should be visible among the four example columns after either click.
4. Click **Show prices** twice. Both amount columns should stay visible. Check that Cables still shows a quantity of **2** at **€7.25** each and a line total of **€14.50** if you configured the [line calculation](/platform/controls/input/table/#calculate-the-edited-row).

### Switch one column with a single button

For a single switch, add a separate button called **Toggle unit price**. Add **Hide / Show column**, select **Purchase lines**, click **Add** and choose **Unit price > Toggle visible**. Click **OK** and save.

![Unit price is the only selected column and its dropdown is set to Toggle visible.](/images/lines-column-toggle.jpg)

*Start with prices visible. The first click hides Unit price and the second brings it back. Line total stays visible throughout.*

If you use **Toggle visible** on two columns that start in opposite states, one becomes visible as the other disappears. Use **Hide** for both or **Show** for both when they must end in the same state.

### Check the result

- **One price column remains.** Check that the rule contains two entries and that both dropdowns use the same action.
- **The view changes back immediately.** Check for a second rule on the button and any later visibility rules on the form.
- **The buyer cannot complete a required value.** Show the column again. Check field requirements and the point at which the buyer enters the amount. Test the form with an incomplete line before making the compact view the starting view.

### Editing, deleting or duplicating rules

Select the button and open **Rules**. Use the rule name to edit, the switch to disable or the copy icon to duplicate. When copying a hide rule to the restore button, change every entry to **Show**. The bin beside a column removes it from the rule. The bin beside the rule removes the rule from the design.

### What’s next ![Idea icon](/images/18.png)

Compare [Sort table](/platform/rules/tables/sort-table/) for changing the row order or return to [Table rules](/platform/rules/tables/).
