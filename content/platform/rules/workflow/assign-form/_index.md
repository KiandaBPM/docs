---
title: "Assign form"
weight: 4
typora-root-url: ..\..\..\..\..\static
---

## Introduction

**Assign form** sets who is responsible for a form on a particular process instance. Choose default owners in the form design when the same team handles every case. Use the rule when the owner depends on information entered on this record or needs to change as work progresses.

Check which form is current and who can open the record separately. Assigning a form does not by itself make that form the active stage.

**Example — choose an approval team by value**

A purchase request can go to Procurement or Finance for approval depending on its value. Both groups use the same approval form.

The [form owners](/platform/designer/forms/owners/) can edit the current, unfinished form by default. To control who can open the record, check [Process security](/platform/rules/workflow/process-security/) separately.

## When to use

You can add this rule:

- [x] to a field
- [x] to a form
- [x] to a process (the rule will run on load)

## How to get started

This example uses **Purchase request** followed by **Purchase approval**. The first form has a numeric **Estimated cost (EUR)** field. Check that the **Procurement approver** and **Finance approver** [groups](/platform/users-groups/#groups) exist and have the intended members.

1. Go to **Administration** > **Designer** and open a process you can edit. On **Purchase request**, select the **Submit** button on the canvas. Look for the pen icon ![Pen button](/images/penicon.png) on the button. If the right-hand pane shows **Form submit rules**, select the button itself.

2. Choose **Add a rule** > **Workflow** > **Assign form**. Enter `Procurement below EUR 1000` in **Title**.

3. Click **Edit conditions** ![Edit conditions button](/images/editconditions.png). For the [condition](/platform/rules/general/conditions/), choose **Estimated cost (EUR)**, select **Less than** and enter `1000`.

4. Under **Select form**, choose **Purchase approval**. This is the form the group will own. To include another form, click **Add** ![Add form](/images/add-plus-action.jpg). Use the **×** beside a selected form to remove it.

5. Under **Assign to**, choose **Any user**. Beside **Select user(s)**, change **Users** to **Groups** and select **Procurement approver**.

6. Under **Existing user(s)**, select **Override** to replace the previous owners. **Append** would keep them and add another owner.

   ![Assign form on Submit with Purchase approval assigned to the Procurement approver group below €1,000 and Override selected](/images/assign-form-purchase-approval.jpg)

7. Click **OK**. Add a second **Assign form** rule to the same button. Name it `Finance from EUR 1000`, use **Greater or equal** `1000` and select **Finance approver** as the only group. Keep **Purchase approval** and **Override**. If you duplicate the first rule, remove **Procurement approver** from the copy. Click **OK**.

8. Expand **Rules** on the button. Place both assignments before **Submit process**, **Save process** and **Close**. See [Multiple rules](/platform/rules/general/multiple-rules/). Save the design and reopen each rule to check the selected group.

### Check the assignment

Use a test workspace and fictional data. [Preview the saved design](/platform/designer/#preview-a-process) and submit a separate request for each amount. Preview can create records. Check **Assign to** in the process list. An administrator can also check [Process history](/troubleshooting/version-history-and-auditing/) to see which rule ran.

| Estimated cost | Expected owner of Purchase approval |
| --- | --- |
| €999.99 | Procurement approver |
| €1,000.00 | Finance approver |
| €1,000.01 | Finance approver |

If exactly €1,000 has no matching rule, check that the Finance condition includes equality. If a [returned request](/platform/rules/workflow/go-to-form/) keeps both groups after its value changes, check **Override** and the groups selected in each rule.

### Other ways to choose the owner

- **Any user** also lets you select individual [users](/platform/users-groups/#users) or [partners](/platform/portals/).
- **Current user** assigns the form to the user running the action.
- **Defined in a user field** uses the selection in a [User picker](/platform/controls/input/user-picker/). Under **Select form field**, choose the picker. In the example below, the person selected in **Requester** will own **User Feedback**.
- **Form owner(s)** uses the owners of the form you choose under **Select form field**.

![User Feedback assigned to the person selected in the Requester field using Defined in a user field](/images/assign-form-select-field.jpg)

### Editing, deleting or duplicating rules

When you have clicked on an existing rule, and the rule is visible in the right-hand pane under **Rules**, there are a number of options available to you.

1. To **disable** a rule, click the slider across beside the rule name. 

2. To **copy** a rule, click on the **Duplicate** button ![Duplicate button](/images/duplicate-button.jpg) beside the rule name. 

3. To **delete** a rule, click on the **Bin/Trash** button ![Bin/Trash button](/images/bin.png).

4. To **view** a rule, click on the **rule name** to open the **Edit rule** dialog box.

### User tip ![Target icon](/images/05.png)

To check the starting owners, select the form in **Designer**, open **Edit form** and look at **Default owner(s)**. If several rules run in sequence, a later **Override** replaces the earlier selection. Use **Append** for additional owners.

### What's next  ![Idea icon](/images/18.png)

To find out more about other workflow rules go to [Workflow](/platform/rules/workflow/).

To find out more about other rules go to [Rules](/platform/rules/).
