---
title: "Export table as CSV"
typora-root-url: ..\..\..\..\..\static
weight: 5
---

## Introduction

**Export CSV** writes selected table columns to a text file in a **File** field. Each exported row becomes a record in the file. The separator divides the values, and an optional header identifies the columns. Choose the columns and separator to suit the person or system that will read the file.

**Example — export only the requested columns**

A buyer needs the item, quantity and unit price for each purchase line. The table also contains a calculated total and an internal check. Use **Export CSV** to put just the three requested columns in a file on the form.

## When to use

| What does the buyer need? | Choose |
| --- | --- |
| A CSV file in a **File** field for review or a later rule | **Export CSV**, as shown below |
| A download button on the table itself | [Table settings](/platform/controls/input/table/#how-to-edit-the-table-field) > **Enable export to csv** |
| An Excel workbook with a template and formatting | [Generate Excel workbook](/platform/rules/files/generate-excel-document/) |

Choose the trigger to suit the task. This example uses a button so the buyer can check the rows first. A form rule runs on submission and a process rule runs on load. If the rows come from another rule, make sure the table is ready before exporting it.

## Before you get started

Open an isolated test process in **Administration > Designer** with **Administrator** or **Design business process** access. Disable notifications and external actions. On the **Purchase request** form, prepare these controls.

| Control | Set up |
| --- | --- |
| [Table](/platform/controls/input/table/#build-the-purchase-columns) | Name the table **Purchase lines**. Use **Description** for text and **Qty** and **Unit price** for numbers. The example also shows **Line total** and **Invalid line**. |
| [File](/platform/controls/input/file-upload/) | Outside the table, add an empty field titled **Review document**. Choose a test **Destination** the user can write to and read from. Set **Open file behaviour** to **Download**. Keep the original import file in a separate field. |
| [Button](/platform/controls/actions/button/) | Outside the table, choose **Controls > Actions > Button**. Set **Title** to `Export purchase lines` and click **OK**. |

## How to get started

### Select the columns

1. Select **Export purchase lines** and choose **Add a rule > Tables > Export CSV**. Give the rule the **Title** `Create purchase CSV`.
2. Under **Origin table**, choose **Purchase request > Purchase lines**. This reveals the column checklist and the remaining settings.
3. Under **Columns to export**, select **Description**, **Qty** and **Unit price**. Leave **CSV separator** as a comma (`,`) and set **Include header row** to **Yes**.

![Purchase lines is the origin. Description, Qty and Unit price are selected. The separator is a comma and Include header row is Yes.](/images/purchase-export-options.jpg)

*Check the scrollbar beside the list. Only three of the five selected columns fit in this view.*

4. Scroll **inside the checklist**. Clear **Line total** and **Invalid line** if present. Review every other entry and clear any column the recipient should not receive.
5. Under **Destination file field**, choose **Purchase request > Review document**. Leave **[Edit conditions](/platform/rules/general/conditions/)** empty for this exercise. Click **OK** and save the test design.

![The scrolled checklist shows Unit price selected, Line total and Invalid line cleared, and Review document selected as the destination.](/images/purchase-export-file.jpg)

*Unit price is still selected. Clearing the other two checkboxes excludes those values from the file and leaves them in the table.*

Use **Text box**, **Number** and **Date** fields for exported values. Layout controls and action buttons do not supply data columns. [Hiding a column](/platform/rules/tables/hide-show-column/) changes the view on the form. Check the export selection separately.

### Check the file before sharing it

Enter the [three purchase lines](/platform/rules/tables/#try-the-same-purchase-in-each-guide) or [import the sample file](/platform/rules/tables/import-csv/). In the test form, click **Export purchase lines** once. Under **Review document**, select the new file name to download it. Open the file in a text editor and compare it with the [sample CSV](/downloads/table-rules/purchase-lines.csv).

| Description | Qty | Unit price |
| --- | ---: | ---: |
| Lamps | 3 | 19.95 |
| Cables | 2 | 7.25 |
| Stands | 1 | 30.00 |

Check for one header row and three data rows. The Cables row should contain **2** and **7.25**, the price of one cable. The line total **14.50** and the internal check should be absent. Compare values even if the number of trailing zeros differs.

If the receiving system expects data from the first line, set **Include header row** to **No**. When [importing that file](/platform/rules/tables/import-csv/#match-the-file-settings), set **Skip first line?** to **No** too. Otherwise the first item will be lost on import.

### If Excel shows one column

A CSV file can use a semicolon (`;`) between values. If Excel expects a different separator, a whole line such as `Cables;2;7.25` can appear in one cell. Check the separator in a text editor first.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/purchase-export-separator.gif">
  <img src="/images/purchase-export-separator-still.png" alt="Selecting Semicolon splits Cables, 2 and 7.25 into the Description, Qty and Unit price columns." style="max-width:100%;height:auto">
</picture>

*Illustrated example. Changing the delimiter in the preview separates the values without changing the file.* [Replay the GIF](/images/purchase-export-separator.gif) · [View the still](/images/purchase-export-separator-still.png)

1. Download the [semicolon example](/downloads/table-rules/purchase-lines-semicolon.csv). In Excel for Windows, choose **Data > From Text/CSV**, select the file and click **Import**.
2. Set **Delimiter** to **Semicolon**. Check for three columns in the preview. For the original comma file, select **Comma**.
3. Check that the price of Cables is **7.25** before choosing **Load**. If the columns are correct but the amounts are wrong, check how the spreadsheet reads decimal points. See [Microsoft’s text and CSV import instructions](https://support.microsoft.com/en-us/excel/get-started/import-or-export-text-txt-or-csv-files).

### Use the file in a later rule

To allow export only after approval, use **Edit conditions** to check a status field on the form. This controls whether the whole rule runs. Use **Columns to export** to control which fields appear in the file.

For an email attachment, place **Export CSV** before **[Send email](/platform/rules/communications/send-email/#attachments)**. Choose **Review document** as the attachment. Keep delivery disabled while checking the file and [rule order](/platform/rules/general/multiple-rules/).

- **No file appears.** Check that the button rule is enabled, its conditions are met and the destination is the intended File field. Check the user’s access to its save location.
- **Unexpected columns appear.** Check the **Origin table** selection and scroll through the entire checklist. Generate a fresh test file and inspect the headings again.

### Editing, deleting or duplicating rules

Select the button and open **Rules**. Use the rule name to edit, the switch to disable, the copy icon to duplicate or the bin to delete the rule. On a copy, check both the column selection and the destination.

### What’s next ![Idea icon](/images/18.png)

Try [Import CSV](/platform/rules/tables/import-csv/) on an empty test table or compare the other [Table rules](/platform/rules/tables/).
