---
title: "Form display modes"
linkTitle: "Form display modes"
weight: 2
typora-root-url: ..\..\..\..\..\static
---

A form's **display mode** determines what a person can do with the information on screen. In **Read mode**, they can see the values but cannot change them. In **Edit mode**, they can change enabled fields. A form in edit mode can still contain individual read-only fields.

Kianda normally determines the mode from the stage the record has reached and who owns the form. A rule can change the mode temporarily. This lets you keep an earlier answer visible while someone completes their own part of the work.

**Example.** A reviewer may need to read the asset code on a submitted **Request** and enter notes on **Review**. Both forms belong to the same record, but the reviewer needs to edit only one of them.

## Find the reason a form is read-only

First check whether the person can open the record, select the tab and see the field. A disabled tab, a form open in read mode and a single locked field have different causes.

| What the user sees | What to check first |
| --- | --- |
| The record will not open | Check [record access](/platform/designer/#security). A display rule cannot give someone access to a record they cannot open. |
| A later form has a disabled tab | Check which form is current and whether the later form should activate with it. |
| The form opens and the values are readable, but the user cannot type | Check whether the form has been submitted, who owns it on this record and whether a rule requested **Read mode**. |
| One field is locked while the others work | Select the field in Designer. Check **Enabled**, any parent panel and rules targeting the field. |
| A menu command is missing | Check the users allowed to run the [quick action](/platform/designer/forms/quick-actions/) and the modes in which it appears. |

### Setting display modes statically

With **Administrator** or **Design business process** access, select the form in Designer and choose its pencil. Check **Default owner(s)** and **Activate with**. These determine who normally has the work and when the form becomes active. To prevent input in one field, select that control and check **Enabled**. Use record security for access restrictions.

**Example — compare two activation settings.**

1. In **Administration** > **Designer**, open the [two-form practice process](/platform/designer/forms/#new-form-creation). Select **Review** and its pencil.
2. Check **Default owner(s)**. Use the same test account on **Request** and **Review** so you can test activation on its own.
3. Leave **Activate with** blank for a separate review. Choose **Request** if the two forms should be available together. Select **OK** and save the draft.
4. In a practice design with no external actions, [test both settings](/platform/designer/forms/#try-both-forms-together). Avoid the form's **Save** and **Submit** buttons. With both forms active, check that you can enter **Review notes** before submitting **Request**.

![Mobile preview of an editable Review notes field with Request and Review in the bottom navigation](/images/designer-guide-phone.jpg)

The phone preview shows the grouped example with **Review** selected. If you expect a footer and it is missing, check **Settings** > [Tabs](/platform/designer/#tabs) > **Enable mobile navigation**.

### Changing form display dynamically with rules

Use [Field display mode](/platform/rules/form-actions/field-display-mode/) for a temporary change during a task. Under **Field or form**, choose the narrowest target that covers the values you need to protect from accidental edits. Set **Read mode** to keep those values visible. Provide a way to restore **Edit mode** if a correction is allowed. A display rule leaves the assignment unchanged.

**Worked example — check an asset code before handover.**

1. In the practice draft, add a [Button](/platform/controls/actions/button/) to **Request** called `Check code`. Start with a button that has no other rules.
2. Select the button. Choose **Add a rule** > **Form actions** > **Field display mode**. Give the rule the title `Lock asset code`.
3. Under **Action**, set **Field or form** to **Asset code** and select **Read mode**. Select **OK**. Selecting **Request** would apply the change across the form.
4. Add a second button called `Correct code`. Give it a **Field display mode** rule for the same field, this time with **Edit mode**. Keep the buttons outside any area you plan to lock.
5. Save the design. In a fresh preview, enter `P-104`, choose **Check code** and try to change the value. You should see the code but be unable to change it. Choose **Correct code** and check that you can type again. Exit with the red **X**.

![Field display mode rule showing the Field or form selector and Edit mode and Read mode choices](/images/field-display-rule.jpg)

If you add **Edit conditions**, test both outcomes. A rule that stops matching can leave the earlier display change in place. Provide an explicit way to switch back and check the order in the [Rule debugger](/troubleshooting/rule-debugger/).

To show another form, use [Go to form](/platform/rules/workflow/go-to-form/). Choose **No** for **Set as current form** to keep the current stage, or **Yes** to change it. **Auto** uses form state and ownership to determine the mode.

### What's next  ![Idea icon](/images/18.png)

For a handover, check [Form owners](/platform/designer/forms/owners/) and [Assign form](/platform/rules/workflow/assign-form/). For a controlled correction by a designated user, see [Enable edit](/platform/designer/forms/quick-actions/#enable-edit).
