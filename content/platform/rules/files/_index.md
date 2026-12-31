---
title: "File management rules"
typora-root-url: ..\..\..\..\..\static
weight: 5
---

**File management rules** let a process generate, convert, combine, copy or share documents. Identify the source, the destination and who needs access to the result. A File field can receive a document for the current record. A link gives the recipient a way to open a file stored elsewhere.

**Example — handle a supplier quote**

A buyer can copy an uploaded quote to another File field or use an existing file's path to bring a stored quote into the form. Before sharing an anonymous link, check whether **anyone who receives the link** may see it.

![A file in a field can be copied to another field. A stored file can be selected by path. A file approved for anonymous access can be shared by link.](/images/file-rule-selection.svg)

*Choose the rule by the result you need. Only the last example creates a link for use without signing in.*

## Getting started with File management rules

Open a test process in **Administration > Designer**. You need administrator or **Design business process** access to edit it. Check who can read the original and who can write to the destination before working with live documents.

1. Select the field or form that should run the rule. For a first test, use a separate [Button](/platform/controls/actions/button/) without submission or email actions.
2. Select **Add a rule > File management**. Choose an action from the table below.
3. Give the rule a **Title** that describes its purpose. Choose the fields required by that rule. Select **OK**, save the design and test it with a sample record.

![The File management menu in Designer with all seven actions, from Copy file to Create a file anonymous link.](/images/file-actions-menu.jpg)

*Use the menu in Designer to add the rule. Use the File field’s settings to [choose its storage location](/platform/controls/input/file-upload/#choose-where-to-store-the-file).*

### Choose the rule

| What you have | What you need | Rule |
| --- | --- | --- |
| A file in a File field | A copy in another field, possibly using different storage | [Copy file](/platform/rules/files/copy-file/) |
| A Word file (`.doc` or `.docx`) | A PDF in a separate field | [Convert to PDF](/platform/rules/files/convert-to-pdf/) |
| A mapped Word template and a record | A completed document or PDF | [Generate word document](/platform/rules/files/generate-word-document/) |
| A mapped Excel template and a record | A workbook with values and repeating rows | [Generate excel workbook](/platform/rules/files/generate-excel-document/) |
| A file already in the configured storage location | The file available in a field on the form | [Set existing file](/platform/rules/files/set-file-field/) |
| Two PDFs, or a PDF followed by receipt images | A single PDF pack | [Merge PDF](/platform/rules/files/merge-pdf/) |
| A file approved for anonymous sharing | A time-limited link in a Text box | [Create a file anonymous link](/platform/rules/files/create-a-file-anonymous/) |

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/file-route-example.gif">
  <img src="/images/file-route-example-still.png" alt="Examples of Copy file for a second field, Set existing file for a stored file and Create a file anonymous link for temporary access." style="max-width:100%;height:auto">
</picture>

*Three ways to use an existing document, with the corresponding Kianda menu entries.* [Replay the GIF](/images/file-route-example.gif) · [View the still](/images/file-route-example-still.png)

### Build a purchase review pack

A buyer needs the purchase review and the supplier quote in **one PDF**. Copying both files into a field would still leave two documents.

1. Start with the completed review in **Review document** and the quote in **Supplier quote**. If the quote is already attached, use that field directly.
2. If the review is a Word file, run **Convert to PDF** and open the result in **Review PDF**. If it is already a PDF, skip that step.
3. In **Merge PDF**, select the review PDF first, then the quote. Choose a separate **Review pack** field for the result.
4. Open **Review pack**. Check both pages and the supplier before adding any sharing action. If one rule depends on another, check the [order of execution](/platform/rules/general/multiple-rules/).

### What's next  ![Idea icon](/images/18.png)

Try [the two-page merge exercise](/platform/rules/files/merge-pdf/#prepare-three-file-fields) with fictional PDFs. To let someone fill in a form, see [Anonymous form link](/platform/rules/communications/anonymous-form-link/). For a SharePoint sharing link, see [Create an anonymous link](/platform/rules/sharepoint/create-anonymous-link/).
