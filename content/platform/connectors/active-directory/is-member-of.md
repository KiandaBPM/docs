---
title: "Check Active Directory group membership"
linkTitle: "2. Check group membership"
weight: 2
typora-root-url: ..\..\..\..\static
description: "Pass a verified user and a group to IsMemberOf. Distinguish a confirmed member, a non-member and an unanswered check before routing a request."
---

**IsMemberOf** asks Active Directory whether a particular user belongs to a particular group. For example, the materials team wants to know whether Alex already belongs to **Quality Reviewers** before raising a request to add Alex.

## When to use

Use this check for one account and group at a time. It leaves the membership unchanged. To maintain a whole Kianda team from a directory source, use [Group sync](/platform/connectors/active-directory/#ad-use-case-example---user-synchronisation). To control who can open or act on a Kianda record, configure [process security](/security/process-level-security/).

## Before you get started

Ask the directory owner for a training group, a confirmed direct member and a confirmed non-member. Use a [read-only connection](/platform/connectors/active-directory/#user-account-for-the-connection). If the real team uses nested groups, include an indirect member in a separate test. Agree how your process should treat that result.

Start with [FindUsers](/platform/connectors/active-directory/find-users/). Carry forward the verified account name and distinguished name from a single match. In the example the account is `amurphy`. Keep the requested account separate from the person operating the form.

## How to get started

1. In [Designer](/platform/designer/), add a **Check membership** button and read-only **Membership result** and **Check message** fields. Use a fixed test group approved by the directory owner.
2. Put [Set form field](/platform/rules/data/set-form-field/) first to clear both outputs. Clear them whenever the person or group changes too. An empty result means **unchecked**.
3. Choose **Add a rule > Data > Find items** for the read. Under **Select data source**, expand the Active Directory connection and select **IsMemberOf**. Kianda recognises the remote function. Supply its parameters from the form or a fixed value.
4. Under **Edit conditions**, require one verified match for the current request and a known group. Map the inputs shown for the function. Confirm the account and group formats with the directory owner.

| Function input | Value for this example |
| --- | --- |
| User | The corresponding identity from the verified row. For an account-name input use `amurphy`. For a DN input use the returned distinguished name. |
| Group | The approved **Quality Reviewers** group in the format shown by the picker. Keep this value under the designer’s control. |

In the results mapping, select **Membership result** as the destination and the function’s membership value as the source. Use [On error mapping](/platform/rules/general/mappings/#on-error-mapping) to put `Membership check unavailable` in **Check message**. Save the design.

## Active Directory functions

### Decide what happens next

Run the check with the known member, then the non-member. Compare the returned values before writing conditions. Use the actual values your connection returns. The labels below are suggested messages for the form.

| Evidence | Display | Next step |
| --- | --- | --- |
| Confirmed membership | Already a member | Skip the request to add the person. Continue any separate review checks. |
| Confirmed non-membership | Membership required | Offer an access request for approval. |
| Missing result, error or a change of identity | Check required | Stop this branch. Resolve the cause and check again. |

**Test the distinction.** Run the known member first. Change the requested logon to an unknown one. The earlier positive result must disappear and the membership rule must skip. A successful call can return a negative answer. A failed call gives you no answer. Base the branch on the returned membership value. The fact that the call succeeded is insufficient.

If membership changes are part of your process, use a separate restricted action after approval. **AddUserToGroup** and **RemoveUserFromGroup** take the group name and the user’s `sAMAccountName` and `distinguishedName`. Confirm the target again before the change, then run **IsMemberOf** to verify the result. A form field alone cannot authorise the operation.

<a id="whats-next-idea-iconimages18png"></a>

### What’s next

[Practise the decision](/platform/connectors/active-directory/#try-a-review-request) or [update an approved user attribute](/platform/connectors/active-directory/update-user/).
