---
title: "Table control"
linkTitle: "Table control"
weight: 5
typora-root-url: ..\..\..\..\..\static
---

A **Table** collects repeating sets of answers on one form. Each column contains a control that determines the type of answer. Each row represents one item. Put answers that apply to the whole record outside the table so people enter them only once.

Use a calculation on a row for a result about that item. Use an aggregate across rows for a result about the whole record.

**Example — total a purchase**

A buyer enters a description, quantity and unit price for each purchase line. Changing either number recalculates that row. A separate rule adds the line totals together.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/table-purchase-example.gif">
  <img src="/images/table-purchase-example-still.png" alt="Two lines total €74.35. Changing the first quantity from 3 to 4 raises the total to €94.30. Removing the second line leaves €79.80." style="max-width:100%;height:auto">
</picture>

*Illustrated example. Check the line and the request total after an edit and after removing a row.* [Replay the GIF](/images/table-purchase-example.gif) · [View the still](/images/table-purchase-example-still.png)

If each row needs its own record, see [Use a Sub-Form in a table](/platform/controls/layout/subform/#use-a-sub-form-in-a-table). For example, each certificate in a subcontractor questionnaire can have its own expiry date and verification status in a separate process.

## How to get started

Open a test process in **Administration > Designer** with **Administrator** or **Design business process** access. Use an isolated copy with external actions and notifications disabled.

1. Select the **Purchase request** form. Choose **Controls > Input > Table**.
2. Select the table title or drag handle and click the pencil. Enter **Purchase lines** for **Title** and check that **Name (Unique)** is `purchaseLines`.
3. Set **Add row text** to `Add item`. Choose **Yes** for **Enable adding rows**, **Enable removing rows** and **Add first row onload**. Click **OK**.

![The table editor shows Add item, a page size of 10, adding and removing rows enabled, Show row count enabled and Add first row onload set to Yes.](/images/table-row-options.jpg)

*The first row gives the buyer somewhere to start. **Page size** controls how many rows appear on a page.*

### Build the purchase columns

Start with the two text columns in the new table. Use the pencil to set each **Title** and check **Name (Unique)** before confirming with **OK**. Select a **cell** to work on its column. If the editor shows the table settings, close it and click inside the cell.

| Column | Name | Set up the field |
| --- | --- | --- |
| Description | `description` | Rename **Text 1**. Keep it as a [Text box](/platform/controls/input/textbox/) and select **Required**. |
| Qty | `qty` | Select **Text 2**, choose **Change field > Number** and confirm. Choose **Integer** and select **Required**. |
| Unit price | `unitPrice` | Select the table, then **Controls > Input > Number**. Choose **Default**, set **Decimal places** to `2` and select **Required**. |
| Line total | `lineTotal` | Add another Number with two decimal places. Clear **Enabled** so the buyer can read the calculated amount without editing it. |

Select the **form** again. Outside the table, add a [Number](/platform/controls/input/number/) called **Estimated cost (EUR)** with two decimal places. Clear **Enabled**. You need one total for the whole purchase.

![Designer showing Purchase lines with the four purchase columns and an optional fifth column, Invalid line. The column arrows sit beside each heading.](/images/table-purchase-lines.jpg)

*The finished example also has an **Invalid line** column for [checking each row](/platform/controls/input/number/#check-every-purchase-line). You can build and test the four purchase columns first.*

### Calculate the edited row

![A change to Qty or Unit price runs Set form field for that row. Aggregate table sums the Line total column into Estimated cost outside the table.](/images/table-rule-positions.svg)

1. Click inside a **Qty** cell. Choose **Add a rule > Data > [Set form field](/platform/rules/data/set-form-field/)**. Check that the dialog names **Qty (field)**. Give the rule the title **Calculate line from quantity**.
2. In **Field value mapping**, choose **Purchase lines > row1 > Line total** under **Form field to set**.
3. Under **Value or expression**, open the [Expression builder](/platform/rules/general/expression-builder/) with the ellipsis. Use the row fields in the expression below. If you chose different names, insert your own field tokens.

`Math.round((Number([qty]) || 0) * (Number([unitPrice]) || 0) * 100) / 100`

4. Confirm the expression and the rule. Select a **Unit price** cell and create **Calculate line from price** with the same target and expression. Check that the second dialog names **Unit price (field)**.

In this example a blank operand contributes zero while the buyer types. The expression rounds each line to two decimal places. The two rules let either input update the line. In the two-row example, choosing **row1** in the field picker targets the row being edited. Check this by editing the second line while watching the first.

### Add the request total

Select **Purchase lines** itself and open **Rules**. If **Sum purchase lines** is already there, open it to check the settings. Otherwise choose **Add a rule > Tables > [Aggregate table](/platform/rules/tables/aggregate-table/)** and name the rule **Sum purchase lines**.

Select **Purchase lines** as the table, **Sum** as the operation, **Line total** as the numeric column and **Estimated cost (EUR)** as the result. Leave both sets of conditions empty so every row contributes. Select **Auto update result?** and click **OK**.

If users can revise existing requests, also [copy the rule to Line total](/platform/rules/tables/aggregate-table/#update-the-total-when-a-saved-line-changes). Test a saved request without adding or removing a row. A correct line beside an old request total is a sign to check where the aggregate runs.

### Test two items

Save the design and choose **Run**. Use fictional items. Stop before submitting unless you intend to create a record. Designer preview can create real records.

| Action | Line totals in EUR | Request total in EUR |
| --- | --- | ---: |
| Enter 3 lamps at 19.95 | 59.85 | 59.85 |
| Choose **Add item** and enter 2 cables at 7.25 | 59.85 and 14.50 | 74.35 |
| Change the lamp quantity to 4 | 79.80 and 14.50 | 94.30 |
| Remove the cable row using the bin at the end of the row | 79.80 | 79.80 |
| Remove the last row | No rows | 0.00 |

If a price change leaves the line unchanged, check the rule on **Unit price**. If the amount changes on the wrong line, check the row fields and target. If removing a row leaves an old request total, check the table rule and **Auto update result?**.

### Check empty tables and incomplete rows

Use **Required** on the table to ask for at least one row. Use **Required** on individual columns to ask for a value in each row. Fill in the other required fields first, then check these cases separately.

| Test | Expected result |
| --- | --- |
| Remove every row | The table requirement should block an empty request. |
| Enter one complete line, then add a blank row | The new row needs a description, quantity and unit price. |
| Remove the blank row and keep the complete line | The remaining line should satisfy both the table and column requirements. |

If a complete row still produces a table-level required message, check which field the message names. In an isolated copy, clear **Required** on the table only, keep the column requirements and repeat all three tests. Record the design version and steps if the message persists. Check that empty requests are blocked before publishing.

For purchases that must have a positive total, add a separate [Validate input](/platform/rules/form-actions/validate-input/) rule on **Submit**. Keep **Perform validation** enabled. Use **Estimated cost (EUR) Less or equal 0** and the message `Add at least one purchase line with a positive total.` This policy excludes zero-value requests. Add a [check on each line](/platform/controls/input/number/#check-every-purchase-line) if negative prices are forbidden.

## How to edit, move and delete Table fields

### How to edit column fields in a Table

Click inside a cell and check **Field properties** before editing. The selected column controls that field in every row.

#### How to change the title of a Table column

Click the pencil, edit **Title**, check **Name (Unique)** and choose **OK**. Give each column a distinct name within its row. A field outside the table can have the same name, so check the path when picking a field in a rule.

##### How to delete a column from a Table

Select the column field. Check calculations, rules and exports that use it, then use its bin and confirm **OK**. The bin at the end of a row in a running form removes that row.

#### How to change the field type of an existing Table column

Select a cell, choose **Change field** in the right pane, select the new type and click **OK**. Review its settings and any rules that depend on the old type. Test with representative values before publishing.

#### How to insert new columns in a Table

Select the table to append a column, or select a column to insert the new field to its right. Choose a field type under **Controls > [Input](/platform/controls/input/)**.

#### How to move columns in a Table

Select the table and use the left or right arrows beside the column heading. Check that the quantity, price and result are still easy to compare on a narrow screen.

## How to edit the Table field

Select the table title and click the pencil. Use **Help text** for entry instructions and **Custom CSS class name** for styles defined in [Global CSS](/low-code/global-css/).

| To help people… | Check these settings |
| --- | --- |
| Find and compare rows | **Enable search**, **Enable sorting**, **Show row count** and **Page size** |
| Enter the right number of items | **Add first row onload**, **Enable adding rows**, **Add row text** and **Enable removing rows** |
| Download a CSV file | **Enable export to csv**, **CSV Separator**, **Export CSV Button Text** and **Columns to export**. Check the exported columns before making this available. |

Tables can also display values from a data source. See [Find items](/platform/rules/data/find-items/) and [Table rules](/platform/rules/tables/) for populating and updating rows.

### How to move Table fields

Drag the table by its handle to move it as a unit.

### How to delete Table fields

Select the table itself. Check rules that read its columns or write to the total, then click the table’s bin and confirm **OK**.

### How to edit Table field properties

Select the table for **Show title**, **Required**, **Enabled**, **Visible** and **Layout**. Expand **Layout** to check the mobile width. For an individual column, select a cell instead. See [Field properties](/platform/controls/properties/#field-properties).

### Saving changes and version history

Choose **Save** in Designer. Use the version button at the top right to open **Design Version History**. See [Manage process versions](/how-to/manage-process-versions/).
