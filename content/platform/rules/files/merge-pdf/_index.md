---
title: "Merge PDF"
typora-root-url: ..\..\..\..\..\static
weight: 6
---

## Introduction

Use **Merge PDF** to combine two or more files into one PDF. This exercise joins a purchase review and a supplier quote. You will know it worked when **Review pack** contains a two-page PDF with **A** on the first page and **B** on the second.

![The Review document and Supplier quote fields hold practice PDFs marked A and B. The Review pack should contain both pages in that order.](/images/merge-review-pack.svg)

*Use one file in each source field and a separate field for the result.*

## When to use

Use this rule to assemble a review pack or to add receipt images to a PDF. For a mixture of PDFs and images, put a **PDF first**, followed by the images (`.png` or `.jpg`).

If the purchase review is still a Word document, [convert it to PDF](/platform/rules/files/convert-to-pdf/) first. Use the field containing the finished PDF as the source for this rule. For example, choose **Review PDF** if **Review document** still holds the `.docx` file.

You can attach the rule to a field, to a form on submission or to the process on load. Use a button for this exercise so that both files are in place before you start.

## Before you get started

Use an isolated process in **Administration > Designer**. You need administrator or **Design business process** access to edit it, permission to read the source files and permission to write to the destination.

### Prepare three File fields

On the **Purchase request** form, use **Controls > Input > File** to add three [File fields](/platform/controls/input/file-upload/). Keep them visible and check that each accepts `.pdf` files. Download both fictional, one-page practice files below.

| File field | What to put in it |
| --- | --- |
| **Review document** | [Download purchase-review.pdf](/downloads/document-generation/purchase-review.pdf) with marker **A**. |
| **Supplier quote** | [Download supplier-quote.pdf](/downloads/document-generation/supplier-quote.pdf) with marker **B**. |
| **Review pack** | Leave this field empty for the merged PDF. |

Add a [Button](/platform/controls/actions/button/) from **Controls > Actions > Button**. Name it **Build review pack**. For this test keep email and submission actions off the button.

## How to get started

1. Select **Build review pack**. Choose **Add a rule > File management > Merge PDF**. Enter **Assemble review pack** as the **Title**.
2. If the rule should run only for particular requests, use [Edit conditions](/platform/rules/general/conditions/).
3. Under **Files to be merged (PDF or Image)**, select **Add more files** once. You now have two source rows.
4. In the first row choose **Purchase request > Review document**. In the second choose **Purchase request > Supplier quote**. If you added an extra row, use the bin beside that row to remove it.
5. Under **Merged PDF file**, select **Purchase request > Review pack**. This field is the destination. Keep it out of the source rows.
6. Select **OK**, save the draft and reopen the rule. Check the two sources and the destination. Use **Close** to exit the dialog.

![The new Merge PDF rule shows one source row, Add more files and a separate Merged PDF file selector.](/images/merge-pack-start.jpg)

*Start with one source row. The bottom selector is reserved for the result.*

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/merge-sources-example.gif">
  <img src="/images/merge-sources-example-still.png" alt="Add more files creates the second source row. Review document goes in the first row and Supplier quote in the second." style="max-width:100%;height:auto">
</picture>

*Kianda dialog showing the extra row and the first selection.* [Replay the GIF](/images/merge-sources-example.gif) · [View the still](/images/merge-sources-example-still.png)

![Review document is selected in the first row and the second source row is ready for Supplier quote.](/images/merge-pack-first.jpg)

*For two inputs, fill the blank row with Supplier quote.*

![The Merged PDF file selector shows the Purchase request form and a separate Add option.](/images/merge-pack-options.jpg)

*Expand Purchase request to choose Review pack. The + Add option inside the picker creates a field. Use Add more files above to add a source row.*

### Check both pages

1. Open a fresh test request. Use **Browse** in **Review document** to attach `purchase-review.pdf` and in **Supplier quote** to attach `supplier-quote.pdf`. Save and reopen the request.
2. Open each source to confirm **A** and **B** are in the intended fields. Check that **Review pack** is empty.
3. Select **Build review pack** once. Download the result from **Review pack** and open it. Look for exactly two pages, **A · Purchase review** followed by **B · Supplier quote**. Check both show supplier code `SUP-002`.
4. If the pages are missing, repeated or reversed, compare the source selections with the actual attachments. Correct the test setup and repeat on a fresh request before using the pack elsewhere.

### If the result is unclear

| What you see | What to check |
| --- | --- |
| Only one source selector | Choose **Add more files** above **Merged PDF file**. |
| The output has the same name as the first input | Open the file from **Review pack** and check both pages. The name alone cannot tell you whether the merge worked. |
| The destination stays empty | Open both sources. Check file types, the rule switch, conditions and destination permissions. If a previous rule creates the PDF, check [rule order](/platform/rules/general/multiple-rules/) and verify its output first. |
| An image is missing | First test with the two practice PDFs. Then try a PDF followed by one image, checking that the image field allows the chosen extension. |

![A merge example shows Order List.pdf as the first source and the same filename in Generated PDF.](/images/merge-pdf-name.jpg)

*In this example the first source and the result share a filename. Check the contents of the destination.*

### Editing, deleting or duplicating rules

Select **Build review pack** and find **Assemble review pack** under **Rules**. Select the title to edit it, use the switch to disable it or choose **Duplicate** to copy it. Check each source and the destination on the copy. The bin beside the rule removes the whole rule.

### User tip ![Target icon](/images/05.png)

For a receipt pack, start with a PDF cover sheet. Add a source row for each receipt field, then open the result and check that every receipt is readable and the right way up.

### What’s next ![Idea icon](/images/18.png)

If the pack will be emailed, choose **Review pack** in [Attachments](/platform/rules/communications/send-email/#attachments). Check the file and recipients before sending. See [File management rules](/platform/rules/files/) for related actions.
