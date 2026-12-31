---
title: "Administration"
weight: 1
typora-root-url: ..\..\..\static
description: "Find Designer, Settings, Users & Groups, data connections and Support. Check which access a colleague needs for a specific task."
---

Use **Administration** to build processes, manage the workspace and investigate problems. To start or review an ordinary request, open the relevant [dashboard](/platform/general/) instead.

## Open Administration

Select the **cog** in the top-right toolbar beside your profile. The **Administration** panel shows the tools available to your account. A cog on a dashboard widget opens settings for that widget.

![Administration panel showing Designer, Settings, Data sources, Scheduled tasks, Storage Files, Recycle bin, Users and Groups, Portals, Developer and Support.](/images/workspace-admin.jpg)

*An administrator's view. Your role determines which entries you see.*

## Choose a tool

### Build and connect applications

- **[Designer](/platform/designer/)** — create a process, add forms and rules, preview a draft and publish a version. Look here to change what buyers enter.
- **[Data sources](/platform/connectors/)** — set up and manage connections such as SharePoint or Salesforce. Check which processes use a connection before changing it. A rule can read or update data through it.
- **[Scheduled tasks](/platform/automation/scheduled-tasks/)** — review schedules for processes and rules, such as a recurring reminder. Check the target and timing before running one on demand. A run can send a real message.
- **[Developer](/low-code/)** — write custom field, rule or dashboard widgets for designers to reuse. To place an existing field on a form, use Designer.

### Manage the workspace and access

- **[Settings](/platform/settings/)** — manage workspace branding, login and mobile appearance, regional options and single sign-on. Use your [profile](/platform/general/quickaction/#user-profile) for personal preferences.
- **[Users & Groups](/platform/users-groups/)** — manage accounts, profile details, roles and group membership. Check the user's **Primary role** and group membership. **More roles** reveals the other choices for that role.
- **[Portals](/platform/portals/)** — manage access for partner organisations working with shared processes. Check what each partner should be able to see and do.
- **[Storage Files](/platform/settings/#storage-files)** — manage uploaded files. Check whether a file is public or private before sharing it.

### Investigate a problem

- **Recycle bin** — look for a deleted process, task or record that can be restored. Confirm its type and ID first. For an earlier value on an existing record, use [Process history](/troubleshooting/version-history-and-auditing/).
- **[Support](/platform/general/support/)** — [suggest a product change](/platform/general/support/#suggest-a-product-change), find a ticket, report a problem or inspect application logs if you have access.

## Worked example — a colleague needs to change Supplier

A colleague says, “I can see the purchases, but I can't change Supplier.” Ask what they want to change before requesting another role.

- **The choices on the form.** Open **Administration** > **Designer** and locate **Practice purchase request**. To change the fixed choices in the [Quick start example](/quick-start/connect-your-data/), the colleague needs Designer access and permission to edit that design. If a live list reads from another system, check its source first.
- **The supplier on one request.** Open that ID on the dashboard. Check [process access](/platform/designer/#security), the [active form and its owner](/platform/designer/forms/owners/) and whether the field is editable. A completed practice request is read-only.
- **The column in the register.** Open the dashboard and select **Edit current page**. Inspect the [List widget's columns](/platform/pages/list/#list-view-fields). A page editor can change which fields appear without changing the saved answers.

**Check the result.** The colleague should be able to reach the specific design, record or widget they need. Each task has a different access check. Giving someone a wider workspace role can still leave the original problem unresolved.

## If an entry is missing

An administrator can check [the account's primary role](/platform/users-groups/#view-and-edit-existing-user-details) and group membership. For example, **Design business process** provides access to Designer, **Manage datasources** covers connections, and **Developer** covers custom widgets. For portal administration, look for **Manage portals** on a user or **Manage partners** on a group. For tickets, check **Support**. See [workspace roles](/security/workspace-security/#security-privileges-by-role). Ask for the tool and task you need. If Designer opens but one draft is missing, check the [process administrators](/security/workspace-security/#process-administrators) for that design.

[Find your workspace pages](/platform/general/) · [Open the Quick action menu](/platform/general/quickaction/) · [Get help](/platform/general/help/)
