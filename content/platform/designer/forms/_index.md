---
title: "Forms"
typora-root-url: ..\..\..\..\static
weight: 2
---

## Introduction

A **form** is the part of a Kianda process that people use to enter information, review earlier answers or make a decision. A process can use a single form for a simple task or several forms for work that passes between people.

When you **design a form**, you choose the fields, arrange them into sections and decide what the buttons and rules do. When people **use the form**, they work on a particular **record** (a process instance). They can start a new record or open an existing one to continue the work. The same form design can serve many records, each with its own answers and progress.

Think about who will use each form. A colleague might sign in to the workspace, a partner might use a shared process, or an external contact might follow an anonymous link you have enabled. Decide what each person needs to see and which answers they should be able to change.

## Form design principles

### One form or several?

Use **sections** to group related information that someone completes as one task. Use **separate forms** when parts of the work need their own owners, timing or submission.

For an equipment request, the requester can provide **Equipment details** and **Site access** together. [Build two sections on one form](/platform/controls/layout/panel/#build-two-sections-on-one-form). Put each title in a blue **Richtext** heading with `section-title`, followed by a **Panel** with `panel-card` containing that section's fields.

The person checking the equipment has a different task. Give that person a **Review** form alongside **Request**. The reviewer can add notes to the same record without having to start another request.

### When can each person work?

The **current form** is the stage the process has reached. The first form is normally current when work begins. If the reviewer must wait for the requester to submit, keep the forms in sequence. If both tasks can start together, use **Activate with** to make a group of forms active at the same time.

A **form owner** is responsible for a form on that record. By default, an owner with record access can edit an active, unfinished form. Someone who can read the form may still be unable to change it. **Submit mode** determines which forms finish together.

In both cases below, one test user owns both forms and submits them separately. Compare when that person can start **Review**.

![Two ways to start the same request. With separate stages only Request is active. When Review activates with Request both are active. Both examples keep Only this form.](/images/designer-guide-activation.svg)

| Decision | Where to set it |
| --- | --- |
| Who can open the record? | Check [process security](/platform/designer/#security) and any security rules. |
| Who handles each stage? | Set [Default owner(s)](/platform/designer/forms/owners/#creating-form-owners) on each form. A rule can change the assignment for a record. |
| When does the work start? | By default the first form is current. **Activate with** lets another form become active alongside it. |
| Can this person change a value? | Check the active forms, ownership and [display mode](/platform/designer/forms/display-mode/). |
| Which forms finish together? | Check **Submit mode** on the form the user submits. |

### New form creation

Start with the **Request** form and **Asset code** field from [Process Designer](/platform/designer/#creating-your-first-process). If you already built **Review**, use its pencil to open **Edit form** and check the settings below.

1. In **Administration** > **Designer**, open the practice draft. Select **Add form** beside **Request**.
2. Enter `Review` as the **Title**. Check **Name (Unique)**, for example `review`. The title is the label people see on the tab.
3. For the exercise, use your own test account under **Default owner(s)** on both forms. The illustration shows how a group would look in a team process.
4. Leave **Activate with** blank and select **Only this form** under **Submit mode**. Select **OK**.
5. On **Review**, add a **Text box**, select it and set its **Title** to `Review notes`. Save the draft using the Designer toolbar.

![New form named Review with Procurement approver as an example group, Activate with blank and Only this form selected](/images/designer-guide-review.jpg)

### New form considerations

**For separate stages**, keep **Activate with** blank. In a simple sequence, submitting **Request** completes that form and makes **Review** current. A third form could record the handover of the equipment after review. Keep a separate approval stage if the reviewer must wait for the requester.

**For a group of forms**, set **Activate with** on the form that should join another. Each form still has its own owners. Choose the submission behaviour separately.

- **Only this form** submits the form where the user takes the action. Use it when each form needs its own submission.
- **All forms in edit mode** submits the forms in edit mode together. Check which forms the intended user can edit before choosing this option. A visible tab alone does not tell you what will be submitted.

**Form icon** and **Form theme** help people recognise each stage. Use [Enable quick actions](/platform/designer/forms/quick-actions/) if selected users need a shortcut such as reassignment.

### Try both forms together

Use a new, unpublished practice design with no external actions. **Run** can execute rules. Use the red **X** to leave each preview without saving or submitting a record.

1. Select **Run** with the separate stages above. Type `P-104` on **Request**. **Review** should be disabled. Exit the preview.
2. Select **Review** and its pencil. Change just **Activate with** to **Request**. Keep **Only this form** on both forms. Select **OK**, then save the design.

   ![Review activates with Request while Submit mode stays on Only this form](/images/designer-guide-scope.jpg)

3. Select **Run** again. Enter `P-104` on **Request**.

   ![Request is selected and Asset code contains P-104](/images/designer-guide-request.jpg)

4. Select **Review** and type `Check the tag on site.` Switch back to **Request**. You should still see `P-104` in this preview.

   ![Review is selected and its notes field contains Check the tag on site](/images/designer-guide-notes.jpg)

Both forms are available before either is submitted. Switching tabs shows that the values stayed on screen during the session. It does not prove a record was saved. Exit with **X**. To return to separate stages, clear **Activate with** on **Review**, save the design and start a fresh preview.

## Related rules

| What you want to do | Rule to check |
| --- | --- |
| Show another tab or return work to an earlier stage | [Go to form](/platform/rules/workflow/go-to-form/). Check **Set as current form** before changing the workflow. |
| Give the review to a different person | [Assign form](/platform/rules/workflow/assign-form/). Check whether to keep the existing owners. |
| Make a value read-only during a task | [Field display mode](/platform/rules/form-actions/field-display-mode/). Choose the field or the whole form. |
| Store a draft and keep the same stage | [Save form](/platform/rules/form-actions/save-form/). Inspect the other rules on the button too. |
| Complete a stage | [Submit form](/platform/rules/form-actions/submit-form/). With automatic status, a group uses the title of its first form. |

To check a handover, select the [Submit button](/platform/controls/actions/button/) and inspect its existing rules. Validation runs first. If it passes, the usual sequence is **Submit form** → **Save form** → **Close form**. Check any assignment rules and conditions before adding another copy of a rule.
