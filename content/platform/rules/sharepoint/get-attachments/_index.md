---
title: "Get List item attachments"
typora-root-url: ..\..\..\..\..\static
---

**Get attachments** retrieves files attached to an existing SharePoint list item and places them in a Kianda **File** field. Identify the list and the item before choosing the destination. An item's title may appear more than once, so use its identifier to select the correct record.

**Example — retrieve a task photo**

Two tasks are called **Inspect pump**. Only task 42 has the photo you need. Use that task's ID to retrieve its attachment.

## When to use

Use this rule for files attached to SharePoint **list items**. For a document stored in a **library**, use [Set existing file](/platform/rules/files/set-file-field/) with a path relative to the data source.

![Illustration showing two tasks with the same title. ID 42 selects pump.jpg and leaves the attachment on task 43 out of the example.](/images/sp-task-attachment.svg)

*Illustration of the filter. Both tasks have the same title, so a title match alone is too broad.*

<a id="before-you-get-stared"></a>

## Before you get started

- Confirm the [SharePoint connection](/platform/connectors/sharepoint/) can read the **Tasks** list and its attachments. Use an isolated test list with one fictional attachment on each task. Check the IDs in your own list.
- With **Administrator** or **Design business process** access, open the process in **Administration > Designer**. Save a **Task ID** field for the selected SharePoint item and an empty [File](/platform/controls/input/file-upload/) field called **Inspection photo**. Check who can access the destination.
- Use the ID from the selected task. If you need to look it up, see [Find items](/platform/rules/data/find-items/).

## How to use

1. Select the **Load photo** button. Choose **Add a rule > SharePoint > Get attachments**. Enter **Load the inspection photo** as the **Title**.
2. Open **Edit conditions** and require **Task ID** to have a value. This [condition](/platform/rules/general/conditions/) decides whether the rule runs.
3. Under **Select data source**, choose the SharePoint connection and the **Tasks** list. Check the selected source and item, then confirm with **OK**.
4. Open **Data source filter**. Set the list column **ID** on the left, **Equals** as the comparison and the form field **Task ID** on the right. Select the field so the filter uses its current value. Confirm the filter.
5. Under **Select a destination file input**, choose **Inspection photo**. Select **OK**.

### Check the result

In a fresh test with **Task ID** set to `42`, choose **Load photo**. Expect `pump.jpg` from task 42. Check that the attachment from task 43 is absent. If the wrong photo appears, stop before using it in a document or message and review the list and the ID filter.

If the field stays empty, check that the condition allows the rule to run, the selected ID exists in that list, the file is attached to that item and the connection can read it. Verify the destination field as well.

### User tip ![Target icon](/images/05.png)

Use a fresh test for each task. An old attachment can make a failed lookup look successful. Before removing a file, check the [File field's removal settings](/platform/controls/input/file-upload/).

### What's next  ![Idea icon](/images/18.png)

Check [Multiple rules](/platform/rules/general/multiple-rules/) if an earlier rule supplies **Task ID**, or return to [SharePoint rules](/platform/rules/sharepoint/).
