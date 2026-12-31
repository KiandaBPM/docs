---
title: "Anonymous form link"
typora-root-url: ..\..\..\..\..\static
weight: 3
---

**Anonymous form link** creates a link to a selected form on an existing process instance. It lets the recipient work on that record without signing in to Kianda. The rule stores the link in a field. Check which form and information the recipient will see before sharing it.

**Example — collect a supplier response**

Give a supplier access to **Supplier response** on a purchase request. A separate **Send email** rule can deliver the stored link.

## When to use

Use this rule when someone outside your workspace needs to submit information on a record. If they only need to read a document, see [Create a file anonymous link](/platform/rules/files/create-a-file-anonymous/).

**Each process instance can have only one active anonymous form link.** Creating another one for the same record replaces the previous link, even if its expiry time has not passed. Avoid putting the rule on process load. Reopening the record could invalidate a link you already sent.

![Supplier response is the form to open. Response link is the text box that stores its link. Send email uses the value in that box.](/images/form-link-handoff.svg)

## Before you get started

Use an isolated test process in **Administration > Designer** with administrator or **Design business process** access. Use fictional data and a test inbox you control.

1. Prepare **Supplier response** with only the information the supplier should see. Check the [process security settings](/security/process-level-security/) with the process owner.
2. On the internal request form, add a [Text box](/platform/controls/input/textbox/) named **Response link**. Keep it separate from the supplier’s email address.
3. Add a [Button](/platform/controls/actions/button/) named **Request response** on the internal form. You can also use a field, form submission or process load as a trigger. Use the button here so you control when a link is created.

## How to get started

1. Select **Request response** and choose **Add a rule > Communications > Anonymous form link**.
2. Enter **Create supplier link** in **Title**. Use [Edit conditions](/platform/rules/general/conditions/) if only some requests need an external response.
3. Under **Select a form**, choose **Supplier response**. This is the form the recipient should open.
4. Under **Link expire settings**, choose **Expire in time**. For a short test, set **Days** to `0`, **Hours** to `0` and **Minutes** to `10`.
5. Under **Field to store the generated anonymous link**, select **Response link** on the internal form.
6. In **Message to display after anonymous submission**, enter `Thank you. We received your response.`
7. Review **Hide form topbar** and **Force log out**, then select **OK**.

![Expire in time selected with zero days, zero hours and ten minutes.](/images/form-link-ten-minutes.jpg)

### Choose an expiry limit

The timer starts when the rule creates the link. If the email takes five minutes to arrive, only five minutes remain in this example.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/form-link-expiry-example.gif">
  <img src="/images/form-link-expiry-example-still.png" alt="A ten-minute link created at 10:00 has five minutes left at 10:05 and reaches its limit at 10:10." style="max-width:100%;height:auto">
</picture>

*Illustrated ten-minute test. Allow enough time for delivery and completion when choosing a live limit.* [Replay the GIF](/images/form-link-expiry-example.gif) · [View the still](/images/form-link-expiry-example-still.png)

- **Expire after a number of uses** reveals **Expire link after number of uses**. Enter the allowed count. Test the recipient’s full journey on a separate record before choosing a single use.
- **Never expires** sets no time or use limit. Another link for this record can still replace it.

![Expire after a number of uses selected with a limit of one.](/images/form-link-count.jpg)

### Check what happens after submission

**Hide form topbar** hides the form tiles. Check the actual content available to the recipient separately. **Force log out** controls whether the user is logged out after submission. Choose **Yes** to log out or **No** to leave the session signed in.

![The confirmation message, Hide form topbar checkbox and Force log out option in Designer.](/images/form-link-submission.jpg)

### Send the stored link

1. On the same button, add [Send email](/platform/rules/communications/send-email/) **after** **Create supplier link**. If the first rule has conditions, apply the same checks to the email so it cannot send an old value when link creation is skipped.
2. Select only your approved test inbox in **To**. Leave **CC** and **BCC** empty. Enter `Please confirm your quote` in **Subject**.
3. In **Body**, type `Please review the quote and submit your response here.` Start a new line. Select the **ellipsis (…)**, choose **Response link** under **Add field to expression**, then select **Add to expression** and **OK**. Check for the field token. Typing its name would send those words.
4. Select **OK**, check the [rule order](/platform/rules/general/multiple-rules/) and save the test design. Preview can send real email. Enable delivery only when you are ready.

### Test as the recipient

Run **Request response** once on a test record. Open the received link in a private window signed out of Kianda. Check which fields, files and actions you can access. Stop if you can see internal information. Otherwise submit a test response, check the confirmation message and verify the response on the original record.

| Symptom | Check |
| --- | --- |
| Email has no link | Check the selected storage field, the body token, both rules’ conditions and their order. |
| Link no longer works | Check the time or use limit and whether a second link was created. Use the latest valid message for that record. |
| Wrong form opens | Check **Select a form**. Changing the storage field only changes where Kianda writes the link. |

### User tip ![Target icon](/images/05.png)

After testing, you can make **Response link** invisible in field properties. Treat the link as private and keep it out of screenshots and shared logs.

### What’s next ![Idea icon](/images/18.png)

[Insert a field into an email](/platform/rules/communications/send-email/#expression-builder) or [compare Communication rules](/platform/rules/communications/).
