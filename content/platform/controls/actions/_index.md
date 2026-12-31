---
title: "Actions"
weight: 3
linkTitle: "Actions"
typora-root-url: ..\..\..\..\..\static
---

**Action** controls let people do something on a form, such as run a rule, open a resource, mark up an image or sign. Choose the control according to what the person needs to accomplish. **Input** controls collect values and **Layout** controls organise the form.

**Example — choose actions for an inspection**

An inspector needs to open a checklist, mark the joint that needs attention in a photo and sign the inspection. Halfway through, they may need to save their work. Each of these tasks uses a different **Action** control.

## Getting started with Action controls

| What does the inspector need to do? | Add this control | What to configure |
| --- | --- | --- |
| Save progress or hand the inspection over | [Button](/platform/controls/actions/button/) | Attach the rules that should run when the inspector selects it. |
| Consult the checklist without leaving the inspection | [Link](/platform/controls/actions/link/) | Enter the checklist address and choose **New tab**. |
| Point out the joint in a site photo | [Image](/platform/controls/actions/image/) | Collect the photo in a **File** field first, then select that field as the image source. |
| Sign the inspection | [Signature](/platform/controls/actions/signature/) | Choose the signing method and whether the inspector must authenticate. |

### Build the inspection form

1. Open a test process in **Administration** > **Designer** with **Administrator** or **Design business process** access. Select the inspection form and the panel where you want the field.
2. Open **Controls** > **Actions** and choose a control. Enter a **Title** the inspector will recognise. Check **Name (Unique)** before using it in rules or expressions.
3. Add **Help text** for anything the title leaves out, such as where a link opens. Use **Custom CSS class name** only if you have a matching style in [Global CSS](/low-code/global-css/).
4. Complete the control's settings and select **OK**. Select the field to check its properties. For a button, inspect **Rules** before adding an action.

![Actions menu with Button, Link, Image and Signature.](/images/action-guide-menu.jpg)

*Use Actions for the photo display. The File control that accepts the upload is under Input.*

For this example, put the checklist above the inspection notes and the signature below the photo. Give the inspector a way to **Save and continue** before signing. Keep **Submit** for the completed inspection. [Form action rules](/platform/rules/form-actions/) determine whether a button stores progress, completes a stage or closes the record.

### How to edit, move and delete Action fields

- **Edit** the title or options by selecting the field and the pencil ![Edit field](/images/penicon.png). Select **OK** to apply the change.
- **Move** the field by dragging its handle ![Drag handle](/images/draghandlewhite-frame.png) to the new position. Check the reading order on a phone.
- **Delete** a field only after checking the rules, conditions and expressions that refer to it. Select the field, choose the bin ![Delete field](/images/binicon.png) and confirm with **OK**.

### How to view and edit Action control Field Properties

Select the field by its title or handle. Use **Field properties** on the right to check the **Field type** and **Title**. Use **Show title** to display the label, **Visible** to show the field and **Enabled** to allow interaction. Adjust **Layout** for desktop and mobile.

The options depend on the control. For example, a Button has **Perform validation**. If the photo should be mandatory, check the **Required** setting on the File field that collects it. See [Field properties](/platform/controls/properties/).

### Saving changes and version history

Save the design in Designer. Use **Design Version History** to review or restore a previous design. Saving a process design and saving an inspector's record are separate actions.

Test the complete handover with fictional data in an isolated process. Preview can create records and trigger rules. Check destinations, recipients and permissions before testing. Reopen a saved draft, finish the inspection and check what the reviewer can see after submission.

### What's next  ![Idea icon](/images/18.png)

Start with [a button that saves without closing](/platform/controls/actions/button/), or compare the other [control categories](/platform/controls/).
