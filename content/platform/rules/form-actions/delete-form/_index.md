---
title: "Delete form"
weight: 6
typora-root-url: ..\..\..\..\..\static
---

The **Delete form** rule marks the entire **process instance** for deletion. The [Save form](/platform/rules/form-actions/save-form/) rule commits the deletion.

## When to use

Use this rule when you want to delete a complete record. If you need to keep part of the record, such as an employee's feedback, do not use **Delete form** to remove individual fields.

You can add this rule:

- [x] to a field
- [x] to a form 
- [x] to a process (the rule will run on load)

## How to get started

1. Go to **Administration** > **Designer** and open a process you can edit. Select the **Submit** button on the form and look for the pen icon ![Pen button](/images/penicon.png).

2. Choose **Add a rule** > **Form actions** > **Delete form** and enter a **Title** for the rule.

3. Click **Edit conditions** ![Edit conditions button](/images/editconditions.png) to specify when the rule should mark the instance for deletion. The rule has no additional action settings. See [Conditions](/platform/rules/general/conditions/).

### GDPR example use case

This example uses a process with two forms.

- **Personal Information** collects the employee's name, email address and phone number.

  ![Personal Information form with contact details](/images/examples-form-personal-info.jpg)

- **Company feedback** collects feedback and asks the employee to select **Yes** or **No** for **Delete personal data for GDPR reasons**.

  ![Company feedback form with a Yes or No choice](/images/examples-form-company-feedback.jpg)

> **Important:** Both forms belong to the same process instance. Deleting the instance removes the feedback as well as the contact details.

1. Follow the steps above for the **Submit** button on **Company feedback**.
2. In **Edit conditions**, select **Delete personal data for GDPR reasons**, choose **Equals** and enter `Yes`.

   ![Condition using Equals and Yes for the deletion choice](/images/examples-condition-delete-form.jpg)

3. Click **OK** to save the condition and **OK** to save the rule.

### Check the rule order

Select the **Submit** button and expand **Rules** in the right-hand pane. [Arrange the rules](/platform/rules/general/multiple-rules/) in this order, reusing the existing submit, save and close rules.

1. **Submit form** – Completes the current form.
2. **Delete form** – Marks the instance for deletion if the answer is **Yes**.
3. **Save form** – Commits the deletion if the instance was marked. If the answer is **No**, the instance is saved without a deletion request.
4. **Close form** – Closes the form.

Save the design. **Delete form** alone does not commit the deletion.

### Test the deletion

Use two disposable test instances with fictional data. Record their instance IDs before submitting **Company feedback**. Select **No** on one and **Yes** on the other.

Verify that the **No** instance remains in the list. Ask an administrator to check the **Yes** instance by ID, including in the [Recycle bin](/platform/administration/).

![Five remaining instances with No selected](/images/examples-delete-form-list-widget.jpg)

The screenshot shows five visible records with **No** selected. Absence from a list does not establish permanent deletion.

### Editing, deleting or duplicating rules

When you have clicked on an existing rule, and the rule is visible in the right-hand pane under **Rules**, there are a number of options available to you.

1. To **disable** a rule click the slider across beside the rule name. 

2. To **copy** a rule, click on the **Duplicate** button ![Duplicate button](/images/duplicate-button.jpg) beside the rule name. 

3. To **delete** a rule, click on the **Bin/Trash** button ![Bin/Trash button](/images/bin.png).

4. To **view** a rule, click on the **rule name** to open the **Edit rule** dialog box.

### User tip ![Target icon](/images/05.png)

- For developers, the two steps correspond to calling `model.deleteRecord()` in Ember.js to mark a record for deletion, then `model.save()` to commit it.

### What's next ![Idea icon](/images/18.png) 

To find out more about other form action rules go to [Form Action rules](/platform/rules/form-actions/).

To find out more about other rules go to [Rules](/platform/rules/).
