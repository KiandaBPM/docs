---
title: "Add a user to a group"
typora-root-url: ..\..\..\..\..\static
---

## When to use

**Add a user to a group** adds a SharePoint account to an existing SharePoint group. Choose it when the person should receive the access already associated with that group. Confirm the account, group and intended site before changing membership.

**Example — add a project reviewer**

After a coordinator approves a reviewer for a project, add the reviewer to the agreed project group. Check what that group can access first.

## Before you get started

- Use an isolated [SharePoint connection](/platform/connectors/sharepoint/) with permission to manage the group. Have the site owner confirm the **Atlas reviewers** group and a test reviewer who is not a member. If required, [create the group](/platform/rules/sharepoint/create-a-group/) separately.
- For this workflow, the reviewer needs a Kianda account and a matching SharePoint account. Use the **reviewer's Kianda username or email address** to look up their account in SharePoint. The operator running the rule may be a different person.
- In this example, set [Find a user](/platform/rules/sharepoint/find-a-user/) to **Email** and supply the reviewer's Kianda email address. Check the returned **SharePoint username** and **SharePoint user ID** on the same site as the group. Clear both outputs and any previous approval if the reviewer changes.
- In **Administration > Designer**, restrict the approval step to authorised operators. Supply **Group title** from the approved project settings. Keep the title and returned ID read-only. Add **Decision**, **Membership result**, **Membership message** and a dedicated [Add reviewer button](/platform/controls/actions/button/).

## How to use

1. Select **Add reviewer**, then **Add a rule > SharePoint > Add a user to a group**.
2. Set **Title** to `Add project reviewer` and choose the connection used for the lookup.
3. Select the two form fields shown below. For example, if a lookup for `reviewer@example.org` returns the SharePoint username `atlas-reviewer` and user ID `17`, pass the field containing `17` to **Username or User Id field**. Use the ID returned for your own test reviewer.

| Rule input | Form field | Example value |
| --- | --- | --- |
| Group title field | Group title | Atlas reviewers |
| Username or User Id field | SharePoint user ID | 17 |

![Add project reviewer with the SharePoint source selected and the two membership inputs ready for selection.](/images/sp-guide-add.jpg)

*Use Group Title from a previous Create a group rule or a verified existing title. If you prefer the username, select the field holding the Username returned by SharePoint.*

### Require approval and check the response

1. Open [Edit conditions](/platform/rules/general/conditions/). Use **And** to require **Decision Equals Add**, **Group title Equals Atlas reviewers** and a populated **SharePoint user ID**. Check the stored decision value in your form. The connection and operator still need the appropriate permissions.
2. Reset **Membership result** and **Membership message** before each attempt. In **On success mapping**, choose **Membership result** on the left and **User Id** under **Group properties** on the right. To record the group too, add a separate output field for **Group Title**.
3. Use **On error mapping** to put `Check group membership` in **Membership message**. Select **OK** and save the design.

![Membership output choices include Group Title, Group Id, Username and User Id.](/images/sp-guide-memberfields.jpg)

*Keep the response separate from the input so you can compare the returned ID with the approved reviewer.*

**Check the result.** First leave **Decision** blank and verify that the action is skipped. For an approved test account, check the name and group again, choose **Add** and select **Add reviewer** once. Ask the owner to check the member list for **Atlas reviewers**. Verify the intended library access separately.

### User tips ![Target icon](/images/05.png)

- If the account is wrong, stop and repeat the lookup. A Kianda profile ID or a list item ID can refer to a different object.
- If the result is unclear, check the current members before retrying. Confirm the exact group title and the connection's permissions. Adding a person here does not move them out of another group.

### What's next  ![Idea icon](/images/18.png)

When the assignment ends, [remove the reviewer from this group](/platform/rules/sharepoint/remove-a-user-from-a-group/).
