---
title: "Copy table rows"
typora-root-url: ..\..\..\..\..\static
weight: 6
---

## Introduction

**Copy table rows** creates rows in a destination table from selected rows of a source table. Choose the rows with a filter and the values with column mappings. The original rows stay in place. Check the destination before repeating a copy to avoid unwanted duplicates.

**Example — send selected lines for review**

A buyer wants a second team to review lines with fewer than three units. Use **Copy table rows** to send **Description** and **Qty** to **Review lines**. Keep all three original rows and their unit prices in **Purchase lines**.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/rows-copy-example.gif">
  <img src="/images/rows-copy-example-still.png" alt="Purchase lines keeps Lamps, Cables and Stands. Review lines receives Cables with quantity 2 and Stands with quantity 1, without unit prices." style="max-width:100%;height:auto">
</picture>

*Illustrated example. Two rows match. Only the two mapped columns go to the review table.* [Replay the GIF](/images/rows-copy-example.gif) · [View the still](/images/rows-copy-example-still.png)

## When to use

Use **Copy table rows** to create a line for each matching source row. Use [Add table row](/platform/rules/tables/add-table-row/) when one click should create a single new line from fixed values or other form fields.

You can choose the same table as both source and destination. Use that option only if you intend to create extra rows in the source. For a separate review list, choose two different tables.

## Before you get started

Open an isolated test process in **Administration > Designer** with **Administrator** or **Design business process** access. Disable notifications and external actions. On the purchase form, prepare two [tables](/platform/controls/input/table/).

| Table | Columns | Starting rows |
| --- | --- | --- |
| **Purchase lines** | Description (text), Qty (number), Unit price (number) | [Lamps 3, Cables 2, Stands 1](/platform/rules/tables/#try-the-same-purchase-in-each-guide) |
| **Review lines** | Description (text), Qty (number) | None. Set **Add first row onload** to **No**. |

## How to get started

1. Select the form outside both tables. Choose **Controls > Actions > [Button](/platform/controls/actions/button/)**. Set **Title** to `Copy small orders` and click **OK**.
2. Select the button and choose **Add a rule > Tables > Copy table rows**. Enter `Copy small orders for review` for **Title**. Leave **[Edit conditions](/platform/rules/general/conditions/)** empty for this exercise.
3. Set **Table to copy rows from** to **Purchase lines**. Set **Table to copy rows to** to **Review lines**.

![The source box contains Purchase lines. The empty destination box on the right is where you select Review lines.](/images/rows-copy-source.jpg)

*Halfway through the selection. Choose the destination on the right to reveal the row conditions and mapping.*

### Select which rows to copy

4. Open **Copy row conditions** and select **Add a conditions group**. Choose **Qty** under **row1**, set the comparison to **Less than**, type `3` and click **OK**. Check for **(Qty Less than 3)** under the button.

**Copy row conditions** tests each source row. Leave it empty to include all source rows. Use **Edit conditions** at the top only if the entire operation depends on another condition, such as a form's review status.

### Map the columns

5. Under **Column mapping**, click **Add mapping**. In **Field or text**, search for **Description** and select it under **Purchase lines > row1**. Under **To table**, select **Description** in **Review lines**.
6. Click **Add mapping** again. Select the source **Qty** on the left and the destination **Qty** on the right. Leave **Unit price** out of the mapping. Use the red bin to remove an unwanted pair.

![Copy row conditions shows Qty Less than 3. Column mapping pairs the source row’s Description and Qty with the corresponding destination columns.](/images/rows-copy-columns.jpg)

*Close-up of the mapping controls. Each source field on the left supplies one destination column on the right. The **row1** label identifies a row field in the picker. The test applies to each source row.*

7. Check the two table names, the filter and both pairs. Click **OK** and save the test design. Open a test form with the three purchase lines and an empty review table. Click **Copy small orders** once.

### Check the result

| Source line | Qty Less than 3 | What appears in Review lines |
| --- | --- | --- |
| Lamps, 3 at €19.95 | No | No Lamps row |
| Cables, 2 at €7.25 | Yes | Cables, 2 |
| Stands, 1 at €30.00 | Yes | Stands, 1 |

Confirm that **Purchase lines** still has three rows and **Review lines** has two. If the source has a [request total](/platform/rules/tables/aggregate-table/), it should stay at **€104.35**. Check both descriptions and quantities. If the destination field contains the word `Description` in every row, reopen **Field or text** and select the source field from the picker. Typed text is a fixed value.

### Check unexpected results

- **The mapping is missing.** Select both tables first, expand **Column mapping**, then click **Add mapping**.
- **All three rows were copied.** Look for **Qty Less than 3** under **Copy row conditions**. A check under **Edit conditions** alone does not filter individual rows.
- **An extra blank line appears.** Inspect **Review lines** before the click. Check **Add first row onload** on the destination.
- **The button can run again.** Test a second click with disposable data and check the existing destination rows. If the review should happen only once, restrict the button or rule to that stage of the process.

### Editing, deleting or duplicating rules

Select **Copy small orders** and open **Rules**. Click the rule name to edit it, use its switch to disable it or the copy icon to duplicate it. After changing either table, check the filter and remap the columns. The bin beside the rule removes the whole rule.

### What’s next ![Idea icon](/images/18.png)

Compare [Clear table rows](/platform/rules/tables/clear-table-rows/) to see what the same filter removes, or explore [Table rules](/platform/rules/tables/).
