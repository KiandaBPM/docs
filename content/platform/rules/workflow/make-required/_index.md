---
title: "Make required"
weight: 2
typora-root-url: ..\..\..\..\..\static
---

## Introduction

Select **Required** in the field properties when everyone must answer a question. Use the **Make required** rule when the answer becomes mandatory only under certain conditions. Decide how to make the field optional again when the condition stops applying.

**Example — require a supplier above a threshold**

A purchase request needs a **Supplier** when the **Estimated cost (EUR)** reaches €1,000. If the requester reduces the cost, **Supplier** becomes optional again. Use **Make required** to set both outcomes in one rule.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/supplier-required.gif">
  <img src="/images/supplier-required-still.jpg" alt="Supplier has no asterisk at €999.98, gains one at €1,000 and loses it when the cost returns to €999.98." style="max-width:100%;height:auto">
</picture>

*Purchase request preview. Watch the asterisk beside Supplier as the price changes.* [Replay the GIF](/images/supplier-required.gif) · [View the still](/images/supplier-required-still.jpg)

## When to use

If every request needs a supplier, turn on **Required** in the field properties. If the answer depends on another field, attach **Make required** to the field that changes. You can also attach the rule to a process or form. For a saved request, check the initial state on load. A form rule runs on submission. To set the requirement before validation, use the field change or process load.

| Action | Effect on the target field |
| --- | --- |
| **Required** | The field must be completed when validation runs. |
| **Not Required** | The field becomes optional. |
| **Toggle Required** | Each execution reverses the current setting. |

For a threshold, set the state explicitly. Changing €1,000 to €1,200 must leave **Supplier** required. A toggle could make it optional on the second change.

## How to get started

Open a test process you can edit in **Administration** > **Designer**. You need **Administrator** or **Design business process** access.

### Prepare the two fields

On the **Purchase request** form, add a [Number](/platform/controls/input/number/) field called **Estimated cost (EUR)** and a [List](/platform/controls/input/list/) called **Supplier**. Give the list at least one test choice. Leave **Required** off on **Supplier** initially.

You can enter the cost directly for this exercise. If your form calculates it from line items, use the number field that holds the total.

![Supplier is optional at €999.98 and required at both €1,000.00 and €1,000.02. Two units at €500 each reach the threshold exactly.](/images/supplier-required-threshold.svg)

### Set the threshold and the reverse action

1. Select **Estimated cost (EUR)**, then **Add a rule** > **Workflow** > **Make required**.
2. Enter **Require supplier from EUR 1000** as the **Title**.
3. Select **Edit conditions** and **Add a conditions group**. Choose **Purchase request** > **Estimated cost (EUR)**, select **Greater or equal**, enter **1000** and select **OK**.
4. Under **Action**, select **Purchase request** > **Supplier** and choose **Required**.
5. Select **Add otherwise action**. If the section is empty, select **Add**. Choose **Purchase request** > **Supplier** again and select **Not Required**.
6. Select **OK** and save the design. Reopen the rule on **Estimated cost (EUR)** to check both rows.

![Make required attached to Estimated cost (EUR) with a Greater or equal 1000 condition and Required and Not Required actions on Supplier](/images/make-required-supplier.jpg)

*The dialog title identifies the trigger. Both action rows identify the field that changes.*

Use **Add** in either section for another field. The bin icon removes an action. Use **Close** to leave the dialog without applying your edits.

### Test both sides of €1,000

[Preview the process](/platform/designer/#preview-a-process) with **Supplier** blank. Change the total in this order on the same request.

| Estimated cost | Example for two units | What to check beside Supplier |
| --- | --- | --- |
| €999.98 | 2 × €499.99 | No asterisk |
| €1,000.00 | 2 × €500.00 | An asterisk appears |
| €1,000.02 | 2 × €500.01 | The asterisk stays |
| €999.98 | 2 × €499.99 | The asterisk disappears |

To check submission, use a test process where it is safe to run the button's rules. Check **Perform validation** on **Submit**, complete the other required fields and leave **Supplier** blank at €1,000. Select **Submit**. Expect **Supplier is required**. Selecting a supplier satisfies this requirement.

### Troubleshooting

- **Exactly €1,000 is still optional.** Check that the [condition](/platform/rules/general/conditions/) uses **Greater or equal**. **Greater than** excludes €1,000.
- **The asterisk stays after the amount falls.** Check that **Not Required** targets **Supplier** in the otherwise section. Check for other rules changing the same field.
- **The total changes but the asterisk does not.** Check that the rule is on the total field. For a calculated amount, use the [rule debugger](/troubleshooting/rule-debugger/) to see whether the total changes and the rule runs.
- **The request still fails after a supplier is selected.** Check the validation message. A matching [Validate input](/platform/rules/form-actions/validate-input/) condition stops execution before ordinary rules, saving and closing.

### Editing, deleting or duplicating rules

Select **Estimated cost (EUR)** and find the rule under **Rules** on the right. Select its title to edit it, use the slider to disable it, or select **Duplicate** or the bin icon to copy or delete it. See [Working with rules](/platform/rules/general/#working-with-rules).

### What's next  ![Idea icon](/images/18.png)

[Show or hide supplier details](/platform/rules/workflow/hide-or-disable/), [look up the selected supplier's payment terms](/platform/rules/workflow/start-a-process/) or explore other [Workflow rules](/platform/rules/workflow/).
