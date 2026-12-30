---
title: "List control"
weight: 3
typora-root-url: ..\..\..\..\..\static
---

Use a **List** when people should choose from known options. In this example, a buyer sees a supplier name, while the form uses the selected record’s **Process ID** to look up payment terms. A separate **Purchase type** list shows how to pair short codes with readable labels.

## How to get started

Open a test process in **Administration > Designer** with administrator or **Design business process** access. Select the form or panel where the field belongs. Choose **Controls > Input > List**. In the **New field** dialog, enter the **Title**, check **Name (Unique)** and choose a **List source**.

| Where are the options maintained? | List source |
| --- | --- |
| A few fixed choices you maintain in Designer | **Entered manually** |
| A field on the form, such as a table of items | **Form data** |
| A Kianda process or a connected list such as SharePoint | **Data source** |

### Give each purchase type a code

1. Set **Title** to **Purchase type** and choose **Entered manually**.
2. Replace the sample choices in **Display Field**. Enter one label per line.
3. Select **Enable different value and text fields**. Enter one code per line in **Value Field**. Keep the two columns in the same order.

| Display Field | Value Field |
| --- | --- |
| Equipment | EQ |
| Services | SV |
| Software | SW |

4. Choose **Dropdown list**, enter `Choose a purchase type` in **Placeholder** and click **OK**.

Check all three pairs before using the field in a rule. For example, **Services** should supply `SV`. When you reorder labels, move their codes too. If you only need the labels, leave the separate value option off.

### Use a field on the form

Choose **Form data** and select the field under **Form field source**. For a table of proposed items, select the item description as **Display field** and the item code as **Value field**. Check the choices with two populated rows. If no choices appear, inspect the source rows and the two column selections first.

### Show a supplier name and use its ID

For this example, you need a **Supplier Directory** process with a **Supplier details** form, a **Supplier name** field and two test records. Check that the intended requester can read the relevant records. For an external system, first configure the appropriate [data connector](/platform/connectors/).

1. Add a List called **Supplier**. Choose **Data source**, then **Datasource > Kianda > Processes > Supplier Directory**. Confirm with **OK**.
2. Set **Display field** to **Supplier details > Supplier name**. For **Value field**, select **Common fields > Process ID**.
3. Set **Sort by** to **Supplier name** and **Direction** to **Ascending**.
4. Keep **Query any process?** at **No** and **Query type** at **Default** for this example. Check **Edit conditions** for any filters that would exclude the test records.
5. Choose **Dropdown list**, enter `Select a supplier` in **Placeholder**, set **Filter mode** to **Contains** and click **OK**.

![The dropdown shows Supplier name. It supplies the Process ID for a Find items filter that matches Process ID to Supplier.](/images/list-key.svg)

*The name helps the buyer choose. The ID lets a rule find the selected record. If two names are identical, give buyers a way to tell them apart in the display field too.*

### Clear old details before a lookup

A **Find items** query with no matching rows leaves previously mapped fields untouched. Without a reset, the previous supplier’s email can appear alongside a new selection.

Add [Text box](/platform/controls/input/textbox/) fields called **Supplier code**, **Payment terms** and **Contact email**. Clear **Enabled** on each if the directory supplies the values. Select the **Supplier** List. Choose **Add a rule** for each of the following rules and check their [execution order](/platform/rules/general/multiple-rules/).

1. **Data > [Set form field](/platform/rules/data/set-form-field/)**. Target all three text boxes and leave their values blank. Run this reset on every change, including when the buyer clears the selection.
2. **Data > [Find items](/platform/rules/data/find-items/)**. In **Edit conditions**, use **Supplier Not blank**. Select the same directory and set **Data source filter** to **Process ID Equals Supplier**. On the left choose the directory ID. On the right select the purchase form’s **Supplier** field.

In **Find items**, set **Max rows** to `1` and **Map results to table** to **No**. Map each directory field to the text box of the same name. The filter selects the record. The row limit only caps the number returned.

Try two test suppliers, Alder (`SUP-001`) and Birch (`SUP-002`), with different terms and email addresses. Select Alder, switch to Birch, then clear the field. Check all three outputs after each change. When you clear the field, all three should be blank. If a selected supplier returns no details, verify the record and access before using the values in a message.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/list-switch-example.gif">
  <img src="/images/list-switch-example-still.png" alt="Alder gives SUP-001, Birch gives SUP-002 and clearing Supplier clears the code after the reset rule runs." style="max-width:100%;height:auto">
</picture>

*Illustrated result with both rules configured. The supplier code is a mapped detail, separate from the Process ID.* [Replay the GIF](/images/list-switch-example.gif) · [View the still](/images/list-switch-example-still.png)

### Choose how people select options

Use **Dropdown list** or **Radio list** for one choice. Use **Multi select** or **Checkbox list** for several. For radio buttons and checkboxes, check **List display position** for vertical or horizontal choices.

![Dropdown list settings with Starts With and Contains filters and the mobile selector option.](/images/list-display-format.jpg)

*With **Starts With**, search from the beginning of a name. Choose **Contains** to find a word in the middle. Check **Enable native selector on mobile** on the target phone.*

### Troubleshoot missing choices

| Symptom | What to check |
| --- | --- |
| A requester sees fewer records | Compare their access, **Edit conditions** and **Query type**. Check whether **Created By** or **Assigned To** is selected. |
| A known supplier is missing | Check the spelling, filter mode and sort order. The Kianda editor shows a default **List items limit** of 50. Test a record beyond the first 50. |
| The list works online but is empty offline | Check whether **Enable offline cache** is available for this source. Test **Work offline** on the intended device. Verify both the choices and the lookup results before relying on them offline. |

An online query can return records while the offline dropdown remains empty. If that happens, return online and check the source and cache configuration. Keep the form online until the offline test passes.

<a id="how-to-edit-move-and-delete-file-upload-fields"></a>

### How to edit, move and delete List fields

Select the field and click the pencil. Use **Help text** for guidance beside the title or **Custom CSS class name** for a style defined in [Global CSS](/low-code/global-css/). Click **OK** to apply changes. Drag the handle to move the field. Before using the bin and confirming **OK**, check for rules and conditions that depend on the selection.

### How to edit List field properties

Select the List to open [Field properties](/platform/controls/properties/#field-properties). Check **Show title**, **Enabled** and **Visible**. Select **Required** if every request needs a choice. For a conditional requirement, see [Conditions](/platform/rules/general/conditions/). Expand **Layout** to check the mobile width.

### Saving changes and version history

Select **Save** in Designer to keep the design changes. The version button at the top right opens **Design Version History**. See [Manage process versions](/how-to/manage-process-versions/). Use **Run** only in an isolated test process. Check the choices as a requester before publishing.

### What's next  ![Idea icon](/images/18.png)

Explore the other [Input controls](/platform/controls/input/).

- [Date control](/platform/controls/input/date/)
- [File upload control](/platform/controls/input/file-upload/)
- [Number control](/platform/controls/input/number/)
- [Table control](/platform/controls/input/table/)
- [Text box control](/platform/controls/input/textbox/)
- [Toggle control](/platform/controls/input/toggle/)
- [User picker control](/platform/controls/input/user-picker/)
