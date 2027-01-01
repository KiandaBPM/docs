---
title: "Platform security"
linkTitle: "Security"
weight: 7
typora-root-url: ..\..\..\static
description: "Trace a sign-in, missing dashboard or read-only form. Test which people can see and update a purchase before a wider rollout."
---

A buyer can start a purchase, an approver can review it and an unrelated colleague should be unable to read it. Each outcome depends on several settings. Start with **one person, one task and one record**. Find the first place the person gets stuck or sees more than intended.

## Find the right access check

[![Access checks for a reviewer. Follow Yes down from sign-in to dashboard, record and form. Follow No to the settings to check at each step.](/images/access-checks.svg)](/images/access-checks.svg)

*Illustration for a reviewer who uses a dashboard. Select the image to enlarge it. Even when the dashboard is restricted, check access to the record independently.*

1. **Can they reach the right workspace?** Check the [active account and licence](/platform/users-groups/#licenses) and the [sign-in provider](/security/sso/).
2. **Can they open the dashboard?** Check the [page audience](/security/process-level-security/#dashboard-security) and the person's groups. If the page opens from its address, check whether it is hidden from navigation.
3. **Can they open the record by ID?** Check the [process security mode](/security/process-level-security/#process-security-settings) and rules that have run on that record. If the record opens but the row is missing, check the [widget](/security/process-level-security/#widget-security) and list filters.
4. **Can they enter an answer?** Check the [current owner](/platform/designer/forms/owners/), whether that stage is active, the form's display mode and the field's settings. For a missing action, check [button visibility](/security/process-level-security/#panel-and-button-security) and [quick actions](/security/workspace-security/#quick-actions-within-forms).

If the task is to **change the design**, check [Designer access and process administrators](/security/workspace-security/#process-administrators). A saved purchase is one instance of a design. Changing the design and working on the purchase require different permissions.

<a id="security---authentication"></a>

## Authentication

Authentication establishes who is signing in. With [single sign-on](/security/sso/), the organisation's identity provider handles sign-in. Check its requirements, including any additional authentication steps, with the identity administrator. Confirm that the person reaches the expected Kianda account before diagnosing a missing dashboard.

<a id="security---user-management"></a>

## User management

Access to tools comes from [workspace roles](/security/workspace-security/#security-privileges-by-role). Use [groups](/platform/users-groups/#groups) for teams that share responsibility. Check what each group grants before adding a member or synchronising it from a [connected system](/platform/connectors/).

For each process, decide who can start a record, read it, update each stage and make corrections. Check what happens after a reassignment and after completion. For connected data, check [who can query the connection](/platform/connectors/connection-security/) and what it can read or change in the other system.

## Worked example — test a private purchase

Use fictional data and authorised test accounts in a practice workspace. The [purchase security exercise](/security/process-level-security/#worked-example--a-private-purchase-review) shows how to configure the handover. At the review stage, compare the **same ID** from three perspectives.

- **Buyer** — can still read the request and cannot make the decision.
- **Approver** — can open the request and enter the decision on the active review.
- **Outside colleague** — cannot read the record, including through its direct link.

<details><summary>The colleague sees no menu entry but can read the purchase from a link. Did the test pass?</summary>
<p>No. The requirement concerns the purchase itself. Check whether the security mode lets everyone else view it, a group includes the colleague or a rule has changed access. Repeat the direct link test before introducing real data.</p>
</details>

## Kianda quality assurance systems

Kianda describes its information security management system and ISO 27001:2022 certification on its [information security page](https://www.kianda.com/platform/information-security/). For a specific deployment, [confirm the applicable hosting, backup, recovery and retention arrangements](/security/data-residency/) with the people responsible for the service.

Before releasing a process, review the data collected, where it is sent and who can open it. Keep a record of the tested version and the expected and actual results for each account. After a change, use [process history](/troubleshooting/version-history-and-auditing/) to check saved values and [rule diagnostics](/troubleshooting/rule-diagnostics/) to investigate the actions that ran.

<a id="whats-next--idea-iconimages18png"></a>

## What's next

[Manage workspace access](/security/workspace-security/) · [Choose a record security mode](/security/process-level-security/) · [Review sign-in settings](/security/sso/)
