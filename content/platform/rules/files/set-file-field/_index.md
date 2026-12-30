---
title: "Set existing file"
typora-root-url: ..\..\..\..\..\static
weight: 5
---

## Introduction

Use **Set existing file** to make a document already in storage available in a **File** field. For example, a buyer has saved a quote in the **Quotes** folder. You want the reviewer to open that quote from **Review document** on the purchase request.

Start with the **Destination** of the File field. The help for **File URL field or text** describes a path relative to that destination. The filename includes the extension.

![The destination is Purchases. The relative path is Quotes/supplier-quote.pdf and the filename is supplier-quote.pdf.](/images/existing-file-location.svg)

*The folder you start from determines how much of the path to enter.*

### When to use

- **You know where the file is stored.** Use this rule to make it available on a form.
- **The document is already attached and you need a second copy.** Use [Copy file](/platform/rules/files/copy-file/).
- **The user will choose a file from their device.** Use a [File upload control](/platform/controls/input/file-upload/).

You can attach the rule to a field, to a form on submission or to a process on load. Use a button for the first test so you can check the field before and after the rule runs.

## Before you get started

Use an isolated test process in **Administration > Designer**. You need administrator or **Design business process** access to edit it. Check that the configured connection can read the sample file and that the reviewer should have access to it.

1. Download [supplier-quote.pdf](/downloads/document-generation/supplier-quote.pdf). Open it and look for the **B** marker. In a storage location you can use for testing, place it in a folder named **Quotes** under **Purchases**.
2. On the **Purchase request** form, choose **Controls > Input > File**. Name the field **Review document**. Check that it accepts `.pdf` files.
3. Edit the field and under **Save location > Destination** choose your **Purchases** location. For this example set **Folder structure** to **None**. Keep the field visible.
4. Add a [Button](/platform/controls/actions/button/) from **Controls > Actions > Button** named **Find quote**. Leave email and submission actions off this button.

![Save location in a File field with the Destination button and None selected for Folder structure.](/images/upload-folder-options.jpg)

*Use Destination to check where the field starts. This screenshot shows Kianda Files. Your test location will depend on the storage you configured.*

### Work out the relative path

The same file can have different relative paths. For a file stored at `Purchases/Quotes/supplier-quote.pdf`, compare these two configurations.

| File field destination | File URL field or text |
| --- | --- |
| `Purchases` | `Quotes/supplier-quote.pdf` |
| `Purchases/Quotes` | `supplier-quote.pdf` |

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/existing-path-example.gif">
  <img src="/images/existing-path-example-still.png" alt="Start at Purchases, enter Quotes/supplier-quote.pdf for the path and supplier-quote.pdf for the filename." style="max-width:100%;height:auto">
</picture>

*Illustrated example for a field whose destination is Purchases.* [Replay the GIF](/images/existing-path-example.gif) · [View the still](/images/existing-path-example-still.png)

## How to get started

1. Select **Find quote** in Designer. Choose **Add a rule > File management > Set existing file**.
2. Enter **Show supplier quote** as the **Title**. Use [Edit conditions](/platform/rules/general/conditions/) if only certain requests have a quote.
3. Under **Set File**, expand **Purchase request** and select **Review document**.
4. In **FileName field or text**, enter `supplier-quote.pdf`. Include the extension even if your computer hides it.
5. In **File URL field or text**, enter `Quotes/supplier-quote.pdf` for the first row of the table. Use the **?** beside the setting to check how the path is interpreted.
6. Select **OK**, save the design and reopen the rule to check all three entries. Use **Close** to exit the dialog.

![Set File points to Review document. FileName contains supplier-quote.pdf and File URL contains Quotes/supplier-quote.pdf.](/images/existing-file-path.jpg)

*The first setting selects the field on the form. The last two specify the filename and where to find it.*

![Kianda help beside File URL says the URL is relative to the configured destination of the file control.](/images/existing-file-url-help.jpg)

*Check the starting folder before pasting a path. A browser sharing page may take you to a sign-in screen or a viewer.*

### Check the document

Open a test request with an empty **Review document** field. Select **Find quote** once. Open the file from **Review document** and check for **B**, supplier code `SUP-002` and a total of EUR 250. Save and reopen the request to check that the reviewer can still open the expected file.

| Symptom | Check |
| --- | --- |
| The field stays empty | Confirm the rule is enabled on the correct button, any conditions match and the connection can access the folder. |
| The filename appears but the file will not open | Verify the extension, spelling and folder names against the stored file. Check whether the destination already includes **Quotes**. |
| The wrong quote opens | Check the full location of the original. Files with the same name can be in different folders. |
| The rule works for one person only | Compare access to the record and to the underlying file with your administrator. Keep the original permissions in place while investigating. |

### Editing, deleting or duplicating rules

Select **Find quote** and locate **Show supplier quote** under **Rules**. Select the title to edit it, use the switch to disable it or choose **Duplicate** to copy it. Check the destination on the copy. The bin beside the rule removes it.

### User tip ![Target icon](/images/05.png)

Once the fixed example works, you can select [Text box fields](/platform/controls/input/textbox/) for the name and path. For example, use **Quote filename** and **Quote path**. Populate them from a trusted source and check both values on a second request before using the rule with live files.

### What’s next ![Idea icon](/images/18.png)

[Combine the quote with a review PDF](/platform/rules/files/merge-pdf/) or [compare the other file management rules](/platform/rules/files/).
