---
title: "User rules"
weight: 4
typora-root-url: ..\..\..\..\..\static
---

## Introduction

**User rules** connect form data with people and organisations. Use a lookup to find an account, read a profile property to copy a value into the form, or update a property when the change should apply to the person's profile.

These rules work with Kianda accounts. If the information belongs to an external directory, use a [Data rule with the Active Directory connector](/platform/connectors/active-directory/#active-directory-remote-procedures). For example, **Update user property** changes a Kianda profile and **UpdateUser** changes an AD account.

For [subcontractor onboarding](/platform/portals/automate-onboarding/), use **Update user property** to store the organisation’s identifiers on the portal account returned by the portal rule.

Decide whether the next step needs the user selection itself or a value such as a name or email address.

**Example — find a reviewer and display their name**

A buyer knows a reviewer's email address. The purchase request needs a **User picker** to identify the reviewer and a **Text box** to print their name. Use **Lookup user by property** to find the account, then **Get user property** to copy its display name.

| Task | Rule | Result |
| --- | --- | --- |
| Find an account from an email address | [Lookup user by property](/platform/rules/users/lookup-user-by-property/) | A User picker on the form |
| Show a profile value for someone you already know | [Get user property](/platform/rules/users/get-user-property/) | A field on the form |
| Change a phone number on an account | [Update user property](/platform/rules/users/update-user-property/) | Your own profile, or any profile for admins |
| Invite a supplier in an existing partner flow | [Invite partner](/platform/rules/users/invite-partner/) | An email or a link stored in a field |

![Get copies Display Name from a profile to Requested by on the form. Update writes New phone from the form to Phone number on a profile.](/images/user-rule-direction.svg)

*Illustration of the two directions. If you only need a name on a document, choose Get.*

## Getting started with User rules

Open a test process in **Administration > Designer** as an administrator or a user with **Design business process** access. Select the form, field or process that should trigger the action. For the examples, select a [Button](/platform/controls/actions/button/) on the form and open **Add a rule > Users**.

![Users menu showing Get user property, Lookup user by property, Invite partner and Update user property.](/images/user-rule-menu.jpg)

*Designer lists the read action as Get user property.*

Choose [when the rule runs](/platform/rules/general/multiple-rules/#what-runs-first). A process rule runs on load, a form rule on submission, a field rule when its value changes and a button rule when clicked. Use a separate button for a profile change or invitation so someone can check the details first.

### Find a reviewer for a purchase

1. Add a **Reviewer email** Text box and a **Reviewer** [User picker](/platform/controls/input/user-picker/) set to **Single**. Use **Lookup user by property** to find one person by **Email**.
2. Check the account in **Reviewer**. If the email matches no account, the lookup clears the picker. Once you have a match, use **Get user property** with that picker as the source. Copy **Display Name** into a separate **Reviewer name** Text box.
3. To give that person the next form, configure [Assign form](/platform/rules/workflow/assign-form/) with the picker. A name in a Text box cannot assign the form.

> **Prevent infinite loops.** Changing a field can run rules attached to it. Keep the lookup input separate from the results. If a rule on the result writes back to the input, the two rules can keep triggering each other. Kianda does not prevent this automatically. Check the [rule chain](/platform/rules/general/multiple-rules/#prevent-infinite-loops) before testing.

### What's next  ![Idea icon](/images/18.png)

Start with [Lookup user by property](/platform/rules/users/lookup-user-by-property/) if you have an email address. Go straight to [Get user property](/platform/rules/users/get-user-property/) if the reviewer is already selected.
