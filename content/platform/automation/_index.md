---
title: "Task Automation"
linkTitle: "Task Automation"
typora-root-url: ..\..\..\..\static
---

A **task** tells Kianda what to run. A **schedule** tells it when to run. The same inspection process might need a new checklist each Monday, a reminder for one overdue inspection, or a calculation as soon as an inspector changes a value. Start with the event that should cause the work.

## Process level automation

A process **design** defines the forms, fields and rules. An **instance** is one record created from that design. Before automating an action, decide whether it needs a new record or should work with one that already exists.

| What starts the work? | Where to configure it |
| --- | --- |
| A time, a repeating interval or a request from another system | An administrator can [schedule a task](#scheduled-tasks-function) and select the target in a process design. |
| A step in one process needs to start or look up another record | Use [Start a process](/platform/rules/workflow/start-a-process/). Choose whether to create a record or look up an existing one. |
| An event in a record needs to arrange a later action, such as a reminder after submission | In Designer, use [Schedule a rule](/platform/rules/workflow/schedule-a-rule/). Decide when to create the task and when reminders should stop. |
| An external application needs to know that an instance was created, updated or deleted | Configure an outgoing [webhook](/low-code/webhooks/). The receiving application handles the notification. |

### Scheduled tasks function

Open **Administration > Scheduled tasks** to check existing tasks before adding another. For a new task, choose **Schedule a task**, enter its name and set the timing. Select the **Process design**, check the **Process ID** and choose the field or rule to run.

![Schedule a task, Workers and All Tasks on the Scheduled Tasks page.](/images/task-list-controls.jpg)

*All Tasks is selected here. Use Search tasks to look for an existing schedule.*

Try the [three-step timing walkthrough](/how-to/schedule-a-task/). The [Scheduled tasks guide](/platform/automation/scheduled-tasks/) covers the timing options, selecting a single action and checking the next run. For an outside caller, choose **On demand** and arrange for the caller to send a POST request to the task URL.

## Field level automation

A field can already have rules that run when someone uses it. For example, changing a supplier can look up its address and selecting a button can validate a form, save it and close it. For work that belongs to the same interaction, review the [rules on the field](/platform/rules/general/) and their [execution order](/platform/rules/general/multiple-rules/).

When scheduling an action, distinguish the field from a rule attached to it. Targeting a button can run several rules. Expand the button and its **Rules** group to choose just one. Check what values the rule needs if the earlier actions on the button will no longer run first.

## Re-occurrence

Choose a repeating schedule when the same action should run regularly. **Every** sets the interval. Use **Expire** to limit the run count or choose an end date. A reminder tied to one record may need to stop when that record reaches a particular status. See [Stop when the request is complete](/platform/rules/workflow/schedule-a-rule/#stop-when-the-request-is-complete).

### Worked example — two different inspection tasks

1. **Start a new checklist each Monday.** Choose a weekly task in **Scheduled tasks**. Check the inspection design and its starting action. Leave **Process ID** empty for a new instance.
2. **Remind a reviewer about one checklist.** In Designer, attach **Schedule a rule** to the step that requests review. Select only the reminder rule and set an expiry condition for the end of the review.
3. **Check the difference.** Compare the intended records, target actions and stop conditions before enabling either schedule.

**Expected result.** The weekly plan starts separate inspections. The reminder concerns the inspection already awaiting review. If the plan would open another inspection just to send a reminder, revisit the record choice before continuing.
