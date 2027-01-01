---
title: "Process Level Security"
weight: 2
typora-root-url: ..\..\..\static
description: "Choose who can start, view and update records. Compare the three security modes, change access for one record and test what each person sees."
---

## Introduction

A purchase can disappear from a dashboard while its direct link still works. A reviewer can open the same purchase and find the form read-only. To understand either result, ask three questions about the **same record**.

| Question | Where to check |
| --- | --- |
| Who can create, view or update the record? | [Process settings](#process-security-settings) and any [Process security rule](#process-security-rule) that ran on it. |
| Who can do this stage of the work? | The active form, [current owners](/platform/designer/forms/owners/), display mode and any permitted [quick actions](/platform/designer/forms/quick-actions/). |
| Where does someone see the work? | The [dashboard](#dashboard-security), [widget](#widget-security) and list filters. Within a form, check [panels and buttons](#panel-and-button-security). |

Use a practice design you can edit and fictional records. Work with a workspace administrator for account and page access. Before making a change, write down who should be able to start a request, read it and act at each stage. Include someone who should have no access.

## Process security settings

In **Administration** > **Designer**, open the process and go to **Settings** > **Security**. Select **Enable process security**. Under **Process security users**, choose the intended users, groups or partners. Choose the **Process security mode** and save the draft when ready.

**Security users** are the people or groups named in this access list. **Assignees** are the people responsible for work on the record. A person can be both. All three modes restrict creation to security users. They differ in what happens once the record exists.

[![Process settings showing the security users box and all three modes. The selected first mode permits everyone else to view.](/images/process-security-settings.jpg)](/images/process-security-settings.jpg)

*Select the image to enlarge it. Read the end of the selected option before deciding whether a record is private.*

| Process security mode | What to expect |
| --- | --- |
| **Security users can create, assign to can update, everyone else can view** | Assignees can update the record. Everyone else can view it. Use this only where that wider reading access is appropriate. |
| **Security users can create, assign to can view and update** | Assignees can view and update the record. Choose this when access should follow the assignment. Check what happens to the previous owner after each handover. |
| **Security users only can create, view and update** | Only security users can create, view and update. An assignee outside the list needs to be included to gain access under this mode. |

The process setting gives new records their starting point. For an existing purchase, check the version used and any later rule that changed the record. Permission to update a record still leaves the form's ownership, stage and field settings to check. Review **Instance delete settings** separately.

## Process security rule

Use the [Process security rule](/platform/rules/workflow/process-security/) when access needs to change on **one record**. For example, a particular review team may only be known when the buyer submits a purchase. Use [Assign form](/platform/rules/workflow/assign-form/) to give the team the work. Use **Process security** if the team's record access must also change.

1. Select the trigger, such as **Submit** on the request. Choose **Add a rule** > **Workflow** > **Process security**. Give the rule a title and set any conditions.
2. Under **Add to process security users**, choose the source. For **Form owner(s)**, select the approval form in **Select form field**. Make sure the intended owners are already assigned when this rule runs.
3. Under **Existing user(s)**, choose **Append** to keep the current list and add the chosen people, or **Override** to replace the list. Check who would lose access if replaced.
4. Set **Override security settings?** to **No** to keep the current mode. Confirm with **OK** and save the draft.

[![Process security rule adding the owners of Purchase approval with Append selected and Override security settings set to No.](/images/process-security-append-owners.jpg)](/images/process-security-append-owners.jpg)

*The first choice changes the list. The second keeps the current security settings.*

To change the mode as well, choose **Yes** for **Override security settings?**, tick **Enable security** and select the intended mode. **Choosing Yes and leaving Enable security unticked disables process security for this record.**

[![Override security settings set to Yes and Enable security ticked. The selected mode allows everyone else to view.](/images/process-security-modes.jpg)](/images/process-security-modes.jpg)

*In this example, people outside the assignment can still read the record. Check this setting even if the list of security users is short.*

## Panel and button security

Use a panel to group information for a particular audience, or a button to show an action to the people who need it. In Designer, select the control and open its pencil. Set **Enable panel security** or **Enable button security** to **Yes**, then choose **Add security**.

[![Panel visibility with three Field security choices and Allow anonymous link set to No.](/images/panel-add-security.jpg)](/images/panel-add-security.jpg)

| Field security | Who should see this control? |
| --- | --- |
| **User or group** | A known person or team. Select them directly. |
| **User picker field** | The person selected in a field on this record. Check who can change that field. |
| **Form owner(s)** | The owners of the form you select. Check the form name, particularly if it is a later stage. |

[![Button visibility using Form owner(s) with Select a form still empty and Allow anonymous link set to No.](/images/action-guide-owner.jpg)](/images/action-guide-owner.jpg)

*For an Approve button, select the approval form here. Leave Allow anonymous link at No for an internal action.*

Check the [panel](/platform/controls/layout/panel/) and [button](/platform/controls/actions/button/) separately. A title outside a hidden panel can still reveal its subject. Check any other route to an action, including a quick action, and review record access independently.

## Dashboard security

As an administrator, open the dashboard and select **Edit current page** > **Page settings**. Set **Visible to** to the intended users or groups. Confirm with **OK** and **Save** the page.

**An empty page audience adds no restriction.** People outside a restricted audience cannot open the page even with its address. **Hide from navigation?** removes a menu entry while an authorised reader can still follow a link. Test the actual page address and the underlying record separately.

### Widget security

In page edit mode, select the widget's **Update widget settings** cog. Set **Visible to**, check **Device visibility**, select **OK** and **Save** the page. A widget can narrow the audience within a page. It cannot grant access to the page.

The browser receives the page configuration. Keep confidential values out of hidden widgets. Use record permissions to protect records. If a reader sees the list but one row is missing, check the [list's selection and filters](/platform/pages/list/#decide-what-the-list-should-show).

## Worked example — a private purchase review

A buyer should be able to start a purchase and read it after submission. Only the assigned approver should enter the decision. A colleague outside both roles should be unable to open the record. Use three ordinary test accounts and a practice process without live notifications or integrations. If you have the single-form [Quick start purchase](/quick-start/), first add a separate [approval form](/platform/designer/forms/#new-form-creation) with an editable decision field in a practice copy.

1. In the practice design, choose **Security users only can create, view and update**. Put only the test buyer in the starting list. Assign the approval form to the test approver. Keep the two stages separate.
2. On submission, after the approval owner is known and before saving the record, **Append** the approval form's owners using the rule above. Keep **Override security settings?** at **No**. Check no later rule replaces the list.
3. At the review stage, note the test record ID. In separate authorised sessions compare the same record link and the active form. Leave the decision unsubmitted.

| Test account | Expected result at review |
| --- | --- |
| Buyer | Can still read the purchase. Cannot enter the approver's decision. |
| Approver | Can open the purchase and enter a decision on the active approval form. |
| Outside colleague | Cannot open the record, even from its direct link. |

<details><summary>The buyer lost access at handover. Which two settings would you check first?</summary>
<p>Check whether <strong>Override</strong> replaced the buyer in the security users list. Then check whether a rule changed the mode to one that follows the assignment. Use the record's <a href="/troubleshooting/rule-diagnostics/">rule diagnostics</a> to see which rules ran.</p>
</details>

**If the outside account can read the purchase**, stop before using real data. Check for the first mode, a group that includes the colleague, or a rule that disabled security. Hiding the list would only change where the colleague finds it.

<a id="whats-next--idea-iconimages18png"></a>

## What's next

[Review workspace roles](/security/workspace-security/) · [Check assignment](/platform/designer/forms/owners/) · [Check page access](/platform/pages/#who-can-use-the-page)
