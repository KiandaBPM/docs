---
title: "Process security"
weight: 5
typora-root-url: ..\..\..\..\..\static
---

## Introduction

Use **Process security** to change access to a single process instance. For example, when a request moves to approval, you may need to add the approvers to the list of security users for that record.

- Set the starting access for the process in **Designer** > **Settings** > **Security**. Select **Enable process security** to choose the security users and mode. See [Process settings](/platform/designer/#security).
- Use the **Process security** rule to change the security users or mode for a particular record.
- Use [Assign form](/platform/rules/workflow/assign-form/) to choose who owns a form. Assigning a form alone does not establish who else can view the record.

![Process settings with Enable process security selected and the fields for security users and mode visible](/images/process-security-settings.jpg)

## When to use

You can add this rule:

- [x] to a field
- [x] to a form
- [x] to a process (the rule will run on load)

## How to get started

In this example, the **Purchase approval** form already has [owners](/platform/designer/forms/owners/). The process already has security enabled. The aim is to add those owners to the security users for the record and keep the existing security mode.

1. Go to **Administration** > **Designer** and open a process you can edit. Select the **Submit** button on **Purchase request**. Look for the pen icon ![Pen button](/images/penicon.png) on the button.

2. Choose **Add a rule** > **Workflow** > **Process security**. In **Title**, enter `Add purchase approval owners to security users`. To limit when the rule runs, click **Edit conditions** ![Edit conditions button](/images/editconditions.png) and set the [conditions](/platform/rules/general/conditions/).

3. Under **Add to process security users**, choose **Form owner(s)**. Under **Select form field**, choose **Purchase approval**. This uses the form owners as the source of the security users.

4. Under **Existing user(s)**, select **Append** to keep the current security users and add the selected owners. **Override** replaces the list of security users. Check who would lose access before using it.

5. Leave **Override security settings?** set to **No** to keep the current security settings. This option is separate from the choice of **Append** or **Override** in step 4.

   ![Process security uses the owners of Purchase approval, appends them to the security users and leaves Override security settings set to No](/images/process-security-append-owners.jpg)

6. Click **OK**. Expand **Rules** on the button to check the rule, then save the design. Test with fictional records in a test workspace using the checks under **User tip**.

### Other ways to select security users

- **Any user** – Under **Select user(s)**, choose [users or groups](/platform/users-groups/) or [partners](/platform/portals/).
- **Current user** – Use the person running the action.
- **Defined in a user field** – Under **Select form field**, choose a [User picker](/platform/controls/input/user-picker/), for example **Line Manager**.

### Change the security mode for a record

To override the mode, set **Override security settings?** to **Yes**, tick **Enable security** and choose a **Process security mode**. The first mode still allows everyone else to view the record. Check the selected mode before you click **OK**.

![Enable security is ticked and the first of three modes is selected, allowing everyone else to view the record](/images/process-security-modes.jpg)

| Process security mode | Who can view or update the record |
| --- | --- |
| **Security users can create, assign to can update, everyone else can view** | Assignees can update the record. Everyone else can view it. |
| **Security users can create, assign to can view and update** | Assignees can view and update the record. |
| **Security users only can create, view and update** | This mode restricts creation, viewing and updates to security users. |

See [Process level security](/security/process-level-security/) for the difference between record access and dashboard visibility.

**Warning!**

> Selecting **Yes** for **Override security settings?** and leaving **Enable security** unticked disables process security for the record. To keep the current settings, select **No**.

![Override security settings is set to Yes and Enable security is unticked](/images/process-security-override-unchecked.jpg)

### Editing, deleting or duplicating rules

When you have clicked on an existing rule, and the rule is visible in the right-hand pane under **Rules**, there are a number of options available to you.

1. To **disable** a rule, click the slider across beside the rule name. 

2. To **copy** a rule, click on the **Duplicate** button ![Duplicate button](/images/duplicate-button.jpg) beside the rule name. 

3. To **delete** a rule, click on the **Bin/Trash** button ![Bin/Trash button](/images/bin.png).

4. To **view** a rule, click on the **rule name** to open the **Edit rule** dialog box.

### User tip ![Target icon](/images/05.png)

Test the rule with separate accounts for an approver, someone who should keep access and someone outside the intended group. Compare access before and after the rule runs. Check the dashboard and the direct record link, then check whether each user can edit the current form. An administrator’s view alone cannot confirm another user’s access.

### What's next  ![Idea icon](/images/18.png)

To find out more about other workflow rules go to [Workflow](/platform/rules/workflow/).

To find out more about other rules go to [Rules](/platform/rules/).
