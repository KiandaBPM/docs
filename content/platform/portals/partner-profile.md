---
title: "Partner profile"
linkTitle: "Partner Profile"
weight: 2
typora-root-url: ..\..\..\..\static
---

## Introduction

A **portal user** is a person with an account for a particular organisation's portal. A **portal** can serve several people at that organisation. Its pages and process access determine what work is available to them.

The **Partner profile** name in earlier documentation referred to the person accessing shared work. In the current interface, manage these accounts in **Administration > Portals > Users** after selecting the portal.

## When to use

Add an account when a new contact needs access to an existing portal. For a different organisation with separate records and access requirements, first decide whether to [create a separate portal](/platform/portals/b2b-portals/). Use [Users and Groups](/platform/users-groups/) for staff working in the main workspace.

## Before adding an account

- Confirm the person's organisation, approved responsibilities and email address. Use individual accounts so that assignment and activity can be associated with the right person.
- Check the home page and [process access settings](/platform/portals/shared-process/). Decide whether the user should see all matching records for the organisation or a narrower set based on their involvement.
- Check available user licences in the live portal. A subcontractor portal supports up to three subaccounts. Confirm capacity for the proposed user before creating another account.

## How to get started

This procedure is for an administrator with portal management access.

1. Open **Administration > Portals**. Search for the organisation, select its title and open **Users**.
2. Check **Display name** and **Email** for an existing account. If the person is already listed, check that they have the right portal address before creating another account.
3. Select **Add user**. In **Create portal user**, enter **First name** and **Last name**. Check the suggested **Display name**.
4. Enter the person's **Email**. Set **Password** using the displayed **Password rules** and your organisation's account setup procedure. Keep credentials out of screenshots and shared notes.
5. Check the portal and recipient once more. Select **Create user** when authorised. Reopen **Users** and verify the account details.

## Worked example — check a second contact

Alder Engineering has a new certificate coordinator. Another employee already has access.

1. Open **Alder Engineering** and check **Users** for the coordinator's email address.
2. If the account is absent, choose **Add user** and enter **Alex** and **Example** in the name fields.
3. Check that the suggested display name is **Alex Example**. For a practice run, select **Close** here without entering credentials.

![First name Alex and last name Example populate the display name Alex Example.](/images/portals-name.jpg)

*Names help you identify the contact. Verify the email address independently.*

**Expected result.** Closing the practice form leaves the user list unchanged. For an authorised new account, verify access using that user's own session. Check an allowed certificate and one that belongs only to another organisation.

<a id="accepting-a-partner-invite-without-a-subscription"></a>
<a id="accepting-a-partner-invite-with-a-subscription"></a>

## Resolve sign-in and licence questions

| Symptom | What to check |
| --- | --- |
| Someone is following an old partner invitation | Confirm which portal and account the administrator set up. Use **Copy URL** on the correct portal row to check the address before starting a separate subscription. |
| **Manage Users** shows zero licences in **Preview** | Check the remaining user licences in the live portal. Preview can show zero even when capacity is available. The workspace's **Remaining licenses** counter tracks portals. |
| The user signs in but cannot find the work | Check [the home page](/platform/portals/sharing-pages/), the process and its record conditions. Review assignment if the visibility mode depends on it. |
| A user can see another organisation's information | Stop the rollout and have the administrator review [Secure Data Access](/platform/portals/data-access/). Record the affected page and test case without copying private data. |

### What's next  ![Idea icon](/images/18.png)

[Portal properties and attributes](/platform/portals/portal-attributes/) · [Portals overview](/platform/portals/)
