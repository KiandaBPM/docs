---
title: "Lookup user by property"
weight: 2
typora-root-url: ..\..\..\..\..\static
---

## Introduction

Use **Lookup user by property** to turn a value such as a reviewer's email address into a selection in a **User picker**. For a purchase request, the buyer enters an address in **Reviewer email** and checks the account returned in **Reviewer**.

## When to use

Choose **Person** for an individual, **Group** for a group or **Partner** for an existing partner. Choose a property that identifies the intended match and make sure the destination picker accepts that type. If you already have the person selected, [Get user property](/platform/rules/users/get-user-property/) reads their details.

## Before getting started

Open a test process in **Administration > Designer** with permission to edit it. Choose one eligible test account with a unique email address. Keep assignment, notification and profile update rules disabled while checking the result.

- Add a [Text box](/platform/controls/input/textbox/) called **Reviewer email**.
- Add a [User picker](/platform/controls/input/user-picker/) called **Reviewer**. Choose **Users**, set **Selection mode** to **Single** and **Default to current user** to **No**. If you restrict selection to a group, check that the group includes the test account.
- Add a [Button](/platform/controls/actions/button/) called **Find reviewer**.

## How to get started

1. Select **Find reviewer** and choose **Add a rule > Users > Lookup user by property**. Set **Title** to **Find reviewer by email**.
2. Set **Type of user** to **Person** and **User property to locate user by** to **Email**.
3. In **Field value or text**, select **Reviewer email**. A fixed address is useful for a one-off check. Choose the field for a search that changes with the request.
4. In **User field to store lookup result**, select **Reviewer**.
5. Use [Edit conditions](/platform/rules/general/conditions/) to run the lookup only when **Reviewer email** has a value. Select **OK** to keep the rule or **Close** to discard it.

![Lookup editor with Person and Email selected, reviewer@example.org as fixed text and the result picker still to select.](/images/user-rule-lookup.jpg)

*Designer shows a fixed example address. For the purchase request, replace it with the Reviewer email field and select Reviewer on the right.*

### Check the account before using it

**If an email matches no account, the lookup clears the Single User picker.** Try these searches in order on the same form. Use test accounts you control in place of the fictional addresses.

| Reviewer email | Expected result in Reviewer |
| --- | --- |
| `reviewer@example.org` | Casey Example is selected. |
| `missing@example.org` | The picker is empty. Casey is removed. |
| `second@example.org` | Robin Example is selected. |

**What if the buyer deletes the email?** The condition in step 5 skips the lookup when the input is blank. The rule never runs, so it cannot clear Robin's selection. Handle blank input separately and require a verified account before assigning the request.

If the picker is empty, check the address and the test account's eligibility. If you also copied the reviewer's name into a Text box, check that field separately before printing a document.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/user-rule-reviewer.gif">
  <img src="/images/user-rule-reviewer-still.png" alt="The sample email identifies Casey Example in the Reviewer picker. A separate Get user property rule copies Display Name to the Reviewer name text field." style="max-width:100%;height:auto">
</picture>

*Illustrated example with a unique match. Lookup fills the picker. A separate Get rule supplies the name for a document.* [Replay the GIF](/images/user-rule-reviewer.gif) · [View the still](/images/user-rule-reviewer-still.png)

### Search by another property

Check **User property to locate user by** for choices such as **Display Name**, **Phone number**, **UserId** or **Partner main contact email**. An administrator can also define [profile attributes](/platform/users-groups/#modify-profile-attributes).

For a training request, a [List](/platform/controls/input/list/) supplies **Cork**. Choose the **Location** profile attribute and select the list under **Field value or text**. Suppose two trainers match and Kianda returns Casey Example first, then Robin Example.

| Trainer picker selection mode | What the picker displays |
| --- | --- |
| **Single** | Only the first match, Casey Example |
| **Multiple** | Both matches, Casey Example and Robin Example |

**Single** limits what you see. It does not mean only one trainer matched. If one specific person must run the course, search by a unique value or let the requester select the trainer. If you need the team, use **Multiple** and check the [selection limit](/platform/controls/input/user-picker/#allow-up-to-two-reviewers).

### Editing, deleting or duplicating rules

Select the button and open **Rules**. Select the rule title to edit it. Use the switch to disable it, the copy icon to duplicate it or the bin to delete it. On a copy, check the search property and the destination picker.

### User tip ![Target icon](/images/05.png)

If the buyer starts with an employee code, follow the [directory example](/platform/controls/input/user-picker/#example-of-user-picker-use-with-find-items-and-lookup-user-rules) to retrieve the email first. Check that intermediate email before troubleshooting the picker.

### What’s next ![Idea icon](/images/18.png)

Use [Get user property](/platform/rules/users/get-user-property/#read-a-selected-reviewers-name) to copy the selected reviewer's name. Configure [Assign form](/platform/rules/workflow/assign-form/) separately if the reviewer needs to take action.
