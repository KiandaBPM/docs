---
title: "Components"
typora-root-url: ..\..\..\..\static
weight: 4
---

A **Component** is a reusable section of a form. Design its fields, layout and rules together once, then add the section to the processes that need it. A change to a shared validation rule can then reach every process that uses the component. Each process record still holds its own answers.

A component has one form. When you add it to another process, the **component field** in that process refers to the published definition and loads the contents of its form. The process containing the field is sometimes called the **parent process**.

## Decide what to reuse

| What do you want to do? | Where to start |
| --- | --- |
| Group related inputs, give them a common background or show them together on one form | Put them in a [Panel](/platform/controls/layout/panel/). |
| Start with a similar layout and let each design evolve independently | See how to [import or clone design elements](/how-to/reuse-or-clone-process-elements/). |
| Keep the same section and rules consistent across processes | Create a **Component** in Designer. |
| Give users a new way to enter or display a value | Check the [input controls](/platform/controls/input/) and any [custom fields](/platform/controls/custom/) available in the workspace. |

![A single component supplies the same fields to two processes. Each process stores its own answers.](/images/component-guide-reuse.svg)

*The design is shared. Reusing the section in a second process leaves its answers independent of the first.*

## Plan the shared section

You need access to [Designer](/platform/designer/) and permission to maintain the component and the processes where you will use it. Agree who will maintain the definition. Identify any rules that depend on other fields, data sources or custom controls. Keep a rule with the component when it should apply everywhere. Keep decisions specific to one workflow, such as who approves a request, in that process.

Choose field names that are unique across the parent process, including its other forms. A component's visual boundary does not give its fields a separate set of names. Check the names and rule references in each intended design before publishing a change.

### How to create a new component

1. Open **Administration** > **Designer**. On **Process design**, open the arrow beside **Add new** and select **Component**.
2. In **Add new component**, enter a **Process title** that designers will recognise. Check the suggested **Process ID (unique)**. Choose an ID that is unique across both processes and components.
3. Use **Description** to explain what the section collects and any dependencies. Choose or create a **Group** to organise it. Set **Administrators** for the people who will look after it. See [process security](/security/process-level-security/).
4. Select **Save**. In the component designer, build the section on its single form. You can combine standard controls, rules and custom fields or rules available in this workspace.
5. Save the design. When the section is ready for reuse, **publish the component**. This makes it available to designers adding it to a process.

![The Add new menu offers Component below Process.](/images/component-guide-new-menu.jpg)

*Use the arrow to choose what to create. The main button starts a process.*

![Add new component with a title, generated ID, description, group, administrators and Save.](/images/component-guide-new-component.jpg)

*The dialog uses the labels Process title and Process ID even when you are creating a component.*

### Adding a component to a process

1. Open the **parent process** in Designer. Select the destination form or the panel that should contain the section.
2. Open **Controls** > **Components** and select the published component by title. Check that the component field and its contents appear in the intended section.
3. Check layout, field names and rules that refer to other fields. Save the parent design.
4. Use **Run** to check the section with test data. Review on-load and button rules first. A [preview](/platform/designer/#preview-a-process) can create real records or trigger other actions.

### Accessing an existing component

In **Administration** > **Designer**, open the relevant group and look for **Component** in the **Type** column. Select the **title** to open its form and work on the fields and rules.

### Editing an existing component

To change the **title**, **description**, **group** or **administrators**, select the row's **pencil**, edit the details and confirm the dialog. To change the section itself, open the title, edit the form and save the draft.

**Before publishing an update**, list the processes that depend on the component. Check what happens if you add a required field, rename an input or change a rule. Test each affected design in a test workspace, including a record created with the earlier design where appropriate.

The component field tracks the major version of the component it loaded. Kianda uses that version to upgrade the section automatically after a component update. The parent process has its own version history. When checking a change, reopen each dependent design and verify the actual section and its behaviour.

## Worked example — use Requester details in two processes

An equipment request and a training request both need a name and a work email. The training course and equipment description belong to their respective processes. This makes the contact section a good candidate for reuse.

1. In a test workspace, create **Requester details** with the unused ID `requester-details`. Describe it as “Collect the requester name and work email for a request.”
2. On the component form, add a **Richtext** field. Type **Requester details** in its editor, set **Custom CSS class name** to `section-title` and choose the dark blue **Colour scheme**. Clear **Show title**.
3. Select the form again. Directly below the heading, add a white **Panel** with `panel-card`, **12** columns, **Card design?** set to **No** and **Show title** clear. See [Build two sections on one form](/platform/controls/layout/panel/#build-two-sections-on-one-form).
4. Select the panel before adding each text box. Set their titles to **Full name** and **Work email** and check **Name (Unique)** for each. Use `requesterFullName` and `requesterWorkEmail` if they are available in both processes. Make **Work email** required.
5. Save and publish this test component. Add it to the request form in each test process. Save both designs and preview each one separately.
6. In one preview enter a fictional name and leave the email blank. Check the required indicator. In a fresh preview of the other process, check that the same section appears with its own inputs.

![Panel settings with panel-card, a white background, 12 columns and Card design set to No.](/images/layout-guide-panel.jpg)

**Expected result.** Both forms show a blue heading above a white card with the same two fields. Typing a name in one request leaves the other request unchanged. The course and equipment fields stay outside the shared section.

## If the section looks wrong

| Symptom | What to check |
| --- | --- |
| The component is missing from Controls | Check the workspace, row type and publication of the component itself. Reselect the destination form. |
| The section appears in the wrong card | Check which panel was selected when you added it. The heading and the panel are separate controls. |
| A rule works in one process only | Check for duplicate field names, missing inputs or workspace dependencies. Follow the [rule debugger](/troubleshooting/rule-debugger/) to see which condition ran. |
| Another design still shows an older section | Check which component ID the section uses, confirm the update was published and reopen the design. Check whether the designer used a separate copy. |

## Related guides

See [Forms](/platform/designer/forms/) for organising work into stages and [control properties](/platform/controls/properties/) for choosing which part of the layout to change.
