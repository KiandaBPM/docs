---
title: "Modal dialog control"
typora-root-url: ..\..\..\..\..\static
---

A **Modal dialog** displays content over a form while the user stays in the same task. Use one for short instructions, reminders or warnings that need attention at a particular moment. Put essential instructions directly on the form if people need to refer to them while typing.

The **Dialog** holds the content. A rule controls when it opens. Choose a trigger that suits the task, such as a button for optional help or a change to a field for a reminder.

**Example — help someone find an asset code**

Someone entering an **Asset code** may need help finding the number on the equipment. Give them a **View instructions** button. It opens a **Dialog** with an example and a **Close** button so they can return to the same request.

![The Where to find the code dialog explains where to look for the tag and gives P-104 as an example. Close is the only footer button.](/images/layout-guide-instructions.jpg)

Use a [validation rule](/platform/rules/form-actions/validate-input/) if an answer must stop submission. Opening an instruction dialog alone neither checks the answer nor establishes that someone approved it.

## How to get started

In **Administration** > [Designer](/platform/designer/), open an editable test process as an **Administrator** or someone with **Design business process** access. Use a **Request** form with an **Asset code** text box. The [Panel example](/platform/controls/layout/panel/) puts this box inside **Equipment details**.

### Build the instructions dialog

#### How to set the heading for the Dialog

1. Select **Request** and choose **Controls** > **Layout** > **Dialog**. The crossed-out eye indicates that the dialog starts hidden.
2. Select the dialog's outer handle. Under **Field properties**, set **Title** to `Where to find the code`. This becomes the heading of the pop-up.
3. Choose the pencil. Set **Hide "OK" button** to **Yes**, **Hide "Close" button** to **No** and **Enable dismiss (X button right top)** to **Yes**. Keep **Dialog size** at **Default**. Choose **OK** in the editor.

![Dialog settings hide OK, keep Close, enable the top-right X and use the default size.](/images/layout-guide-dialog.jpg)

*The editor's **OK** applies the design change. **Hide "OK" button** controls the button someone sees when the dialog opens.*

#### How to insert body text for the Dialog

1. Select the **Dialog** itself and choose **Controls** > **Layout** > [Richtext](/platform/controls/layout/richtext/).
2. Enter `Tag instructions` for **Title**. In the **Richtext** editor, type “Copy the asset code from the tag next to the barcode. Include the hyphen, as in P-104.” Leave **Show title** off for this message.
3. Select **OK**. Choose **Preview** on the dialog to check the heading, message and **Close** button. Close the preview.

If the instructions appear on the form while the dialog is closed, check whether you added the Richtext to the form or panel. Move it inside the dialog. You can also place inputs in a dialog when the task calls for an answer.

### Open the dialog from a button

The dialog's own **Preview** checks its contents. To open it from the running form, add a button **outside** the dialog and attach a rule to the button.

1. Select the **Equipment details** panel containing **Asset code**, or the form if you have no panel. Choose **Controls** > **Actions** > [Button](/platform/controls/actions/button/).
2. Set **Title** to `View instructions`. Choose **Yes** for **Show in form body** and select **OK**. Select the new button and leave **Perform validation** clear so a person can ask for help with a blank form.
3. With the button selected, choose **Add a rule** > **Workflow** > [Hide or disable](/platform/rules/workflow/hide-or-disable/). Enter `Show code instructions` as the rule title.
4. Under **Action**, select **Request** > **Where to find the code**. Choose the dialog itself, then select **Show**. Leave the conditions empty so the button always opens help. Select **OK**.
5. Check **Rules** on **View instructions**. This example needs only **Show code instructions**. Keep submit, save and close rules on their own buttons.

![The Hide or disable rule is attached to View instructions. Its action targets the Where to find the code dialog on Request and is set to Show.](/images/layout-guide-rule.jpg)

### Test the help button

Save the design and select **Run**. Open **View instructions** with the fields blank. Close the dialog, enter `P-104` in **Asset code** and open the instructions again. When you select **Close**, the request should still be open with `P-104` in place. Repeat in **Mobile preview**.

![Mobile preview showing the help dialog over Request with the X and Close button both in reach.](/images/layout-guide-help.jpg)

*If the button is missing, check that it sits outside the hidden dialog. If the button works only after the form is complete, check **Perform validation**. If the form closes, check which rules are attached to the button.*

### How to edit, move and delete Modal dialog fields

#### How to edit a Modal dialog field

Select the dialog's outer handle and choose the pencil. Check **Title** and **Name (Unique)**. Choose **OK** to apply changes or **Close** to leave the editor.

| Setting | When to use it |
| --- | --- |
| **Hide "OK" button** and **Hide "Close" button** | Choose which footer buttons to display. Keep a clear way to leave the dialog. |
| **Ok button Text** and **Close button Text** | Change a visible button's wording to describe its purpose. |
| **Enable dismiss (X button right top)** | Offer another way to dismiss the dialog. |
| **Dialog size** | Compare **Default** and **Large** with the longest message on a narrow screen. |
| **Keep dialog open on OK** | Use when someone needs to stay in the dialog after selecting **OK**. Provide a separate exit. |

#### How to move a Modal dialog field

Drag the dialog by its outer handle to move it with its contents. Use the Richtext handle only to reposition the message. Check the button's target after the move.

#### How to delete a Modal dialog field

Remove or redirect rules that open the dialog first. Check the controls inside it. Select the dialog, choose the bin and confirm with **OK** or choose **Cancel**.

### How to edit Modal dialog field properties

Check **Title** and **Layout** in [Field properties](/platform/controls/properties/#field-properties). For the size of the pop-up, use **Dialog size** in the pencil editor. Select the nested Richtext to change the message.

### Saving changes and version history

Select **Save** in Designer and review earlier drafts in [Version History](/platform/designer/#version-history). Testing this help button requires no submission.

### What's next  ![Idea icon](/images/18.png)

[Watch the modal dialog walkthrough](/how-to/create-a-modal-dialog/) or [show the request details on a review form](/platform/controls/layout/field-group/).
