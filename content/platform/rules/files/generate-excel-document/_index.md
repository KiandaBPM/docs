---
title: "Generate excel workbook"
typora-root-url: ..\..\..\..\..\static
weight: 4
---

## Introduction

Use **Generate excel workbook** to create a spreadsheet from one Kianda record. In this example a buyer chooses **Generate purchase workbook** and opens a copy showing the supplier code and a row for each purchase item.

![The source File field is Workbook template, which holds PurchaseLines.xlsx. The destination File field is Purchase workbook, which receives the completed copy.](/images/workbook-file-roles.svg)

*Give each File field a distinct name so that you can tell which file to upload and which to open.*

## When to use

Choose this rule when the layout stays the same and the values or number of rows change between requests. To prepare the layout, use the [Excel workbook add-in](/platform/document-generation/excel-workbook-add-in/).

You can attach the rule to a field, to a form on submission or to the process on load. For the first test use a separate button so you can check the request before generating a file.

## Before you get started

Use an isolated test process in **Administration > Designer**. You need administrator or **Design business process** access to edit it and permission to use the chosen file storage.

1. Prepare `PurchaseLines.xlsx` in Excel. Insert a **Supplier code** smart tag in **B2** and the **Purchase lines** table starting in **A7**. See the [template steps](/platform/document-generation/excel-workbook-add-in/#using-the-kianda-add-in-for-excel).
2. On the **Purchase request** form, add two [File fields](/platform/controls/input/file-upload/) from **Controls > Input > File**. Name them **Workbook template** and **Purchase workbook**. Check that both allow `.xlsx` files and that the destination is writable. Keep them visible during testing.
3. Add a [Button](/platform/controls/actions/button/) from **Controls > Actions > Button**. Call it **Generate purchase workbook**. Leave email, submission and other file actions off this button for the first test.

## How to get started

1. Select **Generate purchase workbook** in Designer. Choose **Add a rule > File management > Generate excel workbook**.
2. Enter **Create purchase workbook** as the **Title**. If the rule should run only for certain requests, use [Edit conditions](/platform/rules/general/conditions/).
3. Under **Excel workbook template**, expand **Purchase request** and choose **Workbook template**. Look for **Upload template file** below the selector.
4. Choose **Browse**, upload `PurchaseLines.xlsx` and check the displayed filename.
5. Under **Generated workbook destination**, select **Purchase request > Purchase workbook**. Check that the source and destination are different.
6. Select **OK**, save the draft and reopen the rule to check both selections and the template filename. Use **Close** to exit the dialog.

![Excel workbook template selector with Purchase request and the option to add a field.](/images/workbook-file-picker.jpg)

*Expand the form to choose your existing File field. The + Add option is for creating a field.*

![Upload template file shows a Browse button after a field has been chosen.](/images/workbook-upload-file.jpg)

*Use Browse here to upload the mapped workbook.*

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/workbook-source-example.gif">
  <img src="/images/workbook-source-example-still.png" alt="Selecting an empty File field reveals Browse. A different field already contains PurchaseReview.docx, which is unsuitable for the Excel rule." style="max-width:100%;height:auto">
</picture>

*Kianda dialog examples. The fields here belong to a Word exercise. Use your own Workbook template field for Excel.* [Replay the GIF](/images/workbook-source-example.gif) · [View the still](/images/workbook-source-example-still.png)

### Check the finished workbook

1. Open a saved test request with supplier code `SUP-002`. Add one microphone at EUR 200 and one stand at EUR 50 if the request has no items. Save and reopen the request to check both lines.
2. Start with an empty **Purchase workbook** field. Select **Generate purchase workbook** once. Download the file that appears in **Purchase workbook**.
3. Open it in Excel. For the [example layout](/platform/document-generation/excel-workbook-add-in/), check **B2** for `SUP-002`. Check rows **7** and **8** for the microphone and the stand. The two line totals should add up to EUR 250.
4. Open **Workbook template** separately. You should still see the smart tags there. Keep this template for the next request.

### If the workbook is missing or incorrect

![A File field called Review template already shows PurchaseReview.docx under Upload template file in the Excel rule.](/images/workbook-source-check.jpg)

*This is a mismatch. A field named Review template already contains a Word document. Leave that file in place and select the dedicated Excel template field.*

| What you see | What to check |
| --- | --- |
| No **Browse** button | Check that a File field is selected under **Excel workbook template**. |
| A `.docx` file is listed | Check the selected field before changing anything. Use a separate field for `PurchaseLines.xlsx`. |
| No file in the destination | Check the button, the rule switch and conditions. If validation runs and fails, execution stops before normal rules. Then check the destination’s file restrictions and storage permissions. |
| A file opens but still shows tags or misses items | Check that you opened the destination. Compare the saved request with the [table mapping](/platform/document-generation/excel-workbook-add-in/#check-the-first-workbook) and check which template version you uploaded. |

### Editing, deleting or duplicating rules

Select the button and find **Create purchase workbook** under **Rules**. Select the title to edit it, use the switch to disable it or choose **Duplicate** to copy it. Check the copy’s conditions and destination. The bin removes the rule.

### User tip ![Target icon](/images/05.png)

After testing, you can move the template field to a [utility panel](/platform/controls/layout/panel/) to simplify the form. Review [panel and button security](/security/process-level-security/#panel-and-button-security) and storage permissions separately. Leave the finished workbook accessible to the people who need it.

### What’s next ![Idea icon](/images/18.png)

Check [rule order](/platform/rules/general/multiple-rules/) before using the workbook in another action. See [File management rules](/platform/rules/files/) for other ways to work with files.
