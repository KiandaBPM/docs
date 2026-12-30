---
title: "Set existing file"
typora-root-url: ..\..\..\..\..\static
weight: 5
---

## Introduction

Use **Set existing file** to make a stored document available in a **File** field. Always enter the file path **relative to the data source**. For a SharePoint connection to the root site and a document library named `docs`, enter `/docs/filename.pdf` in **File URL field or text**.

![The SharePoint data source connects to the root site. The docs library contains filename.pdf. FileName is filename.pdf and File URL is /docs/filename.pdf.](/images/existing-sharepoint-location.svg)

### When to use

- **You know where the file is stored.** Use this rule to make it available on a form.
- **The document is already attached and you need a second copy.** Use [Copy file](/platform/rules/files/copy-file/).
- **The user will choose a file from their device.** Use a [File upload control](/platform/controls/input/file-upload/).

You can attach the rule to a field, to a form on submission or to a process on load. Use a button for the first test so you can check the field before and after the rule runs.

## Before you get started

Use an isolated test process in **Administration > Designer**. You need administrator or **Design business process** access to edit it. Check that the configured connection can read the sample file and that the reviewer should have access to it.

1. Check that the [SharePoint data source](/platform/connectors/sharepoint/) connects to the root site. Use a test document library named `docs` for this example.
2. Download [supplier-quote.pdf](/downloads/document-generation/supplier-quote.pdf) and check the **B** marker. Rename the downloaded copy to `filename.pdf` and place it directly in `docs`. Use an empty test location to avoid replacing an existing file.
3. On **Purchase request**, add a [File field](/platform/controls/input/file-upload/) named **Review document**. Under **Save location > Destination**, select the SharePoint location for this example. Check that the field is visible and accepts PDF files.
4. Add a [Button](/platform/controls/actions/button/) named **Find quote**. Leave email and submission actions off this button.

### Work out the relative path

Start at the site the data source connects to. In this example the library is one level below that site, so keep `/docs/` in the path even when you have already selected the library in the File field settings. Omit the site address and any sharing link parameters.

| Where the file is stored | FileName field or text | File URL field or text |
| --- | --- | --- |
| Directly in the `docs` library | `filename.pdf` | `/docs/filename.pdf` |
| In the `Quotes` folder inside `docs` | `filename.pdf` | `/docs/Quotes/filename.pdf` |

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/existing-sharepoint-example.gif">
  <img src="/images/existing-sharepoint-example-still.png" alt="For the root site connection, combine the docs library and filename.pdf to make /docs/filename.pdf." style="max-width:100%;height:auto">
</picture>

*Illustrated path for a file directly in the library.* [Replay the GIF](/images/existing-sharepoint-example.gif) · [View the still](/images/existing-sharepoint-example-still.png)

## How to get started

1. Select **Find quote** in Designer. Choose **Add a rule > File management > Set existing file**.
2. Enter **Show supplier quote** as the **Title**. Use [Edit conditions](/platform/rules/general/conditions/) if only certain requests have a quote.
3. Under **Set File**, expand **Purchase request** and select **Review document**.
4. In **FileName field or text**, enter `filename.pdf`. Include the extension.
5. In **File URL field or text**, enter `/docs/filename.pdf`. If a picker opens while you type, click a blank area of the dialog and check the text.
6. Select **OK**, save the design and reopen the rule to check all three entries. Use **Close** to exit the dialog.

![Set File points to Review document. FileName contains filename.pdf and File URL contains /docs/filename.pdf.](/images/existing-sharepoint-path.jpg)

### Check the document

Open a test request with an empty **Review document** field. Select **Find quote** once. Open the file from **Review document** and check for **B**, supplier code `SUP-002` and a total of EUR 250. Save and reopen the request to check that the reviewer can still open the expected file.

| Symptom | Check |
| --- | --- |
| The field stays empty | Confirm the rule is enabled on the correct button, any conditions match and the connection can access the folder. |
| The filename appears but the file will not open | Verify the extension, spelling and folder names against the stored file. Check the data source’s starting site. For this root site example, include `/docs/` once and keep the leading slash. |
| The wrong quote opens | Check the full location of the original. Files with the same name can be in different folders. |
| The rule works for one person only | Compare access to the record and to the underlying file with your administrator. Keep the original permissions in place while investigating. |

### Editing, deleting or duplicating rules

Select **Find quote** and locate **Show supplier quote** under **Rules**. Select the title to edit it, use the switch to disable it or choose **Duplicate** to copy it. Check the data source and path on the copy. The bin beside the rule removes it.

### User tip ![Target icon](/images/05.png)

Once the fixed example works, you can select [Text box fields](/platform/controls/input/textbox/) for the name and path. For example, use **Quote filename** and **Quote path**. Populate them from a trusted source and check both values on a second request before using the rule with live files.

### What’s next ![Idea icon](/images/18.png)

[Combine the quote with a review PDF](/platform/rules/files/merge-pdf/) or [compare the other file management rules](/platform/rules/files/).
