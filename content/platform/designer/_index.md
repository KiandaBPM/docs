---
title: "Process Designer"
linkTitle: "Designer"
typora-root-url: ..\..\..\static
weight: 1
description: "Introduction to process designer"
---

## Designer introduction

**Process Designer** is where you build a Kianda process app. A **process** describes how a piece of work moves from start to finish. In Designer, you decide what information people need, who does each part of the work and what happens when they finish.

A process can have one **form** or several. You arrange **controls** on each form to show instructions, collect information and give people buttons to act on it. You add **rules** to check answers, assign work or decide which form becomes available next. Designer stores the layout and logic in JSON, so you can build the app on screen without writing code.

The **design** is reusable. When someone first saves or submits a new case, Kianda creates a **record**, also called a **process instance**. Several people can work on different forms in that same record. The **Save** button in Designer creates a version of the design. The default **Save** button on a running form saves the answers for that record.

### Plan the work before adding fields

Start by asking who provides the information and who acts on it. If one person completes everything in one sitting, one form with several sections may be enough. If someone else needs to make a decision, give that decision its own form. The forms can become active in sequence or together.

In **Administration** > **Designer**, you can start a design, edit a draft or reuse work from another process. Choose **Add new process** for an independent design. Use [Import](#import-forms) to reuse forms or fields in the current design. Use [Clone](#editing-forms) when you need another copy of a form in the same design.

### How to work in Designer

The selected item determines what you can change. Select the process title for settings that affect the whole design, a form tab for one stage, or a control for a particular input or button. Check the [Properties pane](#properties-pane) before you add a rule. A rule attached to a button and a rule attached to form submission can run at different times.

**Save** keeps a draft for further design work. **Run** opens a preview so you can test it. **Publish** makes a version available to end users. See [Version History](#version-history) if you need to check which version someone is using.

Use a practice workspace where you have **Administrator** or **Design business process** access. Use fictional details and your own test account throughout. To work on someone else’s draft, check that you have [access to that design](/security/workspace-security/).

> **Before you run a process**, check its rules. Opening a preview can run on-load rules. Buttons can send messages, update data or create real records.

### Practice process

**Worked example — equipment request.** A requester enters an asset code on **Request**. A reviewer checks the code and adds notes on **Review**. Both forms belong to one equipment request. You can try this with one test account. Save the design in the Designer toolbar and leave the running form's **Save** and **Submit** buttons alone.

### Creating your first process

1. Open **Administration** > **Designer** and select **Add new process**.
2. Enter `Equipment request practice` as the **Process title**. Check the suggested **Process ID (unique)**. If it is already in use, choose a distinct ID for your practice design.
3. Add a short **Description**. Use **Group** to organise the design if needed. **Administrators** manage the design. You choose who handles each stage separately under [Form owners](/platform/designer/forms/owners/).
4. Select **Save**. Designer opens the draft with its first form.

![Add new process with a title, suggested ID and description for the equipment request](/images/designer-guide-create.jpg)

Select **form 1**. In **Form properties**, change **Title** to `Request`. Under **Controls** > **Input**, select [Text box](/platform/controls/input/textbox/). Select the new text box on the form, then set its **Title** to `Asset code` in **Field properties**.

Check the tab and the field label. If the tab now says **Asset code**, you changed the form title. Change it back to **Request**, then select the text box itself.

## Add new forms

Use **Add form** when another task needs its own fields or submission. Each form has a title, a unique name, owners and settings for when it becomes active. For the [choice between sections and forms](/platform/designer/forms/#one-form-or-several), consider who completes each task and when.

**Example — add a review stage.**

1. Select **Add form** beside the form tabs. Enter `Review` as the **Title** and check **Name (Unique)**.
2. For this test, check that your test account owns both forms. Leave **Activate with** blank and keep **Submit mode** set to **Only this form**. Select **OK**.
3. Select **Review**. Add a second text box and give it the title `Review notes`.
4. Select **Save** in the Designer toolbar. If **Save comments** opens, enter `Add Review after Request` and select **Save comments**.

![The Designer toolbar has Save and Run beside the Request and Review tabs and Add form](/images/designer-guide-toolbar.jpg)

You now have two stages in one design. To let the same person fill in both forms before submitting either, follow [Try both forms together](/platform/designer/forms/#try-both-forms-together) after the first preview.

## Preview a process

### How to launch the process preview

1. Select **Run** in the Designer toolbar. If prompted to save the design, finish the save. If the preview stays on **Loading**, close it with the red **X**, check the design version and select **Run** again.
2. Enter `P-104` in **Asset code**. With the settings above, **Request** opens for editing. **Review** is visible but disabled. The same owner on both forms can still have work to do at different times.
3. Switch between **Desktop**, **Tablet** and **Mobile**. On a device view, use **Rotate device** to check the other orientation. Check that you can read the field label, enter a value and reach the buttons.
4. Use the red **X** on the preview toolbar to return to Designer. Discard practice entries if prompted. Changes to values in the preview are separate from changes to the design.

![Preview toolbar with Rule debugger, device sizes, Mobile selected and the red X to exit](/images/designer-guide-preview.jpg)

If a rule changes the form when it opens, use the [Rule debugger](/troubleshooting/rule-debugger/) to see which rules ran and in what order. Check the [display mode](/platform/designer/forms/display-mode/) if a field is visible but you cannot type in it.

## Editing forms

Select the form tab and use the pencil ![Edit](/images/penicon.png) to open **Edit form**. Check the title in the dialog before changing [owners, activation or submit mode](/platform/designer/forms/#new-form-considerations). Select **OK**, then save the design.

- **Clone** makes a copy of the selected form. Check the copy's name, fields, owners and rule targets before using it.
- The bin ![Delete](/images/binicon.png) starts **deletion** of the selected form. Confirming deletes the form from the design. If you meant to make a copy, cancel the deletion and choose **Clone**.

## Import forms

Use **Import** when you need a form or fields from another design. Choose the source under **Select a process design**, select what to bring across and check the destination. Review references to fields and buttons in the source process, especially conditions and assignments. Follow [Reuse or clone process elements](/how-to/reuse-or-clone-process-elements/) for the selection steps. Inspect imported rules before using **Run**.

## Properties pane

The heading on the right tells you what you have selected. Use it to check where a change or rule will apply.

### Process level properties

Select the process title beside **Designer**. In **Process properties**, change the title or choose **Wide** or **Narrow** under **Page Layout**. Check **On load rules** for work that runs when the process opens.

![Process properties showing the title and two page layout choices](/images/designer-guide-process.jpg)

### Form level properties

Select **Request**. **Form properties** includes **Title**, **Visible** and **Show info**. Expand **Form submit rules** to inspect rules attached to submission of this form. Check the **Submit** button separately for its own rules.

![Request selected with form properties, Clone, the bin and Form submit rules](/images/designer-guide-form.jpg)

### Field level properties

Select **Asset code**. Check **Field type** and **Title**, then review **Required**, **Enabled**, **Visible** and **Layout**. Expand **Rules** for this field's actions. See [Field properties](/platform/controls/properties/#field-properties) for a worked layout.

![Field properties for the Asset code text box with Enabled and Visible selected](/images/designer-guide-field.jpg)

## Version History

The version beside **Import** identifies the design. A new draft starts at **0.1**. Saving changes to it gives you **0.2**, then **0.3**. Use a short comment to explain what to check.

![Save comments recording a change to activation while keeping Only this form on both forms](/images/designer-guide-comments.jpg)

Select the version number to open **Version history**. Choose a version to see its change summary. Use **Compare** to inspect changes and **Close** to leave. **Restore** changes the design. You can [check a design change](/troubleshooting/version-history-and-auditing/#check-a-design-change) without restoring it.

Leave the practice process unpublished. When a real design is ready, [publishing](/quick-start/publish-your-process/) makes a version available to end users. Check how the publication will affect existing records. The first publication is **1.0**, the next saved draft is **1.1** and the next publication is **2.0**. End users continue to use the published version while you work on the draft.

## Process Settings

Select **Settings** beside the version number. These options apply across the design. You can complete the exercise without changing them.

### General settings

| Setting | What to check |
| --- | --- |
| **Process ID Settings** | **Default** combines the process name and a number, for example `equipment-request-practice-1`. If you choose **Custom**, check that the fields or expression distinguish each record. **Unique ID** is also available. |
| **On load rules execution mode** | Choose **Always**, **When in edit mode** or **When open new**. Check this first if a rule runs on a new request but skips an existing one. |
| **Enable assignment notifications** | Check who will receive a notification when work is assigned. |
| **Prevent closing instances with unsaved data?** | Controls whether users get a warning before leaving with unsaved changes. |
| **Enable process navigator** | Lets users navigate between process elements. |
| **Enable process chat** | Enables conversation about a record. Check **Chat participants** before adding owners automatically. |
| **Enable comments on save** and **Enable publishing comments** | Check these if you expect a comment prompt when saving or publishing a design. |

### Security

Under **Enable process security**, check the **Process security users** and the selected mode. All three modes restrict who can create a record. Their viewing and updating rules differ.

| Mode | Who can use an existing record |
| --- | --- |
| Security users can create, assign to can update, everyone else can view | Assignees can update it. Everyone else can view it. |
| Security users can create, assign to can view and update | Assignees can view and update it. |
| Security users only can create, view and update | Only the specified security users can view and update it. |

Check [process-level security](/security/process-level-security/) and any [Process security rule](/platform/rules/workflow/process-security/) that changes access for an individual record. Review **Instance delete settings** separately. Hiding a tab leaves record access unchanged.

### Tabs

Use **Hide form tabs** or **Hide left nav** to simplify navigation. Give users a way to reach the next form before hiding tabs. Check **Enable mobile navigation** if you expect form names along the bottom of a phone. Compare **Selected tab theme** and **Completed tab theme** so users can distinguish the open tab from a submitted form.

### Anonymous form

**Enable anonymous sharing of forms** allows a link for unauthenticated users to start a new record. Leave this off for the exercise. Before sharing a real form, check which fields and actions a visitor will see. For an invitation to work on a particular record, see [Anonymous form link](/platform/rules/communications/anonymous-form-link/).

## Process instances

The design describes the work. A **process instance** is one record of that work. Saving or submitting a new request can create a record. Reopening that request and saving a correction updates the same record.

In a dashboard [List widget](/platform/pages/list/), open an existing **ID** to continue that request. Starting a new request creates a separate entry when saved. Sharing the URL of an existing record requires the recipient to have access.

### Instance Common fields

Use these fields to identify a record, find its current stage and check which design it uses.

| Field | What it tells you |
| --- | --- |
| **ID** | The record identifier used in the link, for example `equipment-request-practice-1`. |
| **Unique ID** | The system-generated 32-character identifier for this instance. |
| **Status** | With automatic status, the current form title, the first title in an active group, or **Completed** when all forms finish. A [Submit form](/platform/rules/form-actions/submit-form/) rule can set custom text instead. |
| **Version** | The revision of this individual record. Check **Process history** to trace record changes. |
| **Process Version** | The version of the design used by this record. |
| **Process Name** | The design's unique name, such as `equipment-request-practice`. |
| **Process Title** | The readable title, such as **Equipment request practice**. |
| **Created** | When the record was created. |
| **Created by** | Who created it. |
| **Modified** | When it last changed. |
| **Modified by** | Who made the last change. |
| **Assign to** | Who currently has the work. Check [Assign form](/platform/rules/workflow/assign-form/) if the assignee differs from the default owner. |
| **Security users** | The users, groups or partners specified for record security. Interpret this list with the selected security mode. |
