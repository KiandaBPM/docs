---
title: "File upload control"
weight: 2
typora-root-url: ..\..\..\..\..\static
---

Use a **File** field to collect an upload, store a template or receive a document from a rule. Decide what belongs in the field and who can remove it. **Removing an attachment can also delete the file from storage**, depending on the settings you choose.

## How to get started

In this example a requester uploads a Word file to **Review document**. A separate [Convert to PDF](/platform/rules/files/convert-to-pdf/) rule can then write the PDF to a second field.

1. Open a test process in **Administration > Designer** as an **Administrator** or a user with **Design business process** access to that process. Select the **Purchase request** form.
2. Select **Controls > Input > File**. In **New field - File**, set **Title** to **Review document**. Check the unique **Name** suggested from the title, for example `reviewDocument`.
3. Add **Help text**, such as *Upload one completed Word document for review.* Users can open this guidance from the question mark beside the title. Use **Custom CSS class name** only if you have a matching style in [Global CSS](/low-code/global-css/).
4. Select **Destination** and choose a location you can use for testing. Choose **None** under **Folder structure** to save directly there. Start with **Original file name**.
5. For this single upload, enter `.docx` in **File extension**. Set **Allow uploading multiple files**, **Allow file override** and **Allow remove file** to **No**. Leave the button text as **Browse**.
6. Select **OK**. Save the draft in Designer. Use a disposable file and an isolated test record to [check the upload](#saving-changes-and-version-history).

![The selected Review document field shows Browse, the drag handle and the edit and delete controls.](/images/upload-selected-document.jpg)

*Select the field title to configure it in Designer. Use Browse on the running form to choose a file.*

### Choose where to store the file

Under **Save location**, select **Destination** to choose Kianda storage or a configured external data source. Check access to the destination and the folder before using a live process. Set **Open file behaviour** to **Download** or **Open in browser** to suit the file and the device.

![The Kianda Files destination with Download and the four Folder structure choices. None is selected.](/images/upload-folder-options.jpg)

| Folder structure | Where to look for the file |
| :--- | :--- |
| **None** | Directly in the selected location |
| **Process** | In a folder for the process |
| **Process / Form** | In a form folder under the process folder |
| **Custom** | In the hierarchy you set up using the folder options |

### Choose how to name the file

- **Original file name** keeps the name supplied with the file.
- **Auto generated** lets Kianda supply the name.
- **From form field** reveals **File name field**. Select a field, for example **Purchase request > Item or service**, and fill it in before uploading. If two requests can have the same item, choose a more distinctive value such as a request reference.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/upload-name-example.gif">
  <img src="/images/upload-name-example-still.png" alt="Original file name, Auto generated and From form field are the three choices. The last reveals File name field with Item or service selected." style="max-width:100%;height:auto">
</picture>

*The same File field with three different naming options. Only From form field needs a source field.* [Replay the GIF](/images/upload-name-example.gif) · [View the still](/images/upload-name-example-still.png)

### Control replacement and removal

Under **Upload & file handling**, decide whether users need one file or several. For a single file, **Allow file override** lets a later upload replace the current one. With **Allow uploading multiple files** set to **Yes**, users can add files alongside the existing ones. Use **Show uploaded files count** to show the number of files.

Set **Allow remove file** to **Yes** only if the user should be able to remove an attachment. This reveals **Remove and delete file**.

![With Allow remove file enabled, No removes only the form reference. Yes also deletes the stored file.](/images/upload-remove-or-delete.svg)

- Choose **No** to remove the link from the form and leave the file in its save location.
- Choose **Yes** to delete the stored file as well. Check who else uses that file before enabling this option.

![File settings with multiple uploads, removal and deletion enabled. The extension and background upload settings appear below.](/images/upload-file-options.jpg)

*This example allows several files and deletes stored files on removal. For the single review document above, leave those options off.*

### Choose file types and upload methods

- Use **File extension** to filter the file picker, for example `.pdf` for a PDF or `image/*` for images. Leave it empty to allow any file type.
- Enable **Allow drag & drop** for users who want to drag a file onto the field. For photos or video, try **Enable media capture** with the corresponding file type on the intended mobile device.
- Under **Button settings**, adjust the text, icon and colour. A label such as **Upload quote** can distinguish this field from others on the same form.

### Set up background and chunked uploads

**Enable background upload** lets the upload run in the background. **Enable chunked upload** transfers the file in resumable parts. Kianda recommends chunks for larger files (over 2 MB) and slower networks. The 2 MB figure is guidance for choosing an upload method.

1. Open the File field, enable the upload options you need and select **OK**.
2. Select the form's **Save** button. In **Rules**, open its [Save form](/platform/rules/form-actions/save-form/) rule. The rule in this example is titled **Save process**.
3. Under **Action**, select **Perform background save** and choose **OK**.
4. Repeat for **every** field or button with a Save form rule that can save this upload, including a separate submit button if it has one. Save the process design and test each path.

![The Save button has two rules. Save process appears above Close.](/images/upload-save-rules.jpg)

![The Save form rule titled Save process with the Perform background save checkbox under Action.](/images/upload-save-options.jpg)

*The checkbox is clear in this example. Select it on each relevant save rule.*

If a connection drops during an upload, reconnect, return to Kianda and use **Force refresh** on the Home page. Reopen the record and check for the file in the field and at the destination before trying another upload.

### How to edit, move and delete File upload fields

Select the field title or drag handle in Designer. Use the **pen** to change the settings and **OK** to confirm. Drag the handle to reposition the field. To delete the field from the design, check which rules depend on it, then use the **bin** and confirm with **OK**. To remove an attachment from a record, use the [removal settings](#control-replacement-and-removal) instead.

### How to edit File upload field properties

Select the field and open **Field properties** on the right. Check **Field type** and **Title**. Use **Show title**, **Required**, **Enabled** and **Visible** to control how users interact with it. Adjust **Layout** and check both desktop and mobile widths.

![Review document is a visible, enabled File field with Show title selected and Required clear.](/images/upload-document-properties.jpg)

*For a rule's output, check whether making the destination required would block the user before the rule creates the file.* See [Field properties](/platform/controls/properties/#field-properties).

### Saving changes and version history

Save the design in Designer. Use [Design Version History](/how-to/manage-process-versions/) to review earlier designs. To verify an actual upload, run a test with permission to save a record.

1. Use **Browse** to attach a small `.docx` file, save the test request and reopen it.
2. Open the attachment. Check the name, contents and destination. Repeat as the intended reader if they need to open the file.
3. If the file is missing, check the selected folder and naming option. If it only fails on one button, compare its **Perform background save** setting with the working path. If the reader sees a link but cannot open it, check their access to the stored file.

### What's next  ![Idea icon](/images/18.png)

Use separate File fields to [generate a Word document](/platform/rules/files/generate-word-document/) or [convert an existing document to PDF](/platform/rules/files/convert-to-pdf/). For other input types, see [Input controls](/platform/controls/input/).
