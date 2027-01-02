---
title: "Test the app from link to database"
linkTitle: "11. Test and troubleshoot"
weight: 11
typora-root-url: ..\..\static
description: "Verify the SQL row count and key after each action. Diagnose blank links, duplicate inserts, missing approvals and incorrect revision or access results."
---

An editor can display the right name even if a save reached the wrong row. Check the register in a second tab or, for the SQL Server pilot, use the read-only `03_Check_Pilot.sql` from the [pilot download](/build-with-sql/database/). Compare keys as well as labels. Run the tests on fictional data with notifications disabled.

## A five-minute check of the editor

Record the starting count and pick an unused code. Use the same code throughout. If your team has already edited the pilot, expect a change relative to your starting count.

| Action | Expected evidence |
| --- | --- |
| Use **New material** above the List | The address has no `materialId`. All four visible inputs start empty. |
| Try an empty save | Required fields are highlighted. No SQL row appears. |
| Create a sleeve | Exactly one extra row with a new `MaterialID`. The revision columns can be blank. |
| Change its name without closing and save again | Same ID, revised name, no extra row. |
| Refresh **Materials** and use **Open** on the sleeve | The address contains the key and General shows the corrected name. |
| Change the name and close without saving | A fresh visit still shows the last SQL value. |
| Open a non-empty, missing key and try a save with populated fields | No insert and no update. Return to the register. |
| Open the film, then a different material | General, Safety and Actions all match the selected key. No rows carry over. |

If your design also creates a Kianda record, inspect every button, form and process rule, including the other tabs. Check the design version opened by each link. A **Save process** or **Submit process** rule left on an old button can change the behaviour. Compare the process records before and after the test with an account that can see them.

## Confirm the SQL result

The queries below use SQL Server syntax. With [MySQL or Oracle](/build-with-sql/database/#use-mysql-or-oracle), filter the register by your unique code and compare the key, name and number of matches after each save. If you have no register view, check the materials table directly.

In a query window connected to the dedicated SQL Server pilot, replace the example code with your test value. Run this after each save. The first result should keep the same ID. The second should contain one row for that code with the count `1`.

```sql
SELECT MaterialID, MaterialCode, MaterialName, CategoryName,
       UnitOfMeasure, ReleasedRevisionNumber, LatestRevisionNumber
FROM dbo.vwMaterialRegister
WHERE MaterialCode = N'MAT-TEST-01';

SELECT MaterialCode, COUNT(*) AS MatchingRows
FROM dbo.Materials
WHERE MaterialCode = N'MAT-TEST-01'
GROUP BY MaterialCode;
```

On a fresh pilot, the film has two revisions, two actions, five decisions and one pending Quality review. Compare those rows with checks 2–5 in the script. Production should see revision 1. If your team has exercised a release, compare with the recorded decisions and the actual released revision instead.

## Trace a symptom to its cause

| Symptom | First check |
| --- | --- |
| **New material** opens an old item | Clear the Link widget’s query parameters and turn off **Append query?**. |
| **Open** has an empty ID | Include `MaterialID` in [List fields](/build-with-sql/materials-page/). Use `row.properties.MaterialID` and reload the saved page. |
| Address is right but the form is empty | Check parameter case, on-load order, numeric condition, SQL filter, read access and result mappings in [Load a material](/build-with-sql/load-material/). |
| Category is empty or the write fails | Check the List value and the returned column. Both must use `CategoryID`. |
| Second save attempts an insert | Inspect **On success mapping** and [rule order](/build-with-sql/save-material/). Confirm the generated ID reached the form. Look up the code before retrying. |
| New row cannot be found in Production | Check the register first. The released view excludes materials without a released revision. |
| More than one row changes | Stop write testing. Have the database owner assess the affected rows and recovery. Inspect the row filter before any further use. |
| A tab shows stale or duplicate rows | Clear previous results before a repeated search. Check **Override**, the material filter and whether on-load rules ran again. |
| An approval appears twice | Compare `TaskID`, department and round. Two parallel tasks are expected. Check 6 flags inconsistent task and decision pairs. |

## Before a wider trial

- Test as an editor, a reviewer and someone outside the audience. Check the page, direct form URL, SQL query and operation independently. A hidden column and a valid key give no permission to read or change the row.
- Try a duplicate code in a disposable new form. The unique constraint should protect the first row. Keep the failed input available for correction. Confirm no notification went out.
- Open the same practice material twice. The sample filters updates by ID alone. It does not detect another editor changing that row. For shared editing, add a version check at the data boundary and handle a conflict by reloading and comparing.
- Test interrupted writes, simultaneous reviews and a repeated decision before enabling [approval automation](/build-with-sql/release/). Keep a recovery procedure for partial work.

[Return to Build with SQL](/build-with-sql/) · [Data rules](/platform/rules/data/) · [Data source security](/platform/connectors/connection-security/) · [Page widgets](/platform/pages/).
