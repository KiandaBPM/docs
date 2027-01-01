---
title: "Put New material above the materials register"
linkTitle: "3. Build the Materials page"
weight: 3
typora-root-url: ..\..\static
description: "Add a Link widget for new materials and a SQL-backed List with a Handlebars Open column. Pass each row’s MaterialID to the same Kianda form."
---

Give people two ways into the same [General form](/build-with-sql/material-form/). **New material** belongs at the top because there is no row to select yet. **Open** belongs on each row because that row supplies the key.

[![A separate New material tile sits above a SQL register with an Open button at the right of each row.](/images/plm-start.jpg)](/images/plm-start.jpg)

## Start with the Link widget

1. From a dashboard, select **Create a new page**. Enter **Materials**, check the generated name and set **Group** to **PLM**. Use **Visible to** to limit the [page](/platform/pages/) to the pilot team.
2. In **Edit current page**, choose **Link**. In **Add widget**, enter **New material**. Give the widget a full row. You can hide the widget header so the label appears just once.
3. In **Edit button links**, edit the first entry. Set **Link text** to **New material** and **Link description** to `Add a material to the SQL register`. Choose the plus icon if you want to match the example.
4. Select **New Process**. Set **Target process** to **PLM Material**. Leave **Show in dialog?** clear to open the form as a page. Leave **QueryString parameters** empty and **Append query?** off. Carrying a previous page’s `materialId` into this link could reopen an existing material.
5. Confirm the link and widget with **OK**, then save the page. Select **New material**. Copy the path and query from the address bar. In this example they are `/forms/plm-material?isNew=1`. Return to the page.

**List already on the page?** In edit mode select **Move Widget** on the Link, choose **Move Before**, select **Material register** and choose **Move**. Save the page. See [Link widget settings](/platform/pages/link/) for display and audience options.

## Read the register from SQL

1. Choose **Edit current page > List**. Call the widget **Material register**. Use **Update configuration** (pencil) to reopen its data settings.
2. Set **Data from** to **Data source**. Select **Kianda PLM Pilot > your database > Views > dbo.vwMaterialRegister**. For a register of basic material fields alone, you can select **Tables > dbo.Materials** instead. The view adds category names and the two revision numbers.
3. Turn off **Show 'Add process' button?** and **Show delete button?** in this example. The Link above handles creation. Keep deletion out of the everyday register.
4. Under **List view fields**, use **Design fields** to add the SQL columns below. In **List fields**, remove any unused default process columns. Edit the labels with the pencil.

[![The data source picker shows Kianda PLM Pilot and six pilot views, with dbo.vwMaterialRegister selected.](/images/plm-register-source.jpg)](/images/plm-register-source.jpg)

| Field from the view | Column title | Why include it |
| --- | --- | --- |
| `MaterialCode`, `MaterialName` | Code, Material | Recognise the item |
| `CategoryName`, `UnitOfMeasure` | Category, Unit | Check which item and unit the price refers to |
| `ReleasedRevisionNumber` | Released revision | Which version Production can use |
| `LatestRevisionNumber`, `LatestStatus` | Latest revision, Latest status | What is being proposed or reviewed |
| `MaterialID` | MaterialID | Use the pencil and select **Hide column**. Keep the field in the List for the template. |

## Add Open to each row

In **List fields**, select **Add column**. Set **Title** to **Editor**. Leave **Link to form** clear. Paste this HTML into the template editor, replacing the process path with the one you checked above.

```html
{{#if row.properties.MaterialID}}
<a class="btn btn-xs btn-primary" target="_blank" rel="noopener"
   href="/forms/plm-material?isNew=1&amp;materialId={{row.properties.MaterialID}}">Open</a>
{{/if}}
```

The `#if` check leaves the cell empty if there is no key. This prevents a broken row link from opening a blank form. The [List widget](/platform/pages/list/) renders the Handlebars expression once for each row. `row.properties.MaterialID` reads the selected SQL field. Keep its spelling and case. The HTML `&amp;` becomes `&` in the address because `isNew=1` is already the first query parameter. If your copied address has no query, start with `?materialId=` instead. Pass only the key. Read the other values from SQL after the form opens.

Choose **OK**, confirm the List and **Save** the page. Reload it so you are testing the saved template. The sample opens a new tab to keep the register available. Remove `target="_blank"` if you prefer the same tab.

## Check the two addresses

| Select | Example ending | What to check now |
| --- | --- | --- |
| **New material** | `?isNew=1` | No `materialId` |
| **Open** on Packaging film | `?isNew=1&materialId=24` | Substitute the actual numeric key for `MAT-00124` in your database |
| **Open** on another row | `?isNew=1&materialId=25` | A different key for a different material |

Both open a new Kianda form. At this stage both forms can still look blank. If **Open** is missing or the **address** ends in `materialId=`, fix the template before adding any write rules. Select `MaterialID` as a List field even when hidden. Using `{{row.MaterialID}}` produced an empty value for this SQL List.

[Next, read the address and load the selected material](/build-with-sql/load-material/).
