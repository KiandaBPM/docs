---
title: "Send email"
typora-root-url: ..\..\..\..\..\static
weight: 1
---

**Send email** sends a message when the event and conditions you configure occur. You can combine fixed wording with values from the current record and attach documents from File fields.

Decide who should receive the message and when the information will be ready. If another rule generates an attachment, make sure it runs before the email rule. Check the recipient fields separately from any addresses mentioned in the message body.

**Example — send a document to the reviewer**

Send a reviewer the details of a purchase and the completed review document. The reviewer owns **Purchase approval**. The supplier’s contact address belongs in the message body. Putting it in **To** would send the review to the supplier.

![The Purchase approval owner is the recipient. The supplier contact goes in the body and Review document supplies the attachment.](/images/email-recipient-and-content.svg)

## When to use the Send email rule

An Email field holds an address. To send a message, add **Send email** to the event that should trigger it.

| Trigger | What to check |
| :--- | :--- |
| A button click | A second click could send a second message. Use a separate button for a controlled test. |
| A form submission | Check whether [assigning the form](/platform/rules/workflow/assign-form/) already notifies the reviewer. Decide whether a resubmission needs another message. |
| A field change or process load | Editing a field or reopening a request can repeat the event. Use [conditions](/platform/rules/general/conditions/) to limit when the message is needed. |

**Check the order.** On a button with **Perform validation** enabled, a matching [Validate input](/platform/rules/form-actions/validate-input/) rule stops execution before ordinary rules, saving and closing. When validation passes, put the email after the actions that prepare its recipient, values and file. See [Multiple rules](/platform/rules/general/multiple-rules/).

## Before you get started

- Use an isolated test draft in **Administration > Designer** with administrator or **Design business process** access. Preview can run real actions. Keep the email rule off until you have checked all recipients and are ready for a delivery test.
- Choose an approved test inbox you can inspect. Leave **CC** and **BCC** empty for the test. Check the [sender settings](#email-connector) with the workspace administrator.
- For the purchase example, prepare the request fields and a [generated review copy](/platform/rules/files/generate-word-document/). If the file is optional, you can practise with a text-only message first.

## How to get started

1. Select the intended button on the form, then **Add a rule > Communications > Send email**. Check the rule dialog identifies the button. Selecting the process instead creates an on-load rule.
2. Enter **Purchase review email** in **Title**. Use **Edit conditions** to limit the rule to requests ready for review.
3. Select the **person** icon beside **To**. For a delivery test choose **Email address in a field** and enter the approved test address under **Type the address or select from a field**. Select **OK**. **To** is required.
4. Fill in **Subject** and **Body** using the [example below](#expression-builder). Add the [attachment](#attachments) if required. Check **From**, **Send via connector** and tracking.
5. Select **OK**. Under **Rules**, switch **Purchase review email** off before running the design. Save the draft, reload it and reopen the rule. Check the switch and saved settings, including any choices you tried in a picker.

### Selection mode

Use the person icon beside an address field to open **Select email users**. Choose the source of the address and check the selection that appears. Clear an unwanted entry with **×**.

| Selection mode | Choose this when |
| :--- | :--- |
| **Any user or partner** | You know the recipients. Choose from **Users**, **Groups** or **Partners**. Check who belongs to a group before using it. |
| **User(s) defined in a user field** | A user picker on the request holds the intended reviewer. Select it under **Select a user field**. |
| **Form owner(s)** | The message should go to whoever owns a particular form. Under **Form owner of selected form**, choose **Purchase approval**. |
| **Email address in a field** | Enter a specific address or select a field containing the intended email address. Check the value before the trigger runs. |

![Select email users with Form owner(s) and Purchase approval selected.](/images/email-approval-owner.jpg)

*This is the operational recipient setting. Keep the approved inbox selected for the first delivery test.*

A requester might select **Generate review copy** before **Purchase approval** has an [owner](/platform/designer/forms/owners/). Keep generation separate in that case. Trigger the notification once the owner is assigned and the file is ready. Check each approval route with test accounts.

### Expression builder

**Subject** is required. Position the cursor in **Subject** or **Body**, select its **ellipsis (…)**, then pick a field under **Add field to expression**. Choose **Add to expression**, check the token and select **OK**. Repeat with the names used in your process.

**Subject**

> `Review requested for [itemOrService] · [supplierCode]`

**Body**

> `[requestedBy] has requested [itemOrService] for EUR [estimatedCostEUR].`
>
> `Supplier code  [supplierCode]`\
> `Payment terms  [paymentTerms]`\
> `Supplier contact  [contactEmail]`
>
> `Please check the attached review copy against the purchase request before recording your decision in Kianda.`

![Subject and Body have separate ellipsis buttons. The message includes fields for the item, cost and supplier details.](/images/email-review-text.jpg)

*The body toolbar includes formatting, links, Picture, File and Code view. Use Picture for an inline image and File for an attachment.*

Use a [Richtext preview](/platform/rules/general/expression-builder/#test-the-text-without-sending-an-email) to check the six fields before delivery. To link to a saved request, use `ProcessLink("Review purchase")` in the body and check the intended reviewer can open it.

### Attachments

1. Open **Review document** on the test request and inspect the file. **Review template** holds the blank source.
2. In the rule’s **Body** toolbar, select **File** (**Attach a file to email**).
3. Under **File field**, choose **Purchase request > Review document**, then select **Insert attachment**.
4. Check the **Attachments** row. If you selected the template, use the bin beside that entry and insert the correct field.

![Attach file to email with Review document selected in File field and the Insert attachment button.](/images/email-review-attachment.jpg)

*The rule saves a field selection. Check the actual file on the request that triggers the message.*

### Email connector

Check with your administrator whether the subscription uses a [Global SMTP mail connector](/platform/connectors/email/#setting-up-a-global-smtp-mail-connector) under **Administration > Settings > General Settings > Platform preferences**. Look for **Use a custom email connector**. A global connector takes precedence over the sender settings in the rule.

- **Send via connector — Yes.** Select an existing **Email connector** and choose whether to **Save Sent Items** in that account. For a specific **From** address, use a connector authorised to send from it. Typing an address alone is insufficient.
- **Send via connector — No.** Check the workspace’s sender configuration and confirm the actual sender in the test inbox.

![With Send via connector set to Yes, Email connector and Save Sent Items appear.](/images/email-review-connector.jpg)

*No connector is selected in this example. Select a configured account before using this option.*

When **Enable tracking** is available, set it to **Yes** only if you need tracking. Select a prepared form field under **Field to store tracking event (Open, Click, Bounce, Spam)**. Check the inbox separately to confirm receipt.

![With Send via connector set to No and tracking set to Yes, the tracking field selector appears below the Review document attachment.](/images/email-tracking-events.jpg)

*The attachment row confirms which field is selected. The tracking field still needs a destination in this example.*

### Verify the message before rollout

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/email-check-example.gif">
  <img src="/images/email-check-example-still.png" alt="Check the Purchase approval owner in To, supplier details in the body and Review document in Attachments." style="max-width:100%;height:auto">
</picture>

*Captured rule settings for the owner-based example. These checks cover configuration only.* [Replay the GIF](/images/email-check-example.gif) · [View the still](/images/email-check-example-still.png)

For a delivery test, confirm that **To** still contains only the approved inbox, then enable the rule in the isolated copy. Trigger it once. Look for one message with the expected sender, **Review requested for Conference microphones · SUP-002** as the subject, EUR 250.00 and 14-day terms in the body, and a completed attachment you can open.

| If you find | Check before trying again |
| :--- | :--- |
| **To field cannot be empty** | Use the person icon and confirm a selection. Check the user field or assigned owner when using a dynamic recipient. |
| No message | Check the switch, event, validation, conditions and [Rule diagnostics](/troubleshooting/rule-diagnostics/). Check the sender account and spam folder before retrying. |
| Missing or incorrect file | Inspect the file on the triggering record, the attachment field and the order of generation and sending. |
| Duplicate messages | Check repeat clicks, resubmissions, on-load rules and automatic assignment notifications. |

Disable the test action when finished. Before publishing, replace the test address with the intended recipient selection and review **To**, **CC**, **BCC** and any conditions again.

### What’s next ![Idea icon](/images/18.png)

[Configure an Email connector](/platform/connectors/email/) or [review a saved request’s history](/troubleshooting/version-history-and-auditing/).
