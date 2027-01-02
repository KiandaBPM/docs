---
title: "Find a user in Active Directory"
linkTitle: "1. Find users"
weight: 1
typora-root-url: ..\..\..\..\static
description: "Call FindUsers from a Kianda Find items rule. Map the directory result, clear stale values and check that one account matches the request."
---

**FindUsers** searches Active Directory by an attribute such as a logon name or email address. Use **Find items** to put the results on a form. For example, before checking who can review a material, identify the account that belongs to the intended reviewer.

## When to use

Two employees can share the display name **Alex Murphy**. A request for `amurphy` gives you a better starting point. Search within the intended domain and compare the returned account and directory location before you act. If you need a Kianda account for an assignment, use [Lookup user by property](/platform/rules/users/lookup-user-by-property/).

## Before you get started

Use a [training connection](/platform/connectors/active-directory/#how-to-get-started) with read access. Ask the directory owner for a known logon, its email and its **distinguished name** (DN). A DN identifies the object at its current location, for example `CN=Alex Murphy,OU=Training,DC=example,DC=invalid`. A move or rename can change it.

In [Designer](/platform/designer/), add a **Requested logon** text box, a **Find account** button, a read-only **Lookup message** and a [Table](/platform/controls/input/table/) called **Matches**. Give the table read-only columns for **Account**, **Email** and **Directory name**. Keep the search input separate from the results.

## Remote procedure inputs

1. On **Find account**, clear the previous message, candidate rows and any earlier selection or membership result. Clear them when the request changes too. Use [Set form field](/platform/rules/data/set-form-field/) for individual values. Use [Clear table rows](/platform/rules/tables/clear-table-rows/) on **Matches** with no row criteria so the search starts with an empty results table.
2. On the same button choose **Add a rule > Data > Find items**. Under **Edit conditions**, require **Requested logon** to be populated. Leave the reset first and unconditional.
3. Choose **Select data source**, select your Active Directory connection and expand **FindUsers**. Select the procedure and confirm with **OK**.

[![FindUsers expanded in the picker with mail, distinguishedName, samaccountname, memberOf, givenname and surname inputs. The underlying rule maps email and account name into a table.](/images/find-users-ad.png)](/images/find-users-ad.png)

*Select the image to enlarge it. The arrows beside the procedure inputs point into the operation. The mappings below the picker return values to the form.*

### Map the search and results

1. Supply **Requested logon** to the `samaccountname` input. Select the form field so each search uses the current value. For a separate search by email, use `mail`. Avoid sending empty values for unrelated inputs.
2. Set **Map results to table** to **Yes**, select **Matches** and use **Override** for a fresh set. In **Results mapping**, select a destination on the left and the returned field on the right. Check the names available under the procedure’s results.

| Column in Matches | Returned directory value | Example |
| --- | --- | --- |
| Account | `samaccountname` | `amurphy` |
| Email | `mail` | `alex.murphy@example.invalid` |
| Directory name | `distinguishedName`, when returned | `CN=Alex Murphy,OU=Training,DC=example,DC=invalid` |

Set **Max rows** to at least `2` to detect a second candidate. A **Max rows** setting of `1` can hide a second match. Turn off offline caching for this live check. Under **On error mapping**, put `Directory lookup unavailable` in **Lookup message**. Save the design.

## Active Directory functions

### Carry one identity into the next rule

Add a **Match count** number field and read-only **Verified account** and **Verified DN** text boxes. Reset these with the other outputs. After the search, use [Aggregate table](/platform/rules/tables/aggregate-table/) with **Count** on **Matches**. If the count is one and the query completed without an error, use [Lookup value from table](/platform/rules/tables/lookup-value-from-table/) with **Account Equals Requested logon**. Copy **Account** and **Directory name** into the two verified fields. Check that both are present before using them in a change request.

### Check the result before continuing

Run the following checks on the same form. [Find items](/platform/rules/data/find-items/#read-several-tasks-into-a-table) can finish with no result to map. An earlier row or a blank error field cannot establish that the account was found.

| Test | Expected outcome |
| --- | --- |
| Search for the known logon | One current row matches the expected domain, account and email. Compare its DN with the directory owner’s example. |
| Replace it with a logon known to be absent | The previous result and selection disappear. Confirm the search completed before reporting no match. |
| Try a shared surname in a separate test using `surname` | Show the candidates. Refine the lookup until exactly one verified account remains. |
| The lookup reports an error | Display the error message and stop. A failed search leaves the account’s existence unknown. |

If a required identifier is missing, check the selected procedure, search scope, account permissions and [Global Catalog limitations](/platform/connectors/active-directory/#how-to-get-started). Retrieve the missing identifier from the directory before proceeding. Never construct a DN from a display name.

<a id="whats-next-idea-iconimages18png"></a>

### What’s next

Use the verified row to [check group membership](/platform/connectors/active-directory/is-member-of/) or [update an approved attribute](/platform/connectors/active-directory/update-user/). To practise the decision first, [try the review request](/platform/connectors/active-directory/#try-a-review-request).
