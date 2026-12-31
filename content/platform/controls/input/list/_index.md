---
title: "List control"
weight: 3
typora-root-url: ..\..\..\..\..\static
---

A **List** presents a set of choices. Enter the options in Designer for a short, stable set, or use a connected source when the options are maintained elsewhere. Decide whether the user can choose one item or several, which label they should see and which value the process should store.

For a **cascading list**, filter the options of a second list using the first selection. Use **Edit conditions** on the dependent list and check the available choices when the first value changes or is cleared.

**Example — show supplier names and store IDs**

A buyer sees a supplier name, while the form uses the selected record’s **Process ID** to look up payment terms. A separate **Purchase type** list pairs short codes with readable labels.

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

![Entered manually pairs Equipment, Services and Software with EQ, SV and SW in the same row order.](/images/list-purchase-types.jpg)

*Check across each row. When the buyer chooses **Services** on the second line, the field should supply `SV`.*

If you reorder labels, move their codes too. If you only need the labels, leave the separate value option off.

### Use a field on the form

Choose **Form data** and select the field under **Form field source**. For a table of proposed items, select the item description as **Display field** and the item code as **Value field**. Check the choices with two populated rows. If no choices appear, inspect the source rows and the two column selections first.

### Show a supplier name and use its ID

Use two processes for this example. **Supplier Directory** holds one record per supplier. The **Supplier** dropdown on the purchase form reads those records. For an external system, first configure the appropriate [data connector](/platform/connectors/).

**Prepare the directory**

1. In an isolated test workspace, choose **Administration > Designer > Add new**. Create **Supplier Directory** and name the first form **Supplier record**. If you already have this test directory, check the following fields before adding anything.
2. On that form, choose **Controls > Layout > [Panel](/platform/controls/layout/panel/)**. Set the title to **Supplier details** and select **Show title**.
3. Select the panel. Add four required [Text box](/platform/controls/input/textbox/) fields using the names below.

![Supplier details panel with required fields for Supplier name, Supplier code, Contact email and Payment terms.](/images/list-supplier-record.jpg)

*In the directory, each supplier needs a name for the dropdown and three details to copy to the purchase.*

| Directory field | First record | Second record |
| --- | --- | --- |
| Supplier name | Alder Office Demo | Birch AV Demo |
| Supplier code | `SUP-001` | `SUP-002` |
| Contact email | `orders@alder.example` | `sales@birch.example` |
| Payment terms | 30 days | 14 days |

If you created the directory, save and publish the test design with the appropriate permissions. Enter the two fictional records as separate requests, or reuse existing test records. Check that the intended requester can read both. Keep notifications disabled during the test.

**Configure the purchase form**

1. Open the purchase process in Designer. Add a List called **Supplier** to the purchase form. Choose **Data source**, then **Datasource > Kianda > Processes > Supplier Directory**. Confirm with **OK**.
2. Set **Display field** to **Supplier record > Supplier details > Supplier name**. For **Value field**, select **Common fields > Process ID**.
3. Set **Sort by** to the same **Supplier name** field and **Direction** to **Ascending**.
4. Keep **Query any process?** at **No** and **Query type** at **Default** for this example. Check **Edit conditions** for any filters that would exclude the test records.
5. Choose **Dropdown list**, enter `Select a supplier` in **Placeholder**, set **Filter mode** to **Contains** and click **OK**.

![Supplier name selected for Display field and Sort by, Process ID selected for Value field, and Query type set to Default.](/images/list-supplier-key.jpg)

*The editor shows the field inside its panel as **Supplier details > Supplier name**. Under **Common fields**, **Process ID** identifies one supplier record. Keep the directory’s design ID and the supplier’s business code out of **Value field**.*

![The dropdown shows Supplier name. It supplies the Process ID for a Find items filter that matches Process ID to Supplier.](/images/list-key.svg)

*The buyer chooses a name and the lookup uses the ID. If two names are identical, give buyers a way to tell them apart in the display field too.*

### Clear old details before a lookup

A **Find items** query with no matching rows leaves previously mapped fields untouched. Without a reset, the previous supplier’s email can appear alongside a new selection.

On the **purchase form**, add a separate **Supplier details** panel. Leave it visible for this test. Add three text boxes inside it called **Supplier code**, **Payment terms** and **Contact email**. Clear **Enabled** on each so the buyer can read the copied values without editing them.

Select the **Supplier** List on the purchase form. Choose **Add a rule** for each of the two rules below and check their [execution order](/platform/rules/general/multiple-rules/). The reset must run before the lookup.

**1. Clear the three purchase fields on every change**

Choose **Data > [Set form field](/platform/rules/data/set-form-field/)**. Under **Field value mapping**, use **Add mapping** for each text box. Choose the purchase field under **Form field to set** and leave **Value or expression** empty. Leave **Edit conditions** empty so the reset runs even when the buyer clears **Supplier**. Confirm the rule.

![Three reset mappings target Supplier code, Payment terms and Contact email. All three value boxes are empty.](/images/list-reset-supplier-details.jpg)

*Reset the copied details only. The lookup still needs the buyer’s selection in **Supplier**.*

**2. Load the selected supplier**

Choose **Data > [Find items](/platform/rules/data/find-items/)** on the same List.

1. In **Edit conditions**, set **Supplier Not blank**. This controls when the lookup runs.
2. Under **Select data source**, choose **Supplier Directory**. Set **Data source filter** to **Process ID Equals Supplier**. Choose the directory’s **Process ID** on the left and the purchase form’s **Supplier** List on the right. This selects the record.
3. Set **Max rows** to `1` and **Map results to table** to **No**. The row limit alone cannot identify the supplier.
4. Under **Results mapping**, select a purchase text box under **Form field** on the left. Under **Data source field or text** on the right, choose the directory field with the same name. Repeat for all three fields, then confirm the rule.

![Find items matches Process ID to Supplier. Results mapping copies the directory code, payment terms and email on the right to purchase fields on the left.](/images/list-supplier-results.jpg)

*The two columns look alike because both panels use the same labels. Read each row from right to left, from the directory to the purchase.*

**Check the result.** Run the isolated purchase test with notifications disabled. Select Alder and compare all three values with the first record above. Switch to Birch and check that all three now match the second record. Clear **Supplier** and check that all three are blank. If a selection returns no details, check the requester’s access, the stored ID and the filter before using the values in a message.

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
