---
title: "Update user property"
weight: 4
typora-root-url: ..\..\..\..\..\static
---

## Introduction

**Update user property** writes a value to a user's profile. Use it when someone deliberately changes their contact details, for example their phone number. If you only want a phone number on a purchase request, use [Get user property](/platform/rules/users/get-user-property/) instead.

## When to use

A requester may supply a temporary number for one delivery or change the number colleagues should use in future. Store a temporary number on the request. Offer a separate **Update my phone** action for a profile change.

## Before getting started

**Who can run the update?** The permissions of the person running the rule determine whose profile can change.

| Signed-in user | Which profile can they update? |
| --- | --- |
| End user | Only their own profile |
| Administrator | Their own profile or any other user's profile |

Selecting someone in a User picker does not grant permission to update that person. For self-service, choose **Current user**. Reserve actions that update someone else's profile for administrators.

Open a test process in **Administration > Designer** with permission to edit it. Use a dedicated test account and record its original phone number so you can restore it.

Add a [Text box](/platform/controls/input/textbox/) called **New phone** and a [Button](/platform/controls/actions/button/) called **Update my phone**. Use **Current user** for this example. You only need a User picker to choose another account.

> **Check the target before testing.** A profile change can affect other processes that read the same property. Use a dedicated button. Avoid attaching the action to the process or to fields that may change repeatedly.

## How to get started

1. Select **Update my phone** and choose **Add a rule > Users > Update user property**. Set **Title** to **Change my profile phone**.
2. Choose **Current user** under **User profile source**.
3. In **Field or text**, select **New phone**. Under **User property to update**, select **Phone number**.
4. Use [Edit conditions](/platform/rules/general/conditions/) to require a non-empty **New phone**. Check any other rules on the button before enabling it.
5. Select **OK** to keep the rule or **Close** to discard it.

![Current user and Phone number selected with a fixed demonstration number in Field or text.](/images/user-rule-update.jpg)

*Designer also accepts fixed text. A fixed number would be reused each time the action runs. Select the New phone field so each user supplies their own number.*

### Check the result independently

In an authorised test, enter a different test number, confirm the account and use **Update my phone** once. Read **Phone number** back into a separate **Saved phone** field with [Get user property](/platform/rules/users/get-user-property/) on another button. Check it matches the intended number, then restore and verify the original value.

If the saved number is unchanged, check the signed-in user's role and the target account first. Then check the condition, source and property. Seeing the number in **New phone** only proves it was entered on the form.

### Target an account in a picker

For an administrator updating another person's profile, choose **User picker field**. Under **Pick a user field**, select a [User picker](/platform/controls/input/user-picker/) set to **Single**. Require a selection and have the operator confirm the person's identity and new value before updating.

![User picker field selected, revealing Pick a user field for the account to update.](/images/user-rule-update-source.jpg)

*The picker identifies the account. Field or text supplies the replacement value.*

For example, Avery selects Casey in the picker. If Avery is an end user, Avery cannot change Casey's phone number. If Avery is an administrator, Avery can update Casey's profile. With **Current user**, the target is Avery in both cases.

Use **+** for another property and give it a separate source field. The bin beside a row removes the mapping. Check the choices in **User property to update** for your workspace. A property available to Get may be absent from Update.

### Set identifiers after portal creation

In [subcontractor onboarding](/platform/portals/automate-onboarding/#update-the-portal-account), the portal rule returns the organisation's **partner account**. Use that result as the target and the approved subcontractor code as the value. Run the update with the required permissions after confirming successful creation and a valid returned account. Choosing **Current user** would target the person running the rule. The organisation's subaccounts inherit the identifiers from the portal account.

### Editing, deleting or duplicating rules

Select the button and open **Rules**. Select the rule title to edit it. Use the switch to disable it, the copy icon to duplicate it or the bin to delete it. Keep copies disabled until you have checked the target account, property and conditions.

### User tip ![Target icon](/images/05.png)

If two [profile attributes](/platform/users-groups/#modify-profile-attributes) have similar names, confirm the correct one with the administrator. Check one mapping at a time before combining them.

### What’s next ![Idea icon](/images/18.png)

Review [how to prevent infinite loops](/platform/rules/general/multiple-rules/#prevent-infinite-loops) before adding any rule that writes back to **New phone**. See [User rules](/platform/rules/users/) for the other actions.
