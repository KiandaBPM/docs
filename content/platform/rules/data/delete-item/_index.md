---
title: "Delete data item rule"
linkTitle: "Delete item"
typora-root-url: ..\..\..\..\..\static
weight: 5
---

## Introduction

**Delete item** removes a record from a connected data source. Use it for the **delete** operation in create, read, update and delete (CRUD). In this exercise you can remove a disposable inspection task from SharePoint while keeping the purchase request and the other tasks.

> Use a separate test list and an item you created for this exercise. Skip the deletion if you cannot verify the site, list and exact ID, or if you need to keep the record.

## When to use

Use **Delete item** only when removal is intended and authorised. To keep the history of completed work, consider [Update item](/platform/rules/data/update-item/) to change the task status instead. To remove an action from a design, use the rule's bin icon.

Data rules can run on a field, form or process. A process rule runs on load. Keep this deletion on a dedicated [Button](/platform/controls/actions/button/) called **Delete test task**, with a separate confirmation and no other write actions.

## How to get started

1. Confirm the [SharePoint connection](/platform/connectors/sharepoint/) has permission to delete the test item. Restrict the step to authorised operators. Use [Find items](/platform/rules/data/find-items/) to read the task. Show **Task ID**, **Matched ID** and **Current title** as read-only fields.
2. Add **Confirm deletion**, initially blank, and a text field called **Task message**. Reset confirmation whenever the selection changes or a new lookup starts. Clear old lookup results before each search.
3. In **Administration > Designer**, select **Delete test task**, then **Add a rule > Data > Delete item**. Name it `Delete confirmed test task`.
4. Under [Edit conditions](/platform/rules/general/conditions/), require all three checks with **And**. **Task ID** must have a value, **Matched ID** must equal **Task ID** and **Confirm deletion** must equal the stored value `Delete`.
5. Under **Select data source**, choose **SharePoint > Tasks**. Open **Data source filter**, add a conditions group and set **ID Equals Task ID**. Select the list column on the left and the form field on the right. Confirm with **OK** and recheck the summary.

![Delete item for the SharePoint Tasks list with Data source filter, On success mapping and On error mapping.](/images/sp-guide-deleteitem.jpg)

*Edit conditions decides whether the rule runs. The filter selects the record to delete. There are no new column values to send.*

### Check before and after deletion

1. Reset **Task message** before each attempt. In **On success mapping**, map `Check that the task is gone` to **Task message**. In **On error mapping**, map `Deletion could not be confirmed` to the same field. Select **OK** and save the design.
2. Review the filter and conditions with **Confirm deletion** blank. Never test a missing or broad filter. Compare the returned ID and title with the disposable item in SharePoint. A matching title alone is insufficient.
3. For an authorised test, select `Delete` and choose **Delete test task** once. Reset the confirmation. Check **Tasks** directly. The selected ID should be absent and the second task should remain. Refresh the lookup after clearing the previous result.

If the confirmation is unclear, stop. Check whether the task still exists and whether the rule reported an error. A blank form field alone cannot prove deletion. If the wrong item was removed, contact the site owner promptly about recovery. Avoid retrying or widening the filter.

### Editing, deleting or duplicating rules

In **Rules**, select the rule name to edit it. Use the slider to disable it, **Duplicate** ![Duplicate rule](/images/duplicate-button.jpg) to copy it or the bin ![Delete rule](/images/bin.png) to remove it from the design. Check the trigger, connection and mappings on a copy before enabling it. Removing a rule leaves earlier changes to the data source in place.

### What’s next ![Idea icon](/images/18.png)

Return to the [SharePoint list exercise](/platform/connectors/sharepoint/#work-with-a-sharepoint-list) or see [Create item](/platform/rules/data/create-item/) to start with a fresh test task.

See [Data rules](/platform/rules/data/) for related actions and [Mappings](/platform/rules/general/mappings/) for the direction of each field pair.
