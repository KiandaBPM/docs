---
title: "Text box control"
weight: 6
typora-root-url: ..\..\..\..\..\static
---

A **Text box** lets a person enter their own answer. Choose a single line for a name or reference, multiple lines for an explanation, or rich text when the author needs formatting. If answers must come from a fixed set of choices, use a **List**.

**Example — summarise a purchase request**

On a purchase request, **Purchase item** answers “What do you need?” and **Business justification** answers “Why do you need it?” Keeping them separate lets a reviewer see the item in a short summary and read the explanation on the form.

![Use Single line of text for Purchase item, Multiple lines of text for Business justification and Rich text for formatted instructions.](/images/text-entry.svg)

## How to get started

Open a test process in **Administration > Designer** with administrator or **Design business process** access. Select the form or panel where the field belongs.

1. Choose **Controls > Input > Text box**. Select the new field and click the pencil.
2. Enter **Purchase item** as the **Title** and check **Name (Unique)**. If the suggested name is `purchaseItem`, use that name when checking references later.
3. Choose **Single line of text** under **Mode**. Set **Max length** to `40`, **Text style** to **Normal** and **Control type** to **Text**.
4. In **Placeholder**, enter `Conference microphones`. For a longer instruction, enter `Name the item without the price or quantity.` in **Help text**. The user can open the help from the question mark beside the title.
5. Click **OK**. In **Field properties**, select **Required** if every purchase must have an item.

![Single line of text with Max length set to 40, Control type set to Text and Conference microphones in Placeholder.](/images/text-purchase-item.jpg)

*Enter the example in **Placeholder**. Use **Max length** to limit the answer the requester types.*

### Check the hint and the character limit

In an isolated test process, choose **Run**. The placeholder is an example. The field is still empty until someone enters a value or the process supplies one.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/text-hint-example.gif">
  <img src="/images/text-hint-example-still.png" alt="The hint Conference microphones appears in an empty field. Typing Desk lamps supplies a value. Clearing the text restores the hint and leaves the field empty." style="max-width:100%;height:auto">
</picture>

*Illustrated check for the difference between a hint and an answer.* [Replay the GIF](/images/text-hint-example.gif) · [View the still](/images/text-hint-example-still.png)

Try the following checks before using the field in a summary.

| Test | What to check |
| --- | --- |
| Type `Desk lamps` and clear it | The hint returns. A required field still needs an answer. |
| Paste `Black headsets for the main meeting room` | The complete phrase fits the 40-character limit, including spaces. |
| Add one more character | Check whether the extra character is accepted. If users need longer names, review **Max length**. |

### Give the requester room to explain

Add a second Text box called **Business justification**. Select **Multiple lines of text**. Set **Rows** to `4` and **Max length** to `500`. Enter `Explain why the purchase is needed and what it will enable.` as the placeholder.

![The Multiple lines of text editor shows separate Rows and Max length boxes above Text style and Placeholder.](/images/textbox-multiple-lines-options.jpg)

*Rows changes the space visible on the form. Max length controls how many characters the answer can contain.*

Try writing two sentences, then a second paragraph. If the text is hard to read on a phone, check the mobile layout and the number of visible rows before increasing the character limit.

### Choose the other text settings

| Setting | When to use it |
| --- | --- |
| **Rich text** | Choose this mode when authors need formatting. Check **Max length** and **Text style**. Switch back to **Multiple lines of text** for **Rows**. |
| **Text style** | Choose **Normal**, **Capitalise**, **Uppercase** or **Lowercase** for appearance. Check the actual value passed to a rule before relying on letter case. |
| **Control type** | In single-line mode, **Password** masks the characters on screen. Masking alone tells you nothing about who can read the stored value. |
| **Autofill type** | In single-line mode, choose **Default**, **Off**, **Password**, **Address**, **Email** or **Phone**. Suggestions depend on the browser, device and saved information. Keep a way to enter the value manually. |

### Use the entered value in another field

For a purchase summary, add a separate Text box. Open the ellipsis beside **Expression** in its editor. In [Expression builder](/platform/rules/general/expression-builder/), select **Purchase item** under the correct form and choose **Add to expression**. Check the reference in **Expression** before clicking **OK**. For a field named `purchaseItem` the reference is `[purchaseItem]`.

Enter `Desk lamps` in the original field and check the summary. If you see the words “Purchase item” instead, check whether you typed the title as plain text. If you see an unexpected value, inspect both the expression and any [rules](/platform/rules/) that write to the summary.

For details such as **Supplier code** that come from a directory, use the [supplier lookup example](/platform/controls/input/list/#clear-old-details-before-a-lookup). To collect a delivery date, use a [Date field](/platform/controls/input/date/) so you can choose how to handle defaults.

### How to edit, move and delete Text box fields

#### How to edit a Text box field

Select the field and click the pencil. Check **Mode** first if a setting is missing. To apply an existing style, enter the **Custom CSS class name** defined in [Global CSS](/low-code/global-css/). Click **OK** to apply your changes or **Close** to exit the editor.

#### How to move Text box fields

Drag the field by its handle. Place the item name above the justification and check the order on a phone.

#### How to delete Text box fields

Check expressions, mappings and rules for references to the field. Update them before selecting the bin and confirming **OK**.

### How to edit Text box field properties

Select the field to open [Field properties](/platform/controls/properties/#field-properties). Check **Show title**, **Required**, **Enabled** and **Visible**. Clear **Enabled** for a display field that users should not edit. If a required field is disabled, verify how it will receive its value. Expand **Layout** to check the mobile width.

### Saving changes and version history

Select **Save** in Designer to keep the design changes. The version button at the top right opens **Design Version History**. See [Manage process versions](/how-to/manage-process-versions/).

### What's next  ![Idea icon](/images/18.png)

Explore the other [Input controls](/platform/controls/input/).

- [Date control](/platform/controls/input/date/)
- [File upload control](/platform/controls/input/file-upload/)
- [List control](/platform/controls/input/list/)
- [Number control](/platform/controls/input/number/)
- [Table control](/platform/controls/input/table/)
- [Toggle control](/platform/controls/input/toggle/)
- [User picker control](/platform/controls/input/user-picker/)
