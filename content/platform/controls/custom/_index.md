---
title: "Custom controls"
linkTitle: "Custom controls"
typora-root-url: ..\..\..\..\..\static
---

A **custom control** is a field that a developer has created for your workspace. You place it on a form in Designer and choose how it should behave there. The same field widget can appear in several processes, each with its own title, position and settings.

Start with the answer the form needs to collect. A built-in [input control](/platform/controls/input/) can capture common values such as text, dates and choices. A custom field can give someone a specialised way to enter or display data, such as selecting a location and seeing its coordinates together. To reuse a whole section of fields and rules, see [Components](/platform/designer/component/).

## How to get started

You need permission to edit the process and a **Field** widget available in the same workspace. Ask the developer for the name to look for, the settings it needs and the value it produces. This matters when you use that value in a rule or report. A field that shows a readable label can store a different value.

1. Open **Administration** > [Designer](/platform/designer/) and select a test process. Select the destination form. Check that the **Edit form** pencil is available.
2. To place the field inside an existing [Panel](/platform/controls/layout/panel/), select the panel's handle. To add it at form level, select the form.
3. In the left pane, expand **Controls** > **Custom**. Choose the field by its widget title. The new field appears at the bottom of the selected area.
4. Select the new field by its title or handle. Check **Field properties** on the right, then use the pencil to open **Edit field**. Complete the settings the developer provided and confirm the dialog.

![An earlier Designer menu shows three installed fields under Custom, including Field widget and Help pop-up.](/images/custom-fields-example.jpg)

*This workspace has three custom fields. Your list depends on the widgets available to you. If there are no field widgets, the Custom category can be absent.*

### How Custom controls are created

An administrator or developer with access to **Administration** > **Developer** opens **Widgets** and selects **Add new**. In **Edit widget**, they enter a title, check the unique ID, choose an icon and any group, select **Field** and confirm with **OK**. They implement the views in **Widget UI**, add the behaviour in **Widget Code** and select **Update** to compile their changes.

![The Widgets card in Developer resources opens the list of widget definitions.](/images/component-guide-resources.jpg)

*Only the Field type belongs in the Custom controls menu. A Rule widget runs an action. A Dashboard Widget appears on a page.*

A change to the shared code can affect other forms that use the widget. To change one field's label, width or configuration, work in the process design. For the developer steps, see [Field widget development](/low-code/field-widget/).

### How to edit, move and delete Custom fields

- **Edit** — Select the field and choose the pencil. The options in **Edit field** depend on the widget. For example, a developer might provide a hint to show when the input is empty.
- **Move** — Drag the field by its own handle. Check its position relative to the fields above and below it. Dragging the panel handle moves the whole section.
- **Delete** — Check for rules and reports that depend on the field. Select its bin and confirm with **OK** to remove this field from the form. The widget definition remains in Developer.

![The field pencil opens configuration. The bin sits next to it and the move handle is on the left.](/images/custom-field-edit2.jpg)

### How to view or edit Custom control Field properties

Select the field itself. The right pane controls the way this field fits into the form. Check [Field properties](/platform/controls/properties/#field-properties) if you see the panel or form settings instead.

| Property | What to decide |
| --- | --- |
| **Field type** | Confirm you have selected the intended custom field. The illustration shows **Field widget**. |
| **Title** and **Show title** | Give the reader a clear prompt. Keep a visible label when the field would otherwise be hard to identify. |
| **Required** | Decide whether an answer is mandatory. Check how the widget treats an empty answer. A hint in an empty box supplies no value. |
| **Enabled** and **Visible** | Decide when the user can edit the answer and when they can see it. Check the read-only view as well as the editable view. |
| **Layout** | Adjust the blue width bar and expand the layout options to check mobile width. Test a long value and any validation message. |

![A training form with Field widget 1 selected above Type of Training and the Field properties pane open.](/images/custom-field-field-properties.jpg)

*In this training form the field is visible and enabled. Required is clear. The title shown to the reader can be changed independently of the widget's menu entry.*

### Saving changes and version history

Select **Save** in Designer to keep the draft. Use [Version History](/platform/designer/#version-history) to review earlier process designs. Changes to shared widget code are managed separately in Developer.

Before selecting **Run**, check on-load rules, buttons and external services. Even a preview can create real records or upload files. Use fictional data in an isolated test process. Saving a process design and saving a user's answers are separate actions.

## Worked example — add a booking reference to a training request

This example uses the **Reference text** widget from [the field development guide](/low-code/field-widget/#2-build-a-complete-reference-text-field). It demonstrates a configurable hint and a read-only view. A standard text box is also a good fit for a simple reference.

1. Check that **Reference text** is available in the test workspace. Open a training request form and select the panel that contains the course details.
2. Choose **Controls** > **Custom** > **Reference text**. Move it above **Type of Training** and set **Title** to **Booking reference**.
3. Open **Edit field** and set **Placeholder** to `Enter the booking code`. Confirm, leave **Required** clear for this exercise and save the draft.
4. Select **Run**. Check the empty input, enter `PR-104` and move focus out of the box. In a separate test, clear the answer and leave the input again.
5. Check the same field in read-only mode using the process's [display rules](/platform/rules/form-actions/field-display-mode/) if available.

**Expected result.** The empty box shows the hint. After you leave the field, both the text and value hold `PR-104`. Clearing the answer removes that value. In read-only mode the widget shows the current text. An empty answer displays the message **No reference entered.**

## If a custom field behaves unexpectedly

| Symptom | First check |
| --- | --- |
| The Custom menu or a field is missing | Check the workspace, selected form and widget type with the developer. A dashboard widget with the same title will appear elsewhere. |
| The pencil has different options | Confirm the widget title and ask which settings its developer exposed. The right pane controls common field properties. |
| A rule sees an old value | Leave the input and inspect the rule in the [rule debugger](/troubleshooting/rule-debugger/). Ask when the widget updates the field and whether the rule reads its text or value. |
| An answer disappears on reopening | Check the test record and its save workflow. Saving the design alone cannot persist a user's answer. |

<a id="whats-next--idea-icon"></a>

### What's next

Explore [Controls](/platform/controls/), [Layout](/platform/controls/layout/) and [Actions](/platform/controls/actions/). For custom behaviour, start with [low-code development](/low-code/) or compare [custom dashboard widgets](/platform/pages/custom/).
