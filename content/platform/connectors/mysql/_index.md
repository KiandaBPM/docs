---
title: "MySQL connector"
linkTitle: "MySQL"
weight: 4
typora-root-url: ..\..\..\..\static
description: "Connect Kianda to a MySQL database. Check the server, database, account and gateway, then use a known material to test the connection."
---

## When to use

Use the **MySQL** connector when your records already live in MySQL. A [List field](/platform/controls/input/list/) can show category names from a table. [Data rules](/platform/rules/data/) can read, create, update or delete rows where the account has permission.

In the [PLM materials app](/build-with-sql/), Kianda opens a material, lets the user edit it and writes changes directly to the database. If you already have a connection, go straight to [using your own tables with the example](/build-with-sql/database/#use-mysql-or-oracle).

## Before getting started

Ask the database owner for a training database, an account and one known row with its key. Prepare the tables in MySQL. To register a connection you need **Administrator** or **Manage datasources** access.

## How to get started

Open **Administration > Data sources**. Look for an existing entry first. For a new connection, select **Add new > MySQL**. Choosing the tile creates an **incomplete** entry. If you close it, reopen it by name to finish.

[![MySQL Server details with a sample server and database. User and Password are empty.](/images/database-mysql-fields.jpg)](/images/database-mysql-fields.jpg)

*The training values are examples. Replace them with your own connection details.*

| MySQL Server details | What to enter |
| --- | --- |
| **Display name** | The name designers select in Kianda, for example `Materials training – MySQL`. |
| **Server** | The host name or IP address of the MySQL server as seen from the machine making the connection. |
| **Database** | The existing database on that server, for example `materials_training`. Select a table later, in the field, widget or rule. |
| **User** | The MySQL login. Check that the [account can connect from the intended host](https://dev.mysql.com/doc/refman/8.4/en/account-names.html). |
| **Password** | The password for that MySQL account. Keep it out of process fields. |
| **Use Kianda Cloud Connect?** | Enable this to reach a private server through a [registered machine](/platform/connectors/kianda-cloud-connect/). With this option, `localhost` means that machine. |
| **Connectors** | Appears when Cloud Connect is enabled. Choose a machine that can reach the database. Leave **Use any available** only if every eligible machine can reach the same database with the required access. |

[![Use Kianda Cloud Connect selected, showing the Connectors choice Use any available.](/images/database-gateway.jpg)](/images/database-gateway.jpg)

### Test and save

1. Select **Test connection**. If **Status** shows **test failed**, check the [network path](/platform/connectors/data-gateway/), database name and login from the connection host.
2. After **Connection test succeeded**, select **Save** and check for **Details saved successfully**. Open **Security** to [set connection administrators and users](/platform/connectors/connection-security/). Save the settings and select **Close**.
3. With the source **ready**, [inspect it in Designer](/build-with-sql/database/#inspect-the-source-in-designer). In your test form, use **Find items** to read the known row by its key. If a table is missing, check the selected database, [table name and case](https://dev.mysql.com/doc/refman/8.4/en/identifier-case-sensitivity.html) and read access.

<a id="whats-next-idea-iconimages18png"></a>

## What’s next

Follow the PLM example with your MySQL source. [Show category names and store their IDs](/build-with-sql/material-form/#give-the-user-a-choice-of-categories), [put New material above the register](/build-with-sql/materials-page/#start-with-the-link-widget) and [load the selected row](/build-with-sql/load-material/). Before allowing edits, [save a practice material twice](/build-with-sql/save-material/#4-prove-it-with-a-carton-sleeve). Check for one new row with the same key after both saves.
