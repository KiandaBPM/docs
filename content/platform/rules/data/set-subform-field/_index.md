---
title: "Set subform field rule"
linkTitle: "Set subform field"
description: "Update a child record on approval and see which records change when the Sub-Form is linked to a table."
typora-root-url: ..\..\..\..\..\static
weight: 6
---

**Set subform field** writes a value to a field on a linked child record. Choose this rule when the child process owns the answer. Use **Set form field** for a value that belongs to the current record.

Check the scope first. With a table-linked Sub-Form the change applies to **all linked rows**. Set the child values before the parent is saved so the save includes the changes.

**Example — update linked certificates**

An approver has checked both insurance certificates in a subcontractor's pre-qualification questionnaire (PQQ). Use **Data** > **Set subform field** on the approval button to change **Verification status** from **Pending** to **Verified** on the certificates themselves.

## Which records change?

| Where does the value belong? | Rule to use | Scope in this example |
| --- | --- | --- |
| On the PQQ | [Set form field](/platform/rules/data/set-form-field/) | A field on the parent, such as a review note |
| On a standalone [Sub-Form](/platform/controls/layout/subform/) | **Set subform field** | The certificate displayed by that control |
| On a Sub-Form linked to a table | **Set subform field** | Every certificate in the linked table |

Kianda detects the table link and runs the update for each child record. One rule covers both rows. You do not need a separate **Loop table** rule.

> **Approve the whole set only.** If the public liability certificate is valid but the employers’ liability certificate needs replacing, choose **Changes requested** in this example. A single approval would mark both as verified. If reviewers must decide separately, put the decision on each certificate and design an individual review for it.

![Approved runs Set subform field for both records. Changes requested skips the rule and preserves their current values.](/images/subform-decision.svg)

*The condition applies to the approval decision on the PQQ. It does not filter individual rows.*

## Prepare the approval step

Use a test process you can edit with **Administrator** or **Design business process** access.

1. Follow [Use a Sub-Form in a table](/platform/controls/layout/subform/#use-a-sub-form-in-a-table) in a test design. The **Certificates** table contains the **Certificate** Sub-Form. Each **Subcontractor Certificate** has a **Verification status** text box.
2. Use **Insurance** as the approval form on the test PQQ. On that form, add a single-choice [List](/platform/controls/input/list/) called **Decision**. Choose **Entered manually** and enter `Approved` and `Changes requested` on separate lines. Use the same stored values as the labels. Make the decision required.
3. Select the approver's **Submit** button on the PQQ. Check its existing [Form actions](/platform/rules/form-actions/) and enable **Perform validation**. Keep the verification rule off the draft **Save** button.

## Verify the certificates on approval

1. In **Administration** > **Designer**, open **Subcontractor PQQ**. Select **Submit** on the approval form. Choose **Add a rule** > **Data** > **Set subform field**.
2. Enter `Verify certificates on approval` as the **Title**.
3. Select **Edit conditions** > **Add a conditions group**. Choose **Decision**, select **Equals** and enter `Approved`. Click **OK**. Check that the summary reads **Decision Equals Approved**.

![Set subform field rule on Submit showing the title, Decision Equals Approved and the empty selector for the subform](/images/subform-rule.jpg)

*The condition is in place. The next step is to choose the Sub-Form that holds the certificates.*

4. Under **Action**, use **Select a sub-form field** to choose **Certificate** in the **Certificates** table. Check that the selected control points to **Subcontractor Certificate**.
5. In the mapping, choose **Verification status** as the field to update on the child record. Type `Verified` directly as the value. Leave **Add otherwise action** unused so a request for changes preserves the current status of each certificate.
6. Click **OK**. Under **Rules** on **Submit**, drag **Verify certificates on approval** to the top of the list. Reuse the button's existing form actions and save the design.

### Check the button order

For this approval step, use **Set subform field** → **Submit form** → **Save form** → **Close form**. Put the verification rule first so the next designer can see what the approval changes.

Validation still runs first. If validation stops the submission, the verification rule does not run. Otherwise, Kianda runs **Set subform field** before any save rule on the button, regardless of where the save rule appears in the list. **Save form** saves the PQQ and its child records.

The condition controls only this update. If **Changes requested** should return the PQQ for correction, configure that route separately with [Workflow rules](/platform/rules/workflow/).

### Copy a value from the PQQ

The mapping can also take a value from the parent. For example, add a **Review reference** text box to both designs. Map the PQQ's **Review reference** to the child field of the same name. When the approver enters `REV-42` on the PQQ and approves it, both certificates receive `REV-42`. Keep this separate from each certificate's own **Reference**, **INS-101** or **INS-202**.

## Check the result

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/subform-verify.gif">
  <img src="/images/subform-verify-still.png" alt="After approval, INS-101 and INS-202 both show Verified in place of Pending." style="max-width:100%;height:auto">
</picture>

*Illustrated example. One approval changes both certificates.* [Replay the GIF](/images/subform-verify.gif) · [View the still](/images/subform-verify-still.png)

Use separate test PQQs for each case. Save the initial certificate details on the parent first. Check the result by reopening the child records and comparing their references and statuses. Preview can create real records, so use fictional data and test accounts.

| Starting statuses for INS-101 and INS-202 | Action on the PQQ | Expected statuses |
| --- | --- | --- |
| Pending and Pending | Select **Approved** and submit | Verified and Verified |
| Pending and Pending | Select **Changes requested** and submit | Pending and Pending |
| Verified and Pending | Select **Changes requested** and submit | Verified and Pending |
| Pending and Pending | Select **Approved** and save a draft | Pending and Pending |

Check a certificate belonging to a different PQQ as well. Its status should be unchanged.

### If the result is unexpected

- **Neither certificate changed.** Check the button and condition. If the list stores a different value from its label, compare the stored value. Check that validation passed and the PQQ was saved.
- **Only one changed.** Check that you confirmed the [table link](/platform/controls/layout/subform/#use-a-sub-form-in-a-table) and selected the linked **Certificate** field. Check both record references before adding another rule.
- **A status changed again.** Review other rules attached to the fields involved. Field changes can trigger more rules. Kianda does not automatically prevent infinite loops. Trace the dependencies before running the design and break any cycle that could keep writing back to the original field.

### What's next  ![Idea icon](/images/18.png)

Review the [Sub-Form settings](/platform/controls/layout/subform/#choose-how-the-child-form-opens) or check [rule order](/platform/rules/#rule-order) before adding another action to the button.
