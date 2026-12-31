---
title: "Form action rules"
weight: 8
---

**Form action rules** control what happens to a form and its record when someone takes an action. **Save form** stores changes, **Submit form** completes the current stage and **Close form** leaves the form. Check which rules are attached to a button before relying on its label.

**Example — save a draft or send it for approval**

A buyer who needs to return to a draft can save progress. When the request is ready for approval, the button can submit the form, save the change and close the request.

## Getting started with Form action rules

Open a test design in **Administration** > **Designer** with **Administrator** or **Design business process** access. Select the button and expand **Rules** on the right. Check the existing rules before adding any. Open a rule to see its type in the dialog heading. A rule called **Submit process** can be a **Submit form** rule.

For a missing action, choose **Add a rule** > **Form actions**.

![The Form actions menu shows Validate input, Field display mode, Submit form, Save form, Close form and Delete form](/images/rule-guide-form.jpg)

*Use the menu names to identify the actions on your button.*

| Action | Effect |
| --- | --- |
| [Validate input](/platform/rules/form-actions/validate-input/) | Show an error and stop when the invalid condition matches. |
| [Field display mode](/platform/rules/form-actions/field-display-mode/) | Temporarily override the automatic display mode of a field or form. |
| [Submit form](/platform/rules/form-actions/submit-form/) | Complete the current form and make it read-only. By default the next form becomes active. |
| [Save form](/platform/rules/form-actions/save-form/) | Store the process instance, including any changes of stage. |
| [Close form](/platform/rules/form-actions/close-form/) | Leave the form and navigate to the configured destination. |
| [Delete form](/platform/rules/form-actions/delete-form/) | Mark the entire process instance for deletion. Saving commits the deletion. |

### Choose the button sequence

- **Save a draft and keep editing.** Use **Save form**. Leave **Submit form** and **Close form** off this button.
- **Save a draft and leave.** Use **Save form** followed by **Close form**. Reopen the record to continue at the same stage.
- **Send for approval.** Validate the request, [assign the next form](/platform/rules/workflow/assign-form/), then run **Submit form** → **Save form** → **Close form**. Reuse the default actions where present.

For a process with **Purchase request** followed by **Purchase approval**, **Auto (Current form title)** on **Submit form** sets the status to **Purchase approval** when that form becomes active. If several forms become active together, Kianda uses the first form title in the group.

### Stop a request with a zero or negative total

Suppose **Estimated cost (EUR)** is the numeric total of the purchase lines. Check the total on **Submit** before assigning an approver. Make sure the total is available before the click. An ordinary calculation rule on that button would run after validation.

1. Select the **Submit** button on **Purchase request**. Under **Field properties**, enable **Perform validation**.
2. Choose **Add a rule** > **Form actions** > **Validate input**. Give the rule the title `Check purchase total`.
3. Under **Edit conditions**, choose **Estimated cost (EUR)**, **Less or equal** and `0`. Describe the **invalid** case.
4. In the error message, enter `Add at least one purchase line with a positive total.` Click **OK** and save the design.

![Submit button properties with Perform validation selected](/images/rule-guide-perform.jpg)

*Check Perform validation on the button itself.*

![Validate input on Submit checks Estimated cost (EUR) Less or equal 0 and asks for a positive purchase line](/images/rule-guide-validate.jpg)

*The condition describes when the buyer should see the message.*

In an isolated test process, try a zero total. The message should appear and the request should stay open. Kianda skips the assignment, submission, save and close actions even if an assignment appears above the check in **Rules**. With a positive total, the button can proceed if the remaining checks pass.

If a zero total gets through, check the selected button, **Perform validation** and the comparison. If a positive request stays open, check the other validation messages and whether **Close form** is present. Use fictional data and test recipients. Preview can create records.

### Delete a complete record

> **Warning.** **Delete form** affects all forms in the instance, including any feedback held in those forms. To remove an item in a connected source, see [Delete item](/platform/rules/data/delete-item/).

For a deliberate deletion on submission, use **Submit form** → **Delete form** → **Save form** → **Close form**. Put an explicit condition on **Delete form**, such as **Delete this request** **Equals** **Yes**, so an ordinary submission keeps the record. Check both choices with disposable test records.

### What's next  ![Idea icon](/images/18.png)

See [Rule order](/platform/rules/#rule-order) for the three queues and [Go to form](/platform/rules/workflow/go-to-form/) for returning a request to its owner.
