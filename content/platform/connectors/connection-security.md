---
title: "Secure a data source"
linkTitle: "Connection security"
weight: -1
typora-root-url: ..\..\..\..\static
description: "Decide who can edit a connection, who can query it and which records a user may receive. Test a read filter with two accounts."
---

A connection can work perfectly and still return the wrong records. **Connection security** controls who can change the connection, who can query it and, where supported, which data the server returns for a particular user.

Suppose two site teams use the same inspection list. Both teams need the connection. Each should see only its own inspections. Add both groups as connection users, then compare the site on each inspection with the site in the requesting user's profile.

## Before you start

Identify the [data source](/platform/connectors/), target system, table or operation, and account used to reach it. Check which forms, rules, pages and scheduled jobs use the connection. A change can affect several processes.

Use a training source and separate test accounts. Agree on a record each person should see, a record they must never see and an operation they must never perform. Ask the source administrator to limit the account in the external system too.

## Choose who can use the connection

Open **Administration > Data sources**, select the connection name, then **Security**. You need permission to edit this connection. The settings available can vary by connector.

[![Security settings for File system. Connection administrators and Connection users are empty, Enable B2B is checked and profile filtering is off.](/images/sources-security.jpg)](/images/sources-security.jpg)

*An unfinished example. Check the two empty lists and the external access option before using real data. Select the image to enlarge it.*

1. **Connection administrators** controls who can edit connection settings. Select **Users** or **Groups** and add the people who maintain it. Leaving this list blank allows any Kianda administrator to edit the connection.
2. **Connection users** controls who can query data. Select the intended users or groups. **Leaving this list blank allows any user through this check.** Add a restricted group if only its members need the connection.
3. **Enable B2B** allows external B2B users to query this connection. Check its state even on a new entry. In the File system example shown here it was already selected when the connection was created. Leave it off for an internal connection. For portal access, also review the [shared process and its record conditions](/platform/portals/data-access/).

Someone who edits a connection may also need to query it. Check both jobs. A dashboard's audience controls access to the page. A form's conditions can narrow a list. Neither is a substitute for protecting the underlying data.

## Filter queries on the server

Where available, select **Enable data filtering based on user profile parameters**. Kianda uses properties of the user who originated the query to apply the mapped conditions on the server. These parameters take precedence over design-time queries. Check which profile is used for each way the process runs.

[![Profile filter setup showing Whitelist, a Read row, Applies to, Select a table, Add mapping and Deny any queries not specified above set to No.](/images/sources-mapping.jpg)](/images/sources-mapping.jpg)

*This new mapping is unfinished. It still needs a resource and conditions. The blank Applies to field means all. Select the image to enlarge it.*

1. **Check Whitelist first.** Kianda allows users, partners or groups on this list to query through the connection regardless of its security options. Keep it empty unless an exception has been approved. Check group membership before testing.
2. Select **Add mapping**. Choose **Create**, **Read**, **Update** or **Delete** under **Query type**. A new row can start on **Read**. Map the operation the form or rule actually performs.
3. Under **Applies to**, identify who should receive this mapping. Leaving it blank applies the mapping to everyone in scope. This field controls which mapping applies. Use **Connection users** to control who can query.
4. Under **Table / Operation**, choose **Select a table** and select the target resource. For example, choose the inspection list used by the form. The choices depend on the connection.
5. Under **Query parameters**, open **Filter conditions** when offered. In **Edit conditions**, select **Add a conditions group**. Choose the source field on the left, the comparison, then the matching profile property. Check the stored values and types on both sides. Review [And and Or conditions](/platform/rules/general/conditions/) before confirming.
6. Review **Deny any queries not specified above**. Choose **Yes** when only explicitly mapped queries should be allowed. First account for every legitimate operation and resource, including those used in other forms. **No** leaves unspecified queries outside this denial. A single Read mapping alone does not establish read-only access.
7. Confirm the settings with **OK**, then **Save** the data source. Reopen **Security** and check the saved lists, mapping, resource and choice for unspecified queries. Use **Close** to leave an unfinished dialog without applying it.

![Deny any queries not specified above with No selected.](/images/sources-fallback.jpg)

*Check this choice after adding the last mapping. Test a query that has no mapping as well as a query that has one.*

## Worked example — restrict an inspection list by site

This example uses a source that supports a **Read** mapping and a profile property maintained by the administrator. Replace **Site code** with fields your connection actually exposes. If you cannot select a trusted value for the user, stop before sharing the connection. For a portal, first verify which profile properties are available to the connector.

1. Create two fictional inspections in the training source. **Inspection 14** belongs to **North** and **Inspection 15** to **South**. Use **N01** and **S02** as their stored site codes.
2. Put Alex and Sam in **Inspection readers**. Give Alex the profile code **N01** and Sam **S02**. Leave Jo outside the group. Check that none of the three is covered by **Whitelist**.
3. Select **Inspection readers** under **Connection users**. Keep **Enable B2B** off. On this dedicated read-only source, add a **Read** mapping for **Inspections**. Leave **Applies to** blank so the comparison applies to all readers.
4. Compare the source's **Site code** with the requesting user's **Site code** using **Equals**. Choose the profile property as the value, so the comparison changes with the reader. A fixed `N01` would give both readers the same comparison.
5. For this example, deny unspecified queries and give the external account read-only rights. Save and reopen the connection. Open the same [List field](/platform/controls/input/list/) in each test session.

| Test account | Expected result |
| --- | --- |
| Alex, N01 | Only Inspection 14 |
| Sam, S02 | Only Inspection 15 |
| Jo, outside the group | No inspection data through this connection |

Also test a reader with no site code and a record with a blank code. **Neither should expose unassigned data.** If the connector treats two blanks as equal, correct the source data and require a populated, trusted value before release. Verify that readers cannot change their own site code to obtain other records.

Check a second read on an unmapped test resource. It should be denied. Review write permissions separately with the source owner. Do not use a destructive operation on real data to prove that it is blocked.

<details><summary>Alex sees both sites. What should you check first?</summary>
<p>Verify the connection used by the list. Check Alex’s direct and group membership in <strong>Whitelist</strong>, which mapping applies to Alex, its operation and table, and the saved comparison. Then compare Alex’s actual profile value with the source codes. Pause rollout until the excluded inspection stays hidden.</p>
</details>

## Common problems

- **An administrator sees more than the test user.** Compare their groups, exceptions and profile values. Repeat the check as the intended reader.
- **The list is empty for everyone.** Verify the credentials and resource in the external system, then the saved mapping and profile values. Confirm the rule uses the same operation as the mapping.
- **A form works but a scheduled job fails.** Identify the account responsible for the query. Verify its access and profile separately before expanding access.
- **The current list is restricted but an old form still shows a value.** A process can store a copy of a value. Review [record security](/security/process-level-security/) and any saved or cached data separately.

For subcontractors, compare [portal record filtering](/platform/portals/data-access/#match-records-to-the-portal) with the source mapping. Confirm that the connector offers the identifier you intend to compare. For storage and copies, review [Data residency](/security/data-residency/).
