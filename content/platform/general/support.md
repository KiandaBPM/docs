---
title: "Support"
weight: 3
typora-root-url: ..\..\..\..\static
description: "Send product suggestions as requests, track existing tickets, describe the impact of a problem and inspect Application Logs."
---

Use **Support** to [suggest a change to Kianda](#suggest-a-product-change), track a problem and, if you have access, investigate application errors. A ticket keeps the conversation about one issue together. A log entry records an event that may help explain it. For instructions on how to configure a feature, try [Help](/platform/general/help/) first.

## How to get started

Select the **Administration** cog at the top right of your workspace, then **Support**. On **Support tickets**, check for an existing report before creating another one. If the cog or Support is missing, use your organisation's support contact. They can check the same problem on your behalf.

![Application Logs and New Ticket buttons on the Support tickets page.](/images/workspace-support.jpg)

*Use [Application Logs](#application-logs) to investigate an event. Use [New Ticket](#to-create-a-new-ticket) to report a separate issue.*

## Support tickets

### Existing tickets

1. Start with **Open Tickets**. If the report has moved, check **Resolved Tickets**, **Closed Tickets** or **All Tickets**. **Archived Tickets** and **Cancelled Tickets** are separate views.
2. Find the **Ticket Number** or **Subject**. Compare **Status**, **Priority**, **Created** and **Modified** to make sure it is the right report. Use **Refresh data** for the latest results.
3. Open the ticket and read the last response. If a reply is available, add what changed, when you retested and whether you still need help. Keep updates on the same ticket.

A proposed fix may appear under **Resolved Tickets**. Test the original steps safely. If you have the option to close the ticket, do so once you have confirmed the outcome. If the problem persists, reply with the result on the existing ticket where possible.

### Suggest a product change

Send all product suggestions through **Support**. If the option is missing, ask your workspace administrator to raise the request through Support on your behalf.

1. Open **Administration** > **Support** and check for a ticket about the same idea. If one exists, add your example there when you can reply.
2. For a new suggestion, select **New Ticket**. Give the change a short **Title** and set **Ticket Type** to **Request**.
3. In **Description**, explain who is doing the work, what takes extra effort today and what they should be able to do. Choose **Priority** and **User Impact** to reflect the current effect on the team.
4. Review the details. Select **Create Ticket** to send a real request and keep the **Ticket Number**. If you are practising, select **Close**.

[![Ticket Type menu with Request highlighted between General Query and Bug Report.](/images/access-suggestion.jpg)](/images/access-suggestion.jpg)

*Choose Request for a suggestion. Use Bug Report when an existing feature appears to be failing.*

**Example suggestion**

> **Title** — Compare two purchase requests side by side
>
> **Description** — Our buyers check for duplicate orders before approval. Today they switch between two requests to compare the supplier, items and amounts. We would like to select two requests in the register and compare those values in one view.

### To create a new ticket

For a problem, note when it occurred, your time zone, the relevant process and the steps you took. You can find **System version** in [your profile](/platform/general/quickaction/#user-profile).

1. Select **New Ticket**. In **Create Support Ticket**, describe the symptom in the **Title** field. Use up to 100 characters.
2. Choose a **Ticket Type**. Use **General Query** for a question, **Request** for something you need or **Bug Report** for behaviour that appears incorrect.
3. Choose **Priority** (**Low**, **Medium** or **High**) for urgency. Set **User Impact** separately. Check that the initial values of **Low** and **Minor** fit the actual situation.

[![New ticket fields showing Title, Ticket Type, Priority set to Low, User Impact set to Minor and optional Related Process.](/images/workspace-ticket.jpg)](/images/workspace-ticket.jpg)

*Select the image to enlarge it. The question mark beside **User Impact** explains the three levels.*

| User Impact | What is happening |
| --- | --- |
| **Minor** | One person is affected and has a workaround. |
| **Major** | Multiple people are affected and part of the system is disrupted. |
| **Critical** | An outage stops business processes. |

4. Choose **Related Process** if relevant. In **Description**, give the steps, expected result, actual result, time, scope and any workaround. Include the browser and whether you were online.
5. If evidence is needed, **Add Attachments** accepts up to 10 files. Remove personal data, credentials, private links and unrelated details. Share only information your organisation permits.
6. Review the report. **Create Ticket** sends it. **Close** exits the dialog. After sending, find the ticket in the list and keep the **Ticket Number** for follow-up.

### Worked example — a purchase disappears from the list

Suppose a buyer can open a completed request from an alert, but a dashboard intended to show their own purchases omits it. Check the List's [record selection and filters](/platform/pages/list/#decide-what-the-list-should-show) first. An assignments queue can legitimately drop completed work.

If the problem remains, use this fictional example as a model for your description. You can practise writing it without sending a ticket.

> **Title** — Completed purchase missing from my register after refresh
>
> **Description** — At 10:15 UTC on 12 May, I opened Practice purchases in Chrome while online. I cleared the search and filters and refreshed Purchase requests. I expected my completed Conference microphones request to appear. The row was missing. I could still open the same ID from an alert. One buyer is affected and can continue using the alert.

<details><summary>Which User Impact fits this report? What would change it?</summary>
<p>Choose <strong>Minor</strong>. One buyer can continue through the alert. If several buyers lose access to part of the register, check whether <strong>Major</strong> fits. If an outage stops purchasing altogether, choose <strong>Critical</strong>. A deadline can make the original problem urgent even when only one person is affected. Express that urgency in <strong>Priority</strong>.</p>
</details>

The report gives support two ways to look for the same purchase without asking the buyer to submit it again.

## Application logs

Select **Application Logs** on the Support tickets page. Logs can contain information about other people and processes. Inspect only the entries you need.

1. In **Error Summary**, choose **Today**, **Week**, **Month** or **All Time** to review frequent application areas over that period. Check the highlighted period before interpreting the totals.
2. In the log list, search for a distinctive word from the error. Compare **Date & Time**, **Area** and **Message** with the reported action. Check **User** and **Browser** privately to distinguish similar events.
3. Use **Refresh data** to update the list. Record the relevant time and a short, sanitised description. Select **Back to Support** to return to the tickets.

![Error Summary period options with Month selected. Today, Week and All Time are also available.](/images/workspace-log-period.jpg)

*The highlighted period belongs to the summary. Check the timestamp on the individual entry as well.*

If nothing matches, broaden the search and check the time zone. A missing log entry cannot confirm whether a record was saved. Check the record's [history](/troubleshooting/version-history-and-auditing/) and [rule diagnostics](/troubleshooting/rule-diagnostics/) before retrying an action. Running a rule again can repeat a message or an update.

**If an older view offers Clear errors, leave it alone during investigation.** It permanently removes all existing log entries. To reset a search, remove the search text.

<a id="whats-next--idea-iconimages18png"></a>

### What's next

[Find the right guide](/platform/general/help/) · [Check a rule in preview](/troubleshooting/rule-debugger/) · [Report a documentation issue](/platform/general/help/#correct-a-documentation-error)
