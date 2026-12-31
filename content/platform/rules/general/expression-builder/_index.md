---
title: "Expression builder"
weight: 3
typora-root-url: ..\..\..\..\..\static
---

## Introduction

An **expression** combines values to produce a result when Kianda evaluates it. Fixed text and numbers are constants. A field reference supplies the value from the current record. Operators combine values, and functions perform calculations or format the result.

Use the **Expression builder** to insert a field value into a message, calculate a result or add a link to the current record.

**Example — include a purchase description in an email**

A reviewer needs to know what someone ordered. Write the sentence once and let each purchase request supply its own item.

![The field label Item or service becomes the token [itemOrService] and displays Conference microphones in the example sentence.](/images/expression-label-to-value.svg)

The **label** is what the requester sees. The text between the brackets is the field’s unique **Name**. The **value** is what the requester entered. If your field has a different name, use the picker to insert your own token.

## Getting started with expressions – example Email body text

Work in a test draft in **Administration > Designer**. You need access to edit the process as an administrator or through the **Design business process** role. You can try the first sentence with one text field called **Item or service**.

1. Select the button that will start the action. Choose **Add a rule > Communications > Send email** or open an existing [Send email](/platform/rules/communications/send-email/) rule. Keep the rule disabled while you check the text.
2. In **Body**, type `Please review` followed by a space and place the cursor after it. Select the **ellipsis (…)** to the right of **Body**. The ellipsis beside **Subject** edits the subject instead.
3. Under **Add field to expression**, open **Purchase request** and choose **Item or service**. Check the form name if several fields have similar labels.
4. Select **Add to expression**. Check that `[itemOrService]` appears in the **Expression** box on the left. Selecting the field on the right is only the first step.
5. Select **OK** to insert the token. Complete the sentence with a full stop. With the example data, the result should read “Please review Conference microphones.”
6. To insert another value, move the cursor and reopen the builder. If the previous field is still selected, use the **×** beside its name before choosing the next field.

![Expression builder with Purchase request and Item or service selected on the right and the inserted token on the left.](/images/expression-item-token.jpg)

*Check the Expression box before selecting OK. Use Reference to look up functions.*

### Test the text without sending an email

For a longer message, choose **Controls > Layout > [Richtext](/platform/controls/layout/richtext/)** on the form. Call the control **Review preview** and enter the following two lines. Use the names of the fields in your process.

> `[requestedBy] requested [itemOrService] for EUR [estimatedCostEUR].`\
> `Supplier [supplierCode] · [paymentTerms] · [contactEmail]`

In **Preview**, enter **Demo requester** and **Conference microphones**. In this example two microphones at EUR 125 each give a total of EUR 250.00. Leave the last input and check the total before changing suppliers.

![Purchase request showing Conference microphones, Demo requester, Birch AV Demo, EUR 250.00 and the three supplier fields.](/images/expression-birch-fields.jpg)

The example copies the selected supplier’s code, terms and contact into fields on the request. The expression reads those fields. If your process has no supplier lookup, enter sample values in the three fields yourself.

![Review preview shows the requester, item, EUR 250.00, code SUP-002, 14 days and the Birch contact.](/images/expression-birch-preview.jpg)

*The first line stays the same as the supplier changes. Look at all three values on the second line.*

| In the example form | Expected second line |
| :--- | :--- |
| Select **Birch AV Demo** | `Supplier SUP-002 · 14 days · sales@birch.example` |
| Switch to **Alder Office Demo** | `Supplier SUP-001 · 30 days · orders@alder.example` |
| Clear the selection and the copied values | `Supplier · ·` |

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/expression-switch-example.gif">
  <img src="/images/expression-switch-example-still.png" alt="Birch changes to Alder and then clears. The supplier details disappear but the separators and EUR 250.00 remain." style="max-width:100%;height:auto">
</picture>

*Three captured previews of the same request. The dots are literal text.* [Replay the GIF](/images/expression-switch-example.gif) · [View the still](/images/expression-switch-example-still.png)

### If the preview looks wrong

- **A field is missing.** Reinsert it from the correct form. Check the value in Preview with data entered. An empty design canvas may have no calculated total yet.
- **The previous supplier is still there.** Check the copied fields first. A [Find items](/platform/rules/data/find-items/) lookup that returns no rows can leave earlier values in place. Reset the destination fields before the lookup and check the result before using them.
- **Only the dots remain.** Hide the supplier line until the values are available, or put it in a separate control with a [condition](/platform/rules/general/conditions/). Remove the test preview when you finish.

Richtext lets you check the field values. Check the received message separately for email formatting, attachments and delivery.

## Expression functions

Open **Reference** in the builder. Use the functions available there for the context you are editing. Replace the sample names with your own field or form names.

| Expression | Result or use |
| :--- | :--- |
| `+`, `-`, `/`, `*` | Add, subtract, divide or multiply numeric values. |
| `Sum(arg1, arg2, ...)` | Add the supplied values. |
| `Date(arg1)` | Convert a value to a date. |
| `DateAdd(dateArg, day, month, year, hour, min)` | Add the specified days, months, years, hours and minutes to a date. |
| `Status()`, `ProcessID()` | Read the current process status or instance ID. |
| `FormOwner('formName')` | Get the owners of the specified form. |
| `FormCompleted('formName')` | Get the completion date of the specified form. |
| `Pad(value, size, symbol)` | Pad the left of the value with the given symbol. |
| `QueryString('parameter')` | Read a URL parameter. An absent parameter returns an empty string. |
| `IsOnline()` | Check the connection. The result is `yes` or `no`. |
| `WorkspaceURL()` | Get the workspace URL. |
| `ProcessLink()` | Insert an HTML link to the current record in email or rich text. Use `ProcessLink("Review purchase")` for descriptive link text. Check the recipient’s access to the saved record. |
| `Digest()` | Show a table of changes with original and new field values. |
| `Digest('supplierCode','paymentTerms')` | Limit the changes to the named fields. |
| `GetFieldText('fieldName')` | Read the text displayed for a field. |
| `GetFieldValue('fieldName')` | Read the field’s underlying value. |

For a list, compare the displayed text with the stored value before using it in a message. Use fields that hold data for the field functions and filtered digest. A button has no input value to return.

### What's next  ![Idea icon](/images/18.png)

Use the values in a [Send email rule](/platform/rules/communications/send-email/) or a [Number control](/platform/controls/input/number/). For a [Word document](/platform/rules/files/generate-word-document/), insert fields with the Kianda Word add-in.
