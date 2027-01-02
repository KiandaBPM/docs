---
title: "How to schedule a task"
description: "Learn how to automate process tasks with the Kianda platform"
weight: 5
typora-root-url: ..\..\..\static
---

Use this walkthrough to practise setting a weekly limit before creating a task. You need administrator access. The three stills show the current settings. You can finish the exercise without saving or running anything.

## Schedule three weekly checks

1. Open the **Administration** cog and choose **Scheduled tasks**. Check **All Tasks** and search for an existing schedule first. Select **Schedule a task** and name it **Review overdue inspections**.

   ![Schedule a task and All Tasks on the task toolbar.](/images/task-list-controls.jpg)

2. Select **Weekly**. Set **Week day** to **Monday**, **At** to **09:00** and **Every** to **1**.

   ![The check is scheduled every Monday at 09:00.](/images/task-weekly-at.jpg)

3. Select **Expire**, choose **After** and enter **3**.

   ![After limits the schedule to three occurrences.](/images/task-stop-after.jpg)

4. Select a test **Process design**. For one existing inspection, enter its **Process ID**. Leaving this field empty is for a new instance. Expand the relevant field and **Rules** to select only the check you intend to run.
5. Choose **Close** to finish the exercise without creating the task.

**Check your settings.** The interval is one week and the limit is three runs. Setting **Every** to **3** would space the checks three weeks apart. To create a real schedule, first [check the target, save and verify the next run](/platform/automation/scheduled-tasks/#choose-the-record-and-action).

For a request from another application, see [Run a task on demand](/platform/automation/scheduled-tasks/#run-a-task-on-demand).

Back to [How to videos](../)
