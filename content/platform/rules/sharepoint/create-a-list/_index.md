---
title: "Create a list"
typora-root-url: ..\..\..\..\..\static
---

**Create a list** creates a SharePoint list on a site. Choose it when a process needs a new collection of items. Creating the collection and populating it are separate operations. Decide how the process will identify the new list before later actions use it.

**Example — prepare an inspection register**

Set up an **Atlas inspections** list when a new project is approved. Capture its SharePoint ID and relative URL so the coordinator can verify the result before anyone adds inspection records.

## When to use

Use **Create a list** once for a new collection. If the **Atlas inspections** list already exists and the coordinator wants to add a pump inspection, use [Create item](/platform/rules/data/create-item/).

## Before you get started

Ask the site owner to confirm that the [SharePoint connection](/platform/connectors/sharepoint/) can create lists on the test site. Agree an unused list address and confirm its format against a working example for that connection.

With **Administrator** or **Design business process** access, open the test process in **Administration > Designer**. Save three [Text box](/platform/controls/input/textbox/) fields for the inputs and separate fields for **Created list ID** and **Created list address**.

## How to use

1. Select the button for creating the approved project list. Choose **Add a rule > SharePoint > Create a list**. Set **Title** to **Create Atlas inspections**.
2. Select the SharePoint data source for the test site. Under **List template**, choose **Custom List** if it is available. The selector offers templates such as **Custom List** and **Document Library**. If you need the same columns as another list, compare them before adding records.
3. Map each input to its form field.

   | Rule setting | Form field | Example or check |
   | --- | --- | --- |
   | **List name field** | **List name** | Atlas inspections |
   | **List url field** | **List address** | The unused address agreed with the site owner |
   | **List description field** | **Purpose** | Inspection tasks for the Atlas project |

4. Choose **Yes** for **Quick Launch menu** if the list should appear in that navigation menu. Choose **No** to omit the shortcut.
5. Under **On success mapping**, choose **Add mapping**. Select **Created list ID** under **Form field** and **List properties > List Id** under **Data source field or text**. Add a second mapping from **Relative Url** to **Created list address**. **List Name** is also available.
6. Use [Edit conditions](/platform/rules/general/conditions/) to require approval, completed inputs and an empty **Created list ID**. Use [On error mapping](/platform/rules/general/mappings/) to flag a failed request. Select **OK**.

![List template set to Custom List, with List url field and Quick Launch menu below it.](/images/sp-list-template.jpg)

*Select the template, then choose the field that holds the new list address. Quick Launch controls the shortcut.*

### Check the result

After an authorised test, compare the returned ID and relative URL with the list on the intended site. Check the name, description and columns. If the shortcut is missing, look in the site's contents before trying again.

### User tip ![Target icon](/images/05.png)

If the result fields are empty, check SharePoint first. If the list exists, review the output mappings. If it is absent, check the address, template and permission to create lists. Avoid triggering creation each time a process loads.

## What's next  ![Idea icon](/images/18.png)

Use [Find items](/platform/rules/data/find-items/) to read records from a list or return to [SharePoint rules](/platform/rules/sharepoint/).
