---
title: "Generate Word document"
typora-root-url: ..\..\..\..\..\static
weight: 3
---

## Introduction

Use **Generate Word document** to fill a Word template with values from a process. For a purchase review, keep the blank template in **Review template** and send the completed copy to **Review document**. The first file proves you have a template. Open the second to check that the purchase details came through.

![Review template and the stored purchase details feed Generate Word document. Review document holds the copy to check before sending.](/images/word-review-destination.svg)

## When to use

Choose this rule when each request needs the same layout with different values. You can also convert the result to PDF in the same rule.

For this example, a **Generate review copy** button lets the requester check the document before anyone receives it. A rule on a form runs on submission. A process rule runs on load, so consider what should happen when someone reopens a request. See [Multiple rules](/platform/rules/general/multiple-rules/) for how the trigger affects execution.

## Before you get started

Use an isolated test process in **Administration > Designer**. You need administrator or **Design business process** access to edit it, access to the relevant form in the [Kianda Word add-in](/platform/document-generation/word-document-add-in/) and permission to use the chosen file storage.

### Prepare two File fields

1. On the **Purchase request** form, add two [File controls](/platform/controls/input/file-upload/) from **Controls > Input > File**.
2. Name the first **Review template** and allow `.docx` files. Name the second **Review document**. Check any file type restrictions on the destination for Word and, if required, PDF.
3. Keep both fields visible while testing. Add **Controls > Actions > [Button](/platform/controls/actions/button/)** and call it **Generate review copy**. Leave email and submission actions off this button for the first test.

### Insert the fields in Word

Create a Word document with a heading and a label for each value. Leave room after each label for a **smart tag**, the field reference inserted by the add-in.

1. In Word, open the **Kianda Add-in** on the **Home** tab. Sign in, choose the subscription containing your test process and select **Continue**.
2. In the Kianda pane, open the process list using the process link button. Choose **Purchase Request Approval** and the **Purchase request** form, or the equivalent in your design.
3. Place the cursor after the first label, select the field in the pane and choose **Insert**. Repeat for each row below. Use the add-in even if you already have the bracketed expressions from an email.
4. Save the template as `PurchaseReview.docx`.

| Insert this field | Name in this example | Value to check in the completed copy |
| :--- | :--- | :--- |
| Item or service | `itemOrService` | Conference microphones |
| Requested by | `requestedBy` | Demo requester |
| Estimated cost (EUR) | `estimatedCostEUR` | 250.00 |
| Supplier code | `supplierCode` | SUP-002 |
| Payment terms | `paymentTerms` | 14 days |
| Contact email | `contactEmail` | `sales@birch.example` |

Use the supplier details stored on the purchase request. A fresh directory lookup could give an older request today’s payment terms.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/word-check-example.gif">
  <img src="/images/word-check-example-still.png" alt="Compare supplier code SUP-002 and payment terms of 14 days with the two matching fields in the expected copy." style="max-width:100%;height:auto">
</picture>

*Illustration of the expected result. The final check is to open the file Kianda creates.* [Replay the GIF](/images/word-check-example.gif) · [View the still](/images/word-check-example-still.png)

## How to get started

1. Select **Generate review copy** in Designer. Choose **Add a rule > File management > Generate Word document**. Check that the rule belongs to the button.
2. Enter **Build purchase review** as the **Title**. Use **Edit conditions** if the copy should only be generated when the supplier details are present. See [Conditions](/platform/rules/general/conditions/).
3. Under **Select document template**, choose **Purchase request > Review template**. Under **Upload template file**, choose **Browse** and upload `PurchaseReview.docx`. Check the filename.
4. Under **Select document destination**, choose **Purchase request > Review document**. Leave **Convert to PDF?** set to **No** for the first test.
5. Check both selections after uploading. Select **OK**, save the draft and reopen the rule to confirm the settings.

![The source on the left holds PurchaseReview.docx. The destination on the right is Review document and Convert to PDF is set to No.](/images/word-review-files.jpg)

*Browse uploads the source template. The destination on the right tells the rule where to put the result.*

### Check the generated copy

1. Open a test request. Enter the example details, choose **Birch AV Demo** and check the total. Two microphones at EUR 125 each should give EUR 250.00.
2. Check that **Review template** contains the template. Note any files already in **Review document**. Select **Generate review copy** once.
3. Look for a new file in **Review document**. Download and open it. Compare all six values with the table. If only the template is available, stop here and check the settings below.
4. If you also need a PDF, set **Convert to PDF?** to **Yes**, save and repeat on a fresh test request. Open the PDF and check the figures, page breaks and any repeating rows before attaching it to an email.

### If the file is missing or incorrect

| What you see | Check next |
| :--- | :--- |
| The template disappears when you reopen the draft | Reopen the rule. Check the source field, uploaded filename and file type restrictions. |
| A message says the file already exists | Check the destination, folder and naming options. Test with a new name before changing overwrite settings. |
| The button runs but there is no separate download | Check the rule switch, conditions and destination. If you tried an unsaved preview, repeat with an add-in template on a saved test record. Record the version and exact error for [troubleshooting](/troubleshooting/rule-debugger/). |
| The document opens with missing or old values | Compare the fields on the request with the selected form in Word. Reinsert a suspect tag and test with a different value. |
| The reviewer receives a blank template | Check the attachment in [Send email](/platform/rules/communications/send-email/#attachments). Choose **Review document** and verify its contents before sending. |

### Editing, deleting or duplicating rules

Select the button and find **Build purchase review** under **Rules**. Select the title to edit it, use the switch to disable it, or use **Duplicate** to copy it. Check the destination and conditions on the copy before enabling it. The bin removes the rule.

### User tip ![Target icon](/images/05.png)

Open the destination File field’s settings. Under **File name options**, choose **Original file name**, **Auto generated** or **From form field**. For the last option, set **File name field**. Several requests can have the description “Conference microphones”. Choose a value that distinguishes requests and check **Folder structure** where available.

![Upload and file handling settings with Allow file override set to No and Allow uploading multiple files set to Yes.](/images/word-override-settings.jpg)

*Check both file override and multiple uploads. Test a second generation with disposable files before deciding how to handle existing copies.*

Once the test passes, you can move supporting fields to a utility panel to simplify the form. Review [panel and button security](/security/process-level-security/#panel-and-button-security) and storage permissions separately. Hiding a field alone does not establish who can change the file.

### What’s next ![Idea icon](/images/18.png)

[Attach the checked copy to an email](/platform/rules/communications/send-email/#attachments). To convert an existing file separately, see [Convert to PDF](/platform/rules/files/convert-to-pdf/) and the other [File management rules](/platform/rules/files/).
