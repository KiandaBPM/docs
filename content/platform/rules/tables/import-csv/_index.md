---
title: "Import CSV or Excel into Table"
typora-root-url: ..\..\..\..\..\static
weight: 4
---

## Introduction

**Import CSV** loads rows from a CSV file or the first worksheet of an Excel workbook into a Table control. Map the incoming columns to fields in each destination row. Decide whether existing rows should remain before running the import.

**Example — load purchase lines**

A supplier sends three purchase lines. Map the columns to **Description**, **Qty** and **Unit price**. For an `.xlsx` file, put the purchase lines on the **first worksheet**.

> **Check Existing rows behaviour first.** The default, **Override**, replaces the existing rows. Choose **Append** to keep them and add the incoming rows at the end. Repeating an append can add the same items again.

![The table starts with Pens. Override leaves Lamps, Cables and Stands. Append keeps Pens first, followed by those three items.](/images/purchase-import-rows.svg)

*Illustrated example. Both choices use the same file. The difference is whether the existing Pens row stays.*

## When to use

Use a button when the buyer should choose the file and decide when to load it. You can also attach a rule to a field, a form or a process. A process rule runs on load, so use it only if the file is already available and the import should run each time the process loads.

To save the rows to a file instead, use [Export CSV](/platform/rules/tables/export-csv/).

## Before you get started

Open an isolated test process in **Administration > Designer** with **Administrator** or **Design business process** access. Disable notifications and external actions. Use a disposable file and a test table. Check access to the file’s save location.

### Prepare a sample file

Download [purchase-lines.xlsx](/downloads/table-rules/purchase-lines.xlsx) or [purchase-lines.csv](/downloads/table-rules/purchase-lines.csv). Both files contain the same three items and a header row. You can also save the following lines as a plain text file with a `.csv` extension.

```text
Description,Qty,Unit price
Lamps,3,19.95
Cables,2,7.25
Stands,1,30.00
```

### Put the purchase lines on the first worksheet

You can upload an `.xlsx` workbook directly. If a cover or summary sheet comes first, make a copy of the workbook. In the copy, drag the **Purchase lines** tab to the first position and save the workbook. Simply opening the tab leaves the worksheet order unchanged.

For this example, put **Description** in A1, **Qty** in B1 and **Unit price** in C1. Start the items in row 2 with Lamps. Leave out any title rows above the headings.

### Prepare the form

On the **Purchase request** form, add the following controls.

| Control | What to set up |
| --- | --- |
| [Table](/platform/controls/input/table/#build-the-purchase-columns) | Create **Purchase lines** with a text **Description**, an integer **Qty** and a numeric **Unit price** with two decimal places. For an empty start, set **Add first row onload** to **No**. |
| [File](/platform/controls/input/file-upload/) | Outside the table, choose **Controls > Input > File**. Set **Title** to `Purchase file`. Choose a test **Destination**. Set **File extension** to `.xlsx` for the workbook or `.csv` for the CSV examples. Set **Allow uploading multiple files** to **No**. |
| [Button](/platform/controls/actions/button/) | Outside the table, choose **Controls > Actions > Button**. Set **Title** to `Import purchase lines` and click **OK**. |

Check the [rules on the destination fields](/platform/rules/general/multiple-rules/#prevent-infinite-loops) before testing. If a calculation writes back to its own input, break the cycle first.

## How to get started

### Match the file settings

1. Select **Import purchase lines** and choose **Add a rule > Tables > Import CSV**. Set **Title** to `Load supplier lines`.
2. Under **Select the CSV file field**, choose **Purchase request > Purchase file**. This points to the File field. The buyer will choose the actual file on the running form.
3. Set **Num cols. in CSV** to `3` for the three source columns. Leave **CSV separator** at the default comma (`,`) for either sample above. For other CSV files, check the separator in a text editor.
4. Choose **Yes** for **Skip first line?** because both samples have headings. If the first row contains the Lamps order itself, choose **No** to keep that item.

![CSV separator contains a comma, Num cols. in CSV is 3 and Skip first line is set to Yes.](/images/purchase-import-header.jpg)

*Use the separator in the file. For the [semicolon sample](/downloads/table-rules/purchase-lines-semicolon.csv), enter `;` and keep the other two settings.*

### Choose what happens to existing rows

Select **Purchase request > Purchase lines** under **Destination table**. For the first test, choose **Override** on an empty test table. If the table already holds rows that you must keep, choose **Append**.

![Existing rows behaviour is set to Append. CSV Date format shows the DD/MM/YYYY HH:mm hint.](/images/purchase-import-append.jpg)

*This is the setting for keeping a row such as Pens. The purchase file has no dates, so leave CSV Date format empty.*

If a source column contains dates, set **CSV Date format** to match the text in the file. For example, use `DD/MM/YYYY` for `23/04/2027`. Check a date with a day above 12 so a day and month mix-up is easier to spot.

### Map the file columns

Under **Table CSV mapping**, choose the destination on the left and the file column on the right. Complete the first pair and click **Add mapping** twice for the other two.

| Table row field | CSV field or text | Check the Cables row |
| --- | --- | --- |
| **row1 > Description** | **Column 1** | Cables |
| **row1 > Qty** | **Column 2** | 2 |
| **row1 > Unit price** | **Column 3** | 7.25 |

![Description maps to Column 1, Qty to Column 2 and Unit price to Column 3 under Table CSV mapping.](/images/purchase-import-columns.jpg)

*Select the numbered entries in the picker. Typing fixed text supplies that same text on every row. If the supplier changes the column order, update the pairs.*

Leave **[Edit conditions](/platform/rules/general/conditions/)** empty for this exercise. Before clicking **OK**, check all three pairs and the choice of **Override** or **Append**. Save the test design.

### Check the imported rows

1. Open a fresh test form. Under **Purchase file**, use **Browse** to choose the sample that matches the File field’s extension. Wait for the upload to finish.
2. Click **Import purchase lines** once. Check for **Lamps**, **Cables** and **Stands** in that order. The three lines contain **six units** in all. Check that Cables has a quantity of **2** at **7.25** each.
3. To compare the two behaviours, start each test with just one **Pens** row. Use a quantity of **1** and a unit price of **2.50** for Pens. **Override** should leave three rows and **Append** should leave four. Inspect the result without submitting the form.

| What went wrong? | What to check |
| --- | --- |
| An Excel import shows notes or summary figures | Move the data sheet to the first position in a copy of the workbook, save it and upload the copy. |
| The first item is missing or headings appear as data | Check whether the first row contains headings and adjust **Skip first line?** accordingly. |
| Each line appears as one value | Match **CSV separator** to the character between the values. Check **Num cols. in CSV** again. |
| A quantity or price appears in the wrong field | Check the source column positions and the two numeric mappings. |
| An extra row appears | Check **Add first row onload**, whether the table already had rows and how often the button ran with **Append** selected. |

### Editing, deleting or duplicating rules

Select the button and open **Rules**. Use the rule name to edit, the switch to disable or the copy icon to duplicate. Check the source, destination and existing row setting on a copy. The bin beside a mapping removes one pair. The bin beside the rule deletes the rule.

### What’s next ![Idea icon](/images/18.png)

[Export the three columns](/platform/rules/tables/export-csv/) and compare the file with the original, or explore the other [Table rules](/platform/rules/tables/).
