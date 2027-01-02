---
title: "Users & Groups"
linkTitle: "Users and groups"
weight: 7
typora-root-url: ..\..\..\..\static
description: "Manage licences, user accounts and group membership. Check roles, bulk imports and the effect of synchronising a group before changing access."
---

## Introduction

A **user** is a person with a workspace account. A **group** lets you refer to a team in several places. For example, you can choose the same group as the audience for a purchasing dashboard and the owner of a review form. When someone joins the group, check both places.

A **role** determines what tools someone can use. Someone who approves purchases can usually do that work with the **User** role. Give them access to the relevant records and assign the review to them or their group.

## How to get started

As a workspace administrator, select the **Administration** cog at the top right and open **Users & Groups**. Choose **Users** to check one account or **Groups** to check a whole team. You can inspect the settings and select **Close** without making a change.

[![Users and Groups tabs on the Users and groups page.](/images/access-tabs.jpg)](/images/access-tabs.jpg)

| What do you need to do? | Start here |
| --- | --- |
| Give someone an account | Check [licences](#licenses), then [create a user](#create-a-new-user) or [import users](#importing-and-exporting-users). |
| Find out why a tool is missing | Check the [user's role and groups](#view-and-edit-existing-user-details). |
| Change who belongs to a team | Check [how the group is maintained](#viewing-and-editing-group-details) before editing [members](#viewing-and-editing-group-members). |
| Let someone review a request | Check [record access](/security/process-level-security/) and the [current owner](/platform/designer/forms/owners/) of the review form. |

## Users

Start with the person's **Email**. Two people can have the same **Name**. Check **Role** and **Active** before creating another account.

[![Create new user, Bulk import users and Export CSV on the Users tab.](/images/access-user-tools.jpg)](/images/access-user-tools.jpg)

If your organisation uses [automatic provisioning from Office 365](/platform/connectors/office-365/#check-automatic-user-provisioning), check the latest import before creating a user manually. Kianda maintains the link to the Microsoft account using internal user IDs. Ask the administrator to check that link if you find two possible accounts.

### Licenses

An active account uses one licence. **Total licenses** is the workspace allocation. **Remaining licenses** is the number still available. With 250 licences and 19 active users you have 231 left. Activating one more changes the remaining count to 230. The allocation stays at 250.

Check **Activate license** under **Account access**. If no licences remain, you may see a purchase prompt. Review the allocation with the subscription owner before proceeding.

- To take someone off **one team**, remove their group membership.
- To suspend **workspace access**, review their outstanding work before deactivating the licence. The account remains.
- **Delete user** removes the account. First check assignments, responsibilities and your organisation's retention requirements. Never use deletion to test access.

### View and edit existing user details

1. Select the person's name to open **Edit user**. Check **User ID** and **Last active** if you need to distinguish accounts.
2. Check the names, email and licence. Use **Browse** or **Picture URL** for a profile photo where required.
3. Under **Primary role**, select **More roles** to see all the choices. Each circle selects **one** primary role. Choosing a different role replaces the current selection.
4. Expand **Group membership** to review the teams the person belongs to. Check each group's role and where that team is used. Expand **Profile properties** for the person's additional details.
5. Select **Save** for an intended change or **Close** to leave. Reopen the account to check any saved changes.

![Primary role with User selected and More roles expanded to show Manage portals, Design business process, Manage datasources, Developer and Support.](/images/access-roles.jpg)

*For portal administration, the user option is Manage portals. Compare the [group choices](#creating-new-groups) and [what each role is for](/security/workspace-security/#security-privileges-by-role).*

Use **Show user history** to investigate an account change or sign-in attempt. Check the time and event details. For password problems, establish whether the user signs in with Kianda or an [identity provider](/security/sso/). Use **Reset password** only where available for a local account. Follow the provider's recovery procedure for single sign-on.

### Create a new user

1. On **Users**, choose **Create new user**. Enter **First name**, **Last name**, **Display name** and **Email**. Check the address and how the name will appear to colleagues.
2. Under **Account access**, check **Activate license** and **Send welcome email**. Both can be selected when the dialog opens. Confirm the licence and the recipient before saving.
3. Start with **User**, the initial primary role. Choose a different role only when the person's duties require it. Complete any relevant profile properties.
4. Select **Save** when the account and any email are authorised. Find the user by email and check **Active** and **Role**. Add the user to the required [groups](#viewing-and-editing-group-members).

### Modify profile attributes

A property defines something you want to record across the workspace, such as **Department**. The value for one person might be **Procurement**.

1. Open **Profile properties** on the management page. In **Modify user properties**, review **Common user properties** and the properties shown.
2. Under **Custom properties**, select **Add property** if the property is missing. Name it and select **Save**. Check any forms or rules using a property before renaming or removing it.
3. Open an individual user and expand **Profile properties** to enter that person's value. Save and reopen the user to verify it.

### Importing and exporting users

For several accounts, select **Bulk import users**. In **Import users**, select **Download Excel template**. Keep the template headings. Supply email, first name, last name and display name. Phone number is optional.

Use **Choose user import file** to select the completed `.xlsx` workbook and preview the records. Check the row count, repeated addresses, existing accounts and available licences before confirming an import. Stop if the preview differs from the intended list.

Use **Export CSV** for a membership review. The export includes display name, email, primary role, groups, active status and last activity. Store the file securely. For a new import, start with the Excel template.

## Groups

Choose **Groups** to see the teams and their membership counts. A group's role, the people who manage it and the people who belong to it answer different questions.

### Creating new groups

1. Select **Create new group**. In **Add group**, give **Group name** a clear purpose, for example `Procurement approver`.
2. Check **Group role**. Leave **User** selected for a team that just works on assigned forms. Expand **More roles** for specialist responsibilities. Review any group profile properties.
3. Select **Save Changes**. Open the group to review its administrators, membership and sync settings.

![Group role menu with User selected and the additional choices including Manage partners and Design own business process.](/images/access-group-roles.jpg)

*The group list includes Manage partners and Design own business process. Check the effect on everyone in the group before assigning a specialist role.*

### Viewing and editing group members

Select the group name to open **Manage group**. If the team comes from another system, check **Group sync** first. An import can undo a manual edit.

[![Manage group tabs for Members, Group sync and Edit properties.](/images/access-manage.jpg)](/images/access-manage.jpg)

*Select the image to enlarge it. Open Members to change the team and Edit properties to change who manages it.*

As an administrator of a manually managed group, open **Members**.

- Choose **Add members**. In **Add users to group**, select the intended accounts and choose **OK**. Reopen **Members** and verify the names.
- To take someone off the team, select them and choose **Remove**. Check whether they still have access through another group or an individual assignment.
- To move a person between teams, check the destination membership and the old membership separately. Plan the order to avoid unintended access or a gap in coverage.

![Add members and Remove controls on the Members tab.](/images/access-members.jpg)

### Viewing and editing group details

Under **Edit properties**, check **Group name**, **Group role** and **Group administrators**. With the administrators box empty, workspace administrators can manage the group. If you limit management to listed users or groups, include yourself if you need to keep managing it. Select **Save Changes** for an intended change. Use **Show group history** to investigate a membership change.

Under **Group sync**, check **Group member sync**. With **No**, maintain the team manually. For a synchronised team, check the connected [data source](/platform/connectors/), source group and import schedule under [Scheduled tasks](/platform/automation/scheduled-tasks/). Check the actual schedule even if the task was initially set to run hourly.

If Active Directory supplies the membership, [configure the source group and check the LDAP filter](/platform/connectors/active-directory/#ad-use-case-example---user-synchronisation). To check one person’s AD membership during a process, use [IsMemberOf](/platform/connectors/active-directory/is-member-of/).

**Before enabling synchronisation**, compare a complete source list with the current members. A filter that returns only one department can make everyone else appear to have left. Review these options where available.

| Option | Effect to check on import |
| --- | --- |
| **Create new user account** | A person in the source who has no Kianda account can get one. Check available licences. |
| **Override group members** | People absent from the source can lose membership of this group. |
| **Auto disable previously imported users that are missing on re-import** | Missing accounts remain in Kianda but lose sign-in access. |
| **Auto remove previously imported users that are missing on re-import** | Missing accounts can be removed from the workspace. This reaches beyond the group. |

### Deleting groups

Before using **Delete group**, check where the group is used. Replace references in form owners, security lists, dashboards, sync tasks and any [SSO bypass group](/security/sso/). Confirm that the replacement works. If only one member has left, use **Remove** on **Members** instead.

## Worked example — check the next approver

A colleague can sign in but cannot review a purchase. Use an existing practice group and fictional record. You can trace the problem without granting a role.

1. On **Users**, find the colleague's test account and check **Active** and **Group membership**.
2. On **Groups**, open **Procurement approver**. Check the account is in **Members**. Identify where to correct membership if the group is synchronised.
3. On the purchase, check whether **Review** is active, whether the group owns it and whether the record's security permits the reviewer to update it.

**Expected result.** A member with access should be able to work on the active review. An unrelated user should have only the access the process permits.

<details><summary>The colleague is in the group, but only new reviews work. Where would you look?</summary>
<p>Compare the current owner on an older purchase with the default owners in Designer. An existing review may still belong to a different person. Check the assignment on that record before changing the whole group.</p>
</details>

<a id="whats-next--idea-iconimages18png"></a>

## What's next

[Compare roles](/security/workspace-security/) · [Choose form owners](/platform/designer/forms/owners/) · [Investigate a sign-in problem](/security/sso/)
