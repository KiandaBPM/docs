---
title: "Secure Data Access"
linkTitle: "Secure Data Access"
weight: 3
typora-root-url: ..\..\..\..\static
---

## Introduction

Portal access has several layers. A portal account identifies the person, a page provides navigation, and the process configuration determines the records and actions available to that user. A page may also use a separate data connection.

Kianda recognises portal users at the API and applies server-side data filtering according to the configuration. A page filter helps people find work. Hiding a link or filtering a list on screen cannot take the place of record access controls.

## When to use

Plan access before sharing a process or page. Repeat the checks when you clone a portal, change a matching value, add a new source or change who is responsible for a record.

## How to get started

<a id="create-users-and-groups-for-the-b2b-portal"></a>

### Identify the person and organisation

Use **Administration > Portals** and open the intended organisation. Check **Users** and **Properties**. Record which [portal account](/platform/portals/partner-profile/) you will test, which organisation it belongs to and what it should be able to do. Use fictional records and separate authorised test identities.

<a id="create-dashboards-to-share"></a>

### Check the page and its sources

Under **Pages**, identify the [page](/platform/portals/sharing-pages/) that leads to the work. Check the source behind each list, count and link. A custom page can present data from several sources. Review each source even if the page itself opens correctly.

<a id="create-shared-processes-and-attach-dashboards-to-share"></a>

### Match records to the portal

1. Under **Processes**, open the [process import configuration](/platform/portals/shared-process/#how-to-get-started). Check the process ID and select the intended visibility mode.
2. Select **Process filter conditions**. In **Edit conditions**, select **Add a conditions group**.
3. On the left choose the process field containing the organisation reference. Choose **Equals** for an exact match. On the right choose the corresponding portal value, such as **Portal path**, **Portal title** or a configured [attribute](/platform/portals/portal-attributes/).
4. Confirm the condition with **OK**. Review each group before importing. If both an organisation match and a second criterion are required, use **And**. Check that no **Or** branch admits a record for another organisation.
5. Check the separate create, update and delete settings. Only allow actions required for the task.

![Illustration comparing an organisation reference on a record with the portal path and then checking assignment.](/images/portals-match.svg)

*Illustration of the assigned-user option. A record must pass both checks. Other security controls can further limit access.*

**Before relying on a match**, check how the process sets the record value, who can change it and what happens if either side is missing. Avoid values that several organisations share. A process design may also use automatic rules to restrict record access. Review the [process security configuration](/platform/rules/workflow/process-security/) with the designer.

## Worked example — check the organisation boundary

Suppose a test process deliberately stores the portal path in a protected **Contractor reference** field. This is an example of a data design. Confirm the field and value used by your own process before adopting it.

For the fictional **Alder Engineering** portal, compare **Contractor reference** with **Portal path**. Select the portal value so the comparison uses the current portal. For this test choose **Matching conditions and assigned to portal user**.

| Test record | Expected result for the Alder test user |
| --- | --- |
| Alder record assigned to the user | Available if the other required permissions are in place. |
| Alder record assigned only to a colleague | Excluded by the assignment requirement. |
| Another organisation's record | Excluded by the organisation match, even if the assignment is wrong. |
| Record missing its organisation reference | Must remain inaccessible in this design. Treat any exposure as a failed test. |

Check the page, its totals and an authorised direct test link to each record. Repeat with the second organisation's account. Use **Preview** to check presentation and the test accounts to verify actual access. If an excluded record opens, stop the rollout and review the match, visibility mode and other access rules.

## Data access at a datasource level

For a page or process using a [data connection](/platform/connectors/), ask the connection administrator to review **Administration > Data sources**, select the connection and open **Security**.

- Check **Connection administrators** and **Connection users** separately.
- **Enable B2B** allows external B2B users to query the connection. Review the need for external queries before enabling it.
- Where available, review **Enable data filtering based on user profile parameters**. Check the relevant resource, operation and conditions for the connector. Older material may refer to partner default query parameters.

Check read, create, update and delete requirements separately. Record which table or operation each condition protects. Do not assume that a filter for one read operation covers other operations or that a user profile value is the same as a portal attribute. If the expected options are missing, have the connection administrator verify the connector and its access model before sharing data.

## Troubleshooting

If an authorised user sees no records, compare a known record's stored value with the portal value and check its assignment, creator or modifier as appropriate. If the page is correct but a lookup fails, inspect the connection's permitted users and query restrictions. Avoid removing filters to diagnose a missing result.

### What's next  ![Idea icon](/images/18.png)

[Shared processes](/platform/portals/shared-process/) · [Portal properties and attributes](/platform/portals/portal-attributes/) · [Conditions](/platform/rules/general/conditions/)
