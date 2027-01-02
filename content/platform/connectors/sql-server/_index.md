---
title: "SQL Server connector"
weight: 2
typora-root-url: ..\..\..\..\static
description: "Connect Kianda to a SQL Server database, select the right authentication and gateway, and test a lookup and row update using a known key."
---

## Overview

The **SQL Server connector** lets a Kianda application read and change rows in an existing database. A List field can show names from a table. A dashboard can read a view that combines several tables. Data rules can create, find, update and delete individual records when the connected account has permission. Create or change the database schema with database administration tools.

[Build a materials app with SQL Server](/build-with-sql/) includes a practice database, a relationship diagram and two exercises you can try without connecting a server.

## When to Use

Use a SQL connection when the current data already lives in SQL Server. You can look up a category while saving a request in Kianda, or use Kianda as the editor and [write the material directly to SQL](/build-with-sql/save-material/). Decide which system owns each record and which key you will use to reopen it.

## Prerequisites

- Check [existing data sources](/platform/connectors/) before adding one. To register a connection you need **Administrator** or **Manage datasources** access.
- Ask the database owner for the server and database names, the authentication method and an account with the access needed for the planned operations. Identify one test row and its primary key.
- Confirm where the server can be reached from. For a private network, identify a suitable [Kianda Cloud Connect](/platform/connectors/kianda-cloud-connect/) host.

## Configuration Steps

### 1. Access the Connector Setup

Open **Administration > Data sources > Add new** and select **SQL Server**. Select an existing connection by name if you only need to inspect it.

### 2. Fill in Connection Details

| Setting | What to enter |
| --- | --- |
| **Display name** | The name designers select, for example `Kianda PLM Pilot`. Include the environment if several connections look similar. |
| **Server** | The SQL Server host name or address reachable from the connection host. |
| **Database** | The actual database name, for example `KiandaPLMPilot` or `PLM`. The display name can be different. |

#### Optional Authentication Settings

For Windows authentication choose **Trusted connection**. This uses Kianda Cloud Connect. Verify which Windows identity reaches the database from that host. For SQL authentication leave **Trusted connection** off and supply the authorised SQL **User** and **Password** in the connection settings. The server must accept that authentication method.

#### Using Local SQL Server with Kianda Cloud Connect

If the database is on a private network, use **Use Kianda Cloud Connect** and choose the registered machine under **Connectors**. Confirm that this machine can reach the server and database. See [Data gateway](/platform/connectors/data-gateway/) for the network path.

### 3. Validate and Save

Select **Test connection**. After a successful test, select **Save** and check the confirmation. A successful connection alone does not demonstrate that the account can read a particular view or update a table.

### 4. Secure Connection Access

Open **Security**. Check **Connection administrators** and **Connection users** separately. Where row restrictions are needed, check the available [server-side filters and operation coverage](/platform/connectors/connection-security/) with the database owner. Confirm the settings, save the connection and check it again with a test user.

### 5. Exit Setup

Select **Close**. Open the source picker in a **Find items** rule. Expand the database, then **Tables** or **Views**. Choose the object you intend to query. If it is absent, recheck the selected database and the account’s access.

## Local Server Connection Walkthrough

Suppose SQL Server and Cloud Connect run on the same development PC. Set **Server** to `localhost` and **Database** to the existing test database, for example `GreenITR`. For Windows authentication select **Trusted connection**, check **Use Kianda Cloud Connect**, choose that PC, then test and save. If SQL Server is on another machine, use its name as seen from the Cloud Connect host.

![Example SQL Server data source with connection and gateway settings.](/images/sql-server-example.jpg)

## Table-Level Parameters

The selected table or view supplies the available columns. For example, on a [List field](/platform/controls/input/list/) set **List source** to **Data source**, choose the SQL connection and select the employee table. Use a readable name for **Display field**, a stable key for **Value field** and a suitable column for **Sort by**.

![The data source picker with dbo.Employee selected under Tables.](/images/sql-server-employee.jpg)

Compare the available columns with the table in SQL Server. In the [materials example](/build-with-sql/material-form/), the equivalent choices are `CategoryName`, `CategoryID` and `CategoryName`.

![The employee List shows FirstName in both fields and PersonID in the available column list.](/images/sql-server-columns.jpg)

*The screenshot illustrates the available columns. For a lookup that reopens one employee, change **Value field** to `PersonID`. Two employees can have the same first name.*

## Post-Setup: Next Steps

| Operation | How to check it with a practice row |
| --- | --- |
| [Find items](/build-with-sql/load-material/) | Filter by the known ID. Check the returned ID and name, then try a missing ID. |
| [Create item](/build-with-sql/save-material/) | Map required values to a base table. Capture the SQL-generated key on success. |
| [Update item](/platform/rules/data/update-item/) | Filter by the returned key. Map only the intended changes and read the row back. |
| [Delete item](/build-with-sql/delete-material/) | Use a separate confirmation and a disposable row. Verify removal independently. |

## Best Practices for Developers

Use distinct connection names for test and production. Keep the primary key available even when [hiding a List column](/build-with-sql/materials-page/). After changing the database, gateway or authentication method, repeat both an allowed operation and one that should be denied. If a form needs to update multiple tables together, [plan the transaction and recovery](/build-with-sql/release/) with the database owner.
