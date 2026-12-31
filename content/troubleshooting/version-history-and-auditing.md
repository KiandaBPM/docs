---
title: "Version history and auditing"
weight: 8
typora-root-url: ..\..\..\static
---

## Introduction

Kianda keeps separate histories for a process design and for each record created from it. **Version history** in Designer helps you trace changes to forms, fields and rules. **Process history** on a record shows who saved each version and which values changed.

Choose the history that matches the question before comparing versions. You can inspect a change without restoring an earlier version.

**Example — trace a change to payment terms**

A buyer asks why a purchase now shows **14 days** for payment when the original quote said **30 days**. Compare the saved versions of that request in **Process history**. To find when a designer added the payment terms field, open the design's **Version history** instead.

![Designer version history shows fields added to a design. Process history shows fields modified on one saved request.](/images/audit-design-or-request.svg)

## Prerequisites

For a record investigation, use an **Administrator** account with access to the relevant dashboard, list and record. Have the process name, record ID and approximate time of the change to hand. If the record is missing, check the [List widget](/platform/pages/list/) filters and [dashboard security](/security/process-level-security/#dashboard-security).

For a design change, you need access to the process in **Administration > Designer**. The design and its records have independent version numbers.

### Check a design change

Open the process in **Designer** and select its version number (**View design version history**). Open the relevant version and read its change summary. Check whether you are looking at a draft or a published version before drawing conclusions about what users saw.

![The design change summary for version 11.6 lists Review preview under Fields added.](/images/audit-design-changes.jpg)

*Design version 11.6 added Review preview. This tells you when the control appeared in the design. To check a value entered on a particular request, open the record.*

For details of drafts and publication, see [Designer version history](/platform/designer/#version-history).

## Process instance version history

1. On the dashboard, open the process list. Select the **record ID** and check it against the request you are investigating.
2. Select **Process history** ![Process history icon](/images/process-history-button.jpg) near the top right of the record. Select the **Process history** tab beside **Rule diagnostics**.
3. Use **Modified** and **Modified by** to narrow down when the change was saved and by whom. If two versions have the same displayed time, check both.
4. Select the number in the **Version** column, for example **3.0**, to open **View changes for version 3.0**. Leave **Restore** alone while investigating.
5. Read the change summary. Choose **Back to version history** to inspect another version. Select **Close** when finished.

![Version buttons 3.0, 2.0 and 1.0 appear to the left of the Modified dates. Versions 2.0 and 1.0 share the same displayed minute.](/images/audit-select-version.jpg)

*Open the version number. The date helps you find the right row.*

### Trace a returned purchase

This example uses one saved purchase that went back for a revised quote. Start with the latest version and work backwards until you find the first change.

| Record version | What happened | Where the request went |
| :--- | :--- | :--- |
| **1.0** | The requester submitted EUR 975.00 for Alder Office Demo. | Purchase approval for Procurement |
| **2.0** | The reviewer chose **Changes requested**. | Back to Purchase request |
| **3.0** | The requester selected Birch AV Demo and resubmitted for EUR 1,025.00. | Purchase approval for Finance |

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/audit-versions-example.gif">
  <img src="/images/audit-versions-example-still.png" alt="The saved purchase moves to Purchase approval, returns to Purchase request, then goes back to Purchase approval." style="max-width:100%;height:auto">
</picture>

*Captured status changes for the three saved versions. The amounts and routing belong to this example.* [Replay the GIF](/images/audit-versions-example.gif) · [View the still](/images/audit-versions-example-still.png)

### Read the change summary

**Process status** shows the current value for the selected version and the old value. In version 3.0, the request moved from **Purchase request** to **Purchase approval**. **Forms modified** shows that the first form completed and the approval form started.

![Version 3.0 has Purchase approval as the current status and Purchase request as the old status. Forms modified shows completion and start times.](/images/audit-status-change.jpg)

**Fields modified** shows the new value first and **Old value** underneath. Read the related fields together.

![The supplier changes from Alder to Birch, the cost from 975 to 1,025, the code from SUP-001 to SUP-002 and the terms from 30 days to 14 days.](/images/diagnostics-supplier-changes.jpg)

*The change from 30 to 14 days was saved in version 3.0 alongside the supplier change. A user can select the supplier while a rule fills in the terms.*

**Rules executed** helps you decide what to inspect next. In this example, look at **Load selected supplier** in Designer to see which fields it updates. To investigate the change of reviewer, inspect **Finance from EUR 1000** and its conditions.

![Rules executed for the revised purchase include Load selected supplier, Finance from EUR 1000, Submit process and Save process.](/images/audit-executed-rules.jpg)

*Rule titles help you locate the configuration. For a lookup result, use [Rule diagnostics](/troubleshooting/rule-diagnostics/). For an email or file, check the receiving inbox or destination file separately.*

### If the evidence is incomplete

- **No new version.** Confirm the record ID and check whether the change was saved. An unsaved preview cannot establish what changed on the record.
- **The field is missing from this summary.** Check the preceding and following versions. The summary lists only what changed in that version.
- **The current design differs.** Check the published design in use at the time. A later draft may contain different rules or conditions.
- **You need to share the result.** Record the version, time and relevant old and new values. Redact personal data and anonymous access links before sharing evidence.

### Before using Restore

**Restore** is a separate action that can change the record. Use the version number for read-only inspection. If a correction is needed, confirm the record, target version, affected values and authorisation with the process owner first. Restoring a record cannot recall a message already delivered to a recipient.

### What's next  ![Idea icon](/images/18.png)

Use [Rule diagnostics](/troubleshooting/rule-diagnostics/) to investigate a saved run or the [Rule debugger](/troubleshooting/rule-debugger/) to step through a test. For a custom component, see [Custom widget debugging](/troubleshooting/custom-widget-debugging/).
