---
title: "Reset permissions"
typora-root-url: ..\..\..\..\..\static
---

**Reset an item permissions** changes permissions on a selected SharePoint resource. Identify the scope first. A site, a list and a single list item cover different amounts of information. Then identify the user or group, the access level and whether existing permissions should remain.

Use the smallest scope that meets the need. Verify the effect on existing permissions before considering a replacement operation.

**Example — share a single task**

Give one reviewer **Read** access to one inspection task. Target that item and check the recipient and access level separately before running the rule.

## When to use

Use this rule to change access to a SharePoint site, list or individual item. If the person should have the same access as an existing group, first check what that group can see. [Add a user to a group](/platform/rules/sharepoint/add-a-user-to-a-group/) changes membership across the group's resources.

## Before you get started

- Use an isolated test site. Ask the site owner to confirm that the [SharePoint connection](/platform/connectors/sharepoint/) can manage permissions on the target. Record the current access and inheritance so the owner can check the result.
- With **Administrator** or **Design business process** access, open the test process in **Administration > Designer**. Restrict the action to authorised operators. Use verified values for the target, recipient and permission level.
- Look up the reviewer by their Kianda email address on the target SharePoint site. Prepare three fields for the permission rule. **List name** contains `Tasks`, **Task ID** contains `42` and **Reviewer ID** contains the SharePoint user ID returned by [Find a user](/platform/rules/sharepoint/find-a-user/) for the same site. Confirm the account before granting access.

## How to use

1. Select the button for the approved access request. Choose **Add a rule > SharePoint > Reset an item permissions**. Give the rule a **Title** and select the SharePoint data source for the test site.
2. Select **Item** under **Item type**. In **Item id field** choose **Task ID**. In **List title field** choose **List name**. Verify that item 42 in Tasks is the intended inspection.
3. Choose **Add to existing** under **Existing permissions**. Leave **Replace existing** for a separately reviewed change. Replacing access could remove permissions that others rely on.
4. Under **Input mapping**, select **Add mapping**. Set **User or Group id** to **Reviewer ID** and **Permission level** to **Read**. For a group, verify its SharePoint group ID and membership first.
5. Use [Edit conditions](/platform/rules/general/conditions/) to require the approved request and populated fields. Use [On error mapping](/platform/rules/general/mappings/) to flag a failed request for review. Select **OK**.

![Item type set to Item and Existing permissions set to Add to existing.](/images/sp-item-options.jpg)

*Item limits the target to a single list entry. The recipient goes in Input mapping.*

### Choose the scope

| Item type | Fields shown | Check before running |
| --- | --- | --- |
| **Site** | **Site relative url field** | Confirm the intended site and the relative path accepted by your connection. |
| **List** | **List relative url field** | Confirm the path for the whole list. This scope is wider than one task. |
| **Item** | **Item id field** and **List title field** | Match the ID to the list on the selected site. The same number can identify a different item in another list. |

If the site or list path is uncertain, stop and check a known working configuration with the site owner. Avoid guessing from the address of a list view.

### Choose a permission level

For this example, the reviewer only needs to read the task. The selector also offers **View Only**, **Contribute**, **Edit**, **Design**, **Full Control**, **Approve**, **Manage Hierarchy**, **Restricted Read** and **Restricted Interfaces for Translation**. Check the rights attached to the level on the target site. Use the least access that lets the person complete the task.

### Check the result

On the test site, compare the effective access for the reviewer, an existing member and an unrelated item before and after the authorised test. If the reviewer can already edit through a group, adding **Read** does not establish read-only access. Review [SharePoint permission levels and inheritance](https://learn.microsoft.com/en-us/sharePoint/understanding-permission-levels) with the site owner.

### User tip ![Target icon](/images/05.png)

If access differs from the request, check the selected site, list title, item ID and recipient ID first. Ask the owner to check inherited and group access before changing the rule. Avoid switching to **Replace existing** as a troubleshooting step.

## What's next  ![Idea icon](/images/18.png)

Return to [SharePoint rules](/platform/rules/sharepoint/) or check [how to order multiple rules](/platform/rules/general/multiple-rules/) on the same button.
