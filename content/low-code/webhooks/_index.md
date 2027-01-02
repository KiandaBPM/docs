---
title: "Webhooks"
description: "Learn how to configure webhooks to receive web callbacks from record creation"
weight: 11
typora-root-url: ..\..\..\static
---

A **webhook** lets another application know when a Kianda process instance is created, updated or deleted. Kianda sends an HTTP **GET** request to a callback URL that you configure. The receiving application can react to the event without repeatedly checking Kianda for changes.

Use this feature to notify a service that a record changed. If another application needs to start work in Kianda, use an [on-demand task](/platform/automation/scheduled-tasks/#run-a-task-on-demand) instead.

![Illustration. Kianda sends a GET to the receiver after a record event. An external caller sends a POST to Kianda to trigger a task.](/images/automation-request-direction.svg)

*Illustration of the two independent request directions. Choose the feature according to which application initiates the request.*

## Setting Up Webhooks in Kianda

You need **Administrator** or **Developer** access. Check [Users and Groups](/platform/users-groups/) if the Developer area is unavailable. Agree with the receiving team which events are needed and which endpoint should receive each one. Start in an isolated test workspace with fictional records.

1. Open **Administration > Developer** and choose **Webhooks**.

   ![Webhooks card in Developer for configuring process instance callbacks.](/images/callback-card.jpg)

2. In **Instance Callback URLs**, inspect any existing destinations before changing the settings. Use the **?** beside an event to check its request details.
3. Enable the required callback. Enter one approved URL per line in the box for that event. If several services need the same notification, give each its own line.
4. Review the switches and destinations. Select **OK** to save or **Close** to leave without saving. Reopen the dialog to check an authorised change.

![The three independent switches for Created, Updated and Deleted callbacks, each with a help button.](/images/callback-switches.jpg)

*Each switch represents an event. Enabling only the event you need helps the receiving service avoid unrelated work.*

### What the receiver gets

The request includes `instanceID` for the record, `processName` for the process and `eventType` for the change. Use the spelling and capitalisation shown here when reading the query parameters.

| Switch | When Kianda calls the URL | Value of `eventType` |
| --- | --- | --- |
| **Enable Created Callback?** | A new instance is created. | `created` |
| **Enable Updated Callback?** | An instance is updated. | `updated` |
| **Enable Deleted Callback?** | An instance is deleted. | `deleted` |

![Help for Created confirms HTTP GET and lists instanceID, processName and eventType set to created.](/images/callback-created-help.jpg)

*The callback identifies an event. Plan separately how the receiver will obtain any additional data it is authorised to use.*

For example, the query string for a fictional new record could read `instanceID=42&processName=inspection&eventType=created`. The values in your request will depend on the process and instance.

**Callbacks have a 10-second timeout.** Have the receiver acknowledge the request promptly. If processing takes longer, arrange for the receiving application to handle that work separately.

### Worked example — notify a register about new inspections

A reporting service needs to know when an inspection starts. It should ignore changes to existing inspections and events for other processes.

1. Agree on a test receiver that accepts **GET**. Have the receiving team check `processName` and `eventType` before updating the reporting register. The callback dialog groups destinations by event.
2. In a test workspace, use **Enable Created Callback?** for the approved test URL. Leave unrelated settings alone.

   ![Created callback enabled with an empty One URL per line box. Updated and Deleted are off.](/images/webhooks-oneurl.jpg)

3. After the authorised setup, compare a known test creation with the receiving service’s request log. Check the process name and the instance identifier together. Compare a later update with the event filter.

**Expected result.** The receiver recognises the new inspection from its process, ID and `created` event. An update should not create a second entry in this register. That filtering decision belongs to the receiving application.

## Troubleshooting

- **No request arrives.** Check the event switch, the URL line and whether the receiver accepts GET. Confirm that the test created a new instance if you enabled only Created.
- **The wrong records appear.** Check how the receiver filters `processName` and `eventType`. An event type alone does not identify a process.
- **A callback times out.** Compare request arrival and response times with the 10-second limit. Check what the receiver already processed before repeating any action.
- **The integration needs to run a task.** Compare the direction and method with [Scheduled tasks](/platform/automation/scheduled-tasks/). An instance callback URL belongs to the receiving service.

See [Task Automation](/platform/automation/) for other ways to respond to process events.
