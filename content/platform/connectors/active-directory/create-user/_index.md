---
title: "Create a user in Active Directory"
linkTitle: "3. Create a user"
weight: 3
typora-root-url: ..\..\..\..\..\static
description: "Use Create item with CreateUser after an approved request. Map five required parameters, check for an existing account and verify the result before retrying."
---

**CreateUser** creates an account in Active Directory. A common use is an approved new starter request. HR supplies the person’s details, a manager approves the request and an authorised operator provisions the account.

For this example, the quality team has approved a training account for **Sam Lee**. You will map five inputs and confirm that exactly one account exists for the proposed logon. Creating a Kianda workspace user is a [separate administration task](/platform/users-groups/#create-a-new-user).

## Before you get started

- Use a [training connection](/platform/connectors/active-directory/#user-account-for-the-connection) with permission to create users in an agreed test location. Confirm that location and the initial account state with the directory owner. **Preview can make real changes.**
- Use [FindUsers](/platform/connectors/active-directory/find-users/) to check the proposed logon in the intended domain. A match needs investigation. If the read fails or the scope is uncertain, stop. A search confined to one OU can miss another account elsewhere in the domain.
- Agree how IT will supply the initial password. **Password** on a [Text box](/platform/controls/input/textbox/#choose-the-other-text-settings) masks the display only. Keep the password out of saved requests, drafts, notifications, logs and rule text. Check automatic saving and any other rules on the button before testing. If your process cannot handle it securely, keep provisioning with IT and record only the outcome in Kianda.

## How to get started

### Choose the approved action

1. In [Designer](/platform/designer/), place a separate **Create directory account** button on the authorised provisioning step. Keep the initial request and approval steps free of account creation rules.
2. Choose **Add a rule > Data > Create item**, then **Select data source**. Select the restricted connection and expand **CreateUser**. Kianda recognises the remote function and exposes its parameters.
3. Under **Edit conditions**, require an approved request, a completed availability check for the current logon and no previous successful creation. Restrict the process and [connection users](/platform/connectors/connection-security/) as well.

![CreateUser expanded with a properties branch, five required inputs and a results branch.](/images/ad-create-user.jpg)

*Expand properties for additional attributes. Supply only those required for the approved account.*

### Map the five required inputs

In **Input mapping**, select a form field on the left and the procedure parameter on the right. Use **Add mapping** for each pair.

| Source in the provisioning step | CreateUser input | Training example |
| --- | --- | --- |
| Username | `username` | `slee.training` |
| First name | `givenName` | `Sam` |
| Last name | `surname` | `Lee` |
| Email | `email` | `sam.lee@example.invalid` |
| Initial password | `userPassword` | Supplied through the approved provisioning step |

[![Create item targeting Active Directory and CreateUser. The five input mappings end with Password mapped to userPassword. The success and error panels follow.](/images/ad-create-user-rule.jpg)](/images/ad-create-user-rule.jpg)

*The last row shows a field reference. Never use the connection account’s password for a new user.*

### Record the outcome

1. In [On success mapping](/platform/rules/general/mappings/#on-success-mapping), capture the returned account identifier if available. Set a status such as **Creation reported** to prevent another click. Under **On error mapping**, flag the request for review. Avoid including private inputs in the message.
2. Save the design. In an isolated test, confirm that a pending request and a known duplicate cannot call the function. Then run one approved creation for a logon the directory owner has reserved for testing.

## Active Directory functions

### Verify before another attempt

Use **FindUsers** against the approved directory to read the logon back. Compare the account name, email and location with the request. Have the directory owner confirm the account state. Record only the identifiers and outcome needed for the request.

| What happened | What to do |
| --- | --- |
| One new account matches | Mark the request verified. Check any group requirement separately. |
| The function reports a duplicate | Check the existing identity with the directory owner. Keep its attributes unchanged. |
| A timeout occurs or the result is unclear | Pause retries. Reconcile the request with the directory owner before attempting another create. |
| The account exists but another action failed | Resume at the failed step after checking its outcome. Skip account creation. |

[Check the new account’s group membership](/platform/connectors/active-directory/is-member-of/) or [change an attribute later](/platform/connectors/active-directory/update-user/).
