---
title: "Rules"
weight: 4
typora-root-url: ..\..\..\..\static
description: "Introduction to business rules"
---

A **business rule** tells Kianda what to do when an event occurs. Where you attach the rule determines when it runs. A field change, a button click, a form submission and opening a process are different events.

An optional condition can limit when the action applies. The target is the item the action affects, which may be different from the item that triggered it. Identify the event and the desired result, then choose an action from the [rules list](#rules-list).

**Example — respond to a selection and a submission**

Choosing a supplier can fill in payment terms on a purchase request. Clicking **Submit** can check the total and send the request to the right approver.

## How to get started

With **Administrator** or **Design business process** access, open a test process in **Administration** > **Designer**. Save any new forms and fields before you refer to them in a rule.

Try showing a panel only when a buyer selects a supplier. You need a **Supplier** list with two test choices and a **Supplier details** panel. Add a text box for **Payment terms** inside the panel. Turn off **Visible** on the panel so it starts hidden. Save the design. Keep the list outside the panel so the buyer can always change the selection.

1. Select **Supplier** on the canvas. Look for the pen icon ![Pen button](/images/penicon.png) on the list.
2. In the left-hand pane, choose **Add a rule** > **Workflow** > [Hide or disable](/platform/rules/workflow/hide-or-disable/).
3. Give the rule the **Title** `Show supplier details when selected`. Under **Edit conditions**, choose **Add a conditions group** and set **Supplier** to **Not blank**.
4. Choose **Show** for **Supplier details**. Use **Add otherwise action** to **Hide** the same panel when the selection is empty.
5. Click **OK** and save the design. In a test workspace, select a supplier and then clear the selection. The panel should appear and then disappear. If the list disappears too, move it outside the panel.

![The ten categories under Add a rule in Designer, with Workflow at the top](/images/rule-guide-categories.jpg)

*Select the field first, then open a category under Add a rule.*

## Rule design

### Where to apply rules

Choose the item that starts the action. In the example above, **Supplier** starts the action and **Supplier details** is the target.

| Select in Designer | When the rule runs | Example |
| --- | --- | --- |
| Process · **On load rules** | When the process instance loads | Set the initial visibility of a panel on an existing request. |
| Form · **Form submit rules** | When the form is submitted | Set a field when the buyer submits the form. |
| Field · **Rules** | When its value changes, including changes made by another rule | Refresh payment terms when **Supplier** changes. |
| Button · **Rules** | When someone clicks the button | Check the total before sending a request for approval. |

A [condition](/platform/rules/general/conditions/) determines whether to carry out an action at that point. Adding a condition on **Supplier** to a button rule still requires a button click. To respond as soon as the buyer chooses a supplier, attach the rule to **Supplier**.

#### Edit rule dialog box

Open a rule in the right-hand pane. Read the heading to check where it is attached and which action it uses. **Title** is the name you give it in the list.

![Edit rule attached to Supplier (field) shows Find items with the title Load selected supplier](/images/rule-guide-heading.jpg)

*Here the field is Supplier, the rule type is Find items and the title is Load selected supplier.*

If you see **Form submit rules** when you expected the button's rules, select the button itself. Check each rule's **Edit conditions** and action before changing the order.

## Rule order

For a **Submit** button with **Perform validation** enabled, Kianda works through three queues.

1. **Validation** runs first. If a [Validate input](/platform/rules/form-actions/validate-input/) condition matches, Kianda shows the error and stops. No ordinary rules run and the request stays open without saving.
2. **Rules** run after validation passes. Put actions that provide a value before actions that use it.
3. **Saving and closing** happen last when those actions are configured.

![A non-positive total stops submission. If all checks pass, the button assigns an approver, submits, saves and closes.](/images/rule-guide-order.svg)

*Example of a Submit button that checks the purchase total before assigning an approver.*

To change the order on one item, select it and drag the rules in the right-hand **Rules** list. For example, [clear the supplier fields before a lookup](/platform/rules/data/#load-details-for-one-supplier). Moving **Send email** to the top still leaves validation first.

> **Warning.** Kianda runs rules in a cascade. A rule that changes a field also triggers the rules on that field. Kianda does not currently prevent infinite loops. Before testing, follow each field change in Designer. If **Qty** sets **Line total**, remove any action that continually changes **Qty** in response. A loop can make the browser unresponsive.

## Rules list

Use your browser's Find command to search for a rule by name. The 61 actions below follow the **Add a rule** menu. Select one of the ten categories for an overview or a rule for its settings.

**[Workflow](/platform/rules/workflow/)**

[Hide or disable](/platform/rules/workflow/hide-or-disable/) · [Make required](/platform/rules/workflow/make-required/) · [Go to form](/platform/rules/workflow/go-to-form/) · [Assign form](/platform/rules/workflow/assign-form/) · [Process security](/platform/rules/workflow/process-security/) · [Start a process](/platform/rules/workflow/start-a-process/) · [Schedule a rule](/platform/rules/workflow/schedule-a-rule/)

**[Communications](/platform/rules/communications/)**

[Send email](/platform/rules/communications/send-email/) · [Meeting request](/platform/rules/communications/meeting-request/) · [Anonymous form link](/platform/rules/communications/anonymous-form-link/) · [User alert](/platform/rules/communications/user-alert/)

**[Data](/platform/rules/data/)**

[Set form field](/platform/rules/data/set-form-field/) · [Set subform field](/platform/rules/data/set-subform-field/) · [Find items](/platform/rules/data/find-items/) · [Create item](/platform/rules/data/create-item/) · [Update item](/platform/rules/data/update-item/) · [Delete item](/platform/rules/data/delete-item/)

**[Users](/platform/rules/users/)**

[Get user property](/platform/rules/users/get-user-property/) · [Lookup user by property](/platform/rules/users/lookup-user-by-property/) · [Invite partner](/platform/rules/users/invite-partner/) · [Update user property](/platform/rules/users/update-user-property/)

**[File management](/platform/rules/files/)**

[Copy file](/platform/rules/files/copy-file/) · [Convert to PDF](/platform/rules/files/convert-to-pdf/) · [Generate word document](/platform/rules/files/generate-word-document/) · [Generate excel workbook](/platform/rules/files/generate-excel-document/) · [Set existing file](/platform/rules/files/set-file-field/) · [Merge PDF](/platform/rules/files/merge-pdf/) · [Create a file anonymous link](/platform/rules/files/create-a-file-anonymous/)

**[Tables](/platform/rules/tables/)**

[Loop table](/platform/rules/tables/loop-table/) · [Add table row](/platform/rules/tables/add-table-row/) · [Remove table row](/platform/rules/tables/remove-table-row/) · [Import CSV](/platform/rules/tables/import-csv/) · [Export CSV](/platform/rules/tables/export-csv/) · [Copy table rows](/platform/rules/tables/copy-table-rows/) · [Clear table rows](/platform/rules/tables/clear-table-rows/) · [Lookup value from table](/platform/rules/tables/lookup-value-from-table/) · [Update table values](/platform/rules/tables/update-table-values/) · [Sort table](/platform/rules/tables/sort-table/) · [Aggregate table](/platform/rules/tables/aggregate-table/) · [Hide / Show column](/platform/rules/tables/hide-show-column/)

**[Dates](/platform/rules/dates/)**

[Add time to date](/platform/rules/dates/add-time-to-date/) · [Calculate time](/platform/rules/dates/calculate-time/) · [Compare dates](/platform/rules/dates/compare-dates/) · [Format date](/platform/rules/dates/format-date/)

**[Form actions](/platform/rules/form-actions/)**

[Validate input](/platform/rules/form-actions/validate-input/) · [Field display mode](/platform/rules/form-actions/field-display-mode/) · [Submit form](/platform/rules/form-actions/submit-form/) · [Save form](/platform/rules/form-actions/save-form/) · [Close form](/platform/rules/form-actions/close-form/) · [Delete form](/platform/rules/form-actions/delete-form/)

**[SharePoint](/platform/rules/sharepoint/)**

[Create a list](/platform/rules/sharepoint/create-a-list/) · [Create a site](/platform/rules/sharepoint/create-a-site/) · [Create a group](/platform/rules/sharepoint/create-a-group/) · [Find a user](/platform/rules/sharepoint/find-a-user/) · [Add a user to a group](/platform/rules/sharepoint/add-a-user-to-a-group/) · [Remove a user from a group](/platform/rules/sharepoint/remove-a-user-from-a-group/) · [Reset an item permissions](/platform/rules/sharepoint/reset-an-item-permissions/) · [Check in / out an item](/platform/rules/sharepoint/check-in-out-an-item/) · [Get attachments](/platform/rules/sharepoint/get-attachments/) · [Create anonymous link](/platform/rules/sharepoint/create-anonymous-link/)

**[Kianda AI](/platform/rules/kianda-ai/)**

[Text analysis](/platform/rules/kianda-ai/text-analysis/)

### What's next  ![Idea icon](/images/18.png)

Use [Conditions](/platform/rules/general/conditions/) to decide when to run an action, [Mappings](/platform/rules/general/mappings/) to choose where values go and [Multiple rules](/platform/rules/general/multiple-rules/) to check the sequence.
