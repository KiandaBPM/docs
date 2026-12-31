---
title: "User picker control"
weight: 8
typora-root-url: ..\..\..\..\static
---

A **User picker** stores a selection of people or groups on the record. Choose the allowed categories and whether one or several selections are appropriate. A group filter limits the people available for selection. Selecting the group itself stores the group as the answer.

Selecting a reviewer records the choice. To give that person responsibility for another form, configure [Assign form](/platform/rules/workflow/assign-form/) to use the selection.

**Example — choose a reviewer from a team**

A requester chooses one reviewer from a team. The reviewer field should list individual members, and the next form should go to the selected person.

![Single selects one reviewer. Multiple with a maximum of two allows up to two reviewers. Default to current user suits a requester field.](/images/picker-purpose.svg)

## How to get started

Open a test process in **Administration > Designer** with administrator or **Design business process** access. Select the form or panel where the field belongs. To limit the choice to a team, first check its membership in [Users & Groups](/platform/users-groups/). For the example, use a test group called **Purchase reviewers**.

1. Choose **Controls > Input > User picker**. In the **New field** dialog, enter **Reviewer** as the **Title** and check **Name (Unique)**.
2. Enter `Choose the person who will review this purchase.` in **Help text**. The question mark beside the field title opens the hint.
3. Set **Selection mode** to **Single** and **Default to current user** to **No**. This leaves the choice of reviewer to the requester.
4. Under **Member(s) of group(s)**, select **Purchase reviewers**. Leave this blank if the field should have no group restriction.
5. Under **Selection options**, select **Users** only. Set **Default selection option** to **Users** and **Show selection option menu** to **No**.
6. Click **OK**. In **Field properties**, select **Required** if every purchase must have a reviewer.

### Check who can be selected

In an isolated test process, choose **Run** and search for a known member of the group, then a non-member. You should be able to select the member only. Replace the first selection and check that the field holds one person.

| If you need to… | Use this setting |
| --- | --- |
| Limit the people available to a team | **Member(s) of group(s)** restricts the available choices. |
| Select the whole group as the value | Enable **Groups** in **Selection options**. Selecting a group and choosing one of its members serve different purposes. |
| Offer users, groups or partners | Enable the relevant **Selection options** and set **Show selection option menu** to **Yes** so people can switch. |
| Choose which category appears first | Set **Default selection option** to an enabled category. Hiding the menu only changes the controls people see. |

![A User picker with its selection menu open showing Users, Groups and Partners.](/images/user-picker-selection-options.jpg)

*This example offers all three categories. For one named reviewer, keep only Users enabled.*

If a person is missing, check the selected category and their group membership before changing access. If the person is selected but cannot open the request, check [form owners](/platform/designer/forms/owners/) and [Process security](/platform/rules/workflow/process-security/).

### Allow up to two reviewers

Keep **Reviewer** set to **Single** for the lookup example below. To try the two-person option, add a separate User picker called **Reviewers** with the same group restriction and **Users** as the only selection option. Set **Selection mode** to **Multiple**, enter `2` under **Max users to select** and click **OK**.

![Selection mode set to Multiple and Max users to select set to 2.](/images/picker-two-reviewers.jpg)

*Two is the maximum. One reviewer still fits the limit. If your policy requires exactly two, test the one-person case before relying on the field.*

Select two people, try to add a third, then remove one and choose a replacement. Check the names that remain in the field.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/picker-limit-example.gif">
  <img src="/images/picker-limit-example-still.png" alt="Alex fills the first place, Sam fills the second and removing Alex frees one place." style="max-width:100%;height:auto">
</picture>

*Illustrated check for a two-person limit.* [Replay the GIF](/images/picker-limit-example.gif) · [View the still](/images/picker-limit-example-still.png)

### Default the requester to the current user

For a separate **Requester** field, set **Default to current user** to **Yes**. This reveals **Allow override picker value**. Choose **Yes** if someone can request a purchase on another person’s behalf. Choose **No** if the requester should keep the default. Test with two accounts, especially if a second person will reopen the request.

### How to edit, move and delete User picker fields

#### How to edit a User picker field

Select the field and click the pencil. Check the selection mode, group restriction and defaults together. Enter a **Custom CSS class name** if the field uses [Global CSS](/low-code/global-css/). Click **OK** to apply the changes or **Close** to exit the editor.

#### How to move a User picker field

Drag the field by its handle to the new position. Keep the reviewer beside the purchase details needed to make the choice.

#### How to delete a User picker field

Check assignments, alerts and lookup rules for references first. Update the rules, select the field, click the bin and confirm with **OK**.

### How to edit User picker field properties

Select the field to open [Field properties](/platform/controls/properties/#field-properties). Check **Show title**, **Required**, **Enabled** and **Visible**. Expand **Layout** and check that longer names fit on mobile.

### Saving changes and version history

Select **Save** in Designer to keep the design changes. The version button at the top right opens **Design Version History**. See [Manage process versions](/how-to/manage-process-versions/).

### User tips ![Target icon](/images/05.png)

- To give the reviewer the next task, use **Defined in a user field** in [Assign form](/platform/rules/workflow/assign-form/). Under **Select form field**, choose **Reviewer**. Check **Override** or **Append** against the existing owners.
- To notify the reviewer, select **Defined in a user field** in [User alert](/platform/rules/communications/user-alert/) and choose **Reviewer**. Keep notifications disabled while testing the picker.

## Example of User Picker use with Find Items and Lookup User rules

If a directory already identifies the reviewer, use a code to find their email, then use that email to find the Kianda account. Start with one code that maps to exactly one test account.

1. Add two [Text box](/platform/controls/input/textbox/) fields called **Employee code** and **Reviewer email**. Use a **Single** picker called **Reviewer**. Confirm that the test account is eligible for the picker.
2. On **Employee code**, add **Data > [Set form field](/platform/rules/data/set-form-field/)** as the first rule. Clear **Reviewer email** before each search. If the editor offers **Reviewer** as a reset target, include it and test that the previous person is removed.
3. Next, add **Data > [Find items](/platform/rules/data/find-items/)**. Select your directory, filter its employee code against the form’s **Employee code** and map its email to **Reviewer email**. Check this intermediate value before setting up the next rule.
4. On the same field, add **Users > [Lookup user by property](/platform/rules/users/lookup-user-by-property/)** after **Find items**. Set **Type of user** to **Person** and **User property to locate user by** to **Email**.
5. Under **Field value or text**, select **Reviewer email**. Under **User field to store lookup result**, select **Reviewer**. Run the lookup only when **Reviewer email** is populated.

**Test a missing code after a valid one.** A search returning no records can leave the earlier email in place. Check both the email and the picker after a missing code and after a valid code whose email has no matching account. If the old person remains, stop and correct the reset or require the requester to select a reviewer manually. Keep assignments and alerts disabled until a failed lookup cannot reuse the previous reviewer.

If one code represents several people, use **Multiple** and check the maximum. Inspect the returned values and compare the selected accounts with the expected team. Do not rely on a single email to identify several accounts.

### What's next  ![Idea icon](/images/18.png)

Explore the other [Input controls](/platform/controls/input/).

- [Date control](/platform/controls/input/date/)
- [File upload control](/platform/controls/input/file-upload/)
- [List control](/platform/controls/input/list/)
- [Number control](/platform/controls/input/number/)
- [Table control](/platform/controls/input/table/)
- [Text box control](/platform/controls/input/textbox/)
- [Toggle control](/platform/controls/input/toggle/)
