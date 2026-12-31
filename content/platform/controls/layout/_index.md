---
title: "Layout controls"
weight: 2
typora-root-url: ..\..\..\..\..\static
---

**Layout** controls organise what people see and how they move through a form. A **Panel** holds related controls. **Richtext** provides instructions or headings. A **Field group** displays existing fields from another form in the same process, while a **Sub-Form** displays a linked record.

Choose a separate form when a task needs its own owner or submission. A new section alone keeps the work on the current form.

**Example — organise an equipment request**

On an equipment request, group the asset code and location under **Equipment details**. Give the person arranging the visit a separate **Site access** section.

## Getting started with Layout fields

In **Administration** > [Designer](/platform/designer/), open a test process you can edit. You need **Administrator** or **Design business process** access. Select the destination form and expand **Controls** > **Layout**.

![Layout in Designer lists Panel, Dialog, Richtext, Field group and Sub-Form](/images/subform-menu.jpg)

*Select the form first. If you select a panel or a table, the new control can go inside it.*

| What should appear on the form? | Choose |
| --- | --- |
| A section of related fields with a responsive layout | [Panel](/platform/controls/layout/panel/) |
| A message or a prompt in a separate window | [Dialog](/platform/controls/layout/dialog/) |
| Formatted instructions, a heading or a banner | [Richtext](/platform/controls/layout/richtext/) |
| Fields from another form in the same process, such as the original requester's answers | [Field group](/platform/controls/layout/field-group/) |
| An independent record from a child process, such as a subcontractor's certificate | [Sub-Form](/platform/controls/layout/subform/) |

### How to add, edit, move and delete Layout fields

#### How to add Layout fields

To [build two sections](/platform/controls/layout/panel/#build-two-sections-on-one-form), repeat these steps for each part of the form.

1. Select the **form** and add **Richtext**. Type the heading in the editor, enter `section-title` in **Custom CSS class name** and choose the dark blue **Colour scheme**.
2. Select the **form** again and add a **Panel** directly below the heading. Use `panel-card` in the panel's **Custom CSS class name** and keep the white background.
3. Select the **panel** and add its inputs. Return to the **form** before you start the next heading.

![Equipment details above a white card with Asset code and Location, then Site access above a second card with Access notes.](/images/layout-guide-sections.jpg)

*Each blue heading sits outside its card. The first card also has a [prompt that uses the asset code](/platform/controls/layout/richtext/#include-a-value-from-the-form) and a [help button](/platform/controls/layout/dialog/#open-the-dialog-from-a-button).*

For a **Sub-Form**, create the child process first. In the new field dialog, choose **Select a process design** and select the fields to display. See [Sub-Form](/platform/controls/layout/subform/) for a worked example.

#### How to edit Layout fields

Select the field title or drag handle ![Drag handle](/images/draghandlewhite-frame.png). Choose the pencil ![Edit field](/images/penicon.png) to edit the field. Check the title in the dialog before making changes. Select **OK** to keep your edits or **Close** to leave the dialog.

#### How to move Layout fields

Drag the field by its handle ![Drag handle](/images/draghandlewhite-frame.png) to the new position. The fields inside a panel move with it. Move a separate Richtext heading as well. Check the result on a narrow screen.

#### How to delete Layout fields

Select the field, check which controls it contains and review rules that refer to it. Select the bin ![Delete field](/images/binicon.png) and confirm with **OK** to remove the control from the design.

Deleting a parent record is a separate operation. Check [Cascade delete child records](/platform/controls/layout/subform/#choose-how-the-child-form-opens) before allowing anyone to delete records containing subforms.

### How to edit Layout field properties

Select a control to see **Field properties** on the right. Check **Field type** and **Title** to confirm the selection. **Show title** controls the field label. In the two-section example, leave it off for both Richtext and Panel so that only the heading in the Richtext editor appears. **Visible** controls whether the field is shown and **Enabled** controls interaction. Where available, **Required** marks a value as mandatory.

Use the blue **Layout** bar to set the width. Expand the layout options to check **Mobile Layout**. For example, two fields that share a row on desktop can each use the full width on a phone. See [Field properties](/platform/controls/properties/#field-properties).

### Saving changes and version history

Choose **Save** ![Save the design](/images/saveprocess.png) in Designer. Use [Version History](/platform/designer/#version-history) to review earlier designs before reverting a change.

### What's next  ![Idea icon](/images/18.png)

[Display subcontractor certificates in a questionnaire](/platform/controls/layout/subform/) and [mark a certificate as verified on approval](/platform/rules/data/set-subform-field/).
