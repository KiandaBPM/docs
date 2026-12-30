---
title: "Number control"
linkTitle: "Number control"
weight: 4
typora-root-url: ..\..\..\..\..\static
---

Use **Number** for values you calculate with, such as a quantity or a price. For a code such as `0042`, use a [Text box](/platform/controls/input/textbox/) to keep the leading zeros.

## How to get started

Open a test process in **Administration > Designer** as an **Administrator** or a user with **Design business process** access.

1. Select the form, panel or table where the number belongs. Choose **Controls > Input > Number**.
2. Select the field and click the pencil. Enter **Unit price** as the **Title** and check **Name (Unique)**. The purchase example uses `unitPrice`.
3. Choose **Default** under **Display format** and set **Decimal places** to `2`. Click **OK**. In **Field properties**, select **Required** if every item needs a price.

![The Number editor shows Default format, the up and down arrows enabled, native mobile input off and Decimal places set to 2.](/images/number-unit-price.jpg)

*Set the precision explicitly. Enter a price such as 19.95 and check it again after leaving the field.*

### Choose a display format

| Format | Example | What to check |
| --- | --- | --- |
| **Default** | Unit price of 19.95 | Set **Decimal places** to `2`. Try a value with a third decimal place and check the value used in the calculation. |
| **Integer** | Qty of 3 | Test a fractional entry. For purchases that require positive quantities, also check zero and negative values. |
| **Currency** | Estimated cost in euros | Select **Currency format**. With **Euro**, choose the **Country format** used by the intended readers. |
| **Percentage** | Discount rate | Enter a known rate, reopen the request and verify the calculated discount before using it in a total. |

![Currency selected with Euro and the Ireland country format. Other currency options include US Dollar, Australian Dollar, Japanese Yen, Pound Sterling and Canadian Dollar.](/images/number-euro-options.jpg)

*For Euro, the editor offers **Ireland**, **Portugal** and **France**. Check decimal and thousands separators with an amount such as ten thousand euros.*

### Calculate a line from quantity and price

Use the [Purchase lines table](/platform/controls/input/table/#build-the-purchase-columns) with **Qty** set to **Integer**, **Unit price** set to two decimal places and **Line total** disabled for manual entry.

A field’s **Expression** can supply an initial value. For a calculation that must refresh when the buyer edits either input, add a **Set form field** rule to **Qty** and another to **Unit price**. Both write to the current row’s **Line total**. Follow [Calculate the edited row](/platform/controls/input/table/#calculate-the-edited-row) for the expression and targets.

Try `3 × 19.95`. The result should be `59.85`. Change only the price to `20.00` and check for `60.00`. If the quantity triggers a change but the price does not, inspect the rule on **Unit price**.

### Check every purchase line

A €900 item and two items priced at −€5 still give a positive total of €890. A check on the whole purchase would miss the negative price. This example requires a positive whole quantity and a price of at least €0.01. Adapt the limits if your process allows credits or free items.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/number-line-check-example.gif">
  <img src="/images/number-line-check-example-still.png" alt="With a €900 first row, a second row of 2 times minus €5 or 0 times €0.01 needs one correction. Two items at €0.01 clear the correction." style="max-width:100%;height:auto">
</picture>

*Illustrated example. A positive request total can include a line that needs correction.* [Replay the GIF](/images/number-line-check-example.gif) · [View the still](/images/number-line-check-example-still.png)

**Mark each row that needs attention**

1. In **Purchase lines**, add a Number column called **Invalid line** with the name `invalidLine`. Choose **Integer** and clear **Enabled**. Leave it visible while testing.
2. In the field’s **Expression**, use the ellipsis to open the [Expression builder](/platform/rules/general/expression-builder/) and enter the following check. Use the actual names of the two row fields.

`(Number([qty]) >= 1 && Number.isInteger(Number([qty])) && Number([unitPrice]) >= 0.01) ? 0 : 1`

3. Open the **Set form field** rule on **Qty**. Keep the **Line total** mapping. Choose **Add mapping**, target **row1 > Invalid line** and use the same check in **Value or expression**.
4. Repeat on **Unit price**. Each invalid row contributes `1`, even when both entries are wrong. A valid row contributes `0`.

![Field value mapping shows row1 Line total and row1 Invalid line as the two targets on Qty.](/images/table-qty-mappings.jpg)

*Use both mappings on both inputs. The editor shows only the start of each expression. Open the ellipsis to check the full text.*

**Count corrections and block an invalid request**

1. Outside the table, add an **Integer** Number called **Lines needing correction**. Clear **Enabled**.
2. Select **Purchase lines**. Keep **Sum purchase lines** for the cost. Add a separate [Aggregate table](/platform/rules/tables/aggregate-table/) rule called **Count invalid lines**. Select **Purchase lines**, choose **Sum** for **Invalid line**, set **Result field** to **Lines needing correction** and select **Auto update result?**. Leave the row filter empty. Click **OK**.
3. [Copy the rule to the calculated column](/platform/rules/tables/aggregate-table/#update-the-total-when-a-saved-line-changes). For this rule, copy **Count invalid lines** to **row1 > Invalid line**. Check [both rules and their destinations](/platform/rules/tables/aggregate-table/#check-where-each-rule-belongs).
4. Select **Submit** and check **Perform validation**. Choose **Add a rule > Form actions > [Validate input](/platform/rules/form-actions/validate-input/)**. Under **Edit conditions**, set **Lines needing correction Greater than 0**. Enter `Check each line. Enter a quantity of at least 1 and a unit price of at least €0.01.` as the error message.

When that condition applies, validation stops execution before normal rules, saving or closing. Keep a [separate empty-table check](/platform/controls/input/table/#check-empty-tables-and-incomplete-rows). A table with no rows has no row to flag.

### Test the second row

Use an isolated test process with external actions disabled. To compare the totals below, first [add the request total](/platform/controls/input/table/#add-the-request-total). Start with one item at €900. Fill in both descriptions and change only the second row.

| Second row | Request total | Lines needing correction |
| --- | ---: | ---: |
| 2 × −€5 | €890.00 | 1 |
| 0 × €0 | €900.00 | 1 |
| 0 × €0.01 | €900.00 | 1 |
| 2 × €0.01 | €900.02 | 0 |

With a zero quantity and a zero price, the same row fails two checks. It contributes just one correction. If you see two corrections even after fixing both values, check that you chose **Sum** and left the row filter empty.

If the count stays unchanged, check both input mappings and the rule on **Invalid line**. Once the tests pass, clear **Visible** on **Invalid line** to hide the helper column. Recheck the count with the column hidden. Submitting from **Run** can create a real record.

### How to edit, move and delete Number fields

Use the pencil to edit **Title**, **Name (Unique)** and the format. **Placeholder** shows a hint in an empty field. **Help text** appears through the question mark beside the title. Use **Custom CSS class name** for a style defined in [Global CSS](/low-code/global-css/).

Set **Show number up / down arrows** to suit the input. If you select **Enable native number input on mobile**, check decimal entry on the intended device.

Drag the handle to reposition a field. In a table, use the column arrows. Before clicking the bin and confirming **OK**, check for expressions and rules that refer to the number.

### How to edit Number field properties

Select the field to see **Show title**, **Required**, **Enabled**, **Visible** and **Layout**. Check the mobile width and the longest value you expect to display. See [Field properties](/platform/controls/properties/#field-properties).

### Saving changes and version history

Choose **Save** in Designer. Use the version button at the top right to open **Design Version History**. See [Manage process versions](/how-to/manage-process-versions/).

### What's next  ![Idea icon](/images/18.png)

Try [making Supplier required at €1,000](/platform/rules/workflow/make-required/). Explore the other [Input controls](/platform/controls/input/), including [Date](/platform/controls/input/date/), [File](/platform/controls/input/file-upload/), [List](/platform/controls/input/list/), [Toggle](/platform/controls/input/toggle/) and [User picker](/platform/controls/input/user-picker/).
