---
title: "Convert to PDF"
typora-root-url: ..\..\..\..\..\static
weight: 2
---

Use **Convert to PDF** to turn an existing Word file (`.doc` or `.docx`) into a PDF in a separate File field. Start by opening the Word file. If it still contains blank labels or template tags, finish generating the document first.

## When to use

![If you have a finished Word file, convert Review document into Review PDF. If you have a template, use Generate Word document with its PDF option and put the result in Review document.](/images/pdf-two-routes.svg)

- **You already have a completed Word file.** Follow this guide. A requester can open the Word copy, check it and select **Create PDF** when ready.
- **You have a blank template and only need the PDF.** Use [Generate Word document](/platform/rules/files/generate-word-document/) with **Convert to PDF?** set to **Yes**. Check that the selected destination accepts PDF files. You can skip the separate conversion rule.

You can attach the rule to a field, a form or a process. A button gives the user control over when to convert. A form rule runs on submission and a process rule runs on load. Consider what happens if someone reopens a request. See [Multiple rules](/platform/rules/general/multiple-rules/).

## Before you get started

Open a test process in **Administration > Designer** with **Administrator** or **Design business process** access. On **Purchase request**, add or identify these [File fields](/platform/controls/input/file-upload/). Keep both visible for the test.

| File field | What it holds |
| :--- | :--- |
| **Review document** | One completed Word file. Open it and check the purchase details. |
| **Review PDF** | The destination for the new PDF. Start with an empty field and check that it accepts `.pdf` files. |

If your process also generates the Word file, keep **Review template** as a third, separate field. Leave conversion off in **Generate Word document** so **Review document** contains a Word file for this rule.

## How to get started

1. On the form, choose **Controls > Actions > [Button](/platform/controls/actions/button/)**. Name the button **Create PDF** and select it. Keep email and submission actions off this button for the first test.
2. Select **Add a rule > File management > Convert to PDF**. Set **Title** to **Create review PDF**. Use **Edit conditions** if conversion should run only for certain requests. See [Conditions](/platform/rules/general/conditions/).
3. Under **Action**, open **Convert Word File**. Expand **Purchase request** and choose **Review document**, the field with the completed copy.

![The source picker lists Review template and Review document under Purchase request. Choose Review document.](/images/pdf-pick-file.jpg)

*If these are the only two fields in your template-based process, close the dialog and add Review PDF to the form. Reopen or add the rule and select the source again.*

![Convert Word File contains Review document. Converted PDF File is still empty on the right.](/images/pdf-choose-source.jpg)

*The source is selected. The destination on the right is still empty.*

4. In **Converted PDF File**, choose **Purchase request > Review PDF**.
5. Check that the two fields are different. Select **OK** and save the design.

### Check the result

1. Open a saved test request. Upload a completed Word file to **Review document** or generate one from the template. Check a value you can recognise, such as supplier code **SUP-002**.
2. Select **Create PDF** once. Look for a new file ending in `.pdf` in **Review PDF**.
3. Open that PDF. Compare the supplier code, totals, table rows and page breaks with the Word document. If an approver needs to open the stored copy, check access as that reader before sharing the link.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/pdf-result-example.gif">
  <img src="/images/pdf-result-example-still.png" alt="The original example has a .docx in Word file. After conversion, Converted PDF file holds a separate .pdf." style="max-width:100%;height:auto">
</picture>

*Before and after in an earlier Kianda example. Word file corresponds to Review document and Converted PDF file to Review PDF.* [Replay the GIF](/images/pdf-result-example.gif) · [View the still](/images/pdf-result-example-still.png)

### Troubleshoot conversion

| Symptom | First check |
| :--- | :--- |
| The source is missing from the picker | Check the form and the field type. Both selectors need File fields. |
| The button produces no PDF | Check that the source opens as a Word file. Inspect the rule switch, conditions and [Rule diagnostics](/troubleshooting/rule-diagnostics/). If the button performs validation, resolve any validation errors first. |
| The PDF contains empty tags | Open the source. If it is the blank template, select the completed Word field and try again with an empty test destination. |
| The PDF shows an older request | Check the file already in the destination and its [replacement settings](/platform/controls/input/file-upload/#control-replacement-and-removal). Use a fresh test record to isolate the conversion. |

### Editing, deleting or duplicating rules

Select the button, form or process that owns the rule. Under **Rules**, select the rule title to edit it or use the switch to disable it. Use **Duplicate** to copy a rule and check the new conditions and destination before enabling it. Use the **bin** to remove an unwanted rule. Save the design after making changes.

### User tip ![Target icon](/images/05.png)

Choose the storage location on **Review PDF** itself. Open the field with the pen and select **Destination**. Check the folder and write access there if the source opens but the PDF cannot be stored.

### What’s next ![Idea icon](/images/18.png)

For email, select **Review PDF** in [Attachments](/platform/rules/communications/send-email/#attachments) and check the attachment before sending. See [File management rules](/platform/rules/files/) for other file actions.
