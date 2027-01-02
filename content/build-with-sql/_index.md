---
title: "Build a materials app with SQL"
linkTitle: "Build with SQL"
weight: 3
typora-root-url: ..\..\static
description: "Use Kianda with SQL Server, MySQL or Oracle Database. Create and reopen materials, follow revision approvals and show Production the released specification."
---

A supplier offers a thinner packaging film for €1.62 per kg. The film in use costs €1.85. Purchasing wants to see the saving. Production needs to know which thickness it can use today. How do you show both teams the right answer when they look up the same material?

Build a **product lifecycle management (PLM)** app. Start with one page and one form. A **New material** link above the register starts a blank form. **Open** on a row fills the same form from the database. Later, add **Safety** and **Actions** tabs and follow the film through review.

[![New material Link widget above the Material register. Each row has an Open button and separate columns for released and latest revision.](/images/plm-start.jpg)](/images/plm-start.jpg)

[Get the SQL Server pilot and sample data](/build-with-sql/database/) · [Start with an existing connection](/build-with-sql/material-form/)

**Using MySQL or Oracle?** Configure the [MySQL](/platform/connectors/mysql/) or [Oracle Database](/platform/connectors/oracle-database/) connector. Then [match your tables and keys to the example](/build-with-sql/database/#use-mysql-or-oracle) and follow the same lessons.

## Try it here

Select **New material**, enter a name and save twice. Then try opening a row that no longer exists. Watch the two ID fields and the row count. The exercise runs in this page with fictional data and needs no account.

{{< plm-lab >}}

## Where does the work go?

In the [purchase request quick start](/quick-start/), the buyer returns to a saved Kianda record. Here, the material stays in the external database. Kianda provides pages, forms, validation and data rules. The **Save material** button writes to the database. Closing the form discards any edits you have yet to send.

| What you need | How this app does it |
| --- | --- |
| Find a material later | Read a SQL view in a **List** widget. Pass the selected row’s key to a fresh form. |
| Create, read, update and delete (CRUD) | Run **Create item**, **Find items**, **Update item** and, in a separate exercise, **Delete item**. |
| See which revision is safe to use | Read the **released** revision for Production. The newest proposal can still be under review. |
| Return to an approval | Store the task, assignee and decision in SQL. Use a page to find pending work. |

Saving the **design** in Designer is still necessary. The runtime buttons in this example omit **Save form** and **Submit form**. A Kianda instance ID, draft, assignment history or process inbox is therefore not the basis for finding work. If the team needs those features, consider keeping a Kianda process record and linking it to the external material.

## Build the app

### Create a material and reopen it

1. [Connect the pilot database](/build-with-sql/database/). Use the diagram to identify the keys. The SQL Server pilot starts with 50 materials and six views.
2. [Build the General form](/build-with-sql/material-form/). Show category names while storing category IDs. Remove default saving behaviour.
3. [Create the Materials page](/build-with-sql/materials-page/). Put the Link widget first and add an **Open** column to the List.
4. [Load one material](/build-with-sql/load-material/). Distinguish a new form from a link to a missing row.
5. [Create and update](/build-with-sql/save-material/). Save a carton sleeve twice and prove you added just one row.

### Then follow a real change

6. [Add Safety and Actions](/build-with-sql/safety-actions/). Fill two related tables in the same **Activate with** group.
7. [Compare revisions and suppliers](/build-with-sql/revisions/). Find the specification behind each price and practise adding a draft.
8. [Build the approval inbox](/build-with-sql/approvals/). Reconcile one outstanding review with five earlier decisions.
9. [Check what Production can use](/build-with-sql/release/). Trace a decision through to release and plan the checks needed before automating it.

### Finish in a test database

10. [Delete a practice row](/build-with-sql/delete-material/). Keep a confirmed deletion separate from normal editing.
11. [Test and troubleshoot](/build-with-sql/checks/). Check missing IDs, duplicate codes, stale tabs, permissions and failed writes.

## Extend the app with REST

[Try the laboratory exercise](/platform/connectors/rest/laboratory-tests/) to order a tensile test for the proposed 55 µm film. Read it back, change its priority and remove your practice request. Then [add a Laboratory tab](/platform/connectors/rest/laboratory-revision/) that keeps the test tied to the selected revision. You can practise the REST calls without installing the pilot.

## Before you start

Use a practice workspace where you can design processes, edit pages and limit access to testers. For the hands-on build, ask an administrator for a Kianda connection to a dedicated test database. Use the supplied SQL Server scripts or prepare equivalent practice data in your own system. **Preview can write real rows.** Keep notifications off and use fictional records throughout. The approval exercise starts with read-only views. The scripts provide example states. You decide how to implement approval routing.
