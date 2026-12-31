---
title: "Input controls"
weight: 1
typora-root-url: ..\..\..\..\..\static
---

**Input** controls collect the values people enter, select or upload. Choose the type by how the answer will be used. For instance, a quantity needs to support arithmetic, while a reference code may need to keep its leading zeros.

Place a field directly on a form or inside a Panel for an answer that applies to the whole record. Put it in a Table column when each row needs its own answer.

**Example — separate a deadline from purchase lines**

A purchase request has one delivery date, but it can have several items. Put **Needed by** on the form. Put **Description**, **Qty** and **Unit price** in a **Table** so each item has its own values.

![One supplier and one delivery date belong to the purchase. Each row has its own description, quantity and unit price.](/images/input-purchase-layout.svg)

## Getting started with Input controls

Open a test process in **Administration > [Designer](/platform/designer/)**. You need **Administrator** or **Design business process** access. Select the form or [panel](/platform/controls/layout/panel/) that will contain the field, then open **Controls > Input**.

![The Input menu under Controls lists Text box, List, Number, Date, File, Table, User picker and Toggle.](/images/input-choices.jpg)

*Select the table itself to add a column. Select the form again before adding a field that belongs to the whole request.*

### Choose a field for the answer you need

| What should the requester do? | Choose | Purchase example |
| --- | --- | --- |
| Type a name, code or explanation | [Text box](/platform/controls/input/textbox/) | Keep leading zeros in an item code such as `0042`. |
| Choose from known options | [List](/platform/controls/input/list/) | Display a supplier name and use the selected record’s ID for a lookup. |
| Enter a quantity or amount | [Number](/platform/controls/input/number/) | Use a whole number for **Qty** and two decimal places for **Unit price**. |
| Pick a day or time | [Date](/platform/controls/input/date/) | Choose **Date only** for a delivery day. |
| Attach a document | [File](/platform/controls/input/file-upload/) | Ask for a quotation. Check the allowed extensions and whether several files are permitted. |
| Enter a group of fields more than once | [Table](/platform/controls/input/table/) | Give each purchase item its own row. |
| Identify a person or group | [User picker](/platform/controls/input/user-picker/) | Select a reviewer. Use [Assign form](/platform/rules/workflow/assign-form/) to give them the task. |
| Turn an option on or off | [Toggle](/platform/controls/input/toggle/) | Ask if delivery is required. Use a rule to make the address mandatory when selected. |

### How to add, edit, move and delete Input fields

1. Select the purchase form, then **Controls > Input > Text box**. If the editor opens immediately, enter the settings there. Otherwise, select the new field and click the blue pencil.
2. For a one-item request, enter **Purchase item** as the **Title**. Check **Name (Unique)**. The title is the label people see. Rules and [expressions](/platform/rules/general/expression-builder/) can refer to the field by name.
3. Choose **Single line of text**, enter `Desk lamps` in **Placeholder** and click **OK**. In [Field properties](/platform/controls/properties/#field-properties), select **Required** if every request needs an item.
4. Check the position. If the field repeats for each row, you added a column. If you intended one answer for the whole purchase, select the form before adding the field.

To edit a field, select it and click the pencil. To move it within the form, drag its handle. Before you select the bin and confirm **OK**, check for rules, conditions or calculations that use it.

### Saving changes and version history

Choose **Save** in Designer. Use the version button at the top right to open **Design Version History**. See [Manage process versions](/how-to/manage-process-versions/).

Use **Run** in an isolated test process with notifications and external actions disabled. Check that the placeholder disappears when you type. If you added a table and a delivery date, add another row and confirm that the date appears only once. Stop before submitting unless you intend to create a record. A submission from Designer preview can create a real process instance.

### What's next  ![Idea icon](/images/18.png)

Build [purchase lines](/platform/controls/input/table/), [total the rows](/platform/rules/tables/aggregate-table/) and [check each quantity and price](/platform/controls/input/number/#check-every-purchase-line). For a conditional field, try [requiring an address for delivery](/platform/controls/input/toggle/).
