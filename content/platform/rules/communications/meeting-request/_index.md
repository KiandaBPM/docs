---
title: "Meeting request"
typora-root-url: ..\..\..\..\..\static
weight: 2
---

**Meeting request** sends a calendar invitation by email. Use it when the recipients need to set aside time for an event. Decide who should attend and where the start, end and location will come from. For a message or attachment alone, use [Send email](/platform/rules/communications/send-email/).

**Example — arrange a purchase review**

Invite a reviewer to discuss a purchase. Read the meeting times and location from the request so the invitation matches that record.

## When to use

Choose the event that should issue the invitation. You can attach the rule to a field, a form on submission or a process on load. For this example, a buyer selects **Invite reviewer** once. Putting it on process load could send invitations whenever someone reopens the request.

## Before you get started

Open a test copy in **Administration > Designer** with administrator or **Design business process** access. Prepare an approved test inbox and calendar. Preview can send real invitations. Keep the rule disabled until you have checked the recipient and sender.

Add these fields to **Purchase request**. Choose a future date for the exercise and use the same time zone for both times.

| Form field | Control and setting | Example |
| --- | --- | --- |
| Review starts | [Date](/platform/controls/input/date/) with date and time displayed, required | 14 January, 10:00 |
| Review ends | Date with date and time displayed, required | 14 January, 10:30 |
| Meeting room | [Text box](/platform/controls/input/textbox/) or [List](/platform/controls/input/list/) | Room 2 |

![Review starts at 10:00 and ends at 10:30 on 14 January. Meeting room supplies Room 2.](/images/meeting-review-calendar.svg)

Check **Display format** and **Adjust to user timezone** on both Date controls. Make sure the end is later than the start. Add a separate [Button](/platform/controls/actions/button/) named **Invite reviewer** for the test.

## How to get started

1. Select **Invite reviewer**. Choose **Add a rule > Communications > Meeting request**. Check that the first row shows **Start time**, **End time** and **Location**.
2. Enter **Invite purchase reviewer** in **Title**. This names the rule. Use [Edit conditions](/platform/rules/general/conditions/) if only certain requests need a meeting.
3. Map **Start time** to **Review starts**, **End time** to **Review ends** and **Location** to **Meeting room**. Both time fields are required.
4. Check the [sender](#email-connector). Select the person icon beside **To** and choose a single approved test recipient using [Selection mode](#selection-mode). Leave **BCC** empty.
5. Enter `Purchase review` in **Subject** and `Please bring the supplier quote. We will check the total before approval.` in **Body**. Complete both fields.
6. Review the delivery options below, select **OK** and save the test design. Reopen the rule to check the mappings before running it.

![Meeting request starts with Start time, End time and Location above From, To, BCC and Subject.](/images/meeting-review-fields.jpg)

### Email connector

Check with your administrator whether the workspace uses a [Global SMTP mail connector](/platform/connectors/email/#setting-up-a-global-smtp-mail-connector). A global connector takes precedence over the rule’s sender settings.

- **Send via connector — Yes.** Select an **Email connector** authorised to use the **From** address. Choose whether to **Save Sent Items** in that account. Selecting a sender alone does not configure the connection.
- **Send via connector — No.** Check the sender configured for the workspace. If **Enable tracking** appears, leave it off for this first test. To use it later, select **Yes** and choose a prepared field under **Field to store tracking event (Open, Click, Bounce, Spam)**.

![Send via connector set to Yes reveals Email connector and Save Sent Items. The connector still needs to be selected.](/images/meeting-mail-route.jpg)

### Selection mode

Select the person icon next to an address field. In **Select email users**, choose the source of the address and confirm with **OK**.

| Selection mode | Use it when |
| --- | --- |
| **Any user or partner** | You know the recipient. Choose your test account under **Select users**. |
| **User(s) defined in a user field** | The buyer chooses a reviewer in a [User picker](/platform/controls/input/user-picker/). Select that field. |
| **Form owner(s)** | The reviewer owns **Purchase approval**. Select the approval form and check its owners. |
| **Email address in a field** | A form field holds the approved address. Check the value on the test record before sending. |

![The four selection modes in Select email users, with Any user or partner selected.](/images/meeting-address-picker.jpg)

### Expression builder

To include the item under review, place the cursor after `Purchase review – ` in **Subject**. Select the **ellipsis (…)**, choose **Item or service** under **Add field to expression**, then select **Add to expression** and **OK**. When the field contains `Conference microphones`, look for `Purchase review – Conference microphones` in the test inbox. [See the email expression example](/platform/rules/communications/send-email/#expression-builder).

### Attachments

For the first test, leave attachments empty. To include a quote later, open the document in its [File field](/platform/controls/input/file-upload/) first. In the **Body** toolbar select **File**, choose the field under **File field**, then select **Insert attachment**. Verify the **Attachments** row before sending. If you attach a link, check access as the intended recipient.

### Check the invitation

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/meeting-time-example.gif">
  <img src="/images/meeting-time-example-still.png" alt="On the same date, map 10:00 and 10:30 to the start and end, and Room 2 to the location." style="max-width:100%;height:auto">
</picture>

*Illustrated example for a 30-minute review.* [Replay the GIF](/images/meeting-time-example.gif) · [View the still](/images/meeting-time-example-still.png)

Enable the rule in the isolated copy. Complete the three fields and select **Invite reviewer** once. Check the sender, recipient and subject in the test inbox. Look for an invitation in the calendar or an attached `.ics` calendar file in the message. Open it and verify the date, local start and end times, duration and room.

| Symptom | Check |
| --- | --- |
| No time fields in the rule | Check the rule title bar. **Send email** has no meeting fields. Choose **Meeting request**. |
| No invitation arrives | Check **To**, connector settings and the rule switch. Check whether validation stopped the button action or the rule conditions excluded this record. |
| Wrong time or duration | Compare the stored dates and times, the two field mappings and the calendar’s time zone. |
| Duplicate invitation | Check for a second trigger on the form or process before trying again. |

### What’s next ![Idea icon](/images/18.png)

[Configure an Email connector](/platform/connectors/email/) or [send a reminder in Kianda](/platform/rules/communications/user-alert/).
