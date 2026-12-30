---
title: "User alert"
typora-root-url: ..\..\..\..\..\static
weight: 4
---

A **User alert** appears under the notification bell in Kianda. Select the alert to open the associated process instance. Decide who should receive the alert and which record they should open.

## When to use

Alex requests a purchase review. Sam owns **Purchase approval**. For a first test, Alex can send the reminder to **Current user** and check it personally. To notify Sam, choose **Form owner(s)** and select **Purchase approval**.

![Current user alerts Alex, who selects the button. The owner of Purchase approval is Sam. Leaving Process ID blank targets the current record.](/images/alert-review-routing.svg)

You can attach the rule to a field, to a form on submission or to a process on load. Use a button for this example. A rule on load could create another reminder each time someone opens the request.

## How to get started

Open an isolated test process in **Administration > Designer**. You need administrator or **Design business process** access. Use a test account that can open the request. Preview can trigger real notifications.

1. Add a [Button](/platform/controls/actions/button/) named **Remind me** to **Purchase request**. Select the button and choose **Add a rule > Communications > User alert**.
2. Enter **Remind buyer** in **Title**. This identifies the rule in Designer. Use [Edit conditions](/platform/rules/general/conditions/) to limit when it runs.
3. Under **Send alert to**, select **Current user**. The person who selects the button will receive the reminder.
4. Set **Alert title** to `Purchase review` and **Alert message** to `Check the supplier quote before approval.` You can type text or select a field for each. Keep the message within **200 characters**, including any value supplied by a field.
5. Choose a colour under **Alert Status** and an **Alert icon**. State the action in the text so the reader can understand it without the colour.
6. Leave **Process ID** blank to open the current record. Select **OK** and save the test design.

![User alert with Current user selected, Purchase review as the alert title, a short reminder and an empty Process ID. The icon is still to be chosen.](/images/alert-current-review.jpg)

### Check the reminder

Open a saved test request and note its record number. Select **Remind me** once. Open the notification bell in the [Quick action menu](/platform/general/quickaction/) at the top right. Look for **Purchase review**, read the message and select it. Compare the record that opens with the number you noted.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/alert-review-example.gif">
  <img src="/images/alert-review-example-still.png" alt="Alex selects Remind me on request 42, finds Purchase review under the bell and opens request 42." style="max-width:100%;height:auto">
</picture>

*Illustrated example with Current user selected and Process ID blank.* [Replay the GIF](/images/alert-review-example.gif) · [View the still](/images/alert-review-example-still.png)

### Choose the recipient

Once the personal test works, edit **Remind buyer** under **Rules**. Rename the button and rule to match the intended action. Verify the recipient on a test record before enabling delivery to anyone else.

| Send alert to | Who receives it |
| --- | --- |
| **Any user** | The users, groups or partners you choose under **Select user(s)**. Check group membership before testing. |
| **Current user** | The person performing the action, Alex in this example. |
| **Defined in a user field** | The selection in a [User picker](/platform/controls/input/user-picker/) on this record. Choose the field that holds the reviewer. |
| **Form owner(s)** | The owners of the form you select. Choose **Purchase approval** to reach Sam in this example. |

### Check which record opens

Use **Process ID** only when the reminder should open another instance. Enter its ID or choose a field that holds that ID. Verify the recipient can open that record under the existing [process security settings](/security/process-level-security/).

| Symptom | Check |
| --- | --- |
| The buyer sees the alert instead of the reviewer | Check for **Current user**. Choose the approval form’s owners or the reviewer field. |
| The alert opens a different request | Check **Process ID** for a fixed test ID or a field from another record. Clear it for the current request. |
| The alert appears but the record is unavailable | Check the target ID and the recipient’s access with the process owner. |
| No alert appears | Check the signed-in account, the rule switch and conditions, the selected field or owner, and whether validation stopped the action. |

### What’s next ![Idea icon](/images/18.png)

[Compare Communication rules](/platform/rules/communications/) or [check whether Assign form already notifies the reviewer](/platform/rules/workflow/assign-form/).
