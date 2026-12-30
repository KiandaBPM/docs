---
title: "Document generation"
weight: 9
typora-root-url: ..\..\..\..\static
---

Use **document generation** to turn a Kianda record into a report or workbook. You design the template in Word or Excel. A rule in Kianda fills a copy with values from the record that runs the rule.

For example, the person approving a purchase may want a short review to sign off, while the buyer needs a worksheet with one row per item. Both can use data from the same **Purchase request** form.

![Use the Word add-in and Generate Word document for a report, or the Excel add-in and Generate excel workbook for line items.](/images/document-template-choice.svg)

*Choose the format of the finished copy before you build the template.*

| I need to… | Prepare the template | Configure the process |
| --- | --- | --- |
| Share a formatted review | [Word document add-in](/platform/document-generation/word-document-add-in/) | [Generate Word document](/platform/rules/files/generate-word-document/) |
| Analyse line items | [Excel workbook add-in](/platform/document-generation/excel-workbook-add-in/) | [Generate excel workbook](/platform/rules/files/generate-excel-document/) |

If you already have the files, you can [convert a supported file to PDF](/platform/rules/files/convert-to-pdf/) or [combine PDFs into a review pack](/platform/rules/files/merge-pdf/).

## Installing Kianda Add-in to Word or Excel

You need a Kianda subscription, access to the process you want to use and permission to use Office add-ins. Install the [Kianda add-in](https://marketplace.microsoft.com/en-us/product/wa104381285?tab=overview) in the application where you will create the template.

1. Open a blank document in Word or a blank workbook in Excel. Select **Home > Add-ins** or **File > Get Add-ins**, depending on your version. Some ribbons show **Insert > Get Add-ins**.
2. Check **My Add-ins** first. If Kianda is missing, choose **More Add-ins**, open the **Store** if needed and search for **Kianda**.
3. Choose **Add** and review the prompt. Select **Continue** if prompted and your organisation allows the installation.
4. On **Home**, select **Show Kianda Taskpane**. Sign in to Kianda, choose the subscription that contains your process and select **Continue**.

![Show Kianda Taskpane at the right of the Home ribbon in Word.](/images/word-kianda-add-in-button.jpg)

*Word shows the task pane button on Home. The [Excel walkthrough](/platform/document-generation/excel-workbook-add-in/) shows the equivalent button in Excel.*

**Cannot find Kianda?** Check [Microsoft’s add-in instructions](https://support.microsoft.com/en-gb/office/add-ins/view-manage-and-install-add-ins-for-excel-powerpoint-and-word) for your version. If the Store is unavailable, ask your Microsoft 365 administrator how your organisation provides add-ins. If the pane opens but your process is missing, check the selected subscription and your access to that process.

## Before you begin using the Kianda add-in for Word or Excel

Choose a test process with a form and at least one populated field. You will need a designer who can add a rule to the process and two [File fields](/platform/controls/input/file-upload/) to hold the template and the generated copy.

<span id="heading"></span>

### Plan a template outline

Type the fixed parts of the document, such as a heading, the label **Supplier code** and column headings. Leave a space or cell beside each label for the value that changes.

Use the process link button in the Kianda pane to choose a process. Expand the form, position the cursor or select a cell, choose the field and select **Insert**. The add-in creates a **smart tag** that connects that position to the field. Typing a label or copying bracketed text does not make that connection.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/template-value-example.gif">
  <img src="/images/template-value-example-still.png" alt="The Supplier code smart tag in the Excel template becomes SUP-002 in the copy generated for this request." style="max-width:100%;height:auto">
</picture>

*Illustration of one field in the template, the record and the finished workbook.* [Replay the GIF](/images/template-value-example.gif) · [View the still](/images/template-value-example-still.png)

Save the template, then use the corresponding rule above to generate a copy from your test record. Open the **destination** file and compare the value with the form. If the tag is still visible, check which file you opened and how the tag was inserted.

### What’s next ![Idea icon](/images/18.png)

Try [building a workbook with repeating purchase lines](/platform/document-generation/excel-workbook-add-in/#using-the-kianda-add-in-for-excel), or [create a purchase review in Word](/platform/document-generation/word-document-add-in/).
