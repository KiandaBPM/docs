---
title: "Validate input"
weight: 1
typora-root-url: ..\..\..\..\..\static
---

Use **Validate input** to stop an action when a value fails a check. Set the [conditions](/platform/rules/general/conditions/) to describe the **invalid** input. For example, if an incident date must be in the past, show an error when the date is today or later.

## When to use

You can add this rule:

- [x] to a field
- [x] to a form 
- [x] to a process (the rule will run on load)

### How validation affects rule execution

When the user clicks a button with validation enabled, Kianda processes three queues in order.

1. **Validation queue** – Kianda checks the validation rules.
2. **Rules queue** – Kianda runs the normal rules, such as assigning a form or sending an email.
3. **Saving and closing queue** – Kianda runs the save and close actions.

When the conditions of a **Validate input** rule are met, Kianda displays the configured message and stops execution. No normal rules run. The form stays open and the action saves no changes.

For example, the **Submit** button below has three rules. If validation fails, **Submit process**, **Save process** and **Close** are all skipped.

![Submit button with Submit process, Save process and Close rules](/images/submit-button-rules.jpg)

## How to get started

In this example, the user must enter an incident date before today.

1. Go to **Administration** > **Designer** and open a process you can edit. Select the [Date field](/platform/controls/input/date/) called **Date of Incident**, select **Required** and save the design.

2. Select the **Submit** button on the form. Look for the pen icon ![Pen button](/images/penicon.png) and check that **Perform validation** is enabled under **Field properties**.

3. Choose **Add a rule** > **Form actions** > **Validate input**. In the **Title** field, enter `Validate incident date`.

4. Click **Edit conditions** ![Edit conditions button](/images/editconditions.png). Select **Date of Incident** and choose **Is After Today**.

   ![First condition with Is After Today selected for Date of Incident](/images/examples-condition-after-today.jpg)

5. Click **Add condition**. Select **Date of Incident** again and choose **Is Today**. Join the two conditions with **Or** and click **OK**. The first condition alone would allow today's date.

6. Under **Error message to display when rule conditions above apply**, enter `Date must be a past date.` Leave **Trigger rules if validation condition apply** empty for this example.

7. Click **OK** and save the design.

### Test the validation

Use **Run** in Designer to preview the process with test data. A successful submission in preview can create a real record. Complete the other required fields so you can check the date in isolation.

| Date of Incident | Expected result when you click Submit |
| --- | --- |
| Empty | The required field check blocks submission. |
| Today | The past-date message appears and execution stops. |
| Tomorrow | The past-date message appears and execution stops. |
| Yesterday | The date passes this check. Other validation rules can still block submission. |

![A future incident date displays the message Date must be a past date](/images/examples-validate-input-error-message.jpg)

### Editing, deleting or duplicating rules

When you have clicked on an existing rule, and the rule is visible in the right-hand pane under **Rules**, there are a number of options available to you.

1. To **disable** a rule click the slider across beside the rule name. 

2. To **copy** a rule, click on the **Duplicate** button ![Duplicate button](/images/duplicate-button.jpg) beside the rule name.

3. To **delete** a rule, click on the **Bin/Trash** button ![Bin/Trash button](/images/bin.png).

4. To **view** a rule, click on the **rule name** to open the **Edit rule** dialog box.

### User tip ![Target icon](/images/05.png)

- If the message appears for the wrong dates, use the [Rule debugger](/troubleshooting/rule-debugger/) to check the selected field and the two conditions. Check that they are joined with **Or**. A date cannot be both today and after today.

### What's next ![Idea icon](/images/18.png) 

To find out more about other form action rules go to [Form Action rules](/platform/rules/form-actions/).

To find out more about other rules go to [Rules](/platform/rules/).