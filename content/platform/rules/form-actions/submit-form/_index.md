---
title: "Submit form"
weight: 3
typora-root-url: ..\..\..\..\..\static
---

The **Submit form** rule completes the current form and makes it read-only. By default, the next form in the process becomes active. The default **Submit** button already includes this rule.

### When to use

Use **Submit form** when the user has finished the current stage. To let the user save progress and return to the same stage, use [Save form](/platform/rules/form-actions/save-form/).

You can add this rule:

- [x] to a field
- [x] to a form
- [x] to a process (the rule will run on load)

## How to get started

This example uses two forms, **Incident** followed by **Review**.

1. Go to **Administration** > **Designer** and open a process you can edit. Select the **Submit** button on **Incident** and look for the pen icon ![Pen button](/images/penicon.png).

2. In the right-hand pane, expand **Rules**. Open the existing **Submit form** rule. Its **Title** may be **Submit process**. If the button has no submission rule, choose **Add a rule** > **Form actions** > **Submit form**.

3. Check that the dialog heading ends in **Submit form**. Enter a descriptive **Title**. To limit when the rule runs, click **Edit conditions** ![Edit conditions button](/images/editconditions.png) and configure the [conditions](/platform/rules/general/conditions/).

4. Under **Set process status**, choose one of the following options.

   - **Auto (Current form title)** – When the user submits **Incident**, **Review** becomes active and the status changes to **Review**. When both forms are complete, the status changes to **completed**.
   - **Manual** – Enter the status you want to display in **Status text after submit**, for example `open`.

5. Click **OK** and save the design. Submit a test incident and check the **Status** column for that instance in your dashboard.

The list below shows the automatic status for an instance awaiting review and two completed instances.

![Process list showing Review and completed in the Status column](/images/examples-submit-form-status.jpg)

The following example sets the status to `open` manually.

![Submit form rule with Manual selected and status text set to open](/images/submit-rule.jpg)

### Automatic status with multiple active forms

When several forms become active together, **Auto (Current form title)** uses the title of the **first form in the group**.

For example, a subcontractor onboarding process activates these forms together in the following order.

1. Company Details
2. QEHS
3. Finance
4. Risk

The automatic process status is **Company Details**. To display a different status, choose **Manual**.

### Submitting multiple forms

The form's **Submit mode** controls which forms the user submits. The default is **Only this form**. To submit all editable forms together, choose **All forms in edit mode**. See [Form display modes](/platform/designer/forms/display-mode/).

### Editing, deleting or duplicating rules

When you have clicked on an existing rule, and the rule is visible in the right-hand pane under **Rules**, there are a number of options available to you.

1. To **disable** a rule click the slider across beside the rule name. 

2. To **copy** a rule, click on the **Duplicate** button ![Duplicate button](/images/duplicate-button.jpg) beside the rule name. 

3. To **delete** a rule, click on the **Bin/Trash** button ![Bin/Trash button](/images/bin.png).

4. To **view** a rule, click on the **rule name** to open the **Edit rule** dialog box.

### User tip ![Target icon](/images/05.png)

- If the next form is active but the dashboard still shows a custom status, check whether **Set process status** is set to **Manual**.

### What's next ![Idea icon](/images/18.png) 

To find out more about other form action rules go to [Form Action rules](/platform/rules/form-actions/).

To find out more about other rules go to [Rules](/platform/rules/).
