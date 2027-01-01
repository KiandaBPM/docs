---
title: "Start a process"
weight: 6
typora-root-url: ..\..\..\..\..\static
---

## Introduction

**Start a process** lets a rule in one record start a new process instance or work with an existing instance. The **source** is the record where the rule runs. The **target** is the record you want to create or locate.

Decide first whether the target already exists. For an existing record, identify it by its Process ID. Plan separately which values should go to the target and which results should come back to the source.

**Example — retrieve an existing supplier**

A buyer selects a supplier on a purchase request. How do you bring that supplier's payment terms into the request without creating a second supplier?

Use **Start a process** with **Lookup existing process?** set to **Yes**. Identify the supplier record by its **Process ID** and use **On success mapping** to bring the terms back. To register a new supplier instead, [start a new instance](#create-a-new-supplier-and-keep-its-id).

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/supplier-lookup.gif">
  <img src="/images/supplier-lookup-still.png" alt="The request uses the supplier's Process ID to find the record. On success mapping returns 14 days to the request." style="max-width:100%;height:auto">
</picture>

*Illustrated lookup. In this example the supplier's payment terms are 14 days.* [Replay the GIF](/images/supplier-lookup.gif) · [View the still](/images/supplier-lookup-still.png)

## When to use

The **process design** is the template, such as **Supplier Directory**. An **instance** is one record created from that template. The target can be another design or the same design as the current process.

| Goal | Lookup existing process? | What you need |
| --- | --- | --- |
| Read an existing supplier's terms | **Yes** | The supplier's Process ID and a return mapping |
| Update an existing supplier | **Yes** | The supplier's Process ID, the changes to send and a way to save them in the target |
| Register a new supplier | **No** | The new supplier's details and a field to receive the new ID if you need it later |

Choose the trigger carefully. A field rule can run when a selection changes, a button rule on a click, a form rule on submission and a process rule on load. For creation, use a deliberate action such as a **Register supplier** button. Consider what a second click or a reopened request would do.

## Before getting started

Use **Administration** > **Designer** with **Administrator** or **Design business process** access. Work in a test design you can edit. Confirm that the intended users can access the target records and have permission for the operation.

For the lookup example, prepare two processes.

- **Supplier Directory** has a **Supplier record** form with **Supplier name** and **Payment terms** inside **Supplier details**. Prepare two test records with different terms.
- **Purchase Request Approval** has a **Purchase request** form with a **Supplier** [List](/platform/controls/input/list/) and a **Payment terms** [text box](/platform/controls/input/textbox/) inside **Supplier details**. Leave the list outside the panel. Keep the receiving field visible while testing.

If you already use [Find items](/platform/rules/data/find-items/) to fill **Payment terms**, test this example separately. Two rules writing to the same field can mask a mapping error.

### Show a name and store an ID

Configure the **Supplier** list in the purchase request.

| Setting | Selection |
| --- | --- |
| List source | **Data source** > **Datasource** > **Kianda** > **Processes** > **Supplier Directory** |
| Display field | **Supplier record** > **Supplier details** > **Supplier name** |
| Value field | **Common fields** > **Process ID** |

The buyer sees a name. The rule receives the selected record's ID. In the [instance common fields reference](/platform/designer/#instance-common-fields), this ID is listed as **ID**. **Process Name** identifies the design and **Unique ID** is a separate field.

## How to get started

### Read the selected supplier's payment terms

1. Select **Supplier** on the purchase request, then **Add a rule** > **Workflow** > **Start a process**.
2. Enter **Read payment terms from the supplier record** as the **Title**.
3. Select **Edit conditions** and set **Purchase request** > **Supplier** to **Not blank**. Select **OK**.
4. If **Process source** appears, choose **Own process**. Under **Select a process design**, choose **Supplier Directory**.
5. Set **Lookup existing process?** to **Yes**. In the field picker that appears, select **Purchase request** > **Supplier**. Although the prompt says *target process name*, this field must contain the selected instance's **Process ID**.
6. Leave **Input mapping** and **Table mapping** empty. Expand **On success mapping** and select **Add mapping**.
7. On the **left**, select **Payment terms** in the purchase request. On the **right**, select **Payment terms** in the supplier record. Check the process names above the two columns.
8. Set **Trigger rules in target instance?** to **No**. Select **OK** and save the design. To leave without applying the rule, select **Close**.

![Start a process attached to Supplier with Supplier Directory selected, lookup set to Yes and Payment terms mapped from the directory on the right to the request on the left](/images/start-process-supplier-lookup.jpg)

*Configuration example. The green arrow points left, towards the field that receives the result.*

### Check the lookup

[Preview the request](/platform/designer/#preview-a-process) with test records. Select a supplier with terms of **14 days**, then one with **30 days**. Check **Payment terms** after each selection and confirm that the directory still contains the original records.

Clear the selection too. The **Not blank** condition skips the lookup when the list is empty. To prevent old terms from remaining, add [Set form field](/platform/rules/data/set-form-field/) **before** the lookup on **Supplier**. Clear **Payment terms** on every supplier change, including a change to blank. Repeat the test.

### Create a new supplier and keep its ID

For this separate example, add **Proposed supplier** and **New supplier ID** text boxes and a **Register supplier** button to the request.

![Input mapping sends Proposed supplier to Supplier name. On success mapping returns the new supplier's Process ID to New supplier ID.](/images/process-mapping-directions.svg)

1. Select **Register supplier** and add a **Start a process** rule. Choose **Supplier Directory** and set **Lookup existing process?** to **No**.
2. Under [Input mapping](#input-mapping), send **Proposed supplier** to **Supplier name**. Include any other values the target needs.
3. Under [On success mapping](#on-success-mapping), select **New supplier ID** on the left and **Common fields** > **Process ID** on the right.
4. Check [which target rules save the supplier](#trigger-rules-in-the-target) before running the example. Confirm the rule with **OK** and save the design.
5. In an isolated test, register one supplier. Check that the returned ID matches the new directory record. Save and reopen the request to check that it retains the ID.

For a later update, use a separate rule with **Lookup existing process?** set to **Yes** and select **New supplier ID** as the lookup field. Map only the values you want to change. Reopen the target and confirm that the same record changed.

### Input mapping

Send individual values **from the current process to the target**. Select **Add mapping**, choose a form field or enter text on the left, then choose the target field on the right. Repeat for each value. The bin icon removes one mapping.

### Table mapping

Use this section when both processes have a table. For example, copy line items from a request to an order.

1. Select **Add table mapping**. Choose the source table on the left and the target table on the right.
2. Select the **ellipsis** to open **Table mappings**. Choose **Copy rows** to copy data or **Update rows** to change rows in the target.
3. Use **Copy row conditions** or **Update row conditions** to [limit the rows affected](/platform/rules/general/conditions/). Test with one row that meets the conditions and one that does not.
4. Under **Column mapping**, pair each **Field or text** with a column under **To table**. For example, map **Qty** to **Quantity**. If you use the lightning bolt to fill in names, check every pair before confirming.

Use **Add table mapping** for another table or the bin icon to remove a mapping.

### On success mapping

Bring values **from the target back to the current process**. Select **Add mapping**. Choose the receiving field on the left and the target field or text on the right. Use the bin icon to remove a pair. See [Success/Error Mapping](/platform/rules/general/mappings/).

### Trigger rules in the target

Set **Trigger rules in target instance?** to **Yes** when the target needs to run rules. In **Select a field or rule to trigger on target process**, choose a field to run all its attached rules, or expand it and select just the rule you need.

To save mapped values, inspect the target's **Save** button. If it runs **Save process**, select that rule or select the button to run all its actions. Review the other attached actions first. Reopen the target record after testing to verify the saved values.

- **Enable real-time rule execution?** Select **Yes** to request immediate execution of the target rules.
- With real-time execution set to **No**, select **Yes** for **Execute in series?** to request sequential server-side execution. Use this when a later action depends on an earlier one.

![Enable real-time rule execution set to No and Execute in series set to Yes](/images/start-process-serial.jpg)

### Troubleshooting

| Symptom | Check |
| --- | --- |
| A second supplier appeared | Check **Lookup existing process?** and the trigger. Pause further creation tests until you know which action ran. |
| The lookup finds no record | Check the stored **Value field** against the target's **Process ID** and verify access using the intended user role. |
| The request stays blank or shows the previous terms | Check the reset runs first and the return mapping points left. Use the [rule debugger](/troubleshooting/rule-debugger/) to check the trigger and condition. |
| The target looks unchanged after reopening | Check the input mapping, the target's save rule and the user's permission to update that record. |

### Editing, deleting or duplicating rules

Select the field or button that triggers the rule and find the rule under **Rules** on the right. Select its title to edit it, use the slider to disable it, or select **Duplicate** or the bin icon to copy or delete it. See [Working with rules](/platform/rules/general/#working-with-rules).

### User tip ![Target icon](/images/05.png)

Where **Process source** offers **Partner process**, select the partner and verify the target design before mapping fields. Confirm that the partner organisation has enabled [process security](/security/process-level-security/#process-security-settings) on the target.

To let subcontractors work on records through their own portal, [share the process](/platform/portals/shared-process/) and [match records to the portal account](/platform/portals/data-access/#match-records-to-the-portal).

### What's next  ![Idea icon](/images/18.png)

[Show the supplier panel only when a supplier is selected](/platform/rules/workflow/hide-or-disable/) or explore other [Workflow rules](/platform/rules/workflow/).
