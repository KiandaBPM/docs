---
title: "Field group control"
typora-root-url: ..\..\..\..\..\static
---

A **Field group** displays a selection of existing fields from another form in the same process. Use it when two stages need the same answers. A Panel organises controls on the current form. A Sub-Form brings in a separate record.

**Example — review existing answers**

A reviewer needs the **Asset code** and **Location** entered on **Request**. Add a **Field group** to **Review** to show both answers without asking anyone to type them again.

**A Field group references the original fields.** In an editable group, changing an answer can change it on the first form too. If the reviewer needs to record a different code while preserving the original, add a separate **Verified asset code** input.

![The Review form shows Equipment to review with Asset code P-104 and Location Pump room.](/images/layout-guide-mirror.jpg)

| What the reviewer needs | Control to use |
| --- | --- |
| The current answers from another form in this process | **Field group** |
| A place to record a new decision or correction | New inputs in a [Panel](/platform/controls/layout/panel/) |
| A sentence that includes a value, such as “Check the asset tag P-104” | [Richtext with a field reference](/platform/controls/layout/richtext/#include-a-value-from-the-form) |
| Another process's record, such as an equipment certificate | [Sub-Form](/platform/controls/layout/subform/) |

## How to get started

Open a test design in **Administration** > [Designer](/platform/designer/) with **Administrator** or **Design business process** access. Use two forms in the same process, **Request** and **Review**. To follow the exercise without submitting a record, make both forms available in **Run**. In a practice process, you can set [Activate with](/platform/designer/forms/#new-form-creation) on **Review** to **Request** so both are active together.

1. On **Request**, check that **Equipment details** contains the **Asset code** and **Location** text boxes. If you need to create them, follow [Build two sections on one form](/platform/controls/layout/panel/#build-two-sections-on-one-form).
2. Select the destination form, **Review**, then choose **Controls** > **Layout** > **Field group**. Give the group the **Title** `Equipment to review` and check **Name (Unique)**.
3. Under **Select fields to group or mirror**, expand **Request** and then **Equipment details** using the plus signs on the left. Select the **Asset code** and **Location** rows by name. The **Add** shortcut on the right creates a field.
4. Expand **Grouped fields**. Check that the list contains exactly those two inputs, with **Asset code** first. Drag a row by its handle to change the order. The bin beside a row removes that reference from the group.
5. Select **OK**. Select the group on **Review** and turn on **Show title** to display **Equipment to review**. If the form already has a separate blue Richtext heading, leave **Show title** clear.

![Under Request, the two selected text boxes are highlighted. Grouped fields lists Asset code first and Location second, with a handle, pencil and bin on each row.](/images/layout-guide-group.jpg)

*Select the two inputs individually. The heading, instruction text and help button stay on Request.*

### Check what an edit changes

![The original Asset code on Request and its mirror on Review share one value. A new Verified asset code text box keeps a separate answer.](/images/layout-guide-shared-value.svg)

*Illustration of the relationship between the two forms. A new box lets the reviewer record a different answer.*

Use fictional values in a test design. Save the design and choose **Run**. For this test both forms and the mirrored fields must be editable.

| Try this | Check the result |
| --- | --- |
| On **Request**, enter `P-104` and `Pump room`. | Both answers are visible on **Request**. |
| Open **Review**. | The group shows `P-104` and `Pump room`. |
| In the group, change `P-104` to `P-105`. Leave the field and return to **Request**. | **Asset code** now shows `P-105`. **Location** is still `Pump room`. |

![On Request, Asset code and the optional Richtext prompt both show P-105 after the change on Review.](/images/layout-guide-prompt.jpg)

*This checks the shared value in the open form. You can close the preview without saving or submitting a record.*

If **Review** is unavailable, check the form's visibility, workflow stage and ownership. If an answer is blank, reopen the group and check the source form, panel and field. A new text box with the same label has its own value.

### How to edit, move and delete Field groups

Select the group's outer handle and choose the pencil. Expand **Grouped fields** to change the selection or order. The pencil beside an individual row opens **Mirror field**. Use **Mirror Label** for alternative wording such as `Requested asset code`. The label still refers to the same answer.

![Mirror field Asset code offers a Mirror Label override.](/images/layout-guide-label.jpg)

Drag the **group's** handle on the form to move the whole group. To remove one item, use the bin on its row inside **Grouped fields**. To remove the whole group from **Review**, select its outer handle and choose the bin. Check the selection before confirming with **OK**, or choose **Cancel**.

## How to edit Field group properties

Select the group. In [Field properties](/platform/controls/properties/#field-properties), check **Field type** is **Field group**. Use **Show title** for the group label, **Visible** to display the group and **Layout** and **Mobile Layout** to set its width.

For a read-only review, clear **Enabled** and test with the intended reviewer. Check that the answers display and cannot be changed through the group. Check the source form separately. For mandatory answers, test the actual submit action and its validation settings. A group label alone cannot tell you which source values are complete.

### Saving changes and version history

Choose **Save** in Designer to keep the design. Review earlier versions in [Version History](/platform/designer/#version-history).

### What's next  ![Idea icon](/images/18.png)

[Add a separate help dialog](/platform/controls/layout/dialog/) or [set the field widths for smaller screens](/platform/controls/properties/#field-properties).
