---
title: "Delete one disposable material by ID"
linkTitle: "10. Delete a practice row"
weight: 10
typora-root-url: ..\..\static
description: "Use Delete item on a separate test button. Confirm the stored material code, constrain the SQL filter to one row and verify the result independently."
---

Removing a row from a form table, deleting a Kianda process record and deleting a SQL row are three different operations. Use [Delete item](/platform/rules/data/delete-item/) only for the last one. For a material with approvals or production history, preserve the record and manage its lifecycle instead.

This lesson is optional. Use a dedicated test database, an authorised test operator and a row you are prepared to lose. Leave the normal **Materials** register and its delete option alone.

## Make your own disposable row

1. Use [New material](/build-with-sql/save-material/) to create a row with an unused code such as `MAT-DELETE-01`. Give it a recognisable name. Leave it without suppliers, revisions or actions. Record the generated **Material ID** and count the rows.
2. Close and reopen it from the register. Compare the ID, stored code and name. Confirm that there are no dependent records. A blank released revision alone cannot prove this.
3. In a separate practice design, add a **Target ID** field, read-only **Matched ID**, **Stored code**, **Stored name** and **Result** fields, and a blank text field called **Confirm code**. Keep the default process save and submit actions off this design.

The seed includes an initially unlinked example, `MAT-00150`. It may have acquired dependencies since installation. Creating your own row keeps the shared sample intact.

## Separate lookup from confirmation

On a **Check material** button clear the previous match, result and confirmation first. Use [Find items](/build-with-sql/load-material/) on **dbo.Materials** with the positive ID check and `MaterialID` **Equals** **Target ID**. Map the returned `MaterialID`, `MaterialCode` and `MaterialName` into the three read-only fields. Reset the confirmation if the target changes.

On a separate **Delete practice material** button, select **Add a rule > Data > Delete item**. Use only this one write. Substitute your actual disposable code wherever the example uses `MAT-DELETE-01`.

| Setting | Required check |
| --- | --- |
| **Edit conditions**, joined by **And** | **Target ID Not blank**, **Matched ID Equals Target ID**, **Stored code Equals** `MAT-DELETE-01` and **Confirm code Equals Stored code** |
| **Select data source** | **Kianda PLM Pilot > your database > Tables > dbo.Materials** |
| **Data source filter**, joined by **And** | SQL `MaterialID` **Equals** **Matched ID** and SQL `MaterialCode` **Equals** the fixed practice code `MAT-DELETE-01` |
| **On success mapping** | Set **Result** to `Refresh Materials and verify removal.` |
| **On error mapping** | Set **Result** to `Removal not confirmed. Check the row and its dependencies.` |

**Stop if either filter is missing or the row differs from the one you created.** The rule conditions decide whether the action runs. They cannot replace the SQL filter. A foreign key can prevent removal when a revision, action or supplier link depends on the material. Preserve that protection. Never delete related history just to complete this exercise.

## Check the result

1. With the confirmation blank, try the button. The row should remain. Check again with an incorrect code.
2. If authorised to complete the exercise, compare the matched values once more, type the exact disposable code and select **Delete practice material** once.
3. Refresh the register independently. Expect the count to fall by one and the neighbouring records to remain. Start a fresh lookup by ID. Expect no match. Close the old editor to discard stale values.
4. If the result is uncertain, check the database before retrying. Re-running the seed script will not restore a deleted row. Remove the practice action and any temporary delete access through your normal administration process.

[Next, check the app end to end](/build-with-sql/checks/).
