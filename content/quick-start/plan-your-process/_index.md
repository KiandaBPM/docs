---
title: "Process logic with rules"
linkTitle: "3. Check the request"
description: "Stop a purchase of €1,000 or more when the supplier is missing. Test the boundary and correct the form."
weight: 3
typora-root-url: ..\..\..\static
---

[Quick start](/quick-start/) · **Step 3 of 4** · Back to [Supplier choices](/quick-start/connect-your-data/)

<a id="1-introduction"></a>

A buyer should be able to submit €999.99 without a supplier. At exactly €1,000 the same blank field should stop them. Add one rule to **Submit** so the buyer can correct the request without retyping the item or cost.

<a id="2-understanding-rules-in-kianda"></a>
<a id="planning-process-logic"></a>

## Decide when to stop

A rule connects an **event** to an **action**. A **condition** limits when that action applies. [Validate input](/platform/rules/form-actions/validate-input/) displays an error when its condition is **true**. Describe the request you want to stop.

| Part | In this process |
| --- | --- |
| Event | The buyer selects **Submit**. Changing the amount alone does not run this button rule. |
| Condition | The cost is at least €1,000 **and** the supplier is blank. |
| Action | Display a message, keep the form open and skip the submission. |

<a id="3-creating-and-managing-rules"></a>
<a id="adding-rules-to-controls"></a>

## Attach the check to Submit

1. Open your draft in **Administration** > **Designer**. On **Purchase request**, check that **Item or service** and **Estimated cost (EUR)** are required. **Supplier** must be optional.
2. Select the **Submit** button on the canvas. Check for **Field properties** and enable **Perform validation**. If the pane says **Form submit rules**, select the button itself.
3. Expand **Rules**. Keep the existing submission, save and close rules. Their titles can differ from their rule types. For example, **Submit process** can be a **Submit form** rule.
4. Choose **Add a rule** > **Form actions** > **Validate input**. Check the dialog names **Submit** and enter `Check supplier for purchases of EUR 1000 or more` as the rule **Title**.

<a id="4-rule-conditions"></a>
<a id="overview-of-rule-conditions"></a>
<a id="condition-groups-and-conditions"></a>
<a id="configuring-rule-conditions"></a>

## Put both tests in one group

1. Select **Edit conditions** > **Add a conditions group**. In the first row choose **Purchase request** > **Estimated cost (EUR)**. Wait for the field name to appear.
2. Select **Greater or equal**. Enter `1000` without a currency symbol or thousands separator. Tab out of the box.
3. Select **Add condition** inside this group. In the second row, select **Purchase request** > **Supplier** and **Is blank**. Leave the comparison value empty.
4. In the dropdown at the end of the **first row**, choose **And**. Check there is one group with two rows, then select **OK**.

![Edit conditions showing cost Greater or equal 1000 and Supplier Is blank in one group. The first row ends with And.](/images/conditions-supplier-group.jpg)

*Use the first row to join tests within a group. The controls below the group join different groups.*

5. Read the summary under **Edit conditions**. If either test is missing, reopen the editor and complete the row.
6. In **Error message to display when rule conditions above apply**, enter `Select a supplier for purchases of €1,000 or more.` Leave **Trigger rules if validation condition apply** empty. Select **OK** and save in Designer.

![Validate input attached to Submit with both tests, the supplier message and an empty trigger selector.](/images/conditions-supplier-warning.jpg)

<a id="example-of-rule-conditions"></a>
<a id="testing-and-debugging-rules"></a>

## Prove the rule works

**Predict first.** Which one of these three requests should stay open? Change one value at a time in the [practice simulation](/quick-start/#try-it-here) to check your answer without creating records.

| Estimated cost | Supplier | Expected result for this check |
| --- | --- | --- |
| €999.99 | Blank | Pass. The amount is below the limit. |
| €1,000 | Blank | Stop. Both tests are true. |
| €1,000 | Birch Audio | Pass. The supplier is present. |

**Before you test Submit**, open **Settings** beside the design version. Under [**Enable process security**](/platform/designer/#security) set **Process security users** to your test account and choose **Security users only can create, view and update**. Disable assignment notifications for this exercise. Check for outbound email, integration or assignment rules and save your design.

A misconfigured rule can allow submission and create a real record even in preview. If you cannot isolate the test, use the simulation above and check the setup with your administrator.

1. Select **Run**. Enter `Conference microphones` and `1000`. Leave **Supplier** blank. Select **Submit** once.
2. Look for your exact message. Both answers should remain on the form. A generic required-field warning means you are testing a different check.
3. Exit with the red **X**. Save the successful test for the published page, where you will be able to find the record.

<a id="available-condition-operators"></a>

**If the result surprises you**

- **Exactly €1,000 goes through.** Check **Greater or equal** versus **Greater than**, the field selected and **Perform validation**. Check for an existing practice record before trying again.
- **Both valid cases stop.** With **Or**, either test alone is enough. Select **And** on the first row. If small requests still need a supplier, clear the field's permanent **Required** setting.
- **Nothing happens while typing.** That is expected for a button rule. For an immediate required marker, explore [Make required](/platform/rules/workflow/make-required/) on the cost field with an otherwise action that reverses it.

<a id="quick-start"></a>

**Checkpoint** · Your own message appears at the boundary and the buyer can correct the request. [Next, publish and reopen a completed request →](/quick-start/publish-your-process/)

<a id="11-best-practices-for-using-rules"></a>
<a id="types-of-rules"></a>
<a id="combining-rules-for-robust-processes"></a>

## Choose the right trigger for the next change

- <span id="process-onload-rules"></span>Use an **on-load rule** to initialise an opening form. Check the [execution mode](/platform/designer/#general-settings) so reopening a saved record does not overwrite its answers.
- Use a **field rule** to respond to a changed selection, such as looking up a supplier. A button is also a field and its event is a click.
- <span id="form-submission-rules"></span>Use a **form submit rule** for behaviour tied to completing that stage. Inspect the existing button and form rules before adding an action twice.

When validation blocks this button, Kianda skips ordinary rules and the save and close actions. [Trace the execution order](/platform/rules/general/multiple-rules/) before adding other actions. <span id="documentation-and-maintenance"></span>Record the threshold and test cases in your version comments so the next designer can repeat your checks.

<a id="rule-categories-and-their-uses"></a>

## Find a rule by task

Use the [full rule directory](/platform/rules/#rules-list) to explore more categories, including user and date rules.

<a id="5-workflow-rules"></a>

**Control the next step.** Change the current form or give the next task to a reviewer.

<span id="hide-or-disable"></span>[Hide or disable](/platform/rules/workflow/hide-or-disable/) · <span id="make-required"></span>[Make required](/platform/rules/workflow/make-required/) · <span id="go-to-form"></span>[Go to form](/platform/rules/workflow/go-to-form/) · <span id="assign-form"></span>[Assign form](/platform/rules/workflow/assign-form/) · <span id="process-security"></span>[Process security](/platform/rules/workflow/process-security/) · <span id="start-a-process"></span>[Start a process](/platform/rules/workflow/start-a-process/) · <span id="schedule-a-rule"></span>[Schedule a rule](/platform/rules/workflow/schedule-a-rule/)

<a id="6-communication-rules"></a>

**Contact someone.** Check recipients and permissions before enabling messages or sharing a link.

<span id="send-email"></span>[Send email](/platform/rules/communications/send-email/) · <span id="meeting-request"></span>[Meeting request](/platform/rules/communications/meeting-request/) · <span id="anonymous-form-link"></span>[Anonymous form link](/platform/rules/communications/anonymous-form-link/) · <span id="user-alert"></span>[User alert](/platform/rules/communications/user-alert/)

<a id="7-data-rules"></a>

**Read or update data.** Start with a lookup. Check the key and number of matches before a write.

<span id="set-form-field"></span>[Set form field](/platform/rules/data/set-form-field/) · <span id="find-items"></span>[Find items](/platform/rules/data/find-items/) · <span id="create-item"></span>[Create item](/platform/rules/data/create-item/) · <span id="update-item"></span>[Update item](/platform/rules/data/update-item/) · <span id="delete-item"></span>[Delete item](/platform/rules/data/delete-item/)

<a id="8-file-management-rules"></a>

**Work with documents.** After approval, generate a purchase document and verify its destination.

<span id="copy-file"></span>[Copy file](/platform/rules/files/copy-file/) · <span id="convert-to-pdf"></span>[Convert to PDF](/platform/rules/files/convert-to-pdf/) · <span id="generate-word-document"></span>[Generate Word document](/platform/rules/files/generate-word-document/) · <span id="generate-excel-workbook"></span>[Generate Excel workbook](/platform/rules/files/generate-excel-document/) · <span id="set-existing-file"></span>[Set existing file](/platform/rules/files/set-file-field/) · <span id="merge-pdf"></span>[Merge PDF](/platform/rules/files/merge-pdf/) · <span id="create-file-anonymous-link"></span>[Create file anonymous link](/platform/rules/files/create-a-file-anonymous/)

<a id="9-table-management-rules"></a>

**Work with line items.** Use a row rule for one line and an aggregate for the whole purchase.

<span id="loop-table"></span>[Loop table](/platform/rules/tables/loop-table/) · <span id="add-table-row"></span>[Add table row](/platform/rules/tables/add-table-row/) · <span id="remove-table-row"></span>[Remove table row](/platform/rules/tables/remove-table-row/) · <span id="import-csv"></span>[Import CSV](/platform/rules/tables/import-csv/) · <span id="export-csv"></span>[Export CSV](/platform/rules/tables/export-csv/) · <span id="copy-table-rows"></span>[Copy table rows](/platform/rules/tables/copy-table-rows/) · <span id="clear-table-rows"></span>[Clear table rows](/platform/rules/tables/clear-table-rows/) · <span id="lookup-value-from-table"></span>[Lookup value from table](/platform/rules/tables/lookup-value-from-table/) · <span id="update-table-values"></span>[Update table values](/platform/rules/tables/update-table-values/) · <span id="sort-table"></span>[Sort table](/platform/rules/tables/sort-table/) · <span id="aggregate-table"></span>[Aggregate table](/platform/rules/tables/aggregate-table/) · <span id="hide--show-column"></span>[Hide / show column](/platform/rules/tables/hide-show-column/)

<a id="10-action-rules"></a>

**Handle form actions.** Saving keeps a draft in progress. Submitting completes the current stage.

<span id="validate-input"></span>[Validate input](/platform/rules/form-actions/validate-input/) · <span id="field-display-mode"></span>[Field display mode](/platform/rules/form-actions/field-display-mode/) · <span id="submit-form"></span>[Submit form](/platform/rules/form-actions/submit-form/) · <span id="save-form"></span>[Save form](/platform/rules/form-actions/save-form/) · <span id="close-form"></span>[Close form](/platform/rules/form-actions/close-form/) · <span id="delete-form"></span>[Delete form](/platform/rules/form-actions/delete-form/)

<span id="custom-rules"></span>Explore [custom rule widgets](/low-code/rule-widget/) when built-in rules cannot express the behaviour. For more complex tests, see [condition groups and operators](/platform/rules/general/conditions/) and the [Rule debugger](/troubleshooting/rule-debugger/).
