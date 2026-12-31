---
title: "Create data item rule"
linkTitle: "Create item"
typora-root-url: ..\..\..\..\..\static
weight: 3
---

## Introduction

**Create item** adds a new item in a connected data source using values you supply or map from the form. Use it when a new record is required. If the record already exists, use **Update item** with its identifier.

Choose a trigger that should create an item each time it runs. Store the returned identifier if later rules need to find or change that same item.

**Example — create an inspection task**

A buyer requests a pump inspection. Use **Create item** to add a task to the maintenance team's SharePoint list. Keep the ID SharePoint returns so the buyer can open that exact task later, even if another task has the same title.

## When to use

Use **Create item** to add a record to an existing [data source](/platform/connectors/). It covers **create** in the four operations create, read, update and delete (CRUD). To edit an existing task, use [Update item](/platform/rules/data/update-item/). To store the supplier's PDF or a photo, choose a [File field destination](/platform/connectors/sharepoint/#store-quotes-and-site-photos).

A Data rule can run on a field, form or process. A process rule runs on load. For this write, use a dedicated [Button](/platform/controls/actions/button/) called **Create task** so opening a request cannot create a task.

## How to get started

Use a [SharePoint test connection](/platform/connectors/sharepoint/) with permission to add items to **Tasks**. Check the list includes **Title** and **Description** and supply any other columns your list requires. On a test purchase request, add **Item or service**, **Business justification**, a read-only **Task ID** for the returned ID and a text field called **Task message**.

1. In **Administration > Designer**, select **Create task** and choose **Add a rule > Data > Create item**. Set **Title** to `Create inspection task`.
2. Open [Edit conditions](/platform/rules/general/conditions/). Require **Item or service** to have a value and **Task ID** to be blank. This helps prevent a repeat click after the ID is returned.
3. Choose **Select data source > SharePoint > Tasks**. Expand **Input mapping**. Select the form field on the left and the list column on the right.

| Form field or text | Data source field | Example value |
| --- | --- | --- |
| Item or service | Title | Inspect pump |
| Business justification | Description | Check the seal before ordering parts |

![Create item input mapping sends Item or service on the purchase request to Title on the task.](/images/sp-guide-title.jpg)

*Use Add mapping for the Description column of the same task. Each row pairs a value with a column.*

### Keep the new task ID

1. Open **On success mapping**. Select **Task ID** under **Form field** on the left, then **ID** under **Data source field or text** on the right. With another connector, check which identifier it returns.
2. Clear any old **Task message** before the attempt. In **On error mapping**, choose **Task message** and enter `Check the task list before retrying` under **Error message or text**. Select **OK** and save the design.
3. On a fresh test request, enter both example values and select **Create task** once. Check **Tasks** in SharePoint. One new task should contain the title and description. Compare its **ID** with **Task ID** on the form.
4. Save the test request and reopen it. Keep the ID for the next steps. The other guides use `42` as an example. Use the actual ID from your list.

**If the response is missing**, check SharePoint before trying again. A missing ID on the form does not establish that the write failed. If the task exists, check the success mapping. If it is absent, check access, required columns and the error response. Do not clear an existing ID simply to enable another attempt.

### Editing, deleting or duplicating rules

In **Rules**, select the rule name to edit it. Use the slider to disable it, **Duplicate** ![Duplicate rule](/images/duplicate-button.jpg) to copy it or the bin ![Delete rule](/images/bin.png) to remove it from the design. Check the trigger, connection and mappings on a copy before enabling it. Removing a rule leaves earlier changes to the data source in place.

### What’s next ![Idea icon](/images/18.png)

[Find the task by ID](/platform/rules/data/find-items/) and read its title back into the request.

See [Data rules](/platform/rules/data/) for related actions and [Mappings](/platform/rules/general/mappings/) for the direction of each field pair.
