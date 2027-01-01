---
title: "Secure portal data access"
linkTitle: "Secure data access"
weight: 6
typora-root-url: ..\..\..\..\static
---

## Introduction

The **portal account** identifies the organisation. The **subaccount** identifies the person signed in. To protect worker profiles and certificates, match the subcontractor code on each record to the code inherited from the portal account. You can also require the person to be the creator, assignee or modifier.

The Kianda API recognises portal users and applies the configured process filters on the server. These filters apply when a custom page requests the process records too. A page filter can help a person find a certificate. Hiding a link or a widget cannot restrict access to the underlying record.

## When to use

Plan access before sharing a process or page. Repeat the checks when you clone a portal, change a matching value, add a new source or change who is responsible for a record.

## Prepare the two values

| Where | What to check |
| --- | --- |
| Portal account | [Onboarding](/platform/portals/automate-onboarding/#update-the-portal-account) assigns a unique code, such as `KIA-001`, to the organisation. Its subaccounts inherit this identifier. |
| Process record | Each worker profile and certificate stores the owning organisation's code in a protected field. |

In this example, both processes use a field called `processSubcontractorCode`. Use an approved source for its value. For a new portal upload, populate it from the portal's verified identifier. For a record created internally, use the approved subcontractor associated with the work. Prevent a user from changing the owning organisation through a form or update. Check existing records for missing, incorrect or duplicate organisation mappings before sharing the process.

## How to get started

<a id="create-users-and-groups-for-the-b2b-portal"></a>

### Identify the person and organisation

Use **Administration > Portals** and open the intended organisation. Check **Users** and **Properties**. Identify the [subaccounts](/platform/portals/partner-profile/) you will test, their common portal account and each person’s tasks. Use fictional records and separate authorised test identities.

<a id="create-dashboards-to-share"></a>

### Check the page and its sources

Under **Pages**, identify the [page](/platform/portals/sharing-pages/) that leads to the work. Check the source behind each list, count and link. A custom page can present data from several sources. Review each source even if the page itself opens correctly.

<a id="create-shared-processes-and-attach-dashboards-to-share"></a>

### Match records to the portal

1. Under **Processes**, open the [process import configuration](/platform/portals/shared-process/#how-to-get-started). Check the process ID and select the intended visibility mode.
2. Select **Process filter conditions**. In **Edit conditions**, select **Add a conditions group**.
3. On the left, choose the record field that holds the code, `processSubcontractorCode` in this example. Set the operator to **Equals**.
4. On the right, select the current portal's corresponding code property. Confirm that it resolves to the identifier saved during onboarding. A portal whose account has `KIA-001` should match records for `KIA-001`. Use a property reference so that the same template works for the next subcontractor.
5. Check every group. If a second condition is required, use **And**. Check that no **Or** branch allows a record from another organisation. Choose **OK**, then check the [visibility mode and permitted actions](/platform/portals/shared-process/#choose-a-visibility-mode) before importing.
6. Repeat for each process used on the page. For example, set the filter on both **Worker profiles** and **Certificates**.

> **If the code is missing**, pause setup. The choices can include **Portal title**, **Portal path** and [custom attributes](/platform/portals/portal-attributes/). Verify the definition, saved value and mapping for the code property. Substituting a title, URL or a fixed `KIA-001` in a reusable template could expose the wrong records.

![The flow first compares the record code with the portal code. A matching record must also be assigned to the signed-in person. Failing either check excludes it.](/images/portals-match.svg)

*Illustration of Matching conditions and assigned to portal user. Other process security rules can further restrict access.*

A process may also use automatic rules to restrict record access. Review [process security](/platform/rules/workflow/process-security/) with the designer and check the combined result.

## Worked example — check the organisation boundary

Use two test portals, **Kianda** (`KIA-001`) and **Alder Engineering** (`ALD-001`). Alex and Sam are different subaccounts under Kianda. Give both the same permissions for this exercise. Test the same certificates first with **Matching conditions**, then with **Matching conditions and assigned to portal user**.

| Test certificate | What Alex should see |
| --- | --- |
| `KIA-001`, assigned to Alex | Visible in both modes. |
| `KIA-001`, assigned to Sam | Visible with the code match alone. Excluded when assignment is required. |
| `ALD-001`, assigned to Alex in error | Excluded in both modes. Assignment cannot override the organisation check. |
| Blank code, assigned to Alex | Must remain inaccessible. Treat any exposure as a failed test. |

1. Sign in as Alex. Compare the list, total and authorised direct links to the test records. With only these four certificates and no further restrictions, Alex should see **two**, then **one**.
2. Repeat as Sam. With assignment required, Sam should see only Sam's certificate. Sign in with an Alder test user and confirm neither Kianda certificate opens.
3. In a separate creation test, let Alex upload a fictional certificate. Inspect the saved code as an administrator. Verify the record from Alex's session and check that the Alder user cannot open it. Check update and delete permissions separately.

Use **Preview** for layout and separate signed-in sessions for access checks. If any excluded record opens, stop the rollout and review the process conditions, identifier mapping and security rules before proceeding.

## Data access at a datasource level

For a page or process using a [data connection](/platform/connectors/), ask the connection administrator to review **Administration > Data sources**, select the connection and open **Security**.

- Check **Connection administrators** and **Connection users** separately.
- **Enable B2B** allows external B2B users to query the connection. Review the need for external queries before enabling it.
- Where available, review **Enable data filtering based on user profile parameters**. Check the [server-side mapping, Whitelist exceptions and handling of other queries](/platform/connectors/connection-security/#filter-queries-on-the-server). A Read mapping for one resource leaves other operations to be checked separately.

Check read, create, update and delete requirements separately. Record which table or operation each condition protects. Do not assume that a filter for one read operation covers other operations or that a user profile value is the same as a portal attribute. If the expected options are missing, have the connection administrator verify the connector and its access model before sharing data.

## Troubleshooting

- **Everyone in one portal sees an empty list.** Compare a known record's stored code with the identifier saved on the portal account. Check the [onboarding result](/platform/portals/automate-onboarding/#check-the-result-before-retrying) and the right side of the condition.
- **Only one person is missing a record.** Compare the creator, assignment or modifier with the signed-in subaccount, then review any process security rules.
- **An upload disappears after saving.** Check the new record's code and the selected visibility mode. The creator might have assigned it to a colleague.
- **A lookup fails.** Check the connection's permitted users and query restrictions. Keep the organisation condition in place while investigating.

### What's next  ![Idea icon](/images/18.png)

[Shared processes](/platform/portals/shared-process/) · [Portal properties and attributes](/platform/portals/portal-attributes/) · [Conditions](/platform/rules/general/conditions/)
