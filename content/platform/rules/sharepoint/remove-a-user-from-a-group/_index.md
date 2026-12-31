---
title: "Remove a user from a group"
typora-root-url: ..\..\..\..\..\static
---

## When to use

**Remove a user from a group** ends one SharePoint group membership. The account still exists. Other group memberships and direct permissions may still give the person access. Check which group supplies the access you intend to change.

**Example — end a project assignment**

At the end of the Atlas assignment, remove one reviewer from **Atlas reviewers** and check access to the project separately.

## Before you get started

1. Ask the site owner to confirm that the test reviewer currently belongs to **Atlas reviewers**. Agree how to restore the membership if needed. Use an isolated test site and a [SharePoint connection](/platform/connectors/sharepoint/) authorised to manage that group.
2. Run [Find a user](/platform/rules/sharepoint/find-a-user/) on the same site. Compare the returned username and ID with the member to be removed. Reset the result and confirmation whenever the selected person or group changes.
3. In **Administration > Designer**, restrict this step to authorised operators. Show the confirmed **Group title**, **SharePoint username** and **SharePoint user ID** as read-only values. Add fields for **Decision**, **Removed user ID** and **Membership message**. Provide a separate [Remove reviewer button](/platform/controls/actions/button/).

## How to use

1. Select **Remove reviewer**, then **Add a rule > SharePoint > Remove a user from a group**. Set **Title** to `Remove project reviewer`.
2. Choose the same SharePoint connection. Set **Group title field** to **Group title** and **Username or User Id field** to **SharePoint user ID**.

![Remove project reviewer has a SharePoint source, Group title field and Username or User Id field.](/images/sp-guide-remove.jpg)

*For the example membership, supply Atlas reviewers and the ID returned by Find a user.*

![The membership inputs are the group title Atlas reviewers and the SharePoint user ID 17. The numeric group ID is separate.](/images/sp-guide-pair.svg)

### Confirm the person and group

1. In [Edit conditions](/platform/rules/general/conditions/), use **And** to require **Decision Equals Remove**, **Group title Equals Atlas reviewers** and a populated **SharePoint user ID**. Leave the decision blank by default. Keep removal off the lookup and any form load event.
2. Clear the two response fields before this attempt. In **On success mapping**, map **User Id** to **Removed user ID**. To capture the group, map **Group Title** to a separate form field. The other available properties are **Group Id** and **Username**.
3. In **On error mapping**, map `Check the current members` to **Membership message**. Select **OK** and save the design.

**Check the result.** With approval for the test change, verify the displayed person and group, select **Remove** and choose **Remove reviewer** once. Compare the returned ID with the intended reviewer. In SharePoint, check that this member is absent and another known member remains. If the response is unclear, check the member list before retrying.

### User tip ![Target icon](/images/05.png)

If the reviewer can still open a document, ask the site owner to check other groups and direct sharing. See Microsoft's [guidance on SharePoint sharing and permissions](https://learn.microsoft.com/en-us/sharepoint/modern-experience-sharing-permissions). Avoid resetting an item's permissions to resolve one person's membership.

## What's next  ![Idea icon](/images/18.png)

If the wrong membership was removed, notify the site owner. After they confirm the correction, [add the intended member back](/platform/rules/sharepoint/add-a-user-to-a-group/) and recheck the group.
