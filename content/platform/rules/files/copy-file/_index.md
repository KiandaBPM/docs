---
title: "Copy file"
typora-root-url: ..\..\..\..\..\static
weight: 1
---

## Introduction

Use **Copy file** to copy a document from one File field to another. Before you set the rule, check what the second field already contains. **Override** replaces the file there. **Append** keeps the existing file and adds the copy.

![With purchase review A in the source and supplier quote B in the destination, Override leaves A in the destination. Append keeps both B and A.](/images/copy-file-comparison.svg)

*The examples start from the same two files on separate test records.*

## When to use

Copy a review template into a working document field or give another form a copy of a completed review. The fields can use different data sources, such as a configured [File System connector](/platform/connectors/file-system/) and SharePoint.

- If you have a path to an existing document instead of a source File field, see [Set existing file](/platform/rules/files/set-file-field/).
- If the reader needs **one PDF** containing both documents, use [Merge PDF](/platform/rules/files/merge-pdf/). Append leaves the files separate.

You can attach the rule to a field, to a form on submission or to a process on load. For this test use a button so you can inspect both fields before the copy runs.

## Before you get started

Use an isolated test process in **Administration > Designer**. You need administrator or **Design business process** access to edit it, read access to the source and permission to write to the destination.

1. In **Purchase request**, add two [File fields](/platform/controls/input/file-upload/) from **Controls > Input > File**. Name them **Review template** and **Review document**. Keep both visible and allow `.pdf` files.
2. Edit each field and check **Save location > Destination**. Use test folders. If you want to copy between storage locations, configure the second location on **Review document**.
3. For the Append exercise, set **Allow uploading multiple files** to **Yes** on **Review document**. This lets you work with more than one file. Choose **Copy mode** in the rule separately.
4. Add a [Button](/platform/controls/actions/button/) from **Controls > Actions > Button**. Name it **Copy review**. Leave email and submission actions off this button.

### Get the practice files

Download the two one-page PDFs. The letters printed on them let you check the result even if your storage settings change the filenames.

| Field | Starting file |
| --- | --- |
| **Review template** | [purchase-review.pdf](/downloads/document-generation/purchase-review.pdf), marked **A** |
| **Review document** | [supplier-quote.pdf](/downloads/document-generation/supplier-quote.pdf), marked **B** |

## How to get started

1. Select **Copy review** in Designer. Choose **Add a rule > File management > Copy file**.
2. Enter **Copy the review PDF** as the **Title**. Use [Edit conditions](/platform/rules/general/conditions/) if only certain requests should run the rule.
3. Under **Copy from**, expand **Purchase request** and choose **Review template**.
4. Under **Copy to**, choose **Purchase request > Review document**. Check the names from left to right before you choose a mode.
5. For the first test select **Append** under **Copy mode**. Select **OK**, save the design and reopen the rule to confirm the settings. Use **Close** to exit the dialog.

![Copy from lists Review template and Review document under Purchase request.](/images/copy-source-picker.jpg)

*Choose the existing field. The + Add option creates a field.*

![Copy from is Review template, Copy to is Review document and Append is selected.](/images/copy-mode-append.jpg)

*Choose Append when the quote must stay alongside the review.*

### Compare the two modes

1. On a new test record, use **Browse** to attach **A** to **Review template** and **B** to **Review document**. Save and reopen the record. Check both files.
2. Select **Copy review** once. With **Append**, open both files in **Review document**. You should find the quote **B** and the review **A**.
3. To try **Override**, edit the same rule in the test design, change the mode and save. Use a fresh test record with the same starting files. Only use a destination file you can replace.
4. Select **Copy review** once. Open **Review document**. This time you should see **A** alone. Check the source field separately.

![The same source and destination with Override selected in Copy mode.](/images/copy-mode-override.jpg)

*Override affects the destination. Check that you can replace its contents before running the rule.*

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/copy-choice-example.gif">
  <img src="/images/copy-choice-example-still.png" alt="Two separate examples start with B in the destination. Override leaves A alone and Append leaves both B and A." style="max-width:100%;height:auto">
</picture>

*Kianda settings with illustrated results for the two practice files.* [Replay the GIF](/images/copy-choice-example.gif) · [View the still](/images/copy-choice-example-still.png)

### If the result is unexpected

| Symptom | Check |
| --- | --- |
| No copy appears | Open the source file. Check the rule is enabled on the correct button, its conditions match and the destination accepts PDF files. Check write access to its folder. |
| The previous file is missing | Check **Copy mode** before running the rule again. If the original is important, stop and check its storage location with the administrator. |
| A second file appears unexpectedly | Check for **Append** and duplicate rules on the same action. Start with two different filenames when testing. |

### Editing, deleting or duplicating rules

Select **Copy review** and find the title under **Rules**. Select it to edit, use the switch to disable it or choose **Duplicate** to copy it. Check the destination and mode of the duplicate. The bin beside the rule removes it.

### User tip ![Target icon](/images/05.png)

The **Copy to** field determines where to look for the file. Check its [folder structure and naming options](/platform/controls/input/file-upload/#choose-where-to-store-the-file) if you see the copy on the form but cannot find it in storage.

### What’s next ![Idea icon](/images/18.png)

[Compare the file management rules](/platform/rules/files/#choose-the-rule) or [combine two PDFs into a review pack](/platform/rules/files/merge-pdf/).
