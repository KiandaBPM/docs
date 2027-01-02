---
title: "Data connectors"
weight: 6
typora-root-url: ..\..\..\..\static
description: "Choose a connector, reuse or register a data source and check what a form can read before giving people access."
---

A **connector** tells Kianda how to work with a particular system. A **data source** is a named connection that uses that connector. For example, two SharePoint data sources could point to a training site and a production site. The same form might read tasks from one list, store documents in a library and display the results on a dashboard.

Decide what each person needs to do. A buyer who picks a task needs to read a list. A rule that changes the task needs permission to update it too. Check which connection, account and resource each action uses.

## Choose a starting point

- **People need to sign in with a Microsoft work account.** Prepare an [Office 365 connection](/platform/connectors/office-365/) and [test Microsoft 365 sign-in](/platform/connectors/office-365/sign-in-pilot/).
- **I need choices on a form.** For a short list that rarely changes, enter the choices in a [List field](/platform/controls/input/list/). For records already in Kianda, select the existing process as the data source. For an external list, look for a suitable connection first.
- **I need to check an employee’s group.** Use [Active Directory](/platform/connectors/active-directory/) to check a directory group or [Users & Groups](/platform/users-groups/#groups) to check a Kianda group.
- **I need to use another system.** [Find an existing connection](#viewing-existing-data-sources) or [register one](#registering-a-datasource) with your administrator.
- **The files or database are on our network.** Check [where the gateway needs to run](/platform/connectors/data-gateway/).
- **The connection works for me but a colleague sees the wrong data.** Check [connection users and server-side filters](/platform/connectors/connection-security/) before changing the form.

**Want a working database example?** [Build a materials app](/build-with-sql/). Use the SQL Server pilot or [map your own MySQL or Oracle tables](/build-with-sql/database/#use-mysql-or-oracle). Open a row from a List and save changes directly to the database.

**Calling an external API?** [Set up a REST Service](/platform/connectors/rest/) and [try the laboratory exercise](/platform/connectors/rest/laboratory-tests/). Pass a material code and revision to the service, then use its response to find the test again.

**Have a WSDL?** [Connect to a SOAP service](/platform/connectors/soap/) and [check a supplier’s country](/platform/connectors/soap/country-lookup/). See how a form sends a code and reads one value from a structured reply.

## Predefined data connectors

Open **Administration > Data sources > Add new** to see available types. In **Register a new datasource**, choose the type only when you are ready to create an entry.

[![A section of the connector picker showing SOAP Service, REST Service, File system, Email, FTP and Dropbox.](/images/sources-choices.jpg)](/images/sources-choices.jpg)

*Select the image to enlarge it. Open an existing data source by name if you only need to use one.*

- **Sites, documents and signing** — [SharePoint](/platform/connectors/sharepoint/), [File system](/platform/connectors/file-system/), [Google Drive](/platform/connectors/google-drive/), [Dropbox](/platform/connectors/dropbox/), [FTP](/platform/connectors/ftp/) and [DocuSign](/platform/connectors/docusign/).
- **Databases** — [SQL Server](/platform/connectors/sql-server/), [MySQL](/platform/connectors/mysql/) and [Oracle](/platform/connectors/oracle-database/).
- **Business applications** — [SAP](/platform/connectors/sap/) and [Procore](/platform/connectors/procore/).
- **Accounts, communications and administration** — [Office 365](/platform/connectors/office-365/) for [Microsoft 365 single sign-on](/security/sso/#microsoft-365), [Active Directory](/platform/connectors/active-directory/), [Email](/platform/connectors/email/) and [PowerShell](/platform/connectors/powershell/).
- **Other services** — check the provider's interface before choosing [REST Service](/platform/connectors/rest/) or [SOAP Service](/platform/connectors/soap/). For a [custom connector](/low-code/connector/), a developer first [registers the definition](/low-code/connector/steps-to-create/). You then configure a named connection.

**SharePoint** and **SharePoint Online** can appear as separate tiles. They have different setup screens. Check the [SharePoint guide](/platform/connectors/sharepoint/) for the option that matches your site's authentication method. Your workspace may also show options such as **ACC / BIM360** and **Stripe**.

## Viewing existing data sources

1. Open **Administration > Data sources**. If the tool is missing, ask your administrator to check **Administrator** or **Manage datasources** under [workspace roles](/security/workspace-security/#security-privileges-by-role).
2. Search by name or type. Compare **Name**, **Type and icon**, **Modified**, **Modified By** and **Status**. Use **Refresh data** to update the list.
3. Open the **name** to inspect the details. Confirm the site, server, database or root folder and which environment it belongs to. A familiar name alone can be misleading.

[![Data sources toolbar with Add new, search, refresh and the five list headings.](/images/sources-header.jpg)](/images/sources-header.jpg)

*Select the image to enlarge it. Open an existing name to continue setup. Add new starts another registration.*

An **incomplete** entry can have missing settings or an unfinished registration. **Ready** indicates the connection has passed its connection check. Verify the operation and the person who will use it, especially before allowing changes to records.

**Before changing or removing a connection**, identify its forms, rules, pages and [scheduled tasks](/platform/automation/scheduled-tasks/). Agree how to move those uses first. **Change data source type** and **Delete** affect the connection. For deletion, check the name in the confirmation and cancel if uncertain.

## Registering a datasource

> **Check for an existing entry before choosing a tile.** Selecting **Active Directory**, **File system**, **MySQL**, **Office 365** or **Oracle** creates an incomplete entry immediately. Closing the details can leave the entry in the list and discard unsaved fields. Reopen the entry by name to finish it.

1. Ask the system owner for the correct environment, authentication method, resource and minimum actions needed. Use a test resource with fictional data for your first check.
2. Select **Add new**, then the connector. Set a meaningful **Display name**, such as **Training certificates**. Complete the connector's address, authentication and resource settings. Keep credentials out of names, screenshots and process fields.
3. If the target is on a private network, check **Use Kianda Cloud Connect** and the selected machine. Some types require this option.
4. Review **Security** before making the connection available. If you have to save first, keep the target restricted to practice data while you finish setup.
5. Where offered, choose **Test connection**. Check any error against the connector guide. Select **Save**, then **Close**. Reopen the saved connection and verify the target and restrictions.

### Kianda Cloud Connect

Use [Kianda Cloud Connect](/platform/connectors/kianda-cloud-connect/) when a supported connection needs a machine with local access. **File system** and **Active Directory** require it. Other connectors, including SQL Server, MySQL, Oracle, SharePoint, Email, FTP, PowerShell, SAP, REST and SOAP, can offer it depending on configuration. Check the actual details page before installing anything.

### Setting security for data sources

Open the connection and select **Security**. Set **Connection administrators** for editing and **Connection users** for queries. An empty users list allows any user through that setting. Check **Enable B2B** explicitly. For a restricted source, review the profile filters, exceptions and handling of other queries. Follow [Secure a data source](/platform/connectors/connection-security/) to test the result.

## Worked example — use a task from SharePoint

A buyer needs to select a maintenance task. The administrator has already connected a training site that contains a **Tasks** list.

1. Confirm the training connection and ask the list owner for a fictional task with a known **ID** and **Title**.
2. In [Designer](/platform/designer/), add a [List field](/platform/controls/input/list/) called **Task**. Set **List source** to **Data source**, then choose the training connection and **Tasks**.
3. Use **Title** for **Display field**, **ID** for **Value field** and **Title** for **Sort by**. In the test form, pick the task and compare the selected value with its known ID.
4. If the form needs more details, use [Find items](/platform/rules/data/find-items/) to read by that ID. Clear previous results before a new lookup so an unsuccessful match cannot leave the previous task on screen.

**Expected result.** The buyer sees the task title and the form uses its ID. Two tasks can share a title. Use a more descriptive display column if the buyer cannot tell them apart. Verify with a second account that should have no access.

If the connection test succeeds but the list is empty, check the selected site and resource, the account used in the other system, the user's [connection access](/platform/connectors/connection-security/) and any field conditions. If the list works but updating fails, check the **Update** operation separately.
