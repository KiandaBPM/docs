---
title: "Communication rules"
weight: 2
typora-root-url: ..\..\..\..\..\static
---

## Introduction

**Communication rules** let a process contact someone or give them a way to respond. Choose the channel according to the audience. A User alert appears in Kianda, Send email delivers a message, and Meeting request sends an invitation with a time and place.

If someone outside the workspace needs to enter information, an Anonymous form link can provide access to a particular form. Decide separately how to deliver the link.

**Example — coordinate a quotation**

A buyer needs a supplier to confirm a quote, then an internal reviewer to check it. Which rule should run? Start with what each person needs to receive.

![Use Send email for an inbox message, Meeting request for an invitation, User alert for a Kianda notification and Anonymous form link for access to a form without signing in.](/images/communication-outcomes.svg)

## Choose a rule

| What you want to do | Rule and first check |
| --- | --- |
| Email the quote to a reviewer | [Send email](/platform/rules/communications/send-email/). Check **To** and open the attachment on the record before sending. |
| Reserve time to discuss the quote | [Meeting request](/platform/rules/communications/meeting-request/). Prepare two date and time fields and a location. |
| Let the supplier respond without a Kianda account | [Anonymous form link](/platform/rules/communications/anonymous-form-link/). Store the generated link in a field. To email it, add **Send email** afterwards. |
| Remind the reviewer in Kianda | [User alert](/platform/rules/communications/user-alert/). Check the recipient and which record opens from the notification bell. |

A link to a file serves a different purpose. To share just the quote, see [Create a file anonymous link](/platform/rules/files/create-a-file-anonymous/).

## Getting started with Communication rules

1. Open a test copy of the process in **Administration > Designer**. You need administrator or **Design business process** access.
2. Select the item that should trigger the rule. For a first test, use a separate [Button](/platform/controls/actions/button/). A process rule runs on load, so reopening a request could repeat the action.
3. Choose **Add a rule > Communications** and select the rule from the table. Give it a title that identifies the recipient and purpose, such as **Invite reviewer**.
4. Use [Edit conditions](/platform/rules/general/conditions/) to limit when the action runs. Complete the settings in the linked guide and select **OK**. Review the order under **Rules** before testing.

![Designer shows Send email, Meeting request, Anonymous form link and User alert under Communications.](/images/communications-choices.jpg)

### Example — ask a supplier to respond

Create the link for **Supplier response** first. Store it in **Response link**, then insert that field into the email body. Putting the email first could send a blank or outdated link.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/communications-route-example.gif">
  <img src="/images/communications-route-example-still.png" alt="Create an anonymous form link, store it in Response link and insert that field in Send email." style="max-width:100%;height:auto">
</picture>

*Illustrated rule order for a supplier email.* [Replay the GIF](/images/communications-route-example.gif) · [View the still](/images/communications-route-example-still.png)

### Check before sending

Use fictional details and an approved test account. Preview can run real actions. Keep delivery rules disabled until you have checked all recipients, including recipients supplied by fields and form owners.

- **Nothing arrives.** On a button with **Perform validation** enabled, a matching [Validate input](/platform/rules/form-actions/validate-input/) rule stops execution before ordinary rules, saving and closing. Correct the input, then check the rule switch and conditions.
- **Two notifications arrive.** Check whether [Assign form](/platform/rules/workflow/assign-form/) already notifies the reviewer. Look for another rule on the button, form or process that sends the same message.
- **The wrong person receives the message.** Disable the rule and check the values on the triggering record. The supplier’s contact address and the internal reviewer can both appear on the same form.

### What's next  ![Idea icon](/images/18.png)

[Check the order of multiple rules](/platform/rules/general/multiple-rules/) or [configure an email connector](/platform/connectors/email/).
