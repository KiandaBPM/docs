---
title: "Test Microsoft 365 single sign-on in Kianda"
linkTitle: "Test Microsoft 365 sign-in"
weight: 1
typora-root-url: ..\..\..\..\static
description: "Select the Microsoft 365 connector, test a buyer's first sign-in and trace a missing dashboard or record before rolling out automatic redirection."
---

A sign-in pilot answers three questions. Can a person authenticate with Microsoft? Do they reach the intended Kianda account? Can they see exactly the work they should see?

Run this exercise in an approved training workspace. **Sign-in options apply to the workspace.** Using a pilot account does not limit the effect of a saved change to that account.

## Prepare a safe test

- Ask the connection administrator for the name and tenant of a [ready Office 365 connection](/platform/connectors/office-365/#authorize-the-connection) with **Enable Azure OpenID Connect Single-Sign-On** selected.
- Choose an ordinary test user. Confirm the intended Microsoft work account and the corresponding Kianda account, [licence and groups](/platform/users-groups/) with their administrators. Prepare a page and two fictional records with different access permissions.
- Agree how an administrator will recover access if Microsoft sign-in fails. Verify that route first. Record the original provider, connection and redirect settings privately. Keep an administrator session open and use a separate browser profile for the pilot.
- If the workspace already uses another provider or automatic redirection, arrange a separate test environment. Switching a live provider can interrupt access for existing users.

If your organisation [provisions users automatically](/platform/connectors/office-365/#check-automatic-user-provisioning), check the result of the import before testing. Kianda maintains the link between the two accounts using internal user IDs. Confirm the intended user exists even if the display names and email addresses look right.

## Select the Microsoft 365 connector

1. As a workspace administrator, open **Administration > Settings > Single Sign-On**.
2. On **Sign-in options**, set **Enable single sign-on** to **Yes**. For **Sign-in provider**, choose **Microsoft 365**.
3. Under **Microsoft 365 connector**, select the connection prepared in **Data sources**. Match the exact name, for example **Northwind Training SSO**. If the list only shows **Select a connector**, stop here and check the connection with its owner.
4. For this new pilot, leave **Automatically redirect to SSO** set to **No**.

   [![Microsoft 365 is selected. The connector still needs to be chosen and automatic redirection is set to No.](/images/office365-pilot.jpg)](/images/office365-pilot.jpg)

   *This screen is still waiting for a connector. Choose the approved connection before saving.*

5. Review the settings against the plan, then select **Save changes**. Reload the page and reopen **Single Sign-On** to confirm the saved provider, connector and redirect choice.

**Just inspecting?** Use **Back** without saving. If you changed a selection, reopening the screen in the same session can still show that choice. Reload the page before checking what was saved.

## Worked example — sign in as a buyer

In the Northwind training workspace, a buyer should see the **Purchase register** and **Request 104**. **Request 105** belongs to another team and must stay private. Confirm the test data and permissions before starting.

1. Open the training workspace in the separate browser profile. Choose the Microsoft sign-in option, use the buyer's work account and complete any Microsoft checks. If an existing session selects a different account, stop and start again in the correct profile.
2. Check the workspace and the signed-in Kianda account. Compare them with the planned buyer account. An administrator's existing session can hide a permissions problem.
3. Find **Purchase register** in the menu and open **Request 104**. Check a known detail such as its description.
4. Look for **Request 105** in the register. In this authorised test, also open its prearranged record link as the buyer. A filter can hide a row while the underlying record remains accessible.
5. Sign out of the **pilot session** and repeat the sign-in. Keep the administrator session available.

**Pass condition.** The same buyer reaches the correct workspace on both attempts. The register opens, Request 104 is readable and Request 105 stays inaccessible, including through its link. If the wrong account opens or a private record is exposed, stop the pilot and review access before continuing.

## Where did the test stop?

Open the symptom that matches your test. Start with the first step that failed.

{{< office-sign-in >}}

If you need [Support](/platform/general/support/#to-create-a-new-ticket), share the failed step, time and time zone, a sanitised message and the number of people affected. Provide a Microsoft correlation ID privately if requested. Keep passwords, tokens and personal details out of screenshots.

## Before enabling automatic redirection

**Automatically redirect to SSO** sends people to the configured provider at sign-in. Check the route for contractors and other users who cannot use that provider. If approved users need local sign-in, review the [SSO bypass group](/security/sso/#decide-how-users-reach-sign-in) and test its membership and behaviour before rollout.

**Leave “Remember me” unchecked by default** controls a Kianda checkbox. The Microsoft prompt about staying signed in belongs to the Microsoft session. Follow your organisation's device policy for both.

Agree a change window and who can restore the recorded settings. Repeat the buyer, restricted record and administrator recovery checks after any approved redirect change. If access fails, use the agreed recovery route to restore the previous settings and verify access again before retrying.

[Prepare the Office 365 connection](/platform/connectors/office-365/) · [Review workspace sign-in](/security/sso/) · [Trace record access](/security/process-level-security/)
