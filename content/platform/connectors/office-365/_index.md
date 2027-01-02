---
title: "Office 365"
weight: 3
typora-root-url: ..\..\..\..\static
description: "Set up Office 365 for Microsoft 365 single sign-on, check automatic user provisioning and review directory permissions."
---

Use the **Office 365** connection to let people sign in to Kianda with their Microsoft work account and to provision workspace users automatically.

- **Single sign-on (SSO)** lets Microsoft verify who is signing in. Prepare the **Office 365** connection in **Data sources**, then select it under **Microsoft 365** in **Sign-in options**.
- **Automatic user provisioning** brings people from your Microsoft directory into Kianda. Kianda maintains the link between each workspace account and its corresponding Office 365 account using internal user IDs.

A **ready** connection is the first checkpoint. [Test Microsoft 365 sign-in](/platform/connectors/office-365/sign-in-pilot/) with an ordinary workspace user before considering automatic redirection.

## When to use

| I want to… | Where to start |
| --- | --- |
| Let people sign in with their Microsoft work account | Enable OpenID Connect on this connection and configure the workspace [sign-in provider](/security/sso/#microsoft-365). |
| Find a user or group, update membership or assign a Microsoft licence | Review the [directory operations](#office-365-parameters) and agree which ones the process may run. |
| Provision workspace users automatically | [Check a scheduled import](#check-automatic-user-provisioning) using the connection. For a file import, see [Importing and exporting users](/platform/users-groups/#importing-and-exporting-users). |
| Send a message from a Microsoft mailbox | Use the [Email connector for Office 365](/platform/connectors/email/#connect-office-365). |

## How to get started

You need the Kianda **Administrator** or **Manage datasources** role to set up a data source. Arrange for a workspace administrator to manage sign-in and a Microsoft administrator authorised to review the requested permissions for the correct organisation (tenant).

**Review profile access first.** On a new connection, **Read all users' full profiles** is selected and cannot be cleared. Even if you only want SSO, discuss this access with the Microsoft administrator before authorising. If it exceeds your approved scope, stop and review the [sign-in options](/security/sso/).

1. Open **Administration > Data sources**. Look for an existing **Office 365** connection. Select its name to inspect it. Check the tenant with its owner and identify any processes, scheduled tasks or sign-in settings that depend on it before making a change.

   ![An Office 365 entry in the data sources list. Select the name to reopen it.](/images/office365-entry.jpg)

2. If a new connection is required, select **Add new**. In **Register a new datasource**, choose **Office 365**.

   ![Office 365 tile in the connector picker.](/images/office365-tile.jpg)

3. In **Office 365 data connector**, give **Display name** a distinctive name. Include the organisation and purpose so the workspace administrator can recognise it later.

   [![New connection with full profile access selected and both write access and OpenID Connect clear.](/images/office365-defaults.jpg)](/images/office365-defaults.jpg)

4. For SSO, select **Enable Azure OpenID Connect Single-Sign-On**. This enables the connection to be used for authentication. Leave **Read and write users & groups** clear. Enable it only for separately approved directory changes such as adding people to groups.

> **Closed the screen before saving?** Choosing the tile creates an incomplete entry immediately. After a reload, the entry can be listed under its default name, **Office 365**, with unsaved choices lost. Check the list and reopen the entry before adding another one.

### Check who can use the connection

Open **Security**. Microsoft consent determines the access granted to the application. These Kianda settings control who can edit or query the connection.

[![Security settings showing empty Connection administrators and Connection users lists.](/images/office365-security.jpg)](/images/office365-security.jpg)

- **Connection administrators** — a blank list lets any Kianda administrator edit the connection.
- **Connection users** — a blank list allows any user through this query check. Review who needs directory data, including processes that already use this connection.
- **Enable B2B** — this was selected on the new connection in this example. It allows external B2B users to query the connection. Leave it off for an internal connection.

Confirm approved settings with **OK**. Review [connection security](/platform/connectors/connection-security/#choose-who-can-use-the-connection) before sharing the connection. Manage access to the workspace separately in **Sign-in options**.

### Authorize the connection

![Authorize beside Status incomplete, with Test connection, Save, Security and Close below.](/images/office365-status.jpg)

1. Select **Authorize**. In the Microsoft window, check the organisation and account. Follow your organisation's sign-in and multifactor authentication requirements. If asked whether to stay signed in, follow its policy for this device.
2. Have the Microsoft administrator check the application, publisher, requested permissions and who will be affected. If approval is required or anything differs from the agreed scope, stop and follow the organisation's [Microsoft Entra consent process](https://learn.microsoft.com/en-us/entra/identity/enterprise-apps/grant-admin-consent).
3. Return to Kianda and check **Status**. Run **Test connection**. Look for **ready** and **Connection test succeeded**. If the status remains **incomplete**, resolve the authorisation problem before changing workspace sign-in.
4. Select **Save**, wait for confirmation, then **Close**. Reopen the entry by name and check the saved options, security and status.

### When to reauthorise

Kianda runs a scheduled task that uses the refresh token to renew the connection's authorisation automatically. You do not need to reauthorise the connection manually every six months.

If the connection stops working, check **Status** and run **Test connection**. Ask the administrator to check the scheduled refresh and whether Microsoft access has been revoked. Microsoft explains how [refresh tokens can expire or be revoked](https://learn.microsoft.com/en-us/entra/identity-platform/refresh-tokens).

If a fresh authorisation is required, review the tenant and permissions again. With approval, select **Re-Authorize** on the existing connection, complete the Microsoft prompts, test and save. Repeat the sign-in pilot if the workspace relies on this connection.

## Worked example — prepare a connection for buyers

Northwind wants buyers to sign in to a training workspace. The purchasing process has no reason to change a Microsoft group or assign a licence.

1. With approval for the profile access, name the connection **Northwind Training SSO**. Select the OpenID Connect option and leave directory writes off.

   [![Northwind Training SSO with OpenID Connect selected, write access clear and status still incomplete.](/images/office365-training.jpg)](/images/office365-training.jpg)

2. Review **Security**, authorise the connection in the training tenant, test and save it.
3. Give the workspace administrator the saved name and agreed tenant. Ask them to verify both before selecting the connection in the [buyer sign-in pilot](/platform/connectors/office-365/sign-in-pilot/).

**Expected result.** The saved connection is ready, OpenID Connect is selected and directory writes remain off. The picture shows the step before authorisation.

## Check automatic user provisioning

For example, a new buyer joins the purchasing team. Your organisation already runs a scheduled import from Office 365. Before creating the buyer manually, check whether provisioning has already supplied the account.

1. Ask the administrator responsible for the import to confirm the source tenant, the users included and when the task last ran. Check that the training buyer is in scope.
2. After the approved import runs, open **Administration > Users & Groups > Users**. Find the buyer and [open the user details](/platform/users-groups/#view-and-edit-existing-user-details). Check **User ID**, **Active**, the licence, role and groups.
3. Confirm that there is one intended Kianda account. If it is missing, duplicated or linked to the wrong person, review the provisioning result and the link to the Microsoft account with the administrator. A matching name or email alone cannot confirm the internal link.
4. Test sign-in with that user. Check the buyer can open the permitted register and cannot read another team's private request.

**Expected result.** The buyer signs in to the intended workspace account and has the agreed access. If the account exists but the register is missing, check the page audience and group membership before rerunning an import.

## Office 365 parameters

When a rule or condition uses Office 365 as its data source, choose the operation that fits the request. You can skip these operations for an SSO setup.

| Purpose | Operation names |
| --- | --- |
| List or look up people | **User List**, **Find Users** |
| List or look up groups | **Group List**, **Find Groups** |
| Check available Microsoft licence plans | **Licence Plan List** |
| Create a group or change its membership | **Create Group**, **Add User to Group**, **Remove User From Group** |
| Change a user's Microsoft licence | **Assign Licence to User**, **Remove Licence from User** |

For a process that changes a directory, verify the intended person, group or plan with a read first. Stop if the result is missing or ambiguous. Test with designated training accounts and confirm the result in Microsoft. Manage [Kianda licences](/platform/users-groups/#licenses) separately.

### What's next  ![Idea icon](/images/18.png)

[Test Microsoft 365 sign-in](/platform/connectors/office-365/sign-in-pilot/) · [Compare sign-in providers](/security/sso/) · [Design a process](/platform/designer/)
