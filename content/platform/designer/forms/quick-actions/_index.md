---
title: "Form quick actions"
typora-root-url: ..\..\..\..\..\static
---

**Form quick actions** give selected people a shortcut to a task on the record they have open. They appear in the three-dot menu at the top right of a running form. You choose which commands to offer on each form and who can use each one.

Use **Re-assign** when someone needs to hand a case to a colleague, **Edit** when an authorised person needs to correct an answer, or a **custom action** to put an existing button's behaviour in the menu. If every case needs the same handover, a workflow rule can handle it automatically.

**Example.** On a long **Request** form, a **Close request** shortcut lets the user run the **Close** button's rules without scrolling to the bottom.

![The open three-dot menu on Request offers Close request](/images/designer-guide-menu.jpg)

## How to get started

1. With **Administrator** or **Design business process** access, open the design in **Administration** > **Designer**. Select the form, for example **Request**, then select its pencil ![Edit form](/images/penicon.png).
2. In **Edit form**, select **Enable quick actions**. Choose the action you need. The picture shows all three settings so you can locate their individual **…** buttons.
3. Select **…** beside the chosen action. Configure who can run it and what it does. Select **OK** in the action settings, then **OK** in **Edit form**. Save the design.

![Enable quick actions with separate settings buttons for re-assign, edit and custom action](/images/designer-guide-quick.jpg)

**Choose who can run each command.** The action's users box says **Leave blank for admins only**. To include other people, select the intended **Users**, **Groups** or **Partners**. Check **Allow form owners** separately. Leave it clear if ownership alone should not enable the action. The user also needs [access to the record](/platform/designer/#security).

### Enable reassignment

Use **Enable re-assign** when an authorised person needs to hand a particular request to someone else.

1. On the form you want to hand over, select **Enable re-assign** and its **…** button.
2. In **Re-assign action users**, choose who can perform the handover. For example, a review coordinator might be allowed to reassign work when someone is away.
3. Select **Allow form owners** if the current owners may also hand over their work. Confirm both dialogs and save the design.

![Re-assign action settings with a separate Allow form owners option](/images/designer-guide-reassign.jpg)

The coordinator chooses the new assignee when using the action on the record. To route every request by value, use [Assign form](/platform/rules/workflow/assign-form/). To change the starting team, change the [default owners](/platform/designer/forms/owners/#changing-default-owners).

### Enable edit

Use **Enable edit** for a controlled correction. For example, a supervisor might need to fix an asset code while the request is under review.

| In **Edit action settings** | What to decide |
| --- | --- |
| **Edit action users** | Who may make a correction? |
| **Allow form owners** | Should owners have this shortcut too? |
| **When editing auto hide form footer buttons** | Should the usual footer buttons disappear during the correction? |
| **Trigger rules on save** | Should saving the correction also run rules from an action field? |
| **Save action field** | When triggering rules, which field's rules should run? Inspect that field in Designer first. |

![Edit action settings with Trigger rules on save selected to reveal the empty Save action field](/images/designer-guide-edit.jpg)

If you only intend to correct a value, check for submission, reassignment, notifications or external updates on the selected field. A **Submit** button can advance the process. Leave **Trigger rules on save** clear unless the correction needs those rules. Confirm both dialogs and save the design.

### Enable custom action

A custom action runs the rules of the selected action field. Choose the audience in **Custom action users** and decide whether to include form owners. Inspect the target's rules and conditions before offering the shortcut.

| Setting | Effect |
| --- | --- |
| **Action label** | The command users see in the menu. Choose a verb that describes what will happen. |
| **Target action field** | The field whose action runs. Changing its rules can also change the shortcut's behaviour. |
| **Action display mode** | **Read-only mode** shows the command when viewing, **Edit mode** when editing and **Both** in either mode. The audience settings still apply. |

**Worked example — close a long form.** Try a **Close request** shortcut in the [unpublished practice design](/platform/designer/#add-new-forms). Use an administrator test account for the example. Closing a form can discard unsaved entries.

1. Select the **Close** button on **Request** in Designer. Expand **Rules** and check that its only action is [Close form](/platform/rules/form-actions/close-form/). Check the close rule for a redirect. If the button redirects, saves, submits or runs other actions, use a clean practice form instead.
2. Select **Request** again, open **Edit form** and choose **Enable quick actions** > **Enable custom action**. Select **…** beside the custom action.
3. Leave **Custom action users** blank and **Allow form owners** clear for this administrator test.
4. Set **Action label** to `Close request`. Under **Target action field**, choose the existing **Request** > **Close**. The label is what the user sees. The target supplies the behaviour.
5. Under **Action display mode**, select **Both**. Choose **Read-only mode** or **Edit mode** when the shortcut should appear in just one mode.
6. Select **OK** twice and save the draft in Designer.

![Custom action settings with Close request as the label, Request then Close as the target and Both as the display mode](/images/designer-guide-custom.jpg)

**Check the result.** After checking the design's on-load rules, select **Run** and leave the fields blank. On **Request**, open the top-right **⋮** and choose **Close request**. The running form should close. Use the red **X** on the preview toolbar to return to Designer.

If the command is missing, check the selected form, the action's users, **Allow form owners** and the current [display mode](/platform/designer/forms/display-mode/). If the command is present but does the wrong thing, inspect the target field and its rules. Changing the label leaves those rules in place.
