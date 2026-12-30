---
title: "Find a user"
typora-root-url: ..\..\..\..\..\static
---

## When to use

Use **Find a user** when you know a reviewer's email address but need their SharePoint **Username** or **User Id**. For example, before granting access to the Atlas documents, check which account belongs to the reviewer. Looking up the person leaves group membership unchanged.

For a **Kianda** User picker, use [Lookup user by property](/platform/rules/users/lookup-user-by-property/).

## Before you get started

Ask the site owner for a test account that the [SharePoint connection](/platform/connectors/sharepoint/) can find. Use the same site as the intended **Atlas reviewers** group. In **Administration > Designer**, open a test form and add the following fields.

| Field | Purpose |
| --- | --- |
| **Contact email** | Enter the approved test address. In the example this field is in **Supplier details**. |
| **SharePoint username** | Display the account returned by SharePoint. |
| **SharePoint user ID** | Keep the returned identifier for a later group rule. |
| **Lookup message** | Show a reported error separately from the account details. |

Use [Text boxes](/platform/controls/input/textbox/) for these values and make the three outputs read-only for the operator. Add a [Button](/platform/controls/actions/button/) called **Check user**.

## How to use

1. Use [Set form field](/platform/rules/data/set-form-field/) to clear the three outputs when **Contact email** changes and again as the first rule on **Check user**. Reset any earlier approval for that person. Keep the reset separate from the input so the rules cannot trigger each other in a loop.
2. Select **Check user**, then **Add a rule > SharePoint > Find a user**. Enter `Find reviewer by email` as the rule **Title**.
3. Under **Select a SharePoint data source**, choose the connection. Set **Find user by** to **Email**. Under **Search term field**, select **Contact email**. Use **Edit conditions** to run the search only when an address is present.

![Find user by is set to Email. The Search term field points to Contact email under Supplier details.](/images/sp-guide-search.jpg)

*Use Display name for a known name, Email for an address or Id for a known SharePoint user ID. Change the search field to match your choice.*

### Return the account to the form

Expand **On success mapping**. Select **Add mapping** for each value. Choose the receiving form field on the left and the property under **List properties** on the right.

| Form field | Data source field or text |
| --- | --- |
| SharePoint username | Username |
| SharePoint user ID | User Id |

![The List properties menu in Find a user offers Username and User Id.](/images/sp-guide-findfields.jpg)

*The group rule can use either returned value. This exercise uses User Id.*

Under **On error mapping**, choose **Lookup message** and enter `Could not check the account` under **Error message or text**. Confirm with **OK**. Save the design and test the lookup on its own.

**Check the result.** Enter the approved test address and choose **Check user**. Verify the username and ID with the site owner. Now change the address. Both earlier results should disappear before the next search. If they remain, check the reset rule on **Contact email**.

### User tip ![Target icon](/images/05.png)

If there is no verified account, stop before changing any membership. Check the email, the selected site and the search option. If the rule reports an error, check the connection and use the [error mapping](/platform/rules/general/mappings/) to diagnose it in a private test. A blank message alone does not confirm a match.

### What's next  ![Idea icon](/images/18.png)

Confirm the group title with the owner, then [add the reviewer](/platform/rules/sharepoint/add-a-user-to-a-group/). If the group is missing, see [Create a group](/platform/rules/sharepoint/create-a-group/).
