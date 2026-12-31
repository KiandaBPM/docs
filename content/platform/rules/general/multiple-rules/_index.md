---
title: "Multiple rules"
weight: 2
typora-root-url: ..\..\..\..\..\static
---

## Introduction

Several rules can respond to the same event. When one rule supplies a value that the next rule needs, check the order in which they run. A later rule can also replace a value set by an earlier one.

Check the trigger and the type of rule as well as its position. Validation can stop the action before ordinary rules run. Saving and closing take place after the ordinary rules.

**Example — clear before looking up a supplier**

A buyer looks up a supplier, then mistypes the next code. The previous supplier's name is still on the form. To prevent that, put two rules on the code field. **Reset the result first**, then **look up the new code**. Only a match should replace the reset value.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/rules-example.gif">
  <img src="/images/rules-example-still.png" alt="The same form shows Alder Office Demo for SUP-001, No supplier matched for SUP-MISSING, then Birch AV Demo for SUP-002." style="max-width:100%;height:auto">
</picture>

*Captured preview states. Watch Lookup result as the code changes from a match to a missing code and back to a match.* [Replay the GIF](/images/rules-example.gif) · [View the still](/images/rules-example-still.png)

### What runs first

Start with the event. A process rule runs on load, a form rule on submission, a field rule when the field changes and a button rule when the button is clicked. Reordering the rules on one field only changes the order on that field.

On a **Submit** button with **Perform validation** enabled, Kianda uses three queues.

![Validation runs first. Failure ends execution. If validation passes, ordinary rules run before saving and closing.](/images/rule-execution-queues.svg)

1. **Validation.** If the conditions on a [Validate input](/platform/rules/form-actions/validate-input/) rule apply, execution stops. No ordinary rules run and the form is neither saved nor closed.
2. **Rules.** When validation passes, order ordinary actions so each result exists before the next action needs it.
3. **Saving and closing.** The configured save and close actions run last.

Moving an email higher in the list cannot make it run before validation. **Execute in series** on [Start a process](/platform/rules/workflow/start-a-process/) or [Schedule a rule](/platform/rules/workflow/schedule-a-rule/) controls server-side execution. It does not rearrange the rules on your button.

### Prevent infinite loops

> **Warning.** Kianda runs rules in a cascade. When a rule changes a field, the rules attached to that field run too. **Kianda does not currently prevent infinite loops.** A cycle can make the browser unresponsive. Check the rules in Designer before running the form.

For example, a rule on **Qty** calculates **Line total**. If a rule on **Line total** adds one to **Qty** every time the total changes, the two rules can keep triggering each other. With a unit price of €10, a quantity of 2 gives €20, which raises the quantity to 3, then the total to €30, and so on.

Open **Rules** on each field the first rule changes. Follow each subsequent change and check whether it leads back to an earlier field. If it does, break the cycle. In this example, let **Qty** and **Unit price** determine **Line total** and remove the action that writes back to **Qty**. Moving that action down the list still leaves the cycle in place.

## Rule order example

Open a test process in **Administration** > **Designer** with **Administrator** or **Design business process** access. Use a test account that can read a **Supplier Directory** process with **Supplier code** and **Supplier name** fields. Use unique codes and leave one code out of the directory.

| Supplier code | Supplier name |
| --- | --- |
| `SUP-001` | Alder Office Demo |
| `SUP-002` | Birch AV Demo |

On your test form, add two [Text box](/platform/controls/input/textbox/) fields called **Test supplier code** and **Lookup result**. Leave **Lookup result** visible and turn off **Enabled** so a tester cannot type over the result. Attach both rules to **Test supplier code** and leave **Edit conditions** empty on each so they run on the same change.

### 1. Reset the old result

1. Select **Test supplier code** and choose **Add a rule** > **Data** > [Set form field](/platform/rules/data/set-form-field/).
2. Enter **Reset before supplier lookup** in **Title**.
3. Under **Field value mapping**, set **Form field to set** to **Lookup result**. In **Value or expression**, type `No supplier matched` as text. Select **OK**.

![Set form field maps the text No supplier matched to Lookup result.](/images/rules-reset-result.jpg)

### 2. Replace the result when a supplier matches

1. Select **Test supplier code** again. Choose **Add a rule** > **Data** > [Find items](/platform/rules/data/find-items/) and enter **Test supplier code match** in **Title**.
2. Choose **Select data source** and locate **Supplier Directory** under **Kianda** > **Processes**.
3. Open **Data source filter**. Set **Supplier code** **Equals** **Test supplier code**. Pick the form field on the right so the filter uses the code the buyer entered. Typing the field name would compare every record with that text.
4. Set **Map results to table** to **No** and **Max rows** to **1** for this single-result example.
5. Under **Results mapping**, select **Lookup result** on the left and **Supplier name** on the right. Select **OK**.

![Find items filters Supplier code by the Test supplier code field and maps Supplier name into Lookup result.](/images/rules-supplier-filter.jpg)

*The data source filter selects rows. A condition on the rule would decide whether the lookup runs at all.*

## Changing the rule order of multiple rules

1. Select **Test supplier code** and open **Rules** in the right-hand pane.
2. Find **Reset before supplier lookup** and **Test supplier code match**. If the lookup is first, drag the reset rule by its title and drop it above the lookup. Wait for the list to settle.
3. Check that both rules are enabled, save the design and reopen the field to confirm the order.

![The Rules pane shows two enabled rules, with the reset above the supplier lookup.](/images/rules-supplier-order.jpg)

*If the pane shortens a title, select it to check the full name and mapping.*

### Test all three changes on one form

[Preview the process](/platform/designer/#preview-a-process). Change **Test supplier code**, press **Tab** and wait for each result before entering the next code. Keep the form open throughout. Starting a fresh form would hide the stale-value problem.

| Enter in order | Expected Lookup result | What this checks |
| --- | --- | --- |
| `SUP-001` | Alder Office Demo | A match replaces the reset text. |
| `SUP-MISSING` | No supplier matched | A lookup with no matching row leaves the reset text in place. |
| `SUP-002` | Birch AV Demo | The next match replaces the reset text again. |

- **The previous name remains.** Check that the reset runs on every change and writes to the same field as the lookup. A search returning no rows can leave a previous value untouched. An error mapping alone does not handle this case.
- **Even a known code shows the reset text.** Check that the reset runs first, the code exists, the filter uses the field and the test account can read the directory. The reset text alone cannot tell you whether the search succeeded. On a business form, use a message such as `Supplier could not be verified`.
- **The order is unclear.** Select **Run** and open the [rule debugger](/troubleshooting/rule-debugger/) with **Enable / Disable Rule debugging**. Use **Resume** to finish any load rules, then change the code. Use **Execute rule** to inspect the reset followed by the lookup. Select **Stop debug** when finished.

### Apply the same principle to email attachments

If a purchase review needs an attachment, put [Generate Word document](/platform/rules/files/generate-word-document/) before [Send email](/platform/rules/communications/send-email/) on the same button. Save the generated file to **Review document**. On the email body toolbar, choose **Attach a file to email** > **Review document** > **Insert attachment**. Check **Attachments** for the generated document. Selecting the template would attach the unfilled source. Check the generated file contains the current request details before testing delivery to an approved test mailbox.

### What's next  ![Idea icon](/images/18.png)

[Add conditions](/platform/rules/general/conditions/) to control when a rule applies, [schedule a reminder](/platform/rules/workflow/schedule-a-rule/) or explore other [Rules](/platform/rules/).
