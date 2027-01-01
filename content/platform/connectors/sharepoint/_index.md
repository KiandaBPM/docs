---
title: "SharePoint connector"
weight: 1
typora-root-url: ..\..\..\..\static
---

## Kianda SharePoint Connector — Developer Guide

### Overview

The **SharePoint connector** lets a Kianda process work with a SharePoint site. Configure the connection in **Data sources**, then choose the operation in the form or rule. Check that the connection has access to the site and content involved.

Use a list for structured items, a document library for files and SharePoint groups to manage membership. Creating a connection by itself does not copy data or grant site access.

**Example — connect an inspection form**

A buyer requests a pump inspection. The maintenance team needs a task, the buyer needs a copy of the quote and the engineer wants to attach photos from site. You can use one SharePoint connection for all three if it has access to the relevant list and libraries.

![A task goes to a list through Data rules. A quote or photo goes to a library through a File field. A reviewer joins a group through SharePoint rules.](/images/sp-guide-routes.svg)

| What do you want to do? | Where to start in Kianda |
| --- | --- |
| Store a quote or capture site photos | [File field and library settings](#store-quotes-and-site-photos) |
| Offer a choice of existing tasks | [List field](#3-binding-sharepoint-data-to-kianda-ui) |
| Create, find, update or delete a task | [Data rules](#work-with-a-sharepoint-list) |
| Find the SharePoint account for a reviewer | [Find a user](#5-quick-example-retrieving-a-user-id-from-sharepoint) |
| Create a group or change its membership | [SharePoint rules](/platform/rules/sharepoint/) |

### 1. Setup: Adding a SharePoint Data Connector

If a site owner has already provided a test connection, confirm the site, list and libraries with them. Skip registration and use that connection in Designer. The names **SharePoint**, **Tasks**, **Documents** and **Photos** below are examples.

1. In **Administration > Data sources**, check for an existing connection before selecting **Add new**. In **Register a new datasource**, choose **SharePoint** for the settings shown here.
2. In **SharePoint details**, enter a recognisable **Display name** and the **Site URL**. Use the site that contains the list or library. A sharing link to a single file points to a different resource.
3. Choose the **SharePoint version** that matches your site. The options shown are **SharePoint Online**, **SharePoint 2016** and **SharePoint 2013**. For this single site, choose **Site** under **Scope**. Choose **Site Collection** only if the connection needs that wider scope.
4. Ask the site administrator which **Authentication mode** to use. Complete the settings for **Microsoft Entra** or **System User Credentials** as appropriate. For a private network, check whether you need [Kianda Cloud Connect](/platform/connectors/#kianda-cloud-connect).
5. Select **Test connection**. If it succeeds, review **Security** and [set the connection administrators and users](/platform/connectors/connection-security/) before allowing access. Check **Enable B2B** and the query settings, save the connection and verify the saved choices. Confirm permission for each intended operation in SharePoint separately.

![SharePoint details with SharePoint Online and Site selected. Microsoft Entra and System User Credentials are authentication choices.](/images/sp-guide-setup.jpg)

*These settings belong to the SharePoint registration option. The separate SharePoint Online option opens Datasource details with Datasource Name, Site URL, Scope, Delegated Permissions and Authorize. Check which connection your administrator has provisioned before following these steps.*

### 2. SharePoint Query Parameters You Can Access

Choose a list or library before you pick columns. The available fields depend on that selection. Look for **ID** and **Title** in **Tasks**. Other columns can include **Description**, **Priority**, **Status**, **Created**, **Modified** and custom fields such as **Location**.

An item ID identifies a row within its list. Titles can repeat. The **Title** on a photo is library metadata. Giving it the same text as a task makes it easier to find but does not link the two records.

### 3. Binding SharePoint Data to Kianda UI

For a task picker, add a [List field](/platform/controls/input/list/) called **Task**. Choose **Data source**, then the connection and **Tasks**. Set **Display field** to **Title**, **Value field** to **ID** and **Sort by** to **Title**. If users cannot tell two titles apart, use a display column that also includes a reference. Keep **ID** as the value for the [Find items filter](/platform/rules/data/find-items/).

#### Store quotes and site photos

In **Administration > Designer**, open a test purchase request with a text field called **Item or service**. Add two [File fields](/platform/controls/input/file-upload/) so that a PDF and a set of photos can have different destinations and file types.

1. Name the first field **Supplier quote**. Under **Save location > Destination**, choose the SharePoint connection and the **Documents** library. Set **Folder structure** to **None** to save directly in the chosen location. Enter `.pdf` under **File extension** and confirm the field.
2. Name the second field **Site photos**. Choose **Destination > SharePoint > Photos**. Select **Process** to keep uploads under the process folder. All requests in this process can use the same folder, so choose distinct filenames.
3. On **Site photos**, set **Allow uploading multiple files** and **Enable media capture** to **Yes**. Set **File extension** to `image/*`. Keep **Allow file override** and **Allow remove file** off for this exercise. Try the camera on the intended device or select images from the file picker.

![Supplier quote uses the Documents library and the None option to save directly in the selected location.](/images/sp-guide-documents.jpg)

*Use None for a quote that belongs directly in Documents.*

![Site photos uses the Photos library and a Process folder. Multiple uploads and media capture are enabled, with image/* as the file filter.](/images/sp-guide-photos.jpg)

*Process groups uploads by process. If each request needs its own folder, review the Custom option in the [File guide](/platform/controls/input/file-upload/#choose-where-to-store-the-file).*

#### Give the photos a title

In **Site photos**, expand **SharePoint metadata mapping**. Select **Add mapping**. On the left, under **Form field or text**, select **Purchase request > Item or service**. On the right, under **Data source field**, choose **Title**. Confirm with **OK**.

![SharePoint metadata mapping sends Item or service on the purchase request to Title in the photo library.](/images/sp-guide-metadata.jpg)

*The library can show Inspect pump in its Title column while each file keeps a distinct name, such as pump-front.jpg or pump-seal.jpg.*

**Check the result in a test site.** Enter `Inspect pump`, attach a sample PDF and choose two different test images. Save the test request. Reopen it and check the files in both fields. In SharePoint, open **Documents** to check the PDF, then **Photos** to check the process folder, both filenames and the **Title** column. If a file is missing, check the selected library, folder and upload permissions. If only the title is missing, check the source value and the metadata mapping on **Site photos**.

Already have a document in SharePoint? Use [Set existing file](/platform/rules/files/set-file-field/) with a path relative to the data source, such as `/docs/filename.pdf` for a root site with a `docs` library. For files attached to a **list item**, use [Get attachments](/platform/rules/sharepoint/get-attachments/).

### 4. Managing SharePoint from Kianda via Rules

#### Work with a SharePoint list

Treat **Tasks** as a table. Each item has an ID and columns. In Designer, choose **Add a rule > Data** to work with items in an existing list. The four operations are create, read, update and delete (CRUD).

| Step | Rule | What to check in the test list |
| --- | --- | --- |
| 1 | [Create item](/platform/rules/data/create-item/) | Send **Item or service** to **Title**. Keep the returned **ID** in **Task ID**. |
| 2 | [Find items](/platform/rules/data/find-items/) | Filter by **ID Equals Task ID**. Read the title back before making a change. |
| 3 | [Update item](/platform/rules/data/update-item/) | Change that title to `Inspect pump seal`. Check another task with the original title is untouched. |
| 4 | [Delete item](/platform/rules/data/delete-item/) | Optionally remove only your disposable test task after checking its ID. |

Use [SharePoint rules](/platform/rules/sharepoint/) for site operations such as creating the **list itself** or managing a SharePoint group. Adding a person to a group is a separate decision from storing a quote.

### 5. Quick Example: Retrieving a User ID from SharePoint

To add a reviewer to a SharePoint group, use their Kianda username or email address to find their account on the target SharePoint site. This example uses email.

1. Add **Contact email**, **SharePoint username** and **SharePoint user ID** to your form. Use **Contact email** for the reviewer's Kianda email address. Select a dedicated **Check user** button.
2. Choose **Add a rule > SharePoint > Find a user**. Select the connection, set **Find user by** to **Email** and use **Contact email** as the search term.
3. Under **On success mapping**, map **Username** and **User Id** to the two output fields. See [Find a user](/platform/rules/sharepoint/find-a-user/) for the full check before using the ID for a membership change.

### Summary & Best Practices

- Keep the site and list together with the item ID. The same number can identify a different item in another list.
- Check files in the destination library and on the reopened form. A file name and its library title serve different purposes.
- Reset lookup results before a fresh search. Use [error mappings](/platform/rules/general/mappings/) for reported failures. Check the destination before retrying a write whose result is unclear.
