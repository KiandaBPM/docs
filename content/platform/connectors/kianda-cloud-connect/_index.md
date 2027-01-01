---
title: "Kianda Cloud Connect"
linkTitle: "Install Kianda Cloud Connect"
weight: 21
typora-root-url: ..\..\..\..\static
description: "Install Cloud Connect on the Windows host, sign in to the intended workspace and verify the host from a data source."
---

**Kianda Cloud Connect** links a Windows machine to your workspace so supported connectors can use resources on a private network. A workspace can have several connected machines. Each data source needs a route to the system it uses.

This guide is for the person responsible for the Windows host and workspace connection. If another administrator has already installed Cloud Connect, start with [selecting the right machine](/platform/connectors/data-gateway/#connecting-your-pc-to-kianda-cloud-connect).

## Before installation

- Use the [gateway planning guide](/platform/connectors/data-gateway/) to check the machine, availability and network route. Agree who will maintain the installation and what happens when the machine restarts.
- Arrange administrator rights on the Windows machine for installation. Confirm the account under which the service will run and the access it needs to the local resource.
- Have the intended **workspace URL** and an approved Kianda administrator account for the connection. Use a dedicated account. For clients that identify the subscription by username, the email must be unique across subscriptions. If the same address belongs to multiple workspaces, confirm the supported sign-in method with the administrator first.
- Identify an existing compatible data source or arrange a test connection with its owner. You need permission to open the connection details.

## Downloading Kianda Cloud Connect

1. On the intended machine, sign in to Kianda and open **Administration > Data sources**. Open a compatible source such as **File system**.
2. Locate **Download Kianda Cloud Connect**. For an optional gateway, check whether **Use Kianda Cloud Connect** needs to be selected. If you need a new entry, [read the registration steps](/platform/connectors/#registering-a-datasource) first. Selecting a connector can create an incomplete entry.
3. Download the package from the workspace. Extract the ZIP to an approved location and identify the Windows Installer package, **CloudConnect.msi**.

[![Download Kianda Cloud Connect above the status and connection controls on File system details.](/images/sources-buttons.jpg)](/images/sources-buttons.jpg)

*The download link appears above Status. Select the image to enlarge it.*

![Extracted package with CloudConnect identified as a Windows Installer Package and setup as an application.](/images/cloud-connector-msi.jpg)

*Windows can hide file extensions. Use the Type column to identify the installer.*

> **If Windows blocks the installer or shows an unexpected warning**, stop. Ask IT to verify the download source, publisher and approved version before proceeding. Follow your organisation's installation policy.

4. Start the verified installer. In the setup wizard, select **Next**, check **Select Installation Folder**, then continue to **Confirm Installation**. Confirm the location before authorising installation.
5. On **Installation Complete**, choose **Close**. Open **Kianda Cloud Connect** from Windows.

![Kianda Cloud Connect application in Windows.](/images/kianda-cloud-app.jpg)

## Connecting your PC to Kianda Cloud Connect

1. Check **Machine Identity** in the application. This identifies the PC or server. Keep it available for the administrator selecting the machine in Kianda.
2. Enter **Kianda Username** and **Kianda Password** for the approved workspace account. If the client shows **Workspace URL**, use your workspace address without a trailing slash, for example `https://training.example.com`. Use the workspace root, leaving off dashboard and process paths.
3. Choose **Login**. Review the **Cloud Connection** message and select **OK** when the application confirms success. Check the connection log and **Status**. On clients with a colour indicator, green indicates an active connection and red an inactive one.
4. In the workspace, reopen the data source. Confirm the same machine appears under **Connectors**. Select it for the intended resource, check [connection security](/platform/connectors/connection-security/) and test the connection before relying on it.

**Client versions.** Some earlier clients display **Enable Local Server** and a **Local URL**. Use these only for a deployment that requires a separately configured local server. Confirm the URL with the server administrator. If the client lacks **Workspace URL**, check the account and subscription before signing in.

## Worked example — verify the installation

An administrator has installed the gateway for a training folder. The connection owner needs to know whether the application can reach that folder after the administrator leaves.

1. Compare **Machine Identity** on the host with the machine under **Connectors**. Check **Status** in both places.
2. Use the [File system exercise](/platform/connectors/file-system/#worked-example--list-training-certificates) to confirm a known PDF appears. Check the result with an authorised reader.
3. At the next planned restart, confirm that Cloud Connect reconnects automatically and repeat the same read. Record the time and result for the person maintaining the host.

**Expected result.** The intended machine is connected and the same test file is available before and after the planned restart.

## Troubleshooting

- **Login fails.** Check the workspace address, account status, unique username requirements and network access. Keep passwords out of logs and support tickets.
- **The host is connected but missing in Kianda.** Confirm the workspace, selected connector and machine identity. Refresh the data source list and reopen the connection.
- **The host is visible but the test fails.** Verify that the identity accessing the resource can reach the path or server. An interactive Windows user can have different permissions from a service.
- **The connection drops.** Check for sleep, shutdown, password changes or a network interruption. Record the relevant log time and message before using **Clear**, which clears the displayed log. Ask [Support](/platform/general/support/) for help if needed.
