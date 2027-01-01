---
title: "Invite partner"
weight: 3
typora-root-url: ..\..\..\..\..\static
---

## Introduction

Use this guide if you maintain an existing workflow that uses **Invite partner**. For a new subcontractor portal, start with [Administration > Portals](/platform/portals/b2b-portals/) or [create a portal from a template after approval](/platform/portals/automate-onboarding/).

**Invite partner** gives an external organisation an invitation to a shared process. Decide which process the organisation should use and who should receive the invitation. Kianda can email the invitation or store the invitation link in a form field for separate delivery.

Check the share and its access settings before running the rule. Choosing separate delivery still creates an invitation link.

**Example — invite a supplier**

A buyer invites Birch Supplies to complete a supplier review. The supplier contact receives the invitation for the share intended for that organisation.

## When to use

Choose this rule when an approved contact needs an invitation. To select a partner who already has access, use a [User picker](/platform/controls/input/user-picker/) or [Lookup user by property](/platform/rules/users/lookup-user-by-property/).

## Before getting started

1. Ask the administrator to confirm that the workspace supports this invitation workflow, that the share already exists and that the intended organisation has the right access. If the task is to add a person to an existing portal, [add a subaccount](/platform/portals/partner-profile/#how-to-get-started).
2. Copy the **Title** of the shared process. If the design is **Supplier review** and the share is **Supplier review - Birch**, the value for **Shared process name** must be **Supplier review - Birch**.
3. With permission to edit the test process, open **Administration > Designer**. Add [Text box](/platform/controls/input/textbox/) fields for the seven values below and a separate [Button](/platform/controls/actions/button/) called **Invite supplier**. For link delivery, add an **Invite link** Text box and restrict who can see it.

| Rule setting | Example value in the form field |
| --- | --- |
| **Partner organisation** | Birch Supplies |
| **Shared process name** | Supplier review - Birch |
| **Contact first name** | Alex |
| **Contact last name** | Example |
| **Contact email** | `alex@example.org` |
| **Partner country** | Ireland |
| **Partner city** | Cork |

The address is fictional. Confirm the approved recipient and the exact share with the process owner before using live details.

## How to get started

1. Select **Invite supplier**. Choose **Add a rule > Users > Invite partner** and set **Title** to **Invite approved supplier**.
2. Use [Edit conditions](/platform/rules/general/conditions/) to limit the action to approved requests with the required details. Keep the invitation on a deliberate action so it cannot run each time the form opens.
3. Under **Action**, select the form field for each setting in the table. For **Contact email**, choose the supplier contact's email field. For **Partner logo**, use a File field or a field containing the logo URL if you need a logo.

![Invite partner field mappings with Contact email selected from Supplier details and the help for Partner logo open.](/images/user-rule-invite-mapping.jpg)

*This example shows the contact email mapping. Complete the other fields with the approved supplier details.*

### Choose how to deliver the invitation

![For the Supplier review - Birch share, Yes sends an email and No requires a destination field for the link.](/images/user-rule-delivery.svg)

*Illustration of the two delivery choices for the same shared process.*

**Send invite email? → Yes** sends the invitation to **Contact email** when the rule runs. Check that the address belongs to the intended partner.

![Send invite email set to Yes with Partner account beside it.](/images/user-rule-invite-yes.jpg)

*Yes is selected when you open a new rule.*

**Send invite email? → No** reveals **Field to store invite link**. Select **Invite link**. Arrange for the authorised person to deliver the link privately to the approved contact.

![Send invite email set to No with Field to store invite link and Partner account visible.](/images/user-rule-invite-no.jpg)

*No adds a destination for the link. Treat the link as private.*

If you have set up a partner account in advance, select the User picker that holds it under **Partner account**. Confirm that it identifies the intended partner. For the distinction between an organisation and the people who sign in, see [Portal accounts and subaccounts](/platform/portals/partner-profile/).

> **Choosing No changes delivery. The rule still generates an invitation link when it runs.** To inspect the settings without inviting anyone, select **Close** and leave the rule unapplied. Select **OK** only when you want to keep the configuration.

### Check before sending again

If the contact has no email, check the delivery choice first. For **No**, inspect the selected link field. For **Yes**, verify the address and check the invitation status with the partner administrator. Confirm the share title and existing invitation before retrying to avoid duplicate invitations.

### Editing, deleting or duplicating rules

Select the button and open **Rules**. Select the rule title to edit it. Use the switch to disable it, the copy icon to duplicate it or the bin to delete it. Check for a second enabled invitation on the same action before using a copy.

### User tip ![Target icon](/images/05.png)

Give each share a distinct title. Two suppliers may use the same process design but need different access. Keep the approved share title under the control of the person managing the invitation.

### What’s next ![Idea icon](/images/18.png)

Review [Shared processes](/platform/portals/shared-process/) and [Secure Data Access](/platform/portals/data-access/) with the administrator. Return to [User rules](/platform/rules/users/) for account lookups and profile settings.
