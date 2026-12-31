---
title: "Connect to data sources"
linkTitle: "2. Add supplier choices"
description: "Start with a supplier dropdown. Then learn how to connect it to a directory."
weight: 2
typora-root-url: ..\..\..\static
---

[Quick start](/quick-start/) · **Step 2 of 4** · Back to [Forms and controls](/quick-start/form-controls-layout/)

<a id="1-introduction"></a>

Where should the supplier names come from? If you control a short set of options, you can enter them directly. If another team maintains a directory, connect to its records so buyers can choose from the approved names.

For the first build, add two fictional suppliers to the **Purchase request** form you made in step 1. You can finish all four steps without a connector or external credentials.

<a id="3-integrating-data-sources-with-process-apps"></a>

## Give the buyer two choices

1. In **Administration** > **Designer**, open your **Practice purchase request** draft. Select the **Purchase request** form. Choose **Controls** > **Input** > **List**.
2. In **New field - List**, enter `Supplier` as the **Title** and check **Name (Unique)**. Choose **Entered manually** under **List source**.
3. Replace all the sample entries in **Display Field**. Copy these two lines, with one supplier per line.

```text
Alder Office
Birch Audio
```

4. Leave **Enable different value and text fields** clear. Select **Dropdown list**, use `Select a supplier` as the **Placeholder** and confirm with **OK**.
5. Select the new field. Set **Layout** and **Mobile Layout** to **12**. Leave **Required** clear and the starting selection blank. Save the design.

![The Supplier settings use Entered manually, two names on separate lines, one shared value and label, and Dropdown list.](/images/quick-start-choices.jpg)

**Why leave Supplier optional?** A buyer can submit a small purchase without a supplier. Making the whole field required would block that case too. In step 3 you will make the check depend on the cost.

## Test a change of mind

Select **Run**. Before you select anything, the placeholder should be visible. Choose **Alder Office**, then switch to **Birch Audio**. Can you see just one selected supplier? Exit with the red **X**, reopen **Run** and check a fresh request starts blank. Leave **Save** and **Submit** inside the form alone.

- **One long option?** Replace the separator between the two names with a line break.
- **Choice 1 still appears?** Reopen the List pencil and remove the sample entries.
- **Two choices can be selected together?** Use **Dropdown list** instead of a multiple-selection format.

<a id="6-summary"></a>
<a id="quick-start"></a>

**Checkpoint** · The buyer can select either supplier or leave the field blank. [Next, check the cost when the buyer selects Submit →](/quick-start/plan-your-process/)

<a id="5-data-source-connectors-in-kianda"></a>

## When the options live elsewhere

Return here after the first build. Keep the two manual choices for now. A **connector** describes how Kianda communicates with a system. A **data source** is a configured connection to that system. A **List** is the control the buyer uses to choose a value.

| Who maintains the options? | Choose this List source |
| --- | --- |
| The process designer | **Entered manually**. Use [separate labels and codes](/platform/controls/input/list/#give-each-purchase-type-a-code) if the stored value should differ. |
| The person filling in this form | **Form data**. Read the choices from another field such as the rows of a table. |
| A team maintaining a directory in Kianda or another system | **Data source**. Select the record to use and decide what to show and store. |

<a id="31-list-control-data-binding"></a>

### Connect to a supplier directory

Try this in a separate practice copy with a published **Supplier Directory** and two fictional supplier records. The [List guide](/platform/controls/input/list/#show-a-supplier-name-and-use-its-id) includes the directory setup. Check that the requester can read those records.

1. Edit **Supplier** with its pencil. Change **List source** to **Data source**. Choose **Datasource** > **Kianda** > **Processes** > **Supplier Directory**. Select **OK**.
2. For **Display field**, select **Supplier record** > **Supplier details** > **Supplier name**. For **Value field**, choose **Common fields** > **Process ID**. Sort by supplier name in ascending order.
3. Confirm, save and preview. Check that the names appear. If two suppliers share a name, their IDs still distinguish the records. Give buyers a label they can distinguish too.

![Supplier name is used for display and sorting. The selected value is the directory record's Process ID.](/images/list-supplier-key.jpg)

<a id="32-find-items-rule-data-query"></a>

### Bring the payment terms onto the form

A List lets the buyer **choose** a supplier. [Find items](/platform/rules/data/find-items/) can **copy** details from the chosen record. Match the directory's **Process ID** to the purchase form's **Supplier** value. Map payment terms into a separate field on the purchase form.

[Clear the copied details before the lookup](/platform/controls/input/list/#clear-old-details-before-a-lookup). A query with no matching rows can leave the old values in place. Select one supplier, switch to another, then clear the selection. The old terms should disappear.

<a id="33-saving-form-inputs-to-data-sources"></a>

**Writing back is a separate decision.** Saving a purchase records its answers in Kianda. Updating an external directory needs an explicit action, such as [Create item](/platform/rules/data/create-item/) for a new entry or [Update item](/platform/rules/data/update-item/) for an existing key. Test with disposable records and verify the destination before allowing writes.

<a id="2-accessing-and-registering-data-sources"></a>
<a id="navigating-to-the-data-sources-admin-menu"></a>

### Use an external source

With **Administrator** or **Manage data sources** access, open **Administration** > **Data sources**. Check for an existing approved connection first.

<a id="registering-a-new-data-source"></a>

For a new connection, select **Add new**, choose the [connector](/platform/connectors/) and follow its settings. Use **Test connection** with authorised test details. A successful connection test still leaves the form's filters, mappings and user access to check.

<a id="4-best-practices"></a>

- <span id="performance-optimization"></span>**Too many results?** Filter at the source and verify a known supplier beyond the first page.
- <span id="security-considerations"></span>**Works only for an administrator?** Check access with the intended user. Keep credentials out of form fields.
- <span id="managing-data-source-changes"></span>**Changed a source column?** Recheck the label, stored key and result mappings against an existing record and a fresh selection.
