---
title: "Schedule a rule"
weight: 7
typora-root-url: ..\..\..\..\..\static
---

## Introduction

**Schedule a rule** arranges for a selected rule to run later, once or repeatedly. Choose the event that creates the scheduled task, the target rule that will run and when the schedule should end. If the action should happen during the same click, a sequence of ordinary rules may be enough.

**Example — send reminders every other Monday**

A buyer wants to remind a reviewer every other Monday at 10:00 and stop after two reminders. Use **Schedule a rule** on **Submit** to set up the task. Select the reminder email as its target so the task runs just that rule.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/schedule-example.gif">
  <img src="/images/schedule-example-still.png" alt="Starting with the first scheduled Monday, send one reminder, skip the next Monday and send the second reminder two weeks after the first." style="max-width:100%;height:auto">
</picture>

*Illustrated schedule. Every sets the interval between runs. After limits how many times the task runs.* [Replay the GIF](/images/schedule-example.gif) · [View the still](/images/schedule-example-still.png)

## When to use

Use a schedule for a later action or a recurring task. If you only need one action to follow another on the same click, see [Multiple rules](/platform/rules/general/multiple-rules/).

Decide **what creates the task** and **what the task runs** separately. A button click, a field change, a form submission or a process load can run the scheduling rule. If you attach it to the process, consider what should happen when someone opens the same record again.

![Selecting Review actions targets both Build purchase review and Send review reminder. Selecting the child rule targets the reminder alone.](/images/schedule-target-choice.svg)

*Illustration of the target picker. Expand the field and open Rules to select one action.*

## How to get started

Open a test process in **Administration** > **Designer** with **Administrator** or **Design business process** access. Use an approved test mailbox for every recipient. A scheduled email can reach real people.

### Choose the reminder rule

1. On **Purchase request**, prepare a separate button called **Review actions**. Add a [Send email](/platform/rules/communications/send-email/) rule called **Send review reminder** to it. Set the test recipient, subject and message. Keep this email off **Submit** so it cannot also run as an ordinary rule on the original click. Clicking **Review actions** directly can also send the email. Leave the button alone during the test.
2. Select **Submit** and choose **Add a rule** > **Workflow** > **Schedule a rule**. Enter **Remind the purchase reviewer** in **Title**.
3. If only some requests need reminders, use [Edit conditions](/platform/rules/general/conditions/) to decide when to create the task. Leave the conditions empty for this exercise.
4. Under **Select the field or rule to trigger on schedule**, expand **Review actions** > **Rules** and choose **Send review reminder**. Check that the selected path ends with the email rule. Selecting the button targets all its rules. Selecting **Submit** could include the scheduling rule itself.

![The selected path reads Generate review copy, Rules, Purchase review email – disabled test.](/images/schedule-review-target.jpg)

*Designer example with a disabled test email. The path ends in a rule name. In your example, look for Review actions > Rules > Send review reminder.*

### Set the interval and the limit

1. Select **Weekly**. Set **Week day** to **Monday**, **At** to **10:00** and **Every** to **2**.
2. Tick **Expire**, choose **After** and enter **2** occurrences. The first run counts as one.
3. Tick **Make task unique**. Kianda matches the task title and instance name. Use distinct titles for different reminders on the same request.
4. Leave **Execute in series** at **No** for this single target. Choose **Yes** when you need sequential server-side execution. To change the order of ordinary rules on a button, edit its **Rules** list.
5. Check the target and select **OK** to keep the rule, or **Close** to discard your changes. Save the test design before trying it.

![Weekly on Monday at 10:00 every two weeks, expiring after two occurrences, with Make task unique selected and Execute in series set to No.](/images/schedule-weekly-limit.jpg)

### Stop when the request is complete

A two-run limit alone can still send a reminder after approval. If reminders should continue only until the request reaches a particular status, use **When** in place of **After**.

1. Check the value your process uses for completion in [Common fields](/platform/designer/#instance-common-fields).
2. Under **Expire**, select **When**, open **Conditions apply** and choose **Add a conditions group**.
3. Select **Common fields** > **Status**, choose **Equals** and enter the completion value. Select **OK** and check the summary. Use **Completed** only if it matches your process.

![Expire is set to When and the condition summary reads Status Equals Completed.](/images/schedule-expire-status.jpg)

*Use Edit conditions to control when the scheduling rule runs. Use Expire to control when the recurring task ends.*

Choose **By** for a deadline. Enter a date and time or select a field containing the deadline. **After** also accepts a field containing the number of occurrences.

### Choose another schedule

| Schedule | What to set |
| --- | --- |
| **One time** | Use **Absolute** for a specific date and time or a date field. Use **Relative from now** for a delay in days, hours and minutes. |
| **Minutes** | Enter the interval in minutes in **Every**. |
| **Hourly** | Set **Minutes of hour** and the number of hours in **Every**. |
| **Daily** | Set **At** and **Every**. Select **Week days only** to exclude weekends. |
| **Weekly** | Choose the weekday, time and number of weeks between runs. |
| **Monthly** | Choose **Day** for a date or **The** for a weekday such as the last Friday. Set the time. |
| **Immediately** | Trigger the target straight away. |

### Check the task

In an isolated test process, check every action on **Submit** before using it. After a successful test submission, ask an administrator to open [Administration > Scheduled tasks](/platform/automation/scheduled-tasks/) and check **All Tasks**. Use **Search tasks** to find the reminder by name. Compare **Process**, **Instance** and **Run As** with the intended request and account.

- **No task appears.** Check the process and instance, whether validation stopped submission and whether the scheduling rule's conditions were met.
- **The next run looks wrong.** Compare the displayed next run with the intended first Monday and time. Check **Every** before changing **After**.
- **An email arrives on submission.** Look for a separate email rule on **Submit**. Check the scheduled target as well.
- **A reminder is missing.** Check the last run, status and **Show task history** where available. Check the recipient and mailbox separately. **Trigger task manually** can run the action again.

### Editing, deleting or duplicating rules

Select **Submit** and find the scheduling rule under **Rules**. Select the title to edit it, use the slider to disable it, or use **Duplicate** or the bin icon to copy or delete it. Check existing tasks separately in **Scheduled tasks**. See [Working with rules](/platform/rules/general/#working-with-rules).

## What's next  ![Idea icon](/images/18.png)

[Set up an email](/platform/rules/communications/send-email/), [check the order of actions](/platform/rules/general/multiple-rules/) or explore other [Workflow rules](/platform/rules/workflow/).
