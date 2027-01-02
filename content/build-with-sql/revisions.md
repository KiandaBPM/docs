---
title: "Compare two revisions without changing the released film"
linkTitle: "7. Compare revisions"
weight: 7
typora-root-url: ..\..\static
description: "Follow MaterialID to suppliers and RevisionID to specifications and safety. Add a first draft to a practice material using keys returned by Create item."
---

The proposed film would save €0.23 per kg at the pilot prices. If you overwrite the thickness in a single material record, Production loses the specification it still needs. Keep the identity of the material stable and put proposed changes in a new revision.

## Follow two keys

Open `MAT-00124` from the [Materials page](/build-with-sql/materials-page/). Use the [Safety table](/build-with-sql/safety-actions/) to identify both revision numbers. In `03_Check_Pilot.sql`, compare the rows for the **Thickness** property.

| Revision | Thickness | Unit cost | Safety | Status |
| --- | --- | ---: | --- | --- |
| 1 | 60 µm | €1.85/kg | Reviewed | Released |
| 2 | 55 µm | €1.62/kg | Pending | Under review |

Use `MaterialID` to find both revisions. To inspect just **one**, take its `RevisionID`. The number `2` is a label within this material. Other materials can also have a revision 2.

**What if Quality orders a test?** [Link a lab request to revision 2](/platform/connectors/rest/laboratory-revision/). The lab returns its own ID for each test. Keep it separate from the SQL revision key so that two tests on the same film can be tracked independently.

## Show the selected specification

Try this extension on **Safety**, leaving the review table read-only.

1. Add a **List** called **Revision**. Use **Data source > Kianda PLM Pilot > Views > dbo.vwMaterialRevisions**. Filter `MaterialID` **Equals** **General > Material ID**. Display `RevisionNumber`, use `RevisionID` as the value and sort by `RevisionNumber`. Check the choices after the parent loads.
2. Add a read-only [Table](/platform/controls/input/table/) called **Specification** with **Property**, **Value** and **Unit**. Add a button **Show specification** with no save or submit rule. Clear any previous table results before a fresh lookup.
3. On the button add **Find items** for **Tables > dbo.Specifications**. Require both the loaded material and the revision selection. Filter `RevisionID` **Equals** **Safety > Revision**. Choose **Map results to table > Yes**, **Specification** and **Override**. Allow multiple rows.
4. Map **Property** from `PropertyName`, **Value** from `PropertyValue` and **Unit** from `Unit`. Test each revision in turn. Expect two properties each time. **Thickness** changes from **60** to **55** and retains its unit.

A revision can have several properties but only one safety assessment in this schema. For a single assessment read **dbo.MaterialSafety** by `RevisionID`. Use the returned `SafetyID` to target an edit. A missing review and an existing review marked **Pending** are different states.

## Find the two suppliers

To practise a different relationship, use **Find items** on **dbo.MaterialSuppliers**. Filter by the loaded `MaterialID` and map `MaterialSupplierID`, `SupplierID` and `SupplierReference` to a table. To show names, use a [List column](/platform/controls/input/list/) bound to **dbo.Suppliers** with **SupplierName** as display and **SupplierID** as value.

The film links to supplier codes `SUP-05` and `SUP-06`. A supplier can supply other materials. To change one supplier reference, filter **Update item** on the link’s `MaterialSupplierID` and its `MaterialID`. Editing the shared supplier name would affect other materials too. The pair of material and supplier must be unique.

## Optional exercise — give the sleeve a first draft

Use only the [practice sleeve](/build-with-sql/save-material/) you created, with permission to add child records. Leave the film untouched. Start by confirming that your sleeve has no revisions. Use separate buttons and verify each return before continuing.

| Action | **Create item** target and input mappings | Capture on success |
| --- | --- | --- |
| **Create first draft** | `dbo.MaterialRevisions`. Map the loaded `MaterialID`, revision number `1`, cost `0.12` and currency `EUR`. The default status is **Draft**. | `RevisionID` into **Draft revision ID** |
| **Add thickness** | `dbo.Specifications`. Map **Draft revision ID** to `RevisionID`, `Thickness` to `PropertyName`, `0.5` to `PropertyValue` and `mm` to `Unit`. | `SpecificationID` |
| **Start safety review** | `dbo.MaterialSafety`. Map **Draft revision ID** to `RevisionID`. The default review state is **Pending**. | `SafetyID` |

Require a confirmed parent key at each step. Disable a repeated create once its key is known. After reopening, look up existing rows before enabling the buttons. If a later insert fails, reload its parent and repair just the missing child. Successful earlier rules can already have committed.

**Check it.** Refresh the register. The sleeve now has latest revision **1**, status **Draft** and no released revision. A second attempt to create revision 1 would conflict with the unique material/revision pair. In a shared app, allocate revision numbers under database control to handle two people starting a change together.

[Next, show who still needs to act on Packaging film](/build-with-sql/approvals/).
