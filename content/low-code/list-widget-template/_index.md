---
title: "List widget template customisation"
linkTitle: "List widget templating"
description: "Build a List column with HTML and Handlebars, keep its source fields available and show a useful message when a value is missing."
weight: 6
typora-root-url: ..\..\..\static
---

A buyer checking supplier records needs to spot short payment terms quickly. In this example, the **Payment window** column puts the supplier code above the terms and highlights **14 days** with a clock. The buyer can still sort by supplier and open a record from its ID.

[![Finished List with Alder Office Demo on 30 days and Birch AV Demo on 14 days. Each supplier code appears above its terms.](/images/list-template-sorted.jpg)](/images/list-template-sorted.jpg)

Use the [List widget settings](/platform/pages/list/#configure-your-widget) to choose which records to show, filter them and sort them. Use **Add column** when you want to combine several values in one cell or change how a value looks. Kianda renders the HTML and Handlebars template once for each row. This leaves the saved records unchanged.

## Build a supplier List {#how-to-get-started-with-list-widget-customization}

Work as an administrator on a practice dashboard you can edit. You need permission to read the records. Use a process with three text fields and two sample records, or adapt the example to your own fields.

| Field title | Name (Unique) | First record | Second record |
| --- | --- | --- | --- |
| Supplier name | `supplierName` | Alder Office Demo | Birch AV Demo |
| Supplier code | `supplierCode` | SUP-001 | SUP-002 |
| Payment terms | `paymentTerms` | 30 days | 14 days |

In **Designer**, open the process, select a field and use its pencil to open **Edit field**. The **Title** helps you find the field in the List. Copy **Name (Unique)** exactly, including capital letters, for the template.

![Edit field shows Supplier code as the title and supplierCode as the unique name.](/images/list-template-name.jpg)

### Select the source fields

1. On the dashboard, select **Edit current page** and [add a List widget](/platform/pages/#how-to-add-widgets-to-a-dashboard-page). Enter **Supplier payment terms** as the title and select **OK**. For an existing List, use **Update configuration** (pencil).
2. Set **Data from** to **Process** and choose your **Business process**. This example uses **Supplier Directory** and **Show processes** set to **Matching condition**, with no extra conditions on the practice records.
3. Enable sorting. Turn off **Show 'Add process' button?** and **Show delete button?** for this exercise.
4. Under **List view fields**, expand **Design fields**. In the example, open **Supplier record** and **Supplier details**. Select **Supplier name**, **Supplier code** and **Payment terms**.

![Supplier name, Supplier code and Payment terms under Supplier details in the Design fields tree.](/images/list-template-fields.jpg)

Expand [List fields](/platform/pages/list/#list-view-fields). Keep **ID** so the buyer can open a record. Use the bin beside **Process Name** and **Modified** if you want to remove those columns from the view. Leave all three supplier fields visible for the first check.

### Build the Payment window column

Select **Add column** under **List fields**. Enter **Payment window** as the title and paste this template. Leave **Hide column** and **Link to form** clear for this new column.

```handlebars
<strong>{{row.properties.supplierCode}}</strong><br>
{{#if (eq row.properties.paymentTerms "14 days")}}
  <span class="label label-primary">
    <span class="fa fa-clock-o" aria-hidden="true"></span> 14 days
  </span>
{{else if row.properties.paymentTerms}}
  {{row.properties.paymentTerms}}
{{else}}
  <span>Check payment terms</span>
{{/if}}
```

[Download the Payment window template](/downloads/list-widget/payment-window.hbs)

[![Payment window in the column editor with the supplier code and the three possible results for payment terms.](/images/list-template-template.jpg)](/images/list-template-template.jpg)

`row` is the current record. `{{row.properties.supplierCode}}` inserts its supplier code. The `eq` comparison checks for the exact text `14 days`. Any other non-empty value appears as entered. When the value is missing, the buyer sees **Check payment terms**. Keep the double braces so Handlebars escapes field text.

Select **OK**. Check that the new column appears alongside its source fields.

![List fields includes the two source columns and Payment window above the Add column and Add action controls.](/images/list-template-columns.jpg)

Select **OK** to close the List settings. Select **Save** on the page and wait for **Page saved successfully**. Compare the code and terms in each row with **Payment window** before hiding anything.

[![The original values and Payment window match on both rows. Only the 14-day term has a clock.](/images/list-template-comparison.jpg)](/images/list-template-comparison.jpg)

### Hide the duplicate columns

1. Reopen **Update configuration** and expand **List fields**. Use the pencil beside **Payment terms**.
2. Select **Hide column**. Leave **Visible only to** blank to hide this source column for everyone. Select **OK**. Repeat for **Supplier code**.
3. Keep both fields in **List fields**. Select **OK**, save the page and reload it. Sort by **Supplier name** in both directions. Check that `SUP-002` and **14 days** stay with Birch AV Demo.

[![Hide column is selected. The help explains how Visible only to controls exceptions.](/images/list-template-visibility.jpg)](/images/list-template-visibility.jpg)

**Hiding a column still lets the template display its value.** Only include information the intended audience may see. Review [dashboard and process permissions](/security/process-level-security/#dashboard-security) before sharing.

### Try it with one row

Change the **Payment terms** setting in this example. Watch the original column and the payment window for the same supplier. This exercise runs on the page and leaves your dashboard untouched.

{{< list-template-check >}}

If you remove **Payment terms** with the bin, the template loses its input even when the supplier has terms on file. In the example below, both rows show the fallback. Add the field again under **Design fields**, compare the values, then hide the original column.

[![After removing Payment terms, both rows still show their supplier code but display Check payment terms.](/images/list-template-missing.jpg)](/images/list-template-missing.jpg)

## Adapt the template for purchase orders {#example-of-list-widget-customization}

### Show a purchase stage

A purchase can be at **Supplier Invoice** while the overall process is still in progress. For the overall [process status](/platform/designer/#instance-common-fields), select **Status** under **Common fields** and use `{{row.status}}`. For the purchasing team's stage, select the design field that stores it.

This second template assumes a text field named `InternalStatus`. Change the name and the five values to match your process. The stored value `completed` is lower case. Each icon has a text label, and an unfamiliar stage still appears by name.

```handlebars
{{#if (eq row.properties.InternalStatus "PO Request")}}
  <span class="fa fa-question-circle" aria-hidden="true"></span> PO Request
{{else if (eq row.properties.InternalStatus "Approval")}}
  <span class="fa fa-thumbs-up" aria-hidden="true"></span> Approval
{{else if (eq row.properties.InternalStatus "Supplier Invoice")}}
  <span class="fa fa-newspaper-o" aria-hidden="true"></span> Supplier Invoice
{{else if (eq row.properties.InternalStatus "Payment")}}
  <span class="fa fa-money" aria-hidden="true"></span> Payment
{{else if (eq row.properties.InternalStatus "completed")}}
  <span class="fa fa-check-circle" aria-hidden="true"></span> Completed
{{else if row.properties.InternalStatus}}
  {{row.properties.InternalStatus}}
{{else}}
  <span>Check purchase stage</span>
{{/if}}
```

[Download the purchase stage template](/downloads/list-widget/purchase-stage.hbs)

### When a buyer needs to run an action

A clock or stage icon only conveys information. To run a configured process rule, such as generating a purchase order, choose [Add action](/platform/pages/list/#add-action). Select the field or rule to trigger, choose a button icon and colour, then select **OK** and save the page.

![Add List Action offers a field or rule to trigger, a button icon and a button colour.](/images/list-template-action.jpg)

Check the rule, the user's permissions and the record's current stage before trying the button on a practice record. A rule can change a record or send a notification.

### Check the result

| What you see | What to check |
| --- | --- |
| Every row shows the fallback | Check **List fields** and the spelling of **Name (Unique)**. |
| One row shows the fallback | Open that supplier by ID and check the stored value. |
| The text appears without the clock | Compare the stored text with `14 days`, including spaces and capital letters. |
| The original columns return after a reload | Reopen each source column. Save the visibility changes separately, then reload and check again. |
| Only the first column appears | Check whether the widget is in a [layout container named Content](/platform/pages/#how-to-add-layout-containers-to-a-dashboard-page). |

For an example with a database key, see [Build a SQL materials register](/build-with-sql/materials-page/). If you are retrieving rows through the API, see [how Summaries selects fields](/apis/summaries/#5-list-results-and-field-projection). For behaviour beyond the built-in actions, explore [Global JavaScript](/low-code/global-javascript/) and [custom page widgets](/low-code/page-widget/).
