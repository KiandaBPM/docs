---
title: "Email connector"
weight: 6
typora-root-url: ..\..\..\..\static
---

An **Email connector** gives Kianda a connection to a mail service. The connector determines which account and connection settings are available. A **Send email** rule determines when to send a message, who receives it and what it says.

Use **SMTP** for sending mail. Configure **IMAP** only when the connection also needs to read a mailbox.

**Example — send from a shared address**

To send a purchase approval from a shared address, check for an approved [global SMTP connector](#setting-up-a-global-smtp-mail-connector) first. If you need a separate connection for sending alone, choose **SMTP only**.

## How to get started

You need the **Administrator** or **Manage data sources** role to manage data sources. Check your rights to edit an existing connection before changing it. Agree the sending account, permitted sender address and a test inbox with your mail administrator.

1. Open **Administration > Data sources**. Check for an existing connector approved for this use.
2. To create one, select **Add new data source > Email**. On **Email connection details**, enter a **Display name** that tells designers what it does, for example **Purchase review mail**.
3. Choose **Email provider** and **Connection mode**. Follow the [Office 365](#connect-office-365) or [Other](#connect-another-provider) steps below.

| What the process needs | Connection mode |
| :--- | :--- |
| Read incoming messages | **IMAP only** |
| Send messages, such as a review request | **SMTP only** |
| Read and send messages | **IMAP & SMTP (Read & Send Emails)** |

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/mail-mode-example.gif">
  <img src="/images/mail-mode-example-still.png" alt="The Connection mode selector shows IMAP only for reading, SMTP only for sending, and IMAP and SMTP for both." style="max-width:100%;height:auto">
</picture>

*Three alternative settings. Choose the one that matches the work this connector needs to do.* [Replay the GIF](/images/mail-mode-example.gif) · [View the still](/images/mail-mode-example-still.png)

### Connect Office 365

1. Set **Email provider** to **Office 365** and confirm the mode. Enter the authorised sign-in address in **Office 365 username**.
2. For a mode that reads mail, enter **Mailbox email** if the mailbox differs from the sign-in address. Leave it empty to use the same mailbox. Check that the account has access.
3. For a mode that sends mail, check **SMTP default "from" email**. Use an address the account is authorised to send from.
4. Select **Authorize** and complete the sign-in with the approved account. Check the connection status, then [test and save](#test-and-save-the-connection).

![The Office 365 provider with both protocols selected shows Office 365 username, Mailbox email, SMTP default from email and Authorize.](/images/mail-office-account.jpg)

*Both sets of fields appear here because the example uses IMAP & SMTP. For an outgoing review email, select SMTP only.*

If an older setup asks you to enter a mailbox password for Exchange Online IMAP, use the **Office 365** authorisation path. Microsoft has [retired basic authentication for Exchange Online IMAP](https://learn.microsoft.com/en-us/exchange/clients-and-mobile-in-exchange-online/deprecation-of-basic-authentication-exchange-online). If sign-in or consent is blocked, ask your mail administrator to check the account and organisation policy.

### Connect another provider

Select **Other**. Get the server names, ports, encryption requirements and supported sign-in method from the provider. Complete the sections shown for your mode. Use your provider's values for each server, even if the form shows a different example.

![Other with both modes enabled shows separate IMAP and SMTP server, port, Use SSL and account fields, plus SMTP Test Email Address.](/images/mail-other-settings.jpg)

### IMAP settings

For incoming mail, enter **IMAP server** and **IMAP server port**. Set **Use SSL** as specified for that server. Enter the receiving account's **Username / email** and **Password** in **IMAP Settings**. Check with the provider that this mailbox can use IMAP and the sign-in method shown.

### SMTP details

For outgoing mail, enter **SMTP server** and **SMTP server port**. Check **Use SSL** for the outgoing server separately. Fill in **SMTP Username** and **Password** under **SMTP Settings**. Put an approved test inbox you can inspect in **SMTP Test Email Address**. This is the recipient for testing.

If your organisation uses [Kianda Cloud Connect](/platform/connectors/kianda-cloud-connect/), confirm the connection requirements with its administrator before changing **Use Kianda Cloud Connect?**.

### Test and save the connection

![The connector actions are Test connection, Save, Security and Close.](/images/mail-test-actions.jpg)

1. Treat **Test connection** as a possible live send. Check the account and any test address, then select **Test connection**. If it fails, check the selected mode and the account settings for that mode before retrying.
2. After a successful test, select **Save**.
3. Open **Security**. Set **Connection administrators** for people who can edit the connection and **Connection users** for those who need to query it. Leaving **Connection users** empty allows any user to query the data source. Review [data source security](/platform/connectors/#setting-security-for-data-sources) before sharing access.
4. Save the security settings and select **Close**.

### Verify one review email

In an isolated test process, open the [Send email rule](/platform/rules/communications/send-email/#email-connector). Set **Send via connector** to **Yes**, select **Purchase review mail** in **Email connector** and choose whether to **Save Sent Items**. Set **To** to the approved test inbox only. Leave **CC**, **BCC** and attachments empty for the first check.

When authorised to send, trigger the rule once. Confirm that one message arrives with the expected sender and subject. A successful connection test alone cannot tell you which sender the recipient saw.

| Symptom | What to check |
| :--- | :--- |
| No outgoing settings | Check **Connection mode**. IMAP only is for reading. |
| Reading works but sending fails | Check the SMTP settings or Office 365 authorisation and the account's permission to use the sender address. |
| Connection test passes but the inbox is empty | Check the rule's recipients, switch and conditions, then [Rule diagnostics](/troubleshooting/rule-diagnostics/) and the test inbox's junk folder. Check before sending again. |
| An unexpected sender appears | Check the global preference below, the selected connector and the account's authorised sender. |

## Setting up a Global SMTP mail connector

A global connector takes precedence over individual sender settings. Changing it affects platform email beyond this one process. You need **Administrator** access and a tested connector that can send mail.

![With the custom connector preference off, check Send via connector in the rule. With it on, check the platform SMTP connector first.](/images/mail-connector-scope.svg)

1. Open **Administration > Settings > General Settings > Platform preferences**. Locate **Use a custom email connector**. If you are investigating a sender, inspect the current setting before making changes.
2. For an approved platform-wide change, record the current selection, choose **Yes** and select the intended SMTP connector. Review any option to save messages to **Sent Items**.
3. Select **Save changes**. Verify the sender in an approved test inbox for the process and for a separate platform email affected by the change.

![Use a custom email connector is set to No. The help text says Send platform email through your SMTP connector.](/images/mail-global-preference.jpg)

*This example shows the global preference off. Leave it unchanged when you only need to configure one rule.*
