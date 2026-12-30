---
title: "Get user profile property"
weight: 1
typora-root-url: ..\..\..\..\..\static
---

## Introduction

Use **Get user property** to copy a value from a profile into a form. For example, the person raising a purchase request can fill **Requested by** with their display name. The profile stays unchanged.

## When to use

| Whose details do you need? | **User profile source** | What else do you need? |
| --- | --- | --- |
| The person using the form now | **Current user** | A destination field |
| A reviewer already selected on the form | **Defined in a user picker field** | A User picker for the source and a separate destination field |

If all you have is an email address, [look up the account](/platform/rules/users/lookup-user-by-property/) first. To change the profile itself, see [Update user property](/platform/rules/users/update-user-property/).

## Before getting started

Open a test process in **Administration > Designer** with permission to edit it. Add a [Text box](/platform/controls/input/textbox/) called **Requested by** and a [Button](/platform/controls/actions/button/) called **Use my name**. For **Current user**, you can leave the User picker out.

## How to get started

1. Select **Use my name**. Choose **Add a rule > Users > Get user property**. Set **Title** to **Fill requester name**.
2. Under **User profile source**, choose **Current user**.
3. In **Field to store user profile property**, select **Requested by**. In **User profile property**, select **Display Name**.
4. If the requester's name should stay in place once filled, use [Edit conditions](/platform/rules/general/conditions/) to run the rule only when **Requested by** is empty.
5. Select **OK** to keep the rule or **Close** to discard it.

![Current user selected, with Requested by as the destination and Display Name as the property.](/images/user-rule-get-name.jpg)

*The destination appears on the left. The value comes from the profile property on the right.*

In an isolated test, select **Use my name** with **Requested by** empty. Check that the value matches the signed-in test user's display name. A later approver is a different current user. Avoid refilling the original requester on every load.

### Read a selected reviewer's name

Add a **Reviewer** [User picker](/platform/controls/input/user-picker/) set to **Single** and a **Reviewer name** Text box. On a separate **Read reviewer** button, add **Get user property**.

1. Choose **Defined in a user picker field**. Under **Pick a user field**, select **Reviewer**.
2. Map **Display Name** to **Reviewer name**. Add a condition that **Reviewer** has a value, then select **OK**.
3. Choose a test reviewer different from the signed-in user. Select **Read reviewer** and check that **Reviewer name** shows the selected person. If your own name appears, recheck **User profile source**.

![Defined in a user picker field selected, revealing Pick a user field.](/images/user-rule-get-source.jpg)

*Choose the picker that holds the account here. The destination for the name is a separate field.*

### Read more than one property

Use **+** for another mapping, for example **Email** into **Reviewer contact**. The bin beside a row removes that mapping. If a value is missing, check the selected profile has a value and confirm the exact [profile attribute](/platform/users-groups/#modify-profile-attributes) with an administrator.

### Editing, deleting or duplicating rules

Select the button and open **Rules**. Select the rule title to edit it. Use the switch to disable it, the copy icon to duplicate it or the bin to delete it. On a copy, check the user source and give each property its own destination.

### User tip ![Target icon](/images/05.png)

Keep the lookup email and the email returned from the profile in separate fields. Writing a result back into the search field can [trigger the lookup again](/platform/rules/general/multiple-rules/#prevent-infinite-loops).

### What’s next ![Idea icon](/images/18.png)

Use the account in **Reviewer** to [assign the next form](/platform/rules/workflow/assign-form/). Return to [User rules](/platform/rules/users/) to compare the four actions.
