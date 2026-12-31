---
title: "Update data item rule"
linkTitle: "Update item"
typora-root-url: ..\..\..\..\..\static
weight: 4
---

## Introduction

**Update item** writes values to an existing item in a connected data source. First identify the item, then map only the fields you intend to change. Use a stable identifier when several records can have the same display name. Choose **Create item** if the operation should add another record.

**Example — rename one maintenance task**

A maintenance team needs to change `Inspect pump` to `Inspect pump seal`. Another task has the same original title. Use **Update item** with the first task's ID to change just that task's title.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/sp-guide-target.gif">
  <img src="/images/sp-guide-target-still.png" alt="Tasks 42 and 43 start with the title Inspect pump. Filtering by ID 42 changes only that title to Inspect pump seal." style="max-width:100%;height:auto">
</picture>

*Illustrated example. Two titles match. The ID selects one task and the other title stays the same.* [Replay the GIF](/images/sp-guide-target.gif) · [View the still](/images/sp-guide-target-still.png)

## When to use

Use **Update item** for the **update** operation in create, read, update and delete (CRUD). It writes to the selected [data source](/platform/connectors/). To change a field only on the current form, use [Set form field](/platform/rules/data/set-form-field/).

A Data rule can run on a field, form or process. Use a dedicated **Update task** [Button](/platform/controls/actions/button/) here. An update attached to process load could run each time someone opens the request.

## How to get started

Use a test **Tasks** list where the SharePoint connection can update items. Run [Find items](/platform/rules/data/find-items/) first. Display the read-only **Task ID**, **Matched ID** and **Current title**. Add **Revised title** and **Task message**. Invalidate the lookup results if the selected task changes.

1. In **Administration > Designer**, select **Update task**, then **Add a rule > Data > Update item**. Set **Title** to `Revise inspection task`.
2. Under [Edit conditions](/platform/rules/general/conditions/), use **And** to require a populated **Task ID**, **Matched ID Equals Task ID** and a populated **Revised title**.
3. Choose **Select data source > SharePoint > Tasks**. In **Data source filter**, add a conditions group. Choose the list's **ID**, **Equals** and the form's **Task ID**. Confirm and check the filter summary. The rule conditions alone cannot select the item.
4. In **Input mapping**, select **Revised title** under **Form field or text** on the left and **Title** under **Data source field** on the right. Leave **Description** unmapped.

![Update item with Tasks selected. Data source filter selects the task and Input mapping selects the values to change.](/images/sp-guide-updateitem.jpg)

*Set the ID filter before mapping the new title. Add mapping pairs another column with its value for this update.*

### Protect other values and verify the change

- If you also map optional fields, set **Ignore mapping for blank fields** to **Yes** to skip empty inputs. Leave any column you never want to change out of the mapping.
- Before the attempt, reset **Task message**. In **On success mapping**, map `Update returned successfully` to **Task message**. In **On error mapping**, map `Check the task before retrying` to that field. Select **OK** and save the design.
- Find the intended test task, enter `Inspect pump seal` as **Revised title** and select **Update task** once. Run **Find task** again. The same ID should now have the revised title and the original description in SharePoint. Check the second task by its own ID. Its title should still be `Inspect pump`.

**If the result differs**, stop and inspect the list, filter and input mapping. Check the original ID, the connection's permissions and any error response before another attempt. Never remove the filter to get past a failed update.

### Editing, deleting or duplicating rules

In **Rules**, select the rule name to edit it. Use the slider to disable it, **Duplicate** ![Duplicate rule](/images/duplicate-button.jpg) to copy it or the bin ![Delete rule](/images/bin.png) to remove it from the design. Check the trigger, connection and mappings on a copy before enabling it. Removing a rule leaves earlier changes to the data source in place.

### What’s next ![Idea icon](/images/18.png)

Use [Find items](/platform/rules/data/find-items/) to check the saved value. When a disposable test task is no longer needed, see [Delete item](/platform/rules/data/delete-item/).

See [Data rules](/platform/rules/data/) for related actions and [Mappings](/platform/rules/general/mappings/) for the direction of each field pair.
