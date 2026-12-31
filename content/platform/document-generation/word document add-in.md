---
title: "Word document add-in"
weight: 1
typora-root-url: ..\..\..\..\static
---

## Introduction

The **Kianda add-in for Word** lets you design a document template that combines fixed text and formatting with values from a process record. Use the template for the wording and layout shared by all documents. Insert smart tags wherever the answers should change from one record to the next.

A **Generate Word document** rule uses that template to produce a document for a particular record.

**Example — add a purchase description to a report**

Type **Purchase for** in Word. Use the add-in to insert **Item or service** after it. For a request with **Conference microphones** in that field, the generated copy should show those words after the label.

![The Word template contains the Item or service field. In the generated example, Conference microphones follows the fixed words Purchase for.](/images/word-tag-and-value.svg)

A **smart tag** links a position in the document to a Kianda field. The add-in inserts the tag. The [Generate Word document rule](/platform/rules/files/generate-word-document/) fills it with the value from a particular request.

## Before you get started

- Open Word with the [Kianda add-in installed](/platform/document-generation/#installing-kianda-add-in-to-word-or-excel). You need access to the [add-in](https://marketplace.microsoft.com/en-us/product/wa104381285?tab=overview) and the Kianda subscription containing your process.
- Identify the process, form and fields that hold the values you need. This example uses **Purchase Request Approval > Purchase request**.
- Start a blank Word document. Add a heading, then type **Purchase for**, **Supplier code** and **Payment terms** on separate lines. Leave a space after each label. If someone else maintains the process, agree who will upload the finished template and test it.

### Using the Kianda Add-in for Word

1. On the **Home** tab in Word, select **Show Kianda Taskpane**.
2. Sign in to Kianda, choose the subscription containing the process and select **Continue**.
3. In the Kianda pane, select the **process link** button (two arrows pointing in opposite directions). Choose **Purchase Request Approval**. On the **Fields** tab, expand **Purchase request**.
4. Place the cursor after **Purchase for** in Word. Select **Item or service** in the pane and choose **Insert** at the bottom.
5. Move the cursor after **Supplier code**, select the corresponding field and choose **Insert**. Do the same for **Payment terms**. Format the text in Word.
6. If the request has a [table of purchase lines](#insert-a-table-of-purchase-lines), add it before saving. Save the document as `PurchaseReview.docx`.

![The Show Kianda Taskpane button on the right of the Word Home ribbon.](/images/word-kianda-add-in-button.jpg)

![The process selector is at the top right of the Kianda pane. Company is selected under Request form and Insert is at the bottom left.](/images/word-kianda-field-select.jpg)

*The pane shows an inspection example. To try it with that process, place the cursor after a Company label, choose Request form > Company and select Insert.*

### Insert a table of purchase lines

1. Position the cursor below the purchase details. In the Kianda pane select the **Purchase lines** table and choose **Insert**.
2. Check the column headings and the row beneath them. If Word shows extra rows containing the same tags, delete those extra **rows** in Word. Keep the header and **one data row** containing the tags for each column.
3. Save the template. For a two-line test, enter one microphone at EUR 200 and one stand at EUR 50 on a separate test request. Generate a copy and check that each item appears once with its own quantity and price.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/word-table-rows-example.gif">
  <img src="/images/word-table-rows-example-still.png" alt="Keep the header and one tagged row. In the illustrated output, a microphone and a stand occupy two rows." style="max-width:100%;height:auto">
</picture>

*Illustration of the template and its expected output. The number of purchase lines comes from the request.* [Replay the GIF](/images/word-table-rows-example.gif) · [View the still](/images/word-table-rows-example-still.png)

### List of field types accessible by Word add-in

| Kianda control | What to check in the generated copy |
| :--- | :--- |
| Text box | The entered text, such as a supplier code |
| List | The selected value |
| Number | The value and the decimal places needed for the report |
| Date | The date recorded on the form |
| Table | Each source row and its corresponding column values |
| File | A link to the stored file. Check that the reader has permission to open it. |
| User picker | The selected user's name |
| Toggle | **Yes** when on and **No** when off |

### Example form with all input controls in Kianda

The template below uses all eight controls. The highlighted entries are fields outside the table. The blue header and the single row below it show what to keep for a repeating table. Use **Insert** to create the links in your own document. Typing the bracketed text from this example will only add text.

![Example Word template with highlighted tags for individual fields and a table with one row of tags below the headings.](/images/word-add-in-template.jpg)

### Check the finished template

1. In a test process, prepare two [File fields](/platform/controls/input/file-upload/) called **Review template** and **Review document**. You need administrator or **Design business process** access to edit the design, plus permission to use the file destination.
2. Open **Generate Word document**. Under **Select document template**, select **Review template**. Under **Upload template file**, select **Browse** and upload `PurchaseReview.docx`. Set **Select document destination** to **Review document**. Leave **Convert to PDF?** at **No** for this check.
3. Save the rule and design. Follow the [worked example](/platform/rules/files/generate-word-document/) to generate a copy from a saved test request. Open **Review document** and compare the item, supplier code and terms with the request.

![The Review template field contains PurchaseReview.docx above the Browse button.](/images/word-uploaded-template.jpg)

*This confirms that the template is present. The completed copy belongs in Review document.*

| What went wrong | What to check |
| :--- | :--- |
| A process or field is missing | Check the subscription, process access and expanded form. A field in another form can have a similar label. |
| You see labels or tags where values should be | Check that you opened the generated copy. Verify the source value, reinsert the field with the add-in and upload the revised template. |
| A purchase line repeats | Compare the rows on the request with the template. Keep one tagged data row under the header. |

### What's next ![Idea icon](/images/18.png)

[Generate a review document](/platform/rules/files/generate-word-document/) or prepare a spreadsheet with the [Excel workbook add-in](/platform/document-generation/excel-workbook-add-in/).
