---
title: "Workspace security"
weight: 1
typora-root-url: ..\..\..\static
description: "Match a task to a workspace role, a process administrator, a form owner or a quick action. Trace who can design, open and change a purchase request."
---

When someone says “I need to edit a process”, ask what they want to change. **Adding a question** changes the design for future use. **Answering a question** changes one record. **Correcting a submitted answer** may require a separate action. The same person can have permission for one task and be unable to do another.

## Security privileges by role

As a workspace administrator, open **Administration** > **Users & Groups**. Check the person's **Primary role**, their **Group membership** and each relevant **Group role**. **More roles** expands the list of choices. Select a role for the work the person does.

| Role in Kianda | When to consider it |
| --- | --- |
| **User** | Start requests, complete assigned work and use dashboards within the access granted. Start here for buyers and reviewers. |
| **Administrator** | Manage the workspace, including settings and accounts. For a particular draft, also check who administers the process. |
| **Design business process** | Build forms and workflows in [Designer](/platform/designer/). |
| **Design own business process** | A group option for teams that design their own processes. Check access to any existing draft separately. |
| **Manage portals** on a user or **Manage partners** on a group | Manage access for partner organisations through [Portals](/platform/portals/). |
| **Manage datasources** | Manage [Data sources](/platform/connectors/) and connections. Check who maintains a connection separately from who uses the form. |
| **Developer** | Build [custom widgets](/low-code/) for fields, rules or dashboards. |
| **Support** | Work with [Support tickets](/platform/general/support/). |

For a team that reviews purchases, use a [group](/platform/users-groups/#groups) as the form owner. Before adding someone, check other places that use the group. They might also gain access to a dashboard or to records from another process.

## Process administrators

A **process administrator** maintains a particular design. Check this when a colleague can open Designer but cannot edit a draft another person created.

1. Ask the author or an existing process administrator to open **Administration** > **Designer** and locate the process. Check its ID if several designs have similar titles.
2. Select **Edit process** (pencil) in the process list. Review **Administrators**. Check named users and whether the colleague belongs to a listed group.
3. For an approved handover, select the intended maintainer or group, keep any existing maintainers who still need access and confirm the change. Verify the colleague has Designer access and can open the intended draft.

If the colleague only needs to change an amount on one purchase, open that record and check the next two sections. Giving someone responsibility for a design can affect future versions of the whole application.

## Form ownership

A **form owner** is responsible for a stage on a record. In Designer, select the form tab and its pencil to open **Edit form**. Under **Default owner(s)** choose the intended users, groups or partners. Check **Activate with** to see whether this stage should run alongside another form. Confirm with **OK** and save the draft.

[![Default owners set to Procurement approver, with Groups selected and Activate with empty.](/images/designer-guide-owners.jpg)](/images/designer-guide-owners.jpg)

*Here Procurement approver is responsible for a separate stage. Select the image to enlarge it.*

The defaults tell you where new work starts. On an existing record, check the **current assignment**. An [Assign form rule](/platform/rules/workflow/assign-form/) or a manual reassignment may have changed it. Even the right owner needs [record access](/security/process-level-security/), an active stage and an editable form and field to enter a normal answer.

### Quick actions within forms

Use a [form quick action](/platform/designer/forms/quick-actions/) when someone needs a specific command on an open record. In **Edit form**, select **Enable quick actions**. Enable only the commands you intend to offer.

[![Enable quick actions with individual settings buttons for re-assign, edit and custom action.](/images/designer-guide-quick.jpg)](/images/designer-guide-quick.jpg)

- **Enable re-assign** lets an authorised person hand the form to someone else. The person allowed to hand it over chooses the recipient on the record.
- **Enable edit** permits a correction. Inspect **Trigger rules on save** and the **Save action field** if saving a correction should run rules.
- **Enable custom action** exposes an existing button's behaviour. Review its rules for submission, messages and other side effects.

Select **…** beside each chosen command. In the action's users box, choose **Users**, **Groups** or **Partners**. An empty list means administrators only. Check **Allow form owners** separately to decide whether ownership also grants that command. Confirm the settings and the form with **OK**, then save the design.

[![Re-assign action settings with an empty users box and Allow form owners checked.](/images/designer-guide-reassign.jpg)](/images/designer-guide-reassign.jpg)

*In this example, current owners can also reassign the form. Look for the command in the three-dot menu on the running form.*

## Worked example — who can correct a purchase?

A buyer has submitted a request. **Review** is now active and belongs to **Procurement approver**. The quantity is wrong. Use a fictional record and decide which of these three jobs needs doing before changing access.

1. **Correct this quantity.** Check the buyer's access to the record and whether an authorised person has an **Edit** action on the submitted request. Check what saving it would trigger.
2. **Hand this review to a colleague.** Check **Re-assign** on Review and confirm the new reviewer can open the record. Check the assignment afterwards.
3. **Prevent the mistake next time.** A design maintainer can add [validation](/platform/rules/form-actions/validate-input/) to the quantity in a practice draft. Check that the intended value passes and the invalid value stops the submission.

**Expected result.** A reviewer can work on the assigned stage without permission to change the design. A designer can improve the next version without taking ownership of this review.

<details><summary>The reviewer can open the purchase but cannot type. Should you grant Administrator?</summary>
<p>First check that Review is active and unfinished, the current assignment includes the reviewer and the record permits updates. Then check <a href="/platform/designer/forms/display-mode/">display mode</a> and the field's Enabled setting. A read-only field can affect the correct owner too.</p>
</details>

<a id="whats-next--idea-iconimages18png"></a>

## What's next

[Check the account and team](/platform/users-groups/) · [Choose a record security mode](/security/process-level-security/#process-security-settings) · [Test the handover](/platform/designer/forms/owners/#check-the-handover)
