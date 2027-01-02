---
title: "Build a form that edits SQL data"
linkTitle: "2. Build the General form"
weight: 2
typora-root-url: ..\..\static
description: "Set up a reusable General form with a database-backed category list, two hidden keys and a button that validates without saving a Kianda record."
---

A user needs to create a carton sleeve and later correct its name. Give them one editor for both tasks. Opening the editor starts a fresh form. The values last for that visit unless a rule sends them to the database.

Use this pattern when the business already manages its records in a database. Choose a [Kianda workflow](/quick-start/) when you want to resume a saved form or use native process assignments and history.

[![General shows Packaging film, Flexible films and kg, with Save material and Close below. Safety and Actions appear as tabs.](/images/plm-general.jpg)](/images/plm-general.jpg)

*The finished editor with a material loaded. Start with General. You will add Safety and Actions after the first successful write.*

## Create the design

1. Check that you can use the [pilot connection](/build-with-sql/database/). In **Administration > Designer**, choose **Add new process**. Enter **PLM Material** and check the suggested ID. The examples use `plm-material`. Use your actual ID in links.
2. Edit the first [form](/platform/designer/forms/) with its pencil. Set **Title** to **General**. Leave **Activate with** blank on this form.
3. Add the controls below from **Input**. Select each control to set its title and [properties](/platform/controls/). Use distinct field names throughout the design. The names below are examples. Keep the two ID fields separate.

| Title | Control and suggested name | Settings |
| --- | --- | --- |
| Requested ID | Text box, `requestedId` | Blank, optional. Clear **Visible**. Holds the value supplied in the address. |
| Material ID | Text box, `materialId` | Blank, optional. Clear **Visible**. Only a successful SQL read or insert fills it. |
| Material code | Text box, `materialCode` | Required. Up to 32 characters. Use a unique code. |
| Material name | Text box, `materialName` | Required. Up to 160 characters. |
| Category | List, `category` | Required. Show a name, return the category key. |
| Unit of measure | Text box, `unitOfMeasure` | Required. Up to 24 characters, for example `each` or `kg`. |

The lengths come from the pilot schema. Enforce them in the editor as well. If you need to watch the keys during testing, show them **read-only** in your private design. Hide them again afterwards. A hidden field is still part of the form. It cannot grant or enforce access to a row.

## Give the user a choice of categories

1. Select **Category**. In the [List field](/platform/controls/input/list/), choose **Dropdown** and set **List source** to **Data source**.
2. Under **Datasource**, select **Kianda PLM Pilot > your database > Tables > dbo.MaterialCategories**. Confirm the selection.
3. Set **Display field** to `CategoryName`, **Value field** to `CategoryID` and **Sort by** to `CategoryName`. Keep the initial selection empty.

**Check it.** In **Run**, open the list. The pilot has six categories. Choose **Paper and board**. The user sees the label. The value to send to `dbo.Materials.CategoryID` is the numeric key. When you reopen the record you will map that same number back to this List.

## Decide what the buttons do

A button’s rules determine what gets saved. Renaming a button leaves its existing rules in place. In this practice design only, select each [Button](/platform/controls/actions/button/) by its handle and expand **Rules**.

1. Remove the default **Save** button if present. It would offer a second path that saves a Kianda record.
2. Select **Submit**. Remove the default **Submit process**, **Save process** and **Close** rules. Rename the button **Save material** and keep **Perform validation** selected. Leave its SQL actions empty until [lesson 5](/build-with-sql/save-material/).
3. Keep a separate **Close** button with **Close** alone. Allow users to leave an incomplete form without validation. Check for other saving or submitting actions, including any [quick actions](/platform/designer/forms/quick-actions/) you have enabled.
4. Save the **design** in Designer. Use **Run** and try the empty **Save material** button. Expect the four required fields to flag missing values. **Close** should let you leave.

There is no draft to come back to if you close now. Later, Close will discard only the unsent edits. It cannot undo a write that SQL has already accepted.

Check [process access](/security/process-level-security/), page audience and [connection access](/platform/connectors/connection-security/) separately. Use an isolated test audience. Make the design available to those testers through your normal [publication steps](/quick-start/publish-your-process/). After changing rules, save and test the version the page actually opens.

[Next, put New material above the register](/build-with-sql/materials-page/).
