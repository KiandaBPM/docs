---
title: "Adding Conditions"
typora-root-url: ..\..\..\..\..\static
weight: 1
---

A **condition** is a test Kianda evaluates when a rule is triggered. The event determines **when to check**. The condition determines **whether to act**. If the rule offers an otherwise action, you can also define what happens when the test fails.

Choose the value to test, an operator and, where needed, a comparison value. Depending on the selector, you can use a form field or a common record value such as **Status** or **Modified by**. Combine tests with **And** when all must match or **Or** when any can match.

**Example — check a purchase threshold**

A buyer can leave **Supplier** blank on a small purchase. At €1,000 or more, the buyer must choose a supplier before submitting. To show a useful error message, write the condition for the case that should **stop** submission.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/conditions-example.gif">
  <img src="/images/conditions-example-still.png" alt="With Supplier blank, €999.98 passes this check and €1,000 triggers the message. Choosing a supplier at €1,000 clears the cause of the error." style="max-width:100%;height:auto">
</picture>

*Illustrated validation check. Both tests must be true at the same time for the message to appear.* [Replay the GIF](/images/conditions-example.gif) · [View the still](/images/conditions-example-still.png)

| Part of the rule | In this example |
| --- | --- |
| **Event** | The buyer clicks **Submit**. |
| **Condition** | The cost is at least €1,000 **And** the supplier is blank. |
| **Action** | Show a message and stop submission. |

An event tells Kianda **when to check**. The condition decides **whether the action applies**. Changing the amount alone does not click **Submit**. If the buyer needs to see a required marker as the amount changes, use [Make required](/platform/rules/workflow/make-required/) on the amount field instead.

## Create the condition

In **Administration** > **Designer**, open a test process with **Administrator** or **Design business process** access. On **Purchase request**, add a [Number](/platform/controls/input/number/) field called **Estimated cost (EUR)** and a [List](/platform/controls/input/list/) called **Supplier** with at least one choice. Leave **Required** off for **Supplier**. Use a copy without another rule enforcing the same requirement.

### Build both tests in one group

1. Select **Submit**. Under **Field properties**, check that **Perform validation** is enabled.
2. Select **Add a rule** > **Form actions** > [Validate input](/platform/rules/form-actions/validate-input/). In **Title**, enter **Check supplier for purchases of EUR 1000 or more**.
3. Choose **Edit conditions** > **Add a conditions group**. In the first row, select **Purchase request** > **Estimated cost (EUR)**. Wait for the field name to appear in the selection box.
4. Choose **Greater or equal**, type `1000` and click outside the value box. **Greater than** would allow a request for exactly €1,000 through without a supplier.
5. Select **Add condition** inside the same group. Choose **Purchase request** > **Supplier** and **Is blank**. This test needs no comparison value.
6. In the dropdown at the end of the **first row**, choose **And**. Select **OK**.

![Edit conditions with Estimated cost (EUR) Greater or equal 1000 joined by And to Supplier Is blank in the same group.](/images/conditions-supplier-group.jpg)

*The dropdown on the first row joins the two tests. The And and Or buttons below the group join separate groups.*

### Check the summary and set the message

1. Read the summary under **Edit conditions**. It should include **Estimated cost (EUR) Greater or equal 1000** and **Supplier Is blank**, joined by **And**. If only one test appears, reopen the editor and complete the missing row before continuing.
2. In **Error message to display when rule conditions above apply**, enter `Select a supplier for purchases of €1,000 or more.`
3. Leave **Trigger rules if validation condition apply** empty for this example. Select **OK** and save the test design. Reopen the rule and check both tests are still there.

![Validate input on Submit shows both conditions in the summary, the supplier message and an empty trigger selector.](/images/conditions-supplier-warning.jpg)

When both tests apply, validation stops execution. Ordinary rules, saving and closing are skipped. When either test is false, this rule raises no error. Other validation checks can still stop submission.

### Test the boundary and the correction

In an isolated test process, check the actions on **Submit** before testing. A successful submission can save a record or send an email. Use a fresh test request after each successful submission.

| Estimated cost | Supplier | Expected result for this rule |
| --- | --- | --- |
| €999.98 | Blank | No message. |
| €999.98 | Selected | No message. |
| €1,000.00 | Blank | The message appears and the form stays open. |
| €1,000.00 | Selected | On the same request, choose a supplier and submit again. The rule no longer blocks submission. |

![And gives one error, at €1,000 with no supplier. Or also blocks €999.98 with no supplier and €1,000 with a supplier.](/images/conditions-and-or.svg)

*Illustration of the same four requests. Or would reject two valid purchases because either test alone would be enough.*

- **The message appears below €1,000.** Check the first row for **Or** and confirm the amount test is present.
- **Choosing a supplier makes no difference.** Check that the summary includes **Supplier Is blank**, and that it refers to the same list the buyer uses.
- **Nothing happens until submission.** This rule is on **Submit**. Use a field rule for an immediate response to a change.

### Choose fields, operators and groups

The available operators depend on the field type. Pick the field first, then the comparison. A number can use a typed threshold, a date can use **Is Today**, and a [common field](/platform/designer/#instance-common-fields) such as **Status** can use **Equals** with a value from your process. For a changing value, select the field that holds it.

Use **Add a conditions group** when a second set of tests should be evaluated together. For example, to flag either a missing supplier on a high-value purchase **or** a missing cost, keep the first two rows joined by **And**. In a second group, test **Estimated cost (EUR) Is blank**. Select **Or** between groups. Use a separate validation rule if a missing cost needs its own message.

### Rule action(s) – example Hide or Disable rule

For a visibility change, attach [Hide or disable](/platform/rules/workflow/hide-or-disable/) to **Supplier**. Start with a hidden **Supplier details** panel.

1. In **Edit conditions**, select **Supplier** and **Not blank**.
2. Under **Action**, select **Supplier details** and **Show**.
3. Select **Add otherwise action** and choose **Hide** for the same panel. Select **OK**.

Choose one supplier, switch to another, then clear the list. The panel should stay visible for both selections and hide when the list is empty. A toggle could hide it on the second selection.

Use **Hide and clear** only when you intend to discard the field value. Hiding or clearing a field does not establish who can read the record or prove that previously saved data has been erased. Review [process and field security](/security/process-level-security/) separately.

### What's next  ![Idea icon](/images/18.png)

[Check rule order](/platform/rules/general/multiple-rules/), [filter a dashboard widget](/platform/pages/conditions/) or review [portal data access](/platform/portals/data-access/).
