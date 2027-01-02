---
title: "Oracle Database connector"
linkTitle: "Oracle Database"
weight: 5
typora-root-url: ..\..\..\..\static
description: "Connect Kianda to Oracle Database. Distinguish the service, schema and login, select a gateway if needed and check access to a material by its key."
---

Use the **Oracle** connector to display information from Oracle Database in Kianda and run [data rules](/platform/rules/data/) to read, create, update or delete rows. Prepare tables and views in Oracle and grant the account access to the operations it needs.

In the [PLM materials app](/build-with-sql/), the register can read a view while the editor writes directly to the materials table. If you already have a connection, [match your Oracle objects to the PLM example](/build-with-sql/database/#use-mysql-or-oracle).

## How to get started

Ask the database administrator for the **connect identifier**, the **schema that owns the tables**, a login and one practice row with a known key. These details serve different purposes. For example, the login might read a materials table owned by another user.

With **Administrator** or **Manage datasources** access, open **Administration > Data sources**. Look for an existing entry first. For a new connection, select **Add new > Oracle**. Choosing the tile creates an **incomplete** entry. If you close it, reopen it by name to finish.

[![Oracle details with an example service in Data Source and PLM_OWNER in Schema. User and Password are empty.](/images/database-oracle-fields.jpg)](/images/database-oracle-fields.jpg)

*The training values are examples. Confirm the connection format with your database administrator.*

| Oracle details | What to enter |
| --- | --- |
| **Display name** | The name designers select in Kianda, for example `Materials training – Oracle`. |
| **Data Source** | The Oracle connect identifier supported by your connection setup. Where [Easy Connect](https://docs.oracle.com/en/database/oracle/oracle-database/19/netag/configuring-naming-methods.html) is available, `oracle.example.invalid:1521/PLMTRAIN` illustrates `host:port/service_name`. |
| **Schema** | The [owner of the objects](https://docs.oracle.com/en/database/oracle/oracle-database/19/admqs/managing-schema-objects.html) you need. For `PLM_OWNER.MATERIALS`, enter `PLM_OWNER`. |
| **User** | The Oracle login. If it differs from the owner, check its permissions on the required tables and views. |
| **Password** | The password for that Oracle login. Keep credentials out of **Data Source** and process fields. |
| **Use Kianda Cloud Connect?** | Enable this to reach a private service through a [registered machine](/platform/connectors/kianda-cloud-connect/). Confirm that the machine can resolve the connect identifier. |
| **Connectors** | Appears when Cloud Connect is enabled. Choose the appropriate machine. Leave **Use any available** only if every eligible machine can reach the same service with the required access. |

[![Use Kianda Cloud Connect selected, showing the Connectors choice Use any available.](/images/database-gateway.jpg)](/images/database-gateway.jpg)

### Test and save

1. Select **Test connection**. If **Status** shows **test failed**, check the service name, [network path](/platform/connectors/data-gateway/) and credentials from the connection host.
2. After **Connection test succeeded**, select **Save** and check for **Details saved successfully**. Open **Security** to [set connection administrators and users](/platform/connectors/connection-security/). Save the settings and select **Close**.
3. With the source **ready**, [inspect it in Designer](/build-with-sql/database/#inspect-the-source-in-designer). In your test form, use **Find items** to read the practice row by its key. If sign-in works but the table is missing, check **Schema** and the login’s access to that owner’s objects.

<a id="whats-next-idea-iconimages18png"></a>

## What’s next

Use your Oracle source to [build the General form](/build-with-sql/material-form/), [add an Open link for each row](/build-with-sql/materials-page/#add-open-to-each-row) and [load one material](/build-with-sql/load-material/). Check that [Create item returns the key you need for Update item](/build-with-sql/save-material/#2-add-create-item-second). Then [test both saves against the register](/build-with-sql/checks/#a-five-minute-check-of-the-editor).
