---
title: "Toggle control"
weight: 7
---

A **Toggle** records one of two states. Use it for a yes-or-no choice or confirmation. For more than two options, consider a List. If another question depends on this answer, decide what should happen both when the user selects the checkbox and when they clear it.

**Example — make a delivery address mandatory**

Keep **Delivery address** visible. Make the address required when the buyer selects **Delivery required**, then make it optional again when the buyer clears it.

For a decision that needs an explicit answer, such as **Approved** or **Rejected**, use a required [List](/platform/controls/input/list/) with no initial choice. An untouched checkbox can look the same as a deliberate “No”.

## How to get started

Open a test process in **Administration > Designer** as an **Administrator** or a user with **Design business process** access. Select the purchase form or the panel where you want the option.

1. Choose **Controls > Input > Toggle**. In the **New field - Toggle** dialog, enter **Delivery required** as the **Title** and check **Name (Unique)**.
2. In **Help text**, enter `Select this if the supplier must deliver the order.` The question mark beside the field title opens the hint.
3. Set **Value when enabled** to `Yes` and **Value when disabled** to `No`. These are the values for the selected and unselected states.
4. Under **Display mode**, choose **Checkbox**. Set **Label position** to **Right** and click **OK**. Choose **Toggle button** instead if you prefer a switch.

![Toggle settings with Yes and No as the two values, Checkbox selected and Label position set to Right.](/images/toggle-delivery-required.jpg)

*Choosing **Checkbox** reveals **Label position**. The **Enabled** property in the right pane controls whether the buyer can change the field.*

### Require an address for delivery

1. On the same form, add a [Text box](/platform/controls/input/textbox/) called **Delivery address**. Choose **Multiple lines of text**. Leave **Visible** and **Enabled** on and **Required** off.
2. Select **Delivery required** and choose **Add a rule > Workflow > [Make required](/platform/rules/workflow/make-required/)**. Name the rule **Require address for delivery**.
3. Under **Edit conditions**, select **Add a conditions group**. Choose **Delivery required** and set the condition for the selected state. Check the summary against **Value when enabled** (`Yes` in this example), then confirm.
4. Under **Action**, select **Delivery address** and choose **Required**.
5. Choose **Add otherwise action**. If the section is empty, choose **Add**. Target **Delivery address** again and select **Not Required**. Confirm with **OK** and save the design. Reopen the rule on **Delivery required** and check that both actions still target **Delivery address**.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/toggle-delivery-example.gif">
  <img src="/images/toggle-delivery-example-still.png" alt="Delivery address is optional when the box is clear, required when selected and optional again when cleared." style="max-width:100%;height:auto">
</picture>

*Illustrated example. Watch the requirement on the address change in both directions.* [Replay the GIF](/images/toggle-delivery-example.gif) · [View the still](/images/toggle-delivery-example-still.png)

Set both outcomes explicitly. **Toggle Required** reverses the current setting each time the rule runs. A repeated check of the same delivery choice should leave the requirement unchanged.

### Test both directions

Use **Run** in an isolated test process with notifications and external actions disabled. A preview submission can create a real record.

| Check | Expected result for this setup |
| --- | --- |
| Open a new request | Check the initial choice. If the box is clear, **Delivery address** should be optional. |
| Select **Delivery required** | An asterisk should appear beside **Delivery address**. With validation enabled, an empty required address should prevent submission. |
| Clear the checkbox | The address should remain visible and lose its asterisk. |
| Select delivery again | The address should become required again. |
| Reopen a saved test request | Check that the requirement matches the saved choice before touching the checkbox. |

If the asterisk never appears, check the rule is attached to **Delivery required**, then compare its condition with **Value when enabled**. If the asterisk remains after clearing, check the **Not Required** action and any other rules that target the address.

If the saved choice and requirement differ on reopening, check your [process load rules](/platform/rules/workflow/make-required/). A change rule alone may leave the initial state unchecked.

### How to edit, move and delete Toggle fields

#### How to edit a Toggle field

Select the field and click the pencil. Check the title, both values and the display mode. If you change a value, review [conditions](/platform/rules/general/conditions/) that compare it. Use **Custom CSS class name** for a style defined in [Global CSS](/low-code/global-css/). Click **OK** to confirm.

To show or hide a delivery panel, use [Hide or disable](/platform/rules/workflow/hide-or-disable/) with **Show** and **Hide** actions. Decide separately whether the address must be completed and whether an existing address should be kept. Use **Hide and clear** only if you intend to discard its contents.

To record a separate **Date received**, add a [Date](/platform/controls/input/date/) field and configure a [Set form field](/platform/rules/data/set-form-field/) rule. Decide whether selecting **Order received** a second time should replace the original date. Test that case before relying on the date as a receipt record.

#### How to move a Toggle field

Drag the handle to reposition the field. Keep the delivery choice beside the address it controls.

#### How to delete a Toggle field

Update rules and conditions that use the choice first. Select the field, click the bin and confirm **OK**.

### How to edit Toggle field properties

Select the Toggle to open [Field properties](/platform/controls/properties/#field-properties). Check **Show title**, **Enabled** and **Visible**. Leave **Required** off on **Delivery required** for this example so collection remains an option. Expand **Layout** and check the label and address together on a phone.

### Saving changes and version history

Choose **Save** in Designer. Use the version button at the top right to open **Design Version History**. See [Manage process versions](/how-to/manage-process-versions/).
