---
title: "Go to form"
weight: 3
typora-root-url: ..\..\..\..\..\static
---

Use **Go to form** to take the user to another [form](/platform/designer/forms/) in the same process. You can also make that form the current stage. For example, an approver can return a purchase request for changes without starting a new request.

## When to use

Add **Go to form** to a **button**. Decide what should happen when the user clicks it.

- To show another form and keep the current stage, choose **No** for **Set as current form**. Use a navigation button without a **Close form** rule so the user can see the destination.
- To return a task for revision, choose **Yes**. In the example below, the button changes the current form, saves the record and closes it. The requester opens the same record to continue.

## How to get started

This example uses two sequential forms, **Purchase request** and **Purchase approval**. On **Purchase approval**, the **Decision** field includes **Approved** and **Changes requested**. The requester should own **Purchase request** and have access to the record.

1. Go to **Administration** > **Designer** and open a process you can edit. Select the **Submit** button on **Purchase approval**. Look for the pen icon ![Pen button](/images/penicon.png) on the button.

2. Choose **Add a rule** > **Workflow** > **Go to form**. In **Title**, enter `Return for revision`.

3. Click **Edit conditions** ![Edit conditions button](/images/editconditions.png). For the [condition](/platform/rules/general/conditions/), select **Decision**, **Equals** and **Changes requested**. Without this condition, the rule would also return approved requests.

4. Under **Select form**, choose **Purchase request**. Set **Display mode** to **Auto** and **Set as current form** to **Yes**.

   ![Go to form returns the request when Decision equals Changes requested, with Auto and Set as current form set to Yes](/images/go-to-form-return-for-revision.jpg)

5. Click **OK**. With the **Submit** button selected, expand **Rules** in the right-hand pane. In the [rule list](/platform/rules/general/multiple-rules/), move **Return for revision** between **Submit process** and **Save process**. Reuse the existing submit, save and close rules.

   ![Submit process followed by Return for revision, Save process and Close](/images/go-to-form-revision-order.jpg)

   | Rule title in this example | What it does |
   | --- | --- |
   | **Submit process** | [Submit form](/platform/rules/form-actions/submit-form/) completes the approval form. |
   | **Return for revision** | **Go to form** makes **Purchase request** current when the decision is **Changes requested**. |
   | **Save process** | [Save form](/platform/rules/form-actions/save-form/) saves the result, including the change of current form. |
   | **Close** | [Close form](/platform/rules/form-actions/close-form/) exits the record. |

6. Save the design. In a test workspace, [preview the saved design](/platform/designer/#preview-a-process) and submit a fictional purchase request. At the approval stage, choose **Changes requested** and click **Submit**. Reopen the same record as the requester and check that **Purchase request** is current and editable. Test a second request with **Approved** and check that it does not return to the requester.

### If the request does not return as expected

- **The form stays open with a validation message.** Correct the input and try again. A matching [Validate input](/platform/rules/form-actions/validate-input/) rule stops the action before the workflow rules run.
- **The wrong form is current after reopening.** Check the decision value, the selected form and **Set as current form**. Ask an administrator to check [Process history](/troubleshooting/version-history-and-auditing/) for the saved change.
- **The requester can only read the form.** Check [form ownership](/platform/rules/workflow/assign-form/) and [display mode](/platform/designer/forms/display-mode/). **Auto** uses the form state and ownership. **Read mode** displays the form for viewing. **Edit mode** requests an editable form. Check [record access](/platform/rules/workflow/process-security/) separately.

### Editing, deleting or duplicating rules

   When you have clicked on an existing rule, and the rule is visible in the right-hand pane under **Rules**, there are a number of options available to you.

   1. To **disable** a rule, click the slider across beside the rule name. 

   2. To **copy** a rule, click on the **Duplicate** button ![Duplicate button](/images/duplicate-button.jpg) beside the rule name. 

   3. To **delete** a rule, click on the **Bin/Trash** button ![Bin/Trash button](/images/bin.png).

   4. To **view** a rule, click on the **rule name** to open the **Edit rule** dialog box.

### What's next  ![Idea icon](/images/18.png)

To find out more about other workflow rules go to [Workflow](/platform/rules/workflow/).

To find out more about other rules go to [Rules](/platform/rules/).
