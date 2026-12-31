---
title: "SharePoint rules"
weight: 9
typora-root-url: ..\..\..\..\..\static
---

**SharePoint rules** let a Kianda process create sites or lists, work with documents and attachments, and manage users, groups or permissions through a configured connection. Choose a rule according to the object you need to change.

For individual rows in an existing SharePoint list, use **Data** rules to create, find, update or delete items. Group membership and permissions are separate. Check which resources a group can access before adding people to it.

**Example — give a project reviewer access**

A project coordinator needs to give a reviewer access to the Atlas project's documents. First identify the person in SharePoint, then check the group and its permissions. Make adding or removing a member a separate, deliberate action.

## Before getting started

Use a [SharePoint connection](/platform/connectors/sharepoint/) to an isolated test site. Agree a test account and a SharePoint group with the site owner. Confirm the connection can carry out the intended operation. Limit the process step to authorised operators.

| If the job is to… | Choose… |
| --- | --- |
| Work with items in an existing list | **Data** → [Create item](/platform/rules/data/create-item/), [Find items](/platform/rules/data/find-items/), [Update item](/platform/rules/data/update-item/) or [Delete item](/platform/rules/data/delete-item/) |
| Upload a PDF or take a site photo | **File** → [Save location and metadata](/platform/connectors/sharepoint/#store-quotes-and-site-photos) |
| Find a Kianda account for a User picker | **Users** → [Lookup user by property](/platform/rules/users/lookup-user-by-property/) |
| Find a SharePoint user or manage a group | **SharePoint** → choose a rule below |

## Getting started with SharePoint rules

In **Administration > Designer**, open the process and select the field or button that will trigger the rule. Choose **Add a rule > SharePoint**.

![The ten SharePoint rules in Designer, from Create a list to Create anonymous link.](/images/sp-guide-menu.jpg)

### Give a reviewer access through a group

1. Check with the site owner whether **Atlas reviewers** already exists and what it can access. Use [Create a group](/platform/rules/sharepoint/create-a-group/) only if you need a new SharePoint group.
2. Start with the reviewer's Kianda username or email address. In this example, use [Find a user](/platform/rules/sharepoint/find-a-user/) to look up their Kianda email address in SharePoint. Verify the returned **Username** and keep the **User Id**.
3. When the request is approved, use [Add a user to a group](/platform/rules/sharepoint/add-a-user-to-a-group/) with the group title and the returned SharePoint **User Id**. Check the membership in SharePoint.
4. When the assignment ends, verify the membership again and use [Remove a user from a group](/platform/rules/sharepoint/remove-a-user-from-a-group/). Review any remaining access separately.

![Create a group returns Group Title, for example Atlas reviewers. Find a user returns User Id, for example 17. These values identify the membership.](/images/sp-guide-pair.svg)

*Use the title of an existing group or the Group Title returned when creating one. Keep the same site throughout.*

### Choose a site or file operation

| Rule | When to use it |
| --- | --- |
| [Create a site](/platform/rules/sharepoint/create-a-site/) | Provision a site for a project. |
| [Create a list](/platform/rules/sharepoint/create-a-list/) | Add a list to a site before you put items in it. |
| [Get attachments](/platform/rules/sharepoint/get-attachments/) | Read files attached to a SharePoint list item. |
| [Check in / out an item](/platform/rules/sharepoint/check-in-out-an-item/) | Manage check-out and check-in for a document. |
| [Reset an item permissions](/platform/rules/sharepoint/reset-an-item-permissions/) | Review how to reset permissions on the selected item. Check the impact with the site owner first. |
| [Create anonymous link](/platform/rules/sharepoint/create-anonymous-link/) | Share a permitted file through an anonymous link only when that audience is intended and site policy allows it. |

### What's next  ![Idea icon](/images/18.png)

Try [Find a user](/platform/rules/sharepoint/find-a-user/) on its own first. If you need a task, a quote and site photos on the same purchase request, follow the [SharePoint connector example](/platform/connectors/sharepoint/).
