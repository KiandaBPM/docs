---
title: "Show, hide or disable"
weight: 1
typora-root-url: ..\..\..\..\..\static
---

## Introduction

Use **Hide or disable** to change how a control, panel or form appears during a task. Hide information that is irrelevant to the current choice. Disable an input when the answer should remain visible but the person should not change it. Record security determines who can open the record.

Plan both outcomes. If a change reveals a panel, decide what should happen when the person clears or replaces the triggering value.

**Example — show a panel after a selection**

Keep a purchase request short by showing **Supplier details** only after someone selects a **Supplier**. Clear the selection and the details disappear again. The **Supplier** list stays visible throughout.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/supplier-panel.gif">
  <img src="/images/supplier-panel-still.jpg" alt="Selecting Birch AV Demo reveals Supplier details below the list. Clearing Supplier hides the panel again." style="max-width:100%;height:auto">
</picture>

*Purchase request preview. A separate lookup supplies the code and payment terms.* [Replay the GIF](/images/supplier-panel.gif) · [View the still](/images/supplier-panel-still.jpg)

## When to use

| What you want to do | Action |
| --- | --- |
| Change visibility | **Show** or **Hide** |
| Keep a value visible but prevent editing, or allow editing again | **Disable** or **Enable** |
| Reverse the current state each time the rule runs | **Toggle visible** or **Toggle enable** |
| Hide the target and discard its contents | **Hide and clear** |

Use **Show** and **Hide** for the supplier list. A toggle would reverse the panel's visibility when someone switches from one supplier to another. Reserve **Hide and clear** for values you intend to discard.

## How to get started

Go to **Administration** > **Designer** as an **Administrator** or a user with **Design business process** access. Open a test design you can edit.

### Set up the form

1. On a **Purchase request** form, add a [List](/platform/controls/input/list/) called **Supplier**. Leave it blank initially and give it two test choices.
2. Below the list, add a [Panel](/platform/controls/layout/panel/) called **Supplier details**. Turn on **Show title** and turn off **Visible** so the panel starts hidden.
3. Put **Supplier code** and **Payment terms** [text boxes](/platform/controls/input/textbox/) inside the panel. Keep **Supplier** outside it so users can make the first selection.

You can test visibility with empty text boxes. If a lookup will fill them, turn off **Enabled** on each text box to keep the results read-only.

### Show and hide the same panel

![When Supplier is not blank, show Supplier details. Otherwise hide Supplier details.](/images/supplier-panel-branches.svg)

1. Select the **Supplier** list. This is the field that changes and triggers the rule.
2. Select **Add a rule** > **Workflow** > **Hide or disable**. Enter **Show supplier details when selected** as the **Title**.
3. Select **Edit conditions** and **Add a conditions group**. Choose **Purchase request** > **Supplier**, select **Not blank** and confirm with **OK**.
4. Under **Action**, select **Purchase request** > **Supplier details** and choose **Show**. Select the panel name itself. The adjacent **Add** link in the field picker creates a field.
5. Select **Add otherwise action**. If the section is empty, select **Add**. Choose the same **Supplier details** panel and select **Hide**.
6. Select **OK** and save the design. Reopen the rule on **Supplier** to check both actions.

![Hide or disable attached to Supplier with Show and Hide targeting the same Supplier details panel](/images/hide-or-disable-supplier.jpg)

*Check the two target names first. Only the action changes between the rows.*

To change several targets, select **Add** in the relevant section. The bin icon removes one action. **Remove otherwise action** removes the alternative branch. Use **Close** to leave the dialog without applying your edits.

### Test the selection and reset

[Preview the process](/platform/designer/#preview-a-process) with test data. You can check all four states without submitting the request.

| Try this | Expected result |
| --- | --- |
| Open a new request with no supplier | The list is visible and the panel is hidden. |
| Select a supplier | The panel appears. |
| Select a different supplier | The panel stays visible. |
| Clear the selection | The panel disappears and the list stays visible. |

### Troubleshooting

- **The list is missing.** Check that it sits outside the hidden panel. If the panel never opens, check that the rule is attached to **Supplier**.
- **The panel stays open after clearing the list.** Check the **Not blank** [condition](/platform/rules/general/conditions/) and the **Hide** action in the otherwise section.
- **The previous supplier's details reappear.** Visibility and data are separate. If you use a lookup, first clear the old fields on every supplier change with [Set form field](/platform/rules/data/set-form-field/). Then show or hide the panel and run [Find items](/platform/rules/data/find-items/) only for a non-blank selection.

### Editing, deleting or duplicating rules

Select **Supplier** and find the rule under **Rules** on the right. Select its title to edit it, use the slider to disable it, or select **Duplicate** or the bin icon to copy or delete it. See [Working with rules](/platform/rules/general/#working-with-rules).

### User tip ![Target icon](/images/05.png)

Choose the trigger to match when the form must change. A field rule responds to a value change, a button rule to a click, a form rule to submission and a process rule to loading. If saved requests can reopen with a supplier already selected, test that path too. Use a process rule to set the initial visibility if needed.

A hidden or disabled field's **Required** setting alone does not block submission. Check any separate [Validate input](/platform/rules/form-actions/validate-input/) conditions that refer to it.

### What's next  ![Idea icon](/images/18.png)

[Make Supplier required for requests of €1,000 or more](/platform/rules/workflow/make-required/) or explore other [Workflow rules](/platform/rules/workflow/).
