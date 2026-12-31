---
title: "Button control"
linkTitle: "Button control"
typora-root-url: ..\..\..\..\..\static
---

A **Button** gives someone a deliberate way to start one or more rules. The title tells the user what to expect. The attached rules determine what actually happens when the user clicks it.

Before adding a new button, inspect the existing buttons and their rules. Decide whether this action needs validation, whether it should advance the workflow and whether the form should stay open.

**Example — save a draft and keep working**

An inspector wants to save a half-written note and carry on working. A **Save** button that also closes the form interrupts them. Add a **Save and continue** button with a single **Save form** rule. Keep the final handover on **Submit**.

## How to get started

Open a test process you can edit in **Administration** > **Designer**. Select the inspection form. Before adding a button, select any existing **Save** button by its handle and expand **Rules** on the right. If you see **Form submit rules**, select the button itself.

![Two rules on an existing Save button, Save process followed by Close.](/images/action-guide-rules.jpg)

*This button saves and exits. Check what each rule does before reusing it.*

Open **Save process**. The dialog heading gives the rule type, **Save form**. **Title** is the label shown in the list of rules. Close the dialog without changing it.

![The dialog heading identifies a Save form rule attached to Save. Its title is Save process.](/images/action-guide-rule.jpg)

### Save a draft and keep working

1. Select the panel beside the notes. Choose **Controls** > **Actions** > **Button**.
2. Enter `Save and continue` for **Title**. Check **Name (Unique)**, for example `saveAndContinue`. Enter `Keep this inspection open while you work.` for **Help text**.
3. Set **Show in form body** to **Yes** to place the button with the notes. Select **OK**.
4. Select the new button. Leave **Perform validation** clear for this draft action. Keep the checks for a finished inspection on **Submit**.
5. Choose **Add a rule** > **Form actions** > [Save form](/platform/rules/form-actions/save-form/). Give it the title `Save inspection draft`. Under **Save notification**, enter `Draft saved`. Select **OK**. Check that the only rule on this button is **Save inspection draft**.

![Button title Save and continue, unique name saveAndContinue and help text explaining that the inspection stays open.](/images/action-guide-button.jpg)

*The title tells the inspector what will happen. The rule makes it happen.*

If the form uses [background or chunked file uploads](/platform/controls/input/file-upload/#set-up-background-and-chunked-uploads), check **Perform background save** on the **Save form** rule for every button that saves those uploads.

### Decide when to submit and close

![Save form alone keeps the draft open. Add Close form to leave. On Submit, stop if validation fails or submit, save and close if it passes.](/images/action-guide-button-paths.svg)

*The two draft paths leave the current stage active. Submitting completes it.*

For a **Save and exit** action, use **Save form** followed by [Close form](/platform/rules/form-actions/close-form/). To hand over a finished inspection, check the existing **Submit** button before adding any missing rules.

1. Select **Submit** and enable **Perform validation**. For a check such as “[Checklist reviewed](/platform/controls/actions/link/#record-an-acknowledgement) must be Yes”, add [Validate input](/platform/rules/form-actions/validate-input/) with a condition that describes the **invalid** answer. Use **Required** on the answer field to catch blanks.
2. Add any normal rules needed for the handover, such as [assigning the next form](/platform/rules/workflow/assign-form/). Check the sequence [Submit form](/platform/rules/form-actions/submit-form/) → **Save form** → **Close form**. Reuse existing rules.
3. Test an invalid answer first. Kianda runs validation before normal rules, then handles saving and closing. A matching **Validate input** condition stops the action, shows the error and leaves the form open without saving changes. Moving that rule down the list does not make it run after a handover.

![Properties of a Save button with Perform validation clear.](/images/action-guide-save.jpg)

*Use this configuration for the draft path in this exercise.*


> A change made by a rule can trigger rules on the field it updates. Kianda does not prevent an infinite loop. Trace the chain before testing and remove any path that repeatedly triggers itself. See [Multiple rules](/platform/rules/general/multiple-rules/).

### Choose who sees the button

Edit the button, set **Enable button security** to **Yes** and select **Add security**. Under **Button visibility**, choose who should see it.

| Field security | What to select |
| --- | --- |
| **User or group** | Use **Select user(s) or groups** for a fixed review team. |
| **User picker field** | Use **Select a userpicker field** to follow the reviewer selected on this record. |
| **Form owner(s)** | Use **Select a form** to follow the owners of the chosen form. |

![Form owner(s) selected under Button visibility with Select a form ready for the inspection form and Allow anonymous link set to No.](/images/action-guide-owner.jpg)

*For an owners-only action, choose the form whose owners should see it.*

Keep **Allow anonymous link** at **No** for internal actions. Choose **Yes** only if the button should appear to someone using an [anonymous form link](/platform/rules/communications/anonymous-form-link/). Check [process access](/platform/rules/workflow/process-security/) separately. Test with an intended user and a user outside the selected group.

### How to edit, move and delete Button fields

Select the button by its handle and choose the pencil. Use **Button size** to choose **Default** or a size from **XS** to **XL**. **Block button** fills the available width. Choose **No** to expose **Align button**. Set **Colour scheme** and choose an **Icon** or a shape such as **Oval button**. Keep the action clear in words.

![Button size, alignment and colour choices with Block button and Image button both set to No.](/images/action-guide-style.jpg)

*With Image button off, you can choose an icon and an outline, oval or circle.*

For a graphic, set **Image button** to **Yes** and supply an **Image URL** or use **Browse**. Check the width and height on a phone. Select **OK**. Drag the handle to reposition the button. Before deleting it with the bin, account for its rules and any paths that depend on them.

### How to view and edit Button field properties

Select the button and review **Field properties**. Check **Visible**, **Enabled**, **Show title** and **Layout**. Check **Show in display mode** if the button should appear when the form is in [display mode](/platform/designer/forms/display-mode/). If a button is missing, also check its visibility settings and the current form owner.

### Saving changes and version history

Save in Designer. Use **Design Version History** to recover an earlier design. In an isolated test record enter `Check pump joint`, leave the inspection incomplete and select **Save and continue**. Expect the notification and an open, editable form. Reopen that draft and check the note. If the form closed, look for a **Close form** rule. If the stage changed, check for **Submit form**.

### What's next  ![Idea icon](/images/18.png)

[Open the inspection checklist](/platform/controls/actions/link/) or explore another button action, such as sending a [meeting request](/platform/rules/communications/meeting-request/).
