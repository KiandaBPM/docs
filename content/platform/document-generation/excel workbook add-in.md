---
title: "Excel workbook add-in"
weight: 2
typora-root-url: ..\..\..\..\static
---

## Introduction

The **Kianda add-in for Excel** lets you design a reusable workbook template. A smart tag marks the cell where a value from a process record should appear. Plan separate cells for values that occur once and a table for repeated rows.

The [Generate excel workbook rule](/platform/rules/files/generate-excel-document/) uses the template to create the output workbook for a record.

**Example — put purchase lines in a workbook**

Put a supplier code in one cell and the purchase lines in a table. Each request can use the same template, even if the number of items changes.

![Worksheet plan with Supplier code in A2, a smart tag in B2, headings in row 6 and table tags starting in A7.](/images/excel-purchase-layout.svg)

*Plan the positions first. The bracketed names show where the add-in will insert tags.*

## Before you get started

- [Install the Kianda add-in in Excel](/platform/document-generation/#installing-kianda-add-in-to-word-or-excel). Open a blank workbook.
- Choose a process you can access. This example uses **Purchase Request Approval** and the **Purchase request** form. Use the equivalent names in your process.
- Identify a single field such as **Supplier code** and a [Table](/platform/controls/input/table/) such as **Purchase lines**. For the first test use two different items so that a missing row is easy to spot.

![Purchase lines table in Kianda with Description, Qty, Unit price, Line total and Invalid line columns.](/images/excel-purchase-lines.jpg)

*The exercise follows the first four columns. Your table may also include fields such as Invalid line. Check all the columns in the finished copy before sharing it.*

### Using the Kianda Add-in for Excel

1. On the **Home** tab, choose **Show Kianda Taskpane**. Sign in, choose the subscription that contains your process and select **Continue**.
2. Select the **process link** button in the pane (two arrows pointing in opposite directions). Choose **Purchase Request Approval** and expand **Purchase request**.
3. Type the label **Supplier code** in **A2**. Select **B2**, choose the **Supplier code** field in the pane and select **Insert** at the bottom. Check that the tag is in B2.
4. Type **Description**, **Qty**, **Unit price** and **Line total** in **A6** to **D6**. Match the order of the columns in your process.
5. Select **A7**. In the pane, choose the **Purchase lines** table and select **Insert** once. Check that the column tags appear across the row. Leave space below for the items.
6. To add another single value, select its empty cell, choose the field and select **Insert**. Adjust column widths and save the workbook as `PurchaseLines.xlsx`.

![Show Kianda Taskpane on the Excel Home ribbon.](/images/excel-show-pane.jpg)

*Open the pane from Excel to choose the process and form.*

![The Excel add-in shows Population table selected and the Insert button at the bottom of the pane.](/images/excel-field-select.jpg)

*In this smaller example the table is called Population table. Select the table itself.*

![Row 7 of the example template contains City and Population smart tags in adjacent cells.](/images/excel-table-template.jpg)

*One row of tags is enough for the table. The individual cities appear when you generate a workbook.*

### Check the first workbook

Use [Generate excel workbook](/platform/rules/files/generate-excel-document/#how-to-get-started) to upload the saved template and generate a copy. For a request with supplier code `SUP-002`, one microphone at EUR 200 and one stand at EUR 50, check B2 and the two rows starting at A7.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/excel-row-example.gif">
  <img src="/images/excel-row-example-still.png" alt="Headings in row 6 stay in place. The Purchase lines table starts in A7 and produces two example rows for a microphone and a stand." style="max-width:100%;height:auto">
</picture>

*Illustration of the template and expected output for a two-item request.* [Replay the GIF](/images/excel-row-example.gif) · [View the still](/images/excel-row-example-still.png)

- **Only the column names appear.** Check that you opened the generated file. The template shows the tags. If the copy is also missing rows, check the request has items and reinsert the table at A7 using the add-in.
- **A value is out of date.** Generate a fresh copy from the updated record. Compare it with the saved request.
- **A tag is in the wrong cell.** Correct the template, save it and check which version the rule uses before testing again.

### List of field types accessible by Excel add-in

| Kianda control | What to check in Excel |
| --- | --- |
| Text box, List, Number or Date | The field value appears in the tagged cell. Check the formatting of dates and numbers. |
| Table | The template shows column tags. The generated workbook contains values for each row. |
| File | The cell contains the filename. Open the original File field in Kianda to access the attachment. |
| User picker | The cell contains the user’s name. |
| Toggle | The value is **Yes** when on and **No** when off. |

### What's next ![Idea icon](/images/18.png)

[Set up the two File fields and the workbook rule](/platform/rules/files/generate-excel-document/). For a formatted report, see [Word document add-in](/platform/document-generation/word-document-add-in/).
