---
title: "Create a group"
typora-root-url: ..\..\..\..\..\static
---

## When to use

Use **Create a group** once when a project needs a new SharePoint group. For example, a site owner wants a group called **Atlas reviewers** for people who review purchase documents. If the group already exists, confirm its purpose and [add the reviewer](/platform/rules/sharepoint/add-a-user-to-a-group/) directly.

## Before you get started

Confirm the site and proposed group title with the owner. Check that the [connection](/platform/connectors/sharepoint/) has permission to create a SharePoint group there. Use an isolated site and restrict the setup step to authorised operators.

In **Administration > Designer**, open the project setup form. Add two [Text boxes](/platform/controls/input/textbox/) for the inputs below, read-only output fields called **Created group title** and **Created group ID**, and a **Group message** field. Add a dedicated [Button](/platform/controls/actions/button/) called **Create reviewers**.

## How to use

1. Select **Create reviewers**, then **Add a rule > SharePoint > Create a group**.
2. Enter `Create project reviewers` in **Title** and select the SharePoint data source for the test site. The rule title is the label you see in Designer.
3. Select the form fields under **Group title field** and **Group description field**. Supply the example values through the form.

| Rule input | Form field | Example form value |
| --- | --- | --- |
| Group title field | Group title | Atlas reviewers |
| Group description field | Group description | Reviews purchase documents for Project Atlas |

![The selected SharePoint connection and the two selectors for the group title and description.](/images/sp-guide-create.jpg)

*Choose the fields that contain the approved group name and its purpose.*

### Keep the returned title and ID

1. In **Edit conditions**, require approval for setup and a populated group title. Keep this rule off process load and routine approvals so reopening a request cannot create another group.
2. Expand **On success mapping**. Under **Form field**, choose **Created group title**. On the right, under **Group properties**, choose **Group Title**. Use **Add mapping** to pair **Created group ID** with **Group Id**.
3. In **On error mapping**, map `Check the group with the site owner` to **Group message**. Select **OK** and save the design.

![Group properties returns Group Title and Group Id after group creation.](/images/sp-guide-createfields.jpg)

*Keep Group Id for reference. Membership rules ask for the group title.*

**Check the result.** In an approved test, enter the title and description and choose **Create reviewers** once. Check the returned values against the group in SharePoint. Ask the site owner to verify the group's permissions on the intended library before adding anyone.

### User tip ![Target icon](/images/05.png)

If the result is unclear, check whether the group now exists before retrying. Verify the site, title and permission to create groups. An existing group with the expected name may already serve another purpose.

## What's next  ![Idea icon](/images/18.png)

[Find a user](/platform/rules/sharepoint/find-a-user/) on this site, then [add a user to the group](/platform/rules/sharepoint/add-a-user-to-a-group/) using its confirmed title.
