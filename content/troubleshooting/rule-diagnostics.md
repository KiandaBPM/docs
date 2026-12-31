---
title: "Rule diagnostics"
weight: 11
typora-root-url: ..\..\..\static
---

## Introduction

**Rule diagnostics** helps an administrator investigate the execution of rules on a saved process instance. Use it to check whether a rule ran. To see the values stored on the record, compare versions in **Process history**. An execution status alone does not tell you which values were saved.

**Example — check a change of supplier**

A purchase is waiting for approval. The buyer changed supplier. Check whether the lookup ran, then compare the saved payment terms before and after the change.

![Rule diagnostics shows Load selected supplier as executed. Process history shows the supplier code changing from SUP-001 to SUP-002.](/images/diagnostics-two-views.svg)

**Avoid the orange lightning bolts during inspection.** Their tooltip is **Trigger rule manually**. Triggering a rule on a saved record can send another email or repeat a data change. You can check the evidence below without running the rule again.

## Prerequisites

Use an **Administrator** account with access to the relevant process instance. Open the saved record, for example from its dashboard list. Confirm you have the right purchase before inspecting its history. If the history button or diagnostics tab is missing, ask your workspace administrator to check access.

For a new design or an unsaved change, use the [Rule debugger in preview](/troubleshooting/rule-debugger/) instead.

## How to get started

### Find the rule on the saved record

1. Select **Process history** <img src="/images/process-history-button.jpg" alt="Circular arrow" style="zoom:150%;" /> at the top right of the record. Select the **Rule diagnostics** tab.
2. Check **Current Form**. In this example it is **Purchase approval**. You can inspect the earlier **Purchase request** form without changing the active form.
3. Use the **+** beside the form and field to expand **Purchase request** > **Supplier** > **Rules**. Look for **Load selected supplier**. For a rule that runs when the process opens, check the on-load rules.
4. To narrow a long list, enter `supplier` in the search box. Then use the full rule title, `Load selected supplier`, to isolate the row. Clear the search to see the other rules again.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/diagnostics-filter-example.gif">
  <img src="/images/diagnostics-filter-example-still.png" alt="In Rule diagnostics, searching for supplier narrows the tree. Searching for Load selected supplier isolates the rule under Purchase request and Supplier." style="max-width:100%;height:auto">
</picture>

*Captured search states. The search keeps the parent form and field visible so you can check which event owns the rule.* [Replay the GIF](/images/diagnostics-filter-example.gif) · [View the still](/images/diagnostics-filter-example-still.png)

### Read the execution status

Hover over the tick at the **far right** of the rule row. A green tick means **Executed**. Check the time shown when available. A grey tick means **Not executed**.

![Under Supplier, Load selected supplier and Show supplier details when selected have green ticks. Clear details when supplier is removed has a grey tick.](/images/diagnostics-supplier-search.jpg)

In this purchase, **Load selected supplier** and **Show supplier details when selected** ran. **Clear details when supplier is removed** did not. That combination is consistent with switching from one supplier to another. To check whether the buyer actually removed or replaced the supplier, compare the saved values.

An **Executed** status alone cannot tell you which row matched, whether a later rule changed the field or whether an email reached its recipient.

### Check the saved values

1. Switch to the **Process history** tab in the same dialog. Find the version saved at the time of the reported change.
2. Select **View changes for version**. In the change summary, check **Process status** and **Forms modified**. Find the relevant form and compare each value under **Fields modified** with its **Old value**.
3. Check **Rules executed** for that version. Compare the entries with the rule you found in diagnostics.

![Fields modified shows the supplier changing from Alder Office Demo to Birch AV Demo, the code from SUP-001 to SUP-002 and payment terms from 30 days to 14 days.](/images/diagnostics-supplier-changes.jpg)

*Read each pair from the bold field name down. The saved value appears first. The line marked Old value shows what it replaced.*

The buyer replaced **Alder Office Demo** (`SUP-001`) with **Birch AV Demo** (`SUP-002`). The saved payment terms changed from **30 days** to **14 days**. This confirms what the purchase contained at that point. To establish which rule wrote the terms, check the mapping and any later rules that target the same field.

Select **Back to version history** to compare another version, or **Close** to finish. You do not need to restore a version to read its changes.

### Decide what to investigate next

| What you find | Next check |
| --- | --- |
| The rule is missing | Clear the search. Check the parent field, button, form or on-load rules. The record may use a different design version from the current draft. |
| The rule did not run | Check the event and [conditions](/platform/rules/general/conditions/). Replacing a selection and clearing it are different actions. |
| The rule ran but the old name remained | Check the [lookup filter and mappings](/platform/rules/general/mappings/). Reproduce the change in a safe preview and check the [rule order](/platform/rules/general/multiple-rules/). |
| An email rule ran but the recipient has no message | Note the saved version, rule title and execution time. Check delivery with the mail administrator before considering a resend. |

### Recognise controls that can affect the record

Use the search, expansion controls and status indicators for inspection. Leave the following actions unchanged while gathering evidence.

- **Trigger rule manually** appears beside fields and rules. Use it only when you intend to run an action and have checked its effects.
- **Toggle form visible**, **Toggle field visible**, **Toggle field enable** and **Make editable** can change what you see or can edit.
- **Go to form** navigates to a form. **Re-assign form** and **Change Current Active Form** affect responsibility or the active step.
- **Enable rule debugging** > **Yes** operates on the selected instance. For this walkthrough, use a record with debugging set to **No**. To experiment with different inputs, use a test design in preview.

### What's next  ![Idea icon](/images/18.png)

[Review version history and auditing](/troubleshooting/version-history-and-auditing/), [step through a rule in preview](/troubleshooting/rule-debugger/) or [troubleshoot a custom widget](/troubleshooting/custom-widget-debugging/).
