---
title: "Active Directory connector"
linkTitle: "Active Directory"
weight: 18
typora-root-url: ..\..\..\..\static
description: "Connect Kianda to Active Directory through Cloud Connect. Find a user, check group membership, plan approved account changes and configure group synchronisation."
---

A quality manager asks for Alex Murphy to join a review team. There are two people with that name. Which account belongs to the reviewer, and does it already belong to the right group?

**Active Directory Domain Services (AD DS)** stores users, groups and other objects in a directory. Kianda connects through **Kianda Cloud Connect**. A process can use a **Data** rule to call a named operation on that directory. Start with a read before giving a process permission to make changes.

## When to use

| I want to… | Start here |
| --- | --- |
| Identify a directory account from a logon name or email | [Find users](/platform/connectors/active-directory/find-users/) |
| Check whether one person belongs to one AD group | [Check group membership](/platform/connectors/active-directory/is-member-of/) |
| Provision an account after approval | [Create a user](/platform/connectors/active-directory/create-user/) |
| Change an attribute on an existing account | [Update a user](/platform/connectors/active-directory/update-user/) |
| Keep a Kianda group in step with an external team | [Synchronise a group](#ad-use-case-example---user-synchronisation) |

If the reviewer already has a Kianda account and you just need to assign a form, use [Lookup user by property](/platform/rules/users/lookup-user-by-property/) and a [User picker](/platform/controls/input/user-picker/). A directory result on its own does not assign work or grant access to Kianda.

## Try a review request

Choose the next step for each fictional request. The exercise runs on this page without a connection. It makes no changes to accounts or groups.

{{< directory-check >}}

## Before you get started

### Kianda Cloud Connect

Ask a workspace administrator to [install Cloud Connect](/platform/connectors/kianda-cloud-connect/) on a Windows machine that can reach the intended directory. Check its **Machine Identity**, workspace and connection status. It can reach a domain controller on another machine.

### User account for the connection

Keep these responsibilities separate.

| Who or what | Access to check |
| --- | --- |
| Workspace administrator | **Administrator** or **Manage datasources** to register a source. [Connection administrators](/platform/connectors/connection-security/) maintain that source. |
| Cloud Connect operator | Registers the gateway with the intended Kianda workspace. Check the [client sign-in requirements](/platform/connectors/kianda-cloud-connect/#before-installation) if the account is used across workspaces. |
| **AD User** in the connection | A dedicated directory account with permission for the operation and objects in scope. Ask the directory owner to [delegate only the tasks required](https://learn.microsoft.com/en-us/windows-server/identity/ad-ds/manage/delegation-control-wizard). |
| Person running the process | Needs access to the process and permission to use the connection. Test both. |

For a lookup, start with read access to a training organisational unit (OU). If a different team can create or change accounts, use a separate restricted connection for those actions. An OU groups directory objects for administration. A group has members. Moving a user to an OU and adding them to a group have different effects.

## How to get started

1. Open **Administration > Data sources**. Look for an existing connection. For a new one, select **Add new > Active Directory**. Choosing the tile creates an **incomplete** entry. If you close it without saving, refresh the list and reopen that entry.
2. Complete **Active Directory Details** using the directory owner’s settings.

[![Active Directory Details with an example Training OU, the Domain\username hint, and Cloud Connect selected.](/images/ad-directory-training.jpg)](/images/ad-directory-training.jpg)

*The training path is fictional. Select the image to enlarge it.*

| Setting | What to enter or check |
| --- | --- |
| **Display name** | The name designers select, for example `Directory training`. |
| **Directory path** | The approved LDAP or Global Catalog (GC) path. In `LDAP://OU=Training,DC=example,DC=invalid` the search starts at the Training OU in the example domain. |
| **AD User** | The connection account in `Domain\username` format. Use a backslash. |
| **Password** | The password for the connection account. Keep it in the connection settings and out of the process design. |
| **Use Kianda Cloud Connect?** | Selected and locked for Active Directory. |
| **Connectors** | Choose the registered machine. Keep **Use any available** selected only when all eligible machines can reach the same intended directory with the necessary access. |

**Which path?** A [Lightweight Directory Access Protocol (LDAP) path](https://learn.microsoft.com/en-us/windows/win32/adsi/ldap-adspath) can identify a particular container. The [Global Catalog](https://learn.microsoft.com/en-us/windows/win32/ad/searching-global-catalog-contents) supports searches across the forest, exposes a subset of attributes and is read-only. For a write, ask for a writable LDAP target and confirm the account’s rights there.

### Test and restrict the connection

1. Open **Security**. Restrict **Connection administrators** and **Connection users**. An empty users list allows any user through that check. Review external access and any exceptions. See [Secure a data source](/platform/connectors/connection-security/).
2. Select **Test connection**. If **Status** shows **test failed**, check the selected gateway, path and credentials. After **Connection test succeeded**, select **Save**, check for **Details saved successfully** and select **Close**. Reopen to check the saved settings.
3. With the source **ready**, [look up a known training account](/platform/connectors/active-directory/find-users/). Test as an intended reader and as someone outside the audience. A successful connection test alone cannot establish who can read or change an account.

## Active Directory Remote Procedures

A **remote procedure** is a named function that the data source can run. In [Designer](/platform/designer/), start with the same [Data rules](/platform/rules/data/) you use to create, read, update or delete records (CRUD). Select the Active Directory connection, then the function. Kianda recognises the remote function and presents its parameters for mapping.

For example, choose **Find items** and select **FindUsers**. Map **Requested logon** from the form to `samaccountname`. Map the returned `mail` value back to **Email**. For **Create item** with **CreateUser**, the new account’s email goes in the other direction, from the form to the `email` parameter. Expand the selected function to check the exact names.

[![Active Directory in Select datasource with user, membership and group operations. CreateUser is selected.](/images/ad-functions.jpg)](/images/ad-functions.jpg)

| Operation | Purpose and inputs |
| --- | --- |
| **FindUsers** | Search by a user attribute. Compare the returned identity with the request. |
| **IsMemberOf** | Check a user against a particular group. |
| **CreateUser** | Supply a new username, given name, surname, email and initial password. |
| **UpdateUser** | Identify the existing user by `sAMAccountName` and `distinguishedName` and supply the intended changes. |
| **AddUserToGroup** or **RemoveUserFromGroup** | Change membership using the group name and the user’s account name and distinguished name. |
| **EnableUser** | Supply the two user identifiers and set the enable input to `true` or `false`. |
| **MoveUser** | Supply the two identifiers and the destination path. Refresh the distinguished name after a move. |

### Create a user after approval {#create-user-function-example}

A new starter has an approved account request. First check whether the proposed logon already exists. If it does, resolve the conflict before provisioning. If the lookup fails, retry the read. Only an authorised provisioning step should run [Create item with CreateUser](/platform/connectors/active-directory/create-user/). Verify the new account before requesting any group change.

### Synchronise a Kianda group from AD {#ad-use-case-example---user-synchronisation}

Use **Group sync** when the team in Kianda should follow a directory source over time. For a single decision in a form, use [IsMemberOf](/platform/connectors/active-directory/is-member-of/) instead.

1. Open [Users & Groups](/platform/users-groups/#groups), select a separate training group and open **Group sync**. Set **Group member sync** to **Yes**, select the AD source and specify the source group.
2. Where available, use **Filter** to narrow the source. Ask the directory owner to check the resulting list against the intended membership before an import.
3. Review [account creation, override, disable and removal settings](/platform/users-groups/#viewing-and-editing-group-details). Leave these off for the first comparison. A narrower filter can make existing users appear to be missing.
4. Check the import schedule under [Scheduled tasks](/platform/automation/scheduled-tasks/). After a controlled import, compare **Members** with the expected list. Investigate unexpected additions or omissions before applying the settings to a live group.

[![Manage group tabs for Members, Group sync and Edit properties.](/images/access-manage.jpg)](/images/access-manage.jpg)

**Example filter.** To match user accounts in departments starting with `IT` and exclude disabled accounts, the following is a complete LDAP filter. Confirm whether the filter editor expects a full filter or an additional condition for your source.

```text
(&(objectCategory=person)(objectClass=user)(department=IT*)(!(userAccountControl:1.2.840.113556.1.4.803:=2)))
```

The [bitwise test](https://learn.microsoft.com/en-us/windows/win32/adsi/search-filter-syntax) checks the [disabled flag](https://learn.microsoft.com/en-us/troubleshoot/windows-server/active-directory/useraccountcontrol-manipulate-account-properties) even when other flags are set. The `!` excludes those accounts. Compare an enabled IT user, a disabled IT user and a user in another department. Only the first should match.

[Start with a directory lookup](/platform/connectors/active-directory/find-users/).
