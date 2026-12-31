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

Use **sections** for related information that someone completes as one task. A separate form is useful when the work needs a different owner, starts at a different time or needs its own submission. You can also use separate forms as tabs when one person needs to move between substantial parts of a long record.

For a section within a form, [place a Richtext heading above a Panel](/platform/controls/layout/panel/#build-two-sections-on-one-form). One useful layout is a blue heading with `section-title` followed by a white Panel with `panel-card`. Place the section's fields inside the Panel and repeat the pair for the next section. A Panel groups fields visually. It shares the form's workflow.

### When can each person work?

The **current form** is the stage the process has reached. The first form is normally current when work begins. In a simple sequence, submitting the current form completes it and makes the next form active. A **form group** allows several forms to become active together.

A **form owner** is responsible for a form on a record. By default, an owner with record access can edit an active, unfinished form. Another person may be able to read the values without being able to change them.

### New form considerations

With **Administrator** or **Design business process** access, open the design in **Administration** > **Designer**. Select **Add form**, or select an existing form and its pencil to open **Edit form**. Use these settings to describe the task.

| Setting | What to decide |
| --- | --- |
| **Title** and **Name (Unique)** | Give the tab a recognisable title. Check the unique name that identifies the form in the design. |
| [Default owner(s)](/platform/designer/forms/owners/#creating-form-owners) | Choose who normally handles this form. A rule can change the assignment for an individual record. |
| **Activate with** | Leave it blank for a separate stage. To start alongside another form, select that form here. The owners of each form still apply. |
| **Submit mode** | The default, **Only this form**, completes the form being submitted. **All forms in edit mode** submits the editable forms together. A visible tab may be read-only. |
| **Form icon** and **Form theme** | Help people recognise each stage when they move between tabs. |
| [Enable quick actions](/platform/designer/forms/quick-actions/) | Offer selected users shortcuts for reassignment, corrections or an action you configure. |

Select **OK** and save the design. Check [process security](/platform/designer/#security) for who can open the record and [display mode](/platform/designer/forms/display-mode/) for what each person can change. A separate tab alone gives no protection for sensitive answers.

**Activation and submission are independent.** Forms can start together and still finish separately. Choose the combination that matches the work.

### Examples of form structure

- **One task with several sections.** An employee supplies equipment details and site access instructions in one sitting. Place both sections on **Request**.
- **A handover.** A reviewer checks the submitted request. Add a **Review** form and leave **Activate with** blank so the review waits.
- **Several forms at the same stage.** A subcontractor can fill in company, safety, financial and insurance details in any order. Activate the other three forms with the company details form. If the contractor should finish them together, check that all four are editable for that person before choosing **All forms in edit mode** on the form they submit.

## Worked example — equipment request

The comparison below keeps the owner and **Submit mode** the same. Only **Activate with** changes. Check whether **Review** is available before anyone submits **Request**.

![Two ways to start the same request. With separate stages only Request is active. When Review activates with Request both are active. Both examples keep Only this form.](/images/designer-guide-activation.svg)

### New form creation

Start with the **Request** form and **Asset code** field from [Process Designer](/platform/designer/#creating-your-first-process). If you already built **Review**, use its pencil to open **Edit form** and check the settings below.

1. In **Administration** > **Designer**, open the practice draft. Select **Add form** beside **Request**.
2. Enter `Review` as the **Title**. Check **Name (Unique)**, for example `review`. The title is the label people see on the tab.
3. For the exercise, use your own test account under **Default owner(s)** on both forms. The illustration shows how a group would look in a team process.
4. Leave **Activate with** blank and select **Only this form** under **Submit mode**. Select **OK**.
5. On **Review**, add a **Text box**, select it and set its **Title** to `Review notes`. Save the draft using the Designer toolbar.

![New form named Review with Procurement approver as an example group, Activate with blank and Only this form selected](/images/designer-guide-review.jpg)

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
| Change the owner of a form | [Assign form](/platform/rules/workflow/assign-form/). Check whether to keep the existing owners. |
| Make a value read-only during a task | [Field display mode](/platform/rules/form-actions/field-display-mode/). Choose the field or the whole form. |
| Store a draft and keep the same stage | [Save form](/platform/rules/form-actions/save-form/). Inspect the other rules on the button too. |
| Complete a stage | [Submit form](/platform/rules/form-actions/submit-form/). With automatic status, a group uses the title of its first form. |

To check a handover, select the [Submit button](/platform/controls/actions/button/) and inspect its existing rules. Validation runs first. If it passes, the usual sequence is **Submit form** → **Save form** → **Close form**. Check any assignment rules and conditions before adding another copy of a rule.
