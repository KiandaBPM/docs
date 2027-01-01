---
title: "Portal accounts and subaccounts"
linkTitle: "Portal users"
weight: 5
typora-root-url: ..\..\..\..\static
---

## Introduction

A **portal account** represents one external organisation. Each person signs in with an individual **subaccount** under that portal. A subcontractor portal supports **up to three subaccounts** in total. The portal account itself represents the organisation and does not take one of those three places.

Kianda uses an account identity, also called a *principal*, to refer to a workspace user, a group or a partner organisation. If a rule returns a **partner account**, that is the portal account for the organisation. The first contact, sometimes labelled **Primary User**, is a person with a subaccount.

## Which details belong where?

| Where | Example |
| --- | --- |
| Portal account | Kianda has the code `KIA-001`. All its subaccounts inherit this identifier. |
| Subaccount | Alex has a personal display name, email and sign-in. Kianda can check which records Alex created, modified or was assigned. |
| Record | Each of Kianda's worker profiles and certificates carries `KIA-001`. The process can compare this value with the portal's code. |

If two people upload certificates, the organisation code can match both records while the creator differs. See [Choose a visibility mode](/platform/portals/shared-process/#choose-a-visibility-mode) to decide whether both people should see both uploads.

## When to use

Add a subaccount when another person at the same organisation needs access. For a different organisation with separate records and access requirements, first decide whether to [create a separate portal](/platform/portals/b2b-portals/). Use [Users and Groups](/platform/users-groups/) for staff working in the main workspace.

## Before adding an account

- Confirm the person's organisation, approved responsibilities and email address. Give each person their own sign-in. Never share credentials.
- Check the home page and [process access settings](/platform/portals/shared-process/). Decide whether the user should see all matching records for the organisation or a narrower set based on their involvement.
- Check **Manage Users** in the running portal for the remaining user licences. **Preview** can show zero even when places are available. For example, two existing subaccounts leave one place in a three-user portal.

## How to get started

This procedure is for an administrator with portal management access.

1. Open **Administration > Portals**. Search for the organisation, select its title and open **Users**.
2. Check **Display name** and **Email** for an existing account. If the person is already listed, check that they have the right portal address before creating another account.
3. Select **Add user**. In **Create portal user**, enter **First name** and **Last name**. Check the suggested **Display name**.
4. Enter the person's **Email**. Set **Password** using the displayed **Password rules** and your organisation's account setup procedure. Keep credentials out of screenshots and shared notes.
5. Check the portal and recipient once more. Select **Create user** when authorised. Reopen **Users** and verify the account details.

## Worked example — check a second contact

Kianda has a new certificate coordinator. Sam already has access.

1. Open the **Kianda** portal and check **Users** for the coordinator's email address.
2. If the account is absent, choose **Add user** and enter **Alex** and **Example** in the name fields.
3. Check that the suggested display name is **Alex Example**. For a practice run, select **Close** here without entering credentials.

![First name Alex and last name Example populate the display name Alex Example.](/images/portals-name.jpg)

*Names help you identify the contact. Verify the email address independently.*

**Expected result.** Closing the practice form leaves the user list unchanged. After creating an authorised subaccount, sign in separately as the new user. Check an allowed certificate and one that belongs only to another organisation. If Alex and Sam have different assignments, check a colleague's certificate too.

To check users from inside the portal, open **Manage Users** if it is available to your account. Review the names, email addresses and active status. Check the remaining places before using **Create**.

<a id="accepting-a-partner-invite-without-a-subscription"></a>
<a id="accepting-a-partner-invite-with-a-subscription"></a>

## Resolve sign-in and licence questions

| Symptom | What to check |
| --- | --- |
| Someone is following an old partner invitation | Confirm which portal and account the administrator set up. Use **Copy URL** on the correct portal row and follow the sign-in instructions for the assigned subaccount. |
| **Manage Users** shows zero licences in **Preview** | Check the remaining user licences in the live portal. Preview can show zero even when capacity is available. The workspace's **Remaining licenses** counter tracks portals. |
| The user signs in but cannot find the work | Check [the home page](/platform/portals/sharing-pages/), the process and its record conditions. Review assignment if the visibility mode depends on it. |
| A user can see another organisation's information | Stop the rollout and have the administrator review [Secure Data Access](/platform/portals/data-access/). Record the affected page and test case without copying private data. |

### What's next  ![Idea icon](/images/18.png)

[Set identifiers on the portal account](/platform/portals/automate-onboarding/#update-the-portal-account) · [Portal properties and attributes](/platform/portals/portal-attributes/) · [Portals overview](/platform/portals/)
