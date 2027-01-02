---
title: "Update a user in Active Directory"
linkTitle: "4. Update a user"
weight: 4
typora-root-url: ..\..\..\..\static
description: "Pass a verified account name, distinguished name and approved attribute to UpdateUser. Read the user back and check that other attributes stayed the same."
---

**UpdateUser** changes attributes on an existing directory account. Suppose Alex Murphy moves from Quality Analyst to Senior Quality Analyst. The approved request changes one job title. The email address, group memberships and directory location should stay as they are.

## When to use

Use this procedure when Active Directory owns the value. To change only the person’s Kianda profile, see [Update user property](/platform/rules/users/update-user-property/). To change team membership, first [check the group](/platform/connectors/active-directory/is-member-of/). Use **MoveUser** for a change of directory location.

## Before you get started

Use a [restricted training connection](/platform/connectors/active-directory/#user-account-for-the-connection) with access to the intended account and permission to change just the agreed attribute. Choose an attribute the directory owner can confirm and restore. The example uses `title` if your connection exposes it.

[Find the account](/platform/connectors/active-directory/find-users/) with its current logon. Keep the requested value separate from the returned value. Obtain both identifiers from the same directory object.

| Identifier | Example | Why keep it |
| --- | --- | --- |
| [`sAMAccountName`](https://learn.microsoft.com/en-us/windows/win32/ad/naming-properties) | `amurphy` | The account’s logon name within its domain |
| `distinguishedName` (DN) | `CN=Alex Murphy,OU=Training,DC=example,DC=invalid` | The object’s current name and location |

Refresh the identifiers after an approval delay, move or rename. Stop if the values no longer identify the approved person. If the lookup omits a required identifier, ask the directory owner to check the scope and available attributes.

## How to get started

1. Add read-only **Verified account**, **Verified DN**, **Current title** and **Update message** fields. Keep the **Approved title** from the request separate. If the current title has changed since approval, reconcile it before continuing.
2. On an authorised **Apply title change** button, choose **Add a rule > Data > Update item**. Under **Select data source**, choose the Active Directory connection and select **UpdateUser**.
3. Kianda recognises a remote function. Supply the user identifiers as parameters, using the values from the same verified row. Under **Edit conditions**, check the approval, current match and populated identifiers. Require an approved new value that differs from the current title.
4. In **Input mapping**, choose the form values on the left and the procedure parameters on the right. Expand the available properties to select the attribute.

| Form value | UpdateUser input | Example sent |
| --- | --- | --- |
| Verified account | `sAMAccountName` | `amurphy` |
| Verified DN | `distinguishedName` | The full DN returned for Alex |
| Approved title | Job title property, such as `title` | `Senior Quality Analyst` |

Leave unrelated properties out of the mapping. An empty value can have a different effect from an omitted property. If you intend to clear an attribute, test that operation separately with the directory owner.

### Confirm the change

1. Under [On success mapping](/platform/rules/general/mappings/#on-success-mapping), set **Update message** to `Update sent. Check the directory.` Under **On error mapping**, flag the request for review. Keep later actions conditional on verification.
2. Save the design. Run the change once on the approved training account. Use a fresh **FindUsers** read to check the result, or ask the directory owner to confirm attributes the connection does not return.

## Active Directory functions

### Check the outcome

| Check | Expected result |
| --- | --- |
| Read Alex’s account again | Both identifiers still match. The title now reads **Senior Quality Analyst**. |
| Compare the email and a second Alex Murphy | The email is unchanged. The other person’s record is untouched. |
| Repeat with a missing or ambiguous identity | The update is skipped and the operator can correct the lookup. |
| The function times out | Check whether the title changed before deciding to retry. |
| Read works but writing fails | Check the writable LDAP target, property permissions, current DN and input mapping. |

If a later step needs a group change, check membership separately. The title alone cannot tell you whether the person belongs to **Quality Reviewers**.

<a id="whats-next-idea-iconimages18png"></a>

### What’s next

[Check membership](/platform/connectors/active-directory/is-member-of/), [review the other directory functions](/platform/connectors/active-directory/#active-directory-remote-procedures) or [secure the connection](/platform/connectors/connection-security/).
