---
title: "Data gateway"
linkTitle: "Plan a data gateway"
weight: 10
typora-root-url: ..\..\..\..\static
description: "Decide when to use Kianda Cloud Connect, choose the machine that can reach the data and isolate a failed connection."
---

A **data gateway** lets a cloud process use a resource inside your network. **Kianda Cloud Connect** is the Windows application that provides this route. It runs on a PC or server that can reach the folder, database or service. The data source tells Kianda which machine and resource to use.

For example, a buyer opens a form on a tablet and selects a certificate. The file lookup runs through the selected gateway. A path such as `C:\Training\Certificates` refers to a folder on that machine. The buyer's device can be somewhere else.

![A form requests certificates through a named data source. Cloud Connect on the chosen Windows machine reaches the folder. The result returns to the form.](/images/sources-route.svg)

*Illustration of a folder lookup. If the process also writes files, the account accessing that folder needs the corresponding permissions.*

## Decide whether you need a gateway

- **An existing connection already reaches the resource.** Check its owner, scope and [security settings](/platform/connectors/connection-security/) before requesting another installation.
- **A supported cloud service is reachable directly.** Follow the service's [connector guide](/platform/connectors/). A gateway is only needed if the selected connection and network require it.
- **A folder or service is available only on the local network.** Use a supported connector and a machine that can reach it. The [File system connector](/platform/connectors/file-system/) requires Cloud Connect. For [SQL Server](/platform/connectors/sql-server/), check the server address and authentication method.

## Choose a machine and its permissions

Ask the workspace administrator and the person responsible for the local system to confirm three things.

1. **Availability.** Pick a managed machine that will be running when people and scheduled jobs need the data. A laptop that sleeps overnight can interrupt an early morning job.
2. **Network access.** The machine needs HTTPS access to the intended workspace over port 443 and a route to the target system. Ask IT to verify the approved connection, proxy and firewall settings. The local service can have its own network requirements.
3. **Account access.** Identify the account used to connect Cloud Connect to Kianda and the identity that accesses the local resource. A successful workspace login says nothing about whether the local account can open a folder. On a network share, check both share and folder permissions for that identity.

A gateway can carry data in both directions. A rule can read a list or, with the appropriate operation and permissions, create, change or remove information. Use a read-only test resource to start. Map any values and files that leave the network in your [data residency review](/security/data-residency/).

## Downloading Kianda Cloud Connect

Check **Connectors** on the data source first. If an approved host is already available, proceed to machine selection. For a new host, follow [Download and install Kianda Cloud Connect](/platform/connectors/kianda-cloud-connect/#downloading-kianda-cloud-connect) on the intended Windows machine. You can use the download link on an existing compatible connection.

## Connecting your PC to Kianda Cloud Connect

After the administrator [connects the machine to the workspace](/platform/connectors/kianda-cloud-connect/#connecting-your-pc-to-kianda-cloud-connect), open **Administration > Data sources** and select the intended connection. Check **Use Kianda Cloud Connect** and look under **Connectors**.

- Select the machine that can reach the resource. Check its current status before testing.
- If **Use any available** is offered, use it only when every eligible machine can reach the same data with the intended permissions. Two machines can have folders with the same path and different contents.
- If the required machine is missing or **Offline**, check the application and workspace on that machine. Creating another data source will not bring a host online.

## Worked example — choose the right certificate folder

Two machines are online. Only the records server has the approved training folder. The office PC has an older copy with the same path.

1. Ask the records administrator for a distinctive fictional filename in the approved folder, such as `Training-14.pdf`.
2. On the [File system data source](/platform/connectors/file-system/), select the records server explicitly. Check the root folder, PDF pattern and search scope.
3. Run **Test connection**, review **Security** and save the connection. In a practice form, open the list as an authorised reader and compare the results with the approved folder.

**Expected result.** The list contains the known training file and excludes files found only on the office PC. If the test succeeds but the content is wrong, check the selected machine and path before changing permissions.

## Where a connection can fail

| Symptom | First check |
| --- | --- |
| Machine missing | Cloud Connect login and workspace |
| Machine offline | Host availability and network |
| Test fails | Resource address and local account |
| Test passes, list empty | Search scope, profile filter and connection user |
| Read works, write fails | Operation mapping and target permissions |

For help, record the time, the action, the status and the error without credentials or personal data. Share those details with the connection administrator or [Support](/platform/general/support/).
