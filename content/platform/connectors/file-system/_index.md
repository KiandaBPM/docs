---
title: "File system"
weight: 7
typora-root-url: ..\..\..\..\static
description: "Connect a training folder, list only the PDFs you expect and check what changes when the search includes subfolders."
---

The **File system** connector lets a Kianda form, rule or dashboard work with files in a folder that a [Kianda Cloud Connect](/platform/connectors/kianda-cloud-connect/) machine can reach. You can list file names and paths, read files or, where the operation and permissions allow it, write or delete them.

Use it when the files already live on a managed PC, server or network share. For a document library, consider the [SharePoint connector](/platform/connectors/sharepoint/). If the person should choose a document from their device, consider a [File field](/platform/controls/input/file-upload/) instead.

## How to get started

Ask the folder owner for a dedicated training folder with fictional files and read-only access. Confirm the [gateway machine](/platform/connectors/data-gateway/) and the account that will access the folder. Check the share and folder permissions for that account. The person designing the form may have different access.

1. In **Administration > Data sources**, look for an existing connection to the approved folder. Open its name if it is the one you need.
2. To create a connection, select **Add new > File system**. **Selecting the tile creates an incomplete entry.** If you leave before saving, return to that entry and check its fields before creating another.
3. In **File system details**, enter a clear **Display name**, such as **Training certificates**. Enter the **Root folder path** as seen by the gateway host. Examples include `C:\Training\Certificates` on that machine and `\\server\training\Certificates` on a network share.
4. To restrict the files returned by a search, enter a **File search pattern** such as `*.pdf`. For text documents, use `*.txt`. This optional filter helps select files. Use the root folder and permissions to control access.
5. Under **Search options**, choose **Top Directory Only** to search the root folder or **All Directories** to include its subfolders.

[![File system details with C:\Training\Certificates as the root folder and *.pdf as the search pattern.](/images/sources-path.jpg)](/images/sources-path.jpg)

*Select the image to enlarge it. Use a narrow root folder. A search pattern alone cannot protect a confidential file.*

![Search options with Top Directory Only selected and All Directories available.](/images/sources-options.jpg)

*Start with Top Directory Only. Review the subfolders before widening the search.*

6. **Use Kianda Cloud Connect** is selected and required for this connector. Under **Connectors**, choose the machine that can read the specified path. Choose **Use any available** only if every eligible machine reaches the same files. Check a machine marked **Offline** with its administrator.
7. Open **Security**. Set [connection administrators and users](/platform/connectors/connection-security/) and check **Enable B2B**. Keep external access off for this internal example. Confirm the security settings.
8. Select **Test connection**. If it succeeds, select **Save**, check the confirmation and **Close**. Open the saved name again to check the folder, pattern, machine and security settings.

## Worked example — list training certificates

Use this exercise to check the folder, search pattern and subfolder setting separately. Ask the folder owner to prepare three fictional files.

| Location | File |
| --- | --- |
| Root | `Pump.pdf` |
| Root | `Notes.txt` |
| Archive subfolder | `Expired.pdf` |

1. Use the test connection above with `*.pdf` and **Top Directory Only**.
2. In [Designer](/platform/designer/), add a [List field](/platform/controls/input/list/) called **Certificate** to a practice form. Set **List source** to **Data source**, then choose the **Training certificates** connection.
3. Set **Display field** to **Name**, **Value field** to **Path** and **Sort by** to **Name**. Use **Path** only when the process needs the full path and it is appropriate to store it on the record.
4. Open the list as an authorised test user. Expect **Pump.pdf** only. **Notes.txt** has the wrong extension and **Expired.pdf** is in a subfolder.
5. On this dedicated test connection, change only **Search options** to **All Directories**. Save and reopen the form. Expect **Pump.pdf** and **Expired.pdf**. **Notes.txt** should still be absent.
6. Restore **Top Directory Only** and verify the single result. Check that an account outside **Connection users** cannot read file details through the connection.

<details><summary>Two files named Pump.pdf appear. How can you tell them apart?</summary>
<p>Check their <strong>Path</strong> and <strong>ParentFolderPath</strong> values. Choose a display value that lets the reader identify the correct file without revealing sensitive directory names. Restrict the search to the intended folder if only one file should qualify.</p>
</details>

## File system parameters

When you use the connection in a List, the **Display field**, **Value field** and **Sort by** selectors offer file properties. Choose what people see separately from what the form retains.

| Property | Meaning |
| --- | --- |
| **Name** | Filename with extension |
| **NameNoExtension** | Filename without the extension |
| **Path** | Full path to the file |
| **Extension** | File extension |
| **Modified** | Date and time of the last change |
| **Created** | Date and time of creation |
| **ParentFolderName** | Name of the containing folder |
| **ParentFolderPath** | Path to the containing folder |

A file can move or be renamed. If another rule uses a saved path later, check how the process handles a missing file. Include any retained file paths or copies in your [data residency review](/security/data-residency/).

## Troubleshooting

- **No connectors configured or the host is offline.** Check [Cloud Connect registration](/platform/connectors/kianda-cloud-connect/) and the workspace used by that machine.
- **Test connection fails.** Verify the root folder from the selected machine using the relevant account. Check the network share and local permissions separately.
- **The test succeeds but the list is empty.** Verify the extension, search scope, user access and any List conditions. Check the known file directly with the folder owner.
- **Unexpected files appear.** Check the selected machine, path and subfolders. Stop using the connection if it returns material the reader should not access.

<a id="whats-next-idea-iconimages18png"></a>

### What's next

[Secure a data source](/platform/connectors/connection-security/) · [Choose List field values](/platform/controls/input/list/) · [Find items](/platform/rules/data/find-items/)
