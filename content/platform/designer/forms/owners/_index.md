---
title: "Form owners"
linkTitle: "Form owners"
weight: 1
typora-root-url: ..\..\..\..\static
---

A **form owner** is someone assigned to complete a form on a particular record. You can assign that responsibility to an individual or a group. The person who builds the form in Designer and the person who completes it can be different people.

Choose **default owners** in the design when the same person or team normally handles a stage. The **assignment** on an individual record tells you who has that work now. A rule or an authorised reassignment can change it for that record.

Ownership is only part of the decision about editing. The owner needs access to the record, and their form normally needs to be active and unfinished. A person can own a later stage before it is their turn to work.

Check access, responsibility and editing separately when planning the work.

| Question | Where to look |
| --- | --- |
| Can this person open the record? | [Process security](/platform/designer/#security) and any [record security rules](/platform/rules/workflow/process-security/). |
| Whose turn is it? | Check which form is current, any forms [activated with it](/platform/designer/forms/#try-both-forms-together) and the owners on that record. |
| Can this person change a particular value? | Check [display mode](/platform/designer/forms/display-mode/), field settings and any permitted edit action. |

## Changing form access

### Creating form owners

1. With **Administrator** or **Design business process** access, open the design in **Administration** > **Designer**.
2. Select **Add form** and give the form a title. For an existing form, select its tab and open the pencil ![Edit form](/images/penicon.png).
3. Inspect any names already in **Default owner(s)**. Use the selector to choose **Users**, **Groups** or **Partners** as appropriate for your workspace. Search for the intended owner and select the result. Check the names that remain in the box.
4. Check **Activate with**. Leave it blank for a separate stage. Select **OK** and save the draft.

**Example — assign a team review.** The requester owns **Request** and the procurement team owns **Review**. On **Review**, choose **Groups** and an existing group such as **Procurement approver**. For the [single-user practice exercise](/platform/designer/forms/#new-form-creation), keep your test account instead.

![Default owners with the example Procurement approver group selected and Users, Groups and Partners available](/images/designer-guide-owners.jpg)

In a new request, the person starting the record normally works on the first form. The right to start a request does not give that person edit rights on every other request. Check the reviewer's access separately, especially when a partner is involved.

### Changing default owners

Select the form and open **Edit form**. Under **Default owner(s)**, remove a name with its **×** if it should no longer be a default, then select the replacement. Confirm the full list, select **OK** and save the design. Check a new test case using the intended design version.

For work already in progress, open the individual record and check its current assignee. Use reassignment if that request needs to change hands.

### Choose how to hand over work

| Situation | What to use |
| --- | --- |
| The same team handles every new case | Set that group in **Default owner(s)** on the relevant form. |
| The owner depends on a value entered earlier | Add [Assign form](/platform/rules/workflow/assign-form/) to the handover. Under **Select form**, choose the form to assign. Under **Assign to**, choose the source of the new owner. |
| One owner is away and a colleague must take this case | Use [Re-assign](/platform/designer/forms/quick-actions/#enable-reassignment) on that record if the action is enabled for you. |
| A supervisor needs to correct a value | Consider a limited [Edit action](/platform/designer/forms/quick-actions/#enable-edit). Decide separately who should continue the review. |

In **Assign form**, check **Existing user(s)**. **Append** keeps the existing owners and adds the selected ones. **Override** replaces the existing owners. For example, if Finance alone should handle a high-value request, appending Finance would leave Procurement assigned too. Check for later rules that replace your choice.

### Check the handover

Use a non-production test record at the review stage and authorised test accounts. Compare the same record as the reviewer, the requester and someone outside both groups.

- The intended reviewer should be able to open the record and enter **Review notes**.
- A requester with viewing access should be able to read their submitted details. Check that they cannot edit the review unless you intended to give them that ability.
- For the outside account, compare both the dashboard and the direct record link with the chosen security mode. Some modes allow viewing.

If the wrong person still owns the review, check which assignment conditions ran, the selected form and **Append** versus **Override**. If the right person owns it but cannot type, check activation and display mode before changing the owners again.
