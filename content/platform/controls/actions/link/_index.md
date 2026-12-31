---
title: "Link control"
linkTitle: "Link control"
typora-root-url: ..\..\..\..\..\static
---

A **Link** opens an address from a form. The destination can be a Kianda page, a document or an external website. Choose the target according to whether the person needs to keep the current form open. Check that the intended audience can open the destination.

Use a **Button** when the task needs to run form rules, such as saving a record or submitting a decision.

**Example — consult a checklist during an inspection**

An inspector consulting a checklist may already have typed notes. Choose **New tab** so they can return to the open inspection.

## How to get started

First, get the address of the checklist that an inspector can open. If it lives in SharePoint, use the link to the document that the intended readers can access. Check it with a test reader who has the same access as an inspector.

1. Open a test process you can edit in **Administration** > **Designer**. Select the inspection form and the panel above the notes.
2. Choose **Controls** > **Actions** > **Link**.
3. Set **Title** to `Open inspection checklist`. Check **Name (Unique)**, for example `openInspectionChecklist`. Set **Help text** to `Opens the checklist in a new tab.`
4. Select **New tab** under **Link target**. In **Default URL**, enter the full address, including `https://`. Replace the example address below with your own test URL.
5. Select **OK** and save the design.

![New Link field titled Open inspection checklist, with New tab selected and a sample address in Default URL.](/images/action-guide-link.jpg)

*Use a descriptive title. The inspector should know where the link leads before opening it.*

### Choose where the checklist opens

| Link target | What the inspector sees | When to use it |
| --- | --- | --- |
| **New tab** | The checklist opens separately. The inspection stays in its original tab. | The inspector needs to compare the checklist with the notes or photo. |
| **Same tab** | The destination replaces the inspection in the current tab. | The inspector is ready to leave. Provide a way to save work before following the link. |

### Record an acknowledgement

Opening a link does not tell you whether the inspector read the document. For a required acknowledgement, add a separate [List](/platform/controls/input/list/) called **Checklist reviewed** and choose **Entered manually**. Under **Display Field**, enter **Yes** and **No** on separate lines. Leave it blank initially. Select **Required** to catch a missing answer.

On **Submit**, enable **Perform validation** and add [Validate input](/platform/rules/form-actions/validate-input/). Set its condition to match **Checklist reviewed** equal to **No**. Show `Review the checklist before submitting this inspection.` Keep the draft button available so the inspector can return later.

### How to edit, move and delete Link fields

Select the link by its handle, choose the pencil and change **Default URL** or **Link target**. Update the title and help text if the destination changes. Select **OK**. Drag the handle to move the link. Check rules and email expressions before using the bin and confirming **OK**.

### How to view and edit Link control Field properties

Select the link and check **Visible**, **Enabled** and **Show title** in **Field properties**. Adjust **Layout** so the whole label is readable on a phone. If the inspector sees the link but cannot open the document, check the address and the document's sharing settings.

### Saving changes and version history

Save in Designer. Use **Design Version History** to review earlier configurations. In an isolated test inspection, type `Check pump joint` in the notes and open the checklist. Return to the original tab. The note should still be there. If the inspection disappeared, check **Link target**. Save the draft before leaving the form.

### User tips ![Target icon](/images/05.png)

To include the checklist in a handover message, add [Send email](/platform/rules/communications/send-email/) to the appropriate button. Use the [Expression builder](/platform/rules/general/expression-builder/) to insert the Link field in the message. Check the resulting address and the intended reader's access with a test recipient before using it in a live process.

### What's next  ![Idea icon](/images/18.png)

[Collect and annotate the inspection photo](/platform/controls/actions/image/) or [configure the draft and submit buttons](/platform/controls/actions/button/).
