---
title: "Scheduled tasks"
weight: 5
typora-root-url: ..\..\..\..\static
---

Use **Scheduled Tasks** to run an action in the background at a particular time, at regular intervals or when another system calls Kianda. For example, you can start a weekly inspection or run one check on an existing inspection.

A task combines a **schedule**, a **process design**, a choice of **record** and a **field or rule** to trigger. If the timing should begin when someone submits a particular record, consider [Schedule a rule](/platform/rules/workflow/schedule-a-rule/) in Designer instead.

## How to get started

Use an administrator account with access to **Administration > Scheduled tasks**. Ask the designer which process and action to use. Check the account and permissions needed for the action, especially if it sends mail or writes to a data source.

1. Open the **Administration** cog and choose **Scheduled tasks**.
2. Search by name in **Search tasks**. Select **All Tasks** if the task is missing from the initial list, including a task created by a process rule. Clear the search and use **Refresh data** before creating a replacement.
3. Compare **Schedule**, **Next run time**, **Last run time** and **Status**. Check **Process**, **Instance** and **Run As** to distinguish similar tasks. The account under **Run As** matters when diagnosing access problems.

![Schedule a task, Workers and the selected All Tasks control.](/images/task-list-controls.jpg)

*The toolbar includes Workers and All Tasks. Older instructions call the latter Show All.*

**Total Tasks** and **Running Now** give an overview. **Completed (Last 7 Days)** and **Failed (Last 7 Days)** cover a recent period. Check the individual task before concluding that a particular record was processed.

## Scheduling a task

Select **Schedule a task** and enter a descriptive **Task Name**. Include the purpose so another administrator can tell a weekly check from a one-off correction. You can explore the settings and select **Close** without creating a task.

### Choose the timing

The dialog opens with **One time** and **Absolute** selected. Changing the schedule changes the available settings.

| Schedule | What to set |
| --- | --- |
| **One time** | Use **Absolute** for a date and time. Choose **Relative from now** for a delay in **Days**, **Hours** and **Min**. |
| **Minutes** | Enter the number of minutes between runs in **Every**. |
| **Hourly** | Set **Minutes of hour** for the minute past the hour and **Every** for the interval in hours. For a run at 15 minutes past each hour, enter **15** and **1**. |
| **Daily** | Set **At** and the interval in days. Select **Week days only** to exclude weekends. |
| **Weekly** | Choose **Week day**, **At** and the interval in weeks. **Every** set to **2** means alternate weeks. |
| **Monthly** | Choose **Day** for a date or **The** for a pattern such as the last Friday. Set **At** and the interval in months. |
| **On demand** | A caller sends a POST request to the [task webhook URL](#run-a-task-on-demand). |

![Monthly schedule with The, Last, Friday, 16:00 and Every 1 selected.](/images/task-last-friday.jpg)

*Monthly example. The last Friday can fall on a different date each month.*

For a timed task, select **Expire** to set an end point. Use **By** for a deadline or **After** for a number of occurrences. Check the intended local time with the administrator and compare it with **Next run time** after saving.

### Choose the record and action

1. Select **Process design**. The design determines which fields and rules are available.
2. Read **Process ID (Leave empty for new)** carefully. Leave it empty when the action needs a new instance. For one existing instance, enter that record’s Process ID. Check it against the record in the selected process. A design name or a key from an external database identifies something different.
3. Open **Select the field or rule to trigger on schedule**. Expand the form and locate the field. For one rule, expand the field, then **Rules**, and select the rule by name.
4. Check the complete target. A button can include submission, save and close actions. Selecting it to run just one check can run more than intended. Look for any inputs that the chosen rule normally gets from earlier rules.

![Process ID with the instruction Leave empty for new.](/images/task-process-id.jpg)

*Decide which record the action needs before saving. A blank ID can lead to another record on a later run.*

![The field or rule selector appears after choosing a process design.](/images/task-action-picker.jpg)

*Select the action explicitly. Choosing a process design alone leaves this field empty.*

### Worked example — check one inspection for three Mondays

Suppose an administrator needs a short follow-up on an existing training inspection. Use a test process with a known record and a rule called **Check due date** that works on its saved values. Confirm that the rule is safe to repeat and has no external effects. These names are examples.

1. Select **Schedule a task**. Enter **Review overdue inspections** in **Task Name**.
2. Choose **Weekly**, set **Week day** to **Monday**, **At** to **09:00** and **Every** to **1**.

   ![Weekly settings for Monday at 09:00 every week.](/images/task-weekly-at.jpg)

3. Select **Expire**, choose **After** and enter **3**.

   ![Expire selected with After set to three occurrences.](/images/task-stop-after.jpg)

4. Select the inspection design and enter the test record’s **Process ID**. Expand the relevant field and its **Rules** group. Choose **Check due date**.
5. For a walkthrough, select **Close**. To create an authorised test schedule, review the settings and select **OK**. Find the task in the list and check the instance, account and next run.

**Expected result.** The plan is for three weekly checks on the same inspection. After the first run, verify the expected change on that record and check that another inspection was not created. **Every** controls the gap between checks. **After** limits their number.

### Run a task on demand

Use **On demand** when an external application decides when to run the task. Configure the process, record and target as above. **Task Webhook URL** initially shows **Click OK to generate the URL**.

![Empty Task Webhook URL with the prompt to click OK to generate the URL.](/images/task-webhook-url.jpg)

1. Select **OK** only when ready to create the task and generate its URL. Keep the generated address private.
2. Configure the authorised caller to send an HTTP **POST** to that URL. Generating the URL and calling it are separate steps.
3. To specify a particular instance, the caller can pass the optional query parameter `instanceID`. Verify the intended record first. Avoid specifying conflicting IDs in the task and the request.

An outgoing [instance callback](/low-code/webhooks/) travels in the opposite direction. Kianda sends a **GET** to another application when a record changes.

## Check a run before retrying

- **Task missing.** Clear the search, check **All Tasks** and refresh. For a task created by a rule, check that the event happened and its conditions were met.
- **Unexpected time or frequency.** Open the task by name. Compare the schedule, time, interval and expiry with the next run shown in the list.
- **No visible result.** Check the last run and status. Where available, open **Show task history** and compare the execution time and outcome with the intended record in a [List widget](/platform/pages/list/). Check the destination separately for an email or data update.
- **Considering a retry.** **Trigger task manually** can run the configured action again. Check what already happened first. A retry can repeat an email or create a duplicate record.
- **Removing a schedule.** Verify the task, instance and owner before using **Delete task** where available. In the confirmation, choose **OK** only for the intended removal or **Cancel** to leave the schedule in place. Check existing records separately.

Return to [Task Automation](/platform/automation/) to compare scheduled work with field and process rules.
