---
title: "Connect the PLM pilot database"
linkTitle: "1. Connect the database"
weight: 1
typora-root-url: ..\..\static
description: "Install ten SQL Server tables and six views or use a prepared data source. Check the starting records and identify the keys to use in Kianda."
---

Use a SQL table when you need to change a specific row. Use a view to give readers the columns they need from several tables. For example, a material holds a category number. A register can show the category name and the released revision alongside it.

**Already connected?** Keep existing pilot edits and [inspect the source in Designer](#inspect-the-source-in-designer). For **MySQL** or **Oracle**, skip the scripts and [match your objects to the example](#use-mysql-or-oracle).

## Set up an empty pilot

[Download the SQL Server pilot scripts (ZIP)](/downloads/kianda-plm-pilot.zip)

The scripts target SQL Server 2019 or later and Azure SQL Database. Extract the archive. Run each complete file separately with autocommit enabled. Use a **dedicated empty database**. The account used to install the schema can be different from the one Kianda uses.

| File | Where to run it | Expected result |
| --- | --- | --- |
| `00_Create_Database.sql` | SQL Server, in `master`, once. Skip for an existing empty database. For Azure SQL Database, provision the database first. | Creates `KiandaPLMPilot`. Open a fresh connection directly to that database. |
| `01_Create_Schema.sql` | In the empty pilot | Creates 10 tables and 6 views. Stops if it finds existing user tables other than `sysdiagrams`. |
| `02_Seed_Pilot.sql` | In the same pilot | Adds fictional examples. A subsequent run leaves the seeded database and later edits intact. |
| `03_Check_Pilot.sql` | In the same pilot, whenever you need to check the data | Reports counts, the film example, inconsistent task/decision pairs and the practice material. Reads only. |

If your database has a different name, set `@ExpectedDatabase` in files **01, 02 and 03** to match before running them. For example, if it is called `PLM`, use `N'PLM'`. Connect to the matching database too. Changing the variable does not change the active connection. The scripts do not create logins, grant permissions or send notifications.

## Use MySQL or Oracle

Connect a practice database using [MySQL](/platform/connectors/mysql/) or [Oracle Database](/platform/connectors/oracle-database/). The download uses SQL Server syntax. Use your own tables and test rows for the following lessons. Wherever the examples show **Kianda PLM Pilot** or `dbo`, choose your own connection and objects.

You can build the editor in lessons 2–5 with just two tables. Check these against the [diagram](#read-the-diagram).

| Pilot object | What to use in your database |
| --- | --- |
| `MaterialCategories` | A category key and name. Add a practice category such as **Paper and board**. |
| `Materials` | A generated positive integer key, unique material code, name, category key and unit of measure. Include a practice row with a known key. |
| `vwMaterialRegister` (optional) | A view that includes the material key, or use the materials table directly. Omit the category name and revision columns if your source lacks them. |

Use the names and case returned by the picker. For example, if the key appears as `MATERIAL_ID`, use `row.properties.MATERIAL_ID` in **both** the condition and the link in the [Open template](/build-with-sql/materials-page/#add-open-to-each-row). Keep the URL parameter `materialId` so the [on-load rule](/build-with-sql/load-material/#1-read-the-address) can read it.

[Check the key returned by Create item](/build-with-sql/save-material/#2-add-create-item-second) before trying a second save. Add the remaining tables and views when you reach [Safety and Actions](/build-with-sql/safety-actions/) and [approvals](/build-with-sql/approvals/). Use your own expected counts and sample codes throughout.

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

Choose your own object names if you are following the [MySQL or Oracle setup](#use-mysql-or-oracle). The paths below show the SQL Server pilot.

1. Ask the administrator for the practice source or register the [SQL Server pilot](/platform/connectors/sql-server/) as **Kianda PLM Pilot**. The display name in Kianda can differ from the database name. Allow the practice account to read the required data and to insert and update the materials table. The first five lessons need no delete rights.
2. In [Designer](/platform/designer/), open a practice design. Select **Add a rule > Data > Find items**. Choose **Select data source > Kianda PLM Pilot** and expand the database. Its name may be **PLM** or **KiandaPLMPilot**.
3. Expand **Tables > dbo.Materials**. Confirm that `MaterialID`, `MaterialCode`, `MaterialName`, `CategoryID` and `UnitOfMeasure` are available for mapping. If using the register view, find `dbo.vwMaterialRegister` under **Views**. Close the inspection rule without saving an unfiltered query.
4. Ask the database owner for one material code and its key. In [lesson 4](/build-with-sql/load-material/#2-read-the-row), you will use **Find items** to check that this key returns the expected material. If a table is missing, verify the database, schema and the connected account’s access before changing any mappings.

### Check the SQL Server sample data

Run `03_Check_Pilot.sql` or have the database owner confirm the baseline below. These counts apply to a fresh seed.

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
