---
title: "Load one SQL row when the form opens"
linkTitle: "4. Load a material"
weight: 4
typora-root-url: ..\..\static
description: "Read materialId with QueryString, validate the requested key and map a single Find items result to the General form. Keep failed lookups out of the create path."
---

The [Materials page](/build-with-sql/materials-page/) always opens a fresh form. It can ask for an existing material by putting `materialId` in the address. A request to load a material and confirmation that the material was found are two different pieces of information. Keep both.

## 1. Read the address

1. Open **PLM Material** in **Administration > Designer**. Select the process title. Under **On load rules**, choose **Add a rule > Data > Set form field**. Name it **Read the material link**. Use process-level rules so this happens when the form opens, before someone selects a button.
2. In **Field value mapping**, choose **General > Requested ID** on the left. On the right, open the [Expression builder](/platform/rules/general/expression-builder/) with **…**. Enter the expression below and confirm it. Use the same parameter name and case as the row link.
3. Save the [Set form field rule](/platform/rules/data/set-form-field/). Keep it first. Check that the **On load rules execution mode** includes new forms. Both entry points start a new form.

```text
QueryString('materialId')
```

[![Set form field maps the expression QueryString('materialId') to General, Requested ID.](/images/plm-read-link.jpg)](/images/plm-read-link.jpg)

An absent parameter gives an empty string. A link ending in `materialId=` can look just like a new request. The [Open template](/build-with-sql/materials-page/#add-open-to-each-row) checks `{{#if row.properties.MaterialID}}` so it offers no **Open** button for a row without a key. Test the link before allowing writes.

## 2. Read the row

Add a second process rule, **Data > Find items**. Name it **Load the material**. Leave **Material ID** blank until the query returns a row.

| Setting | Choose | Purpose |
| --- | --- | --- |
| **Edit conditions** | **Requested ID Matches pattern** `^[1-9][0-9]{0,8}$` | Only attempt the lookup for a positive key of one to nine digits. This is a pilot limit. Adapt it to your key type and range. |
| **Select data source** | **Kianda PLM Pilot > your database > Tables > dbo.Materials** | Read the editable material, even if it has no revision. |
| **Data source filter** | **Add a conditions group**. Select SQL `MaterialID`, **Equals**, then **General > Requested ID**. | Identify the row. Select the form field as the value, rather than typing its label. |
| **Max rows** | `1` | Return one row. The primary key guarantees uniqueness. |
| **Map results to table** and **Enable offline cache** | **No** for both | Populate individual controls from an online query. |

In **Results mapping**, set the form field on the left and the returned column on the right. Use **Add mapping** for each pair.

| General field | Data source field |
| --- | --- |
| Material ID | `MaterialID` |
| Material code | `MaterialCode` |
| Material name | `MaterialName` |
| Category | `CategoryID` |
| Unit of measure | `UnitOfMeasure` |

Confirm the rule. **Requested ID** stays unchanged. Returning `CategoryID` lets the List show the corresponding name. Returning `MaterialID` gives subsequent rules a key to work with.

## 3. Handle a missing record

A [Find items](/platform/rules/data/find-items/) query can return no rows without clearing old field values. This design starts each visit with empty controls. If you add an in-place search, clear the previous **Material ID**, displayed fields and related rows *before* each search. Keep the newly requested key. Clear stale messages too.

For a more helpful form, add a read-only **Load message** field. After **Find items**, use **Set form field** when **Requested ID Not blank** **And** **Material ID Is blank**. Display `This material could not be opened. Return to Materials and refresh the list.` Use the same recovery advice for a connection error. Keep the write conditions in the next lesson even if you hide the button.

## Check three visits

Save the design and test the version available to your pilot users. Open each visit afresh.

| Start from | Requested ID | Material ID | Expected result |
| --- | --- | --- | --- |
| **New material** | Empty | Empty | Blank General form |
| **Open** on `MAT-00124` | Key from the link | Same key returned by SQL | Packaging film, Flexible films, kg |
| A non-empty key you confirmed is absent, such as `999999999` in the fresh pilot | Supplied value | Empty | No row to edit. Neither write should run. |

If every link loads the first material, stop before enabling any writes. Check the **Data source filter**. **Edit conditions** determines when a rule runs. It cannot narrow the result set.

[Next, make Save material choose one write](/build-with-sql/save-material/).
