---
title: "Connect the PLM pilot database"
linkTitle: "1. Connect the database"
weight: 1
typora-root-url: ..\..\static
description: "Install ten SQL Server tables and six views or use a prepared data source. Check the starting records and identify the keys to use in Kianda."
---

Use a SQL table when you need to change a specific row. Use a view to give readers the columns they need from several tables. For example, a material holds a category number. A register can show the category name and the released revision alongside it.

**Already connected?** Skip the installation and go to [Inspect the source in Designer](#inspect-the-source-in-designer). Keep existing pilot edits. The initial counts apply to a fresh seed.

## Set up an empty pilot

[Download the four SQL scripts together (ZIP)](/downloads/kianda-plm-pilot.zip)

The scripts target SQL Server 2019 or later and Azure SQL Database. Extract the archive. Run each complete file separately with autocommit enabled. Use a **dedicated empty database**. The account used to install the schema can be different from the one Kianda uses.

| File | Where to run it | Expected result |
| --- | --- | --- |
| `00_Create_Database.sql` | SQL Server, in `master`, once. Skip for an existing empty database. For Azure SQL Database, provision the database first. | Creates `KiandaPLMPilot`. Open a fresh connection directly to that database. |
| `01_Create_Schema.sql` | In the empty pilot | Creates 10 tables and 6 views. Stops if it finds existing user tables other than `sysdiagrams`. |
| `02_Seed_Pilot.sql` | In the same pilot | Adds fictional examples. A subsequent run leaves the seeded database and later edits intact. |
| `03_Check_Pilot.sql` | In the same pilot, whenever you need to check the data | Reports counts, the film example, inconsistent task/decision pairs and the practice material. Reads only. |

If your database has a different name, set `@ExpectedDatabase` in files **01, 02 and 03** to match before running them. For example, if it is called `PLM`, use `N'PLM'`. Connect to the matching database too. Changing the variable does not change the active connection. The scripts do not create logins, grant permissions or send notifications.

## Read the diagram

[![Ten pilot tables. Materials link to categories, suppliers, revisions and actions. Each revision has its own specifications, safety assessment and approval tasks. Each decision belongs to a task.](/images/plm-schema.svg)](/images/plm-schema.svg)

*Select the diagram to enlarge it. Arrows run from a parent to a dependent table. PK means primary key, FK foreign key and UQ unique. The dashed line is optional.*

| Keep this key | What it identifies | Where to use it |
| --- | --- | --- |
| `MaterialID` | One material, even if its name changes | Register link, General form, supplier links and actions |
| `RevisionID` | One version of that material | Specification, safety assessment and approval tasks |
| `TaskID` | One department’s assignment in one review round | Review link and decision |
| `ActionID` | A particular follow-up action | Update that action alone |

Use `MaterialCode` to recognise a material, for example `MAT-00124`. SQL generates `MaterialID`. The number in the code and the primary key can be different. Even **revision 2** only has meaning within a particular material.

## Inspect the source in Designer

1. Ask the administrator for the pilot’s [SQL Server data source](/platform/connectors/sql-server/) or register it as **Kianda PLM Pilot**. The display name in Kianda can differ from the database name. Allow the practice account to read the required data and to insert and update `dbo.Materials`. The first five lessons need no delete rights.
2. In [Designer](/platform/designer/), open a practice design. Select **Add a rule > Data > Find items**. Choose **Select data source > Kianda PLM Pilot** and expand the database. Its name may be **PLM** or **KiandaPLMPilot**.
3. Expand **Tables > dbo.Materials**. Confirm that `MaterialID`, `MaterialCode`, `MaterialName`, `CategoryID` and `UnitOfMeasure` are available for mapping. Under **Views**, find `dbo.vwMaterialRegister`. Close the inspection rule without saving an unfiltered query.
4. Run the check script or have the database owner confirm the baseline below. If a table is missing, verify the database, schema and the connected account’s access before changing any mappings.

| View | Rows at first seed | What one row represents |
| --- | ---: | --- |
| `vwMaterialRegister` | 50 | A material, including those with no revision |
| `vwMaterialRevisions` | 61 | A revision with its safety review, if present |
| `vwMaterialActions` | 19 | A follow-up for a material or one revision |
| `vwApprovalInbox` | 12 | An outstanding task on a revision under review |
| `vwApprovalHistory` | 143 | A recorded decision |
| `vwReleasedMaterials` | 37 | A material with a released revision |

**Check your starting point.** Look up `MAT-00124`. You should see **Packaging film**, released revision **1** and latest revision **2** with status **Under review**. Write down the returned `MaterialID` for your own database. You will use it to check the links.

[Next, build the General form](/build-with-sql/material-form/).
