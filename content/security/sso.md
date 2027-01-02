---
title: "Single Sign On (SSO)"
weight: 4
typora-root-url: ..\..\..\static
description: "Review Microsoft 365 and SAML 2.0 sign-in options, plan a pilot and tell an authentication problem from missing access to a page or record."
---

**Single sign-on (SSO)** lets people use their organisation's identity provider to sign in to Kianda. The provider verifies their identity. Kianda then uses the workspace account, roles and permissions to determine what they can do.

If someone already reaches their workspace but cannot find a dashboard or open a purchase, start with [access to the page and record](/security/process-level-security/). A change to sign-in can affect everyone.

## How to get started

As a workspace administrator, open the **Administration** cog > **Settings** > **Single Sign-On**. The **Sign-in options** page contains the provider and redirect settings. To inspect the current configuration, leave the switches as they are and select **Back**.

[![Single Sign-On card in Settings for enterprise authentication and SSO providers.](/images/access-sso.jpg)](/images/access-sso.jpg)

Before changing sign-in, work with the identity administrator. Agree which accounts should sign in, what should happen for external users and how an administrator will recover access if the provider is unavailable. Use an approved test environment and a pilot account. Keep a working administrator session open while testing in a separate session.

## Choose a sign-in provider

For an approved setup, review **Enable single sign-on** and **Sign-in provider**. Prepare the required connection or identity provider details before enabling the service.

### Microsoft 365

Prepare the [Office 365 connection](/platform/connectors/office-365/) in **Administration > Data sources**. Check the tenant, saved name, OpenID Connect option and connection test with the connection administrator.

In **Sign-in options**, choose **Microsoft 365** under **Sign-in provider**. Select the matching **Microsoft 365 connector**. If it is absent, check the saved connection in this workspace before proceeding. Follow the [Microsoft 365 sign-in pilot](/platform/connectors/office-365/sign-in-pilot/) to test the account, page and record access before enabling automatic redirection.

Kianda maintains the link between Kianda users and Office 365 users using internal user IDs. If your organisation uses [automatic user provisioning](/platform/connectors/office-365/#check-automatic-user-provisioning), check which account was provisioned before investigating sign-in.

### SAML 2.0

**Security Assertion Markup Language (SAML)** lets an identity provider send a signed statement about the user to a service provider, in this case Kianda.

- Get the service provider details for this workspace from its approved configuration or [Support](/platform/general/support/). Use them when configuring the application at the identity provider.
- For **SAML 2.0 Target URL**, use the identity provider's sign-in destination for this application.
- Where **SAML 2.0 Token Signing Certificate** is requested, use **Browse** to supply the identity provider's public signing certificate in the requested format, such as `.cer`. Confirm its validity and who will coordinate renewal. Keep private keys with the identity provider.
- Agree the account identifiers below with the identity administrator.

## SAML assertion attributes

Kianda checks **NameID** first and **UPN** second. Make sure both refer to the intended user. A person's sign-in name and primary email address can differ.

| Attribute | What to check |
| --- | --- |
| **NameID** | Required. Use the `emailAddress` format and check the value against the intended Kianda account. |
| **UPN** | Recommended. The user principal name is the second identifier checked. |
| **emailaddress** | Recommended. Check the email value sent for the account. |

Compare the mapping privately with the identity administrator. Keep assertions, tokens, credentials and personal information out of public issues and screenshots.

## Decide how users reach sign-in

**Automatically redirect to SSO** sends people to the configured provider when they reach sign-in. Test the provider before enabling automatic redirection. Consider contractors or other people who have a Kianda account but cannot authenticate with that provider.

If approved local sign-in is required for a defined set of users, review the **SSO bypass group** with the identity administrator. Prepare the [group](/platform/users-groups/#creating-new-groups) in advance and check every member. This exception lets members use their Kianda username and password. Review membership whenever responsibilities change.

**Leave “Remember me” unchecked by default** controls the initial state of the checkbox. Review session duration and authentication requirements separately with the identity team.

Select **Save changes** only for an approved configuration with a recovery plan. Use **Back** to leave without saving. If you tried a selection, reload the page before checking the saved settings. Reopening the screen can still show the unsaved choice.

## Worked example — a buyer can sign in but has no register

A pilot buyer uses the company sign-in screen and reaches Kianda. The purchase register is missing. Trace the result without changing the provider.

1. In a separate session, check the signed-in account and workspace. Compare with the intended pilot account.
2. Open the authorised test dashboard by its address. If it opens, check **Hide from navigation?**. If it does not, check the page's **Visible to** list and group membership.
3. If the dashboard opens but the buyer cannot find one purchase, compare the widget filters with access to that test record.

**Expected result.** The expected buyer reaches the correct workspace and can see the permitted register and records. An account outside the audience should remain excluded.

<details><summary>What changes if the buyer never reaches Kianda?</summary>
<p>Check whether the provider accepted the account and assigned it to the application. For SAML, check the destination, signing certificate and account identifiers. Then check the matching Kianda account and active licence. Page settings only become relevant once the correct user has signed in.</p>
</details>

## If sign-in fails

Record where the attempt stopped, the time and time zone, the provider and a sanitised error message. Compare one failing account with the scope of the problem. If several people are affected, follow the agreed recovery plan with the identity administrator and [contact Support](/platform/general/support/#to-create-a-new-ticket). Avoid changing workspace-wide sign-in settings to troubleshoot a single user.

[Check users and groups](/platform/users-groups/) · [Review workspace settings](/platform/settings/) · [Trace access to a record](/security/)
