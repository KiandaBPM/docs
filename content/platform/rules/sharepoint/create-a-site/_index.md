---
title: "Create a site"
typora-root-url: ..\..\..\..\..\static
---

**Create a site** creates a SharePoint site under a parent site. Plan the parent, location, name and access requirements before choosing the trigger. A new site is appropriate when work needs its own space for lists or documents.

**Example — set up a project site**

Set up a SharePoint site for the Atlas project and record its address in the project request. Decide who should have access before creating the site.

## When to use

Choose **Create a site** when a project needs its own site under an agreed parent. If the team only needs a new inspection register on an existing site, use [Create a list](/platform/rules/sharepoint/create-a-list/).

<a id="before-you-get-stared"></a>

## Before you get started

- Confirm the parent site, approved template and unused address with the site owner. Check that the [SharePoint connection](/platform/connectors/sharepoint/) can create a site there and that the parent allows the intended type of site.
- Review the parent's permissions. If the project needs a different audience, agree who will manage its access before you proceed.
- With **Administrator** or **Design business process** access, open a test process in **Administration > Designer**. Save [Text box](/platform/controls/input/textbox/) fields for **Project title**, **Requested address** and **Project purpose**. Add separate fields for **Created site ID** and **Created site URL**.

## How to use

1. Select the button that an authorised operator will use after approval. Choose **Add a rule > SharePoint > Create a site** and enter **Create Atlas project site** as the **Title**.
2. Select the SharePoint data source for the intended parent. In **Site template**, choose a template approved for this site. The example shows **Blank Site**. Check that the template provides the layout you need.
3. Under **Site title field**, select **Project title** containing `Atlas project`. Under **Site description field**, select **Project purpose** containing `Inspection plans and project documents`.
4. Under **Site url field**, choose **Requested address**. Check its format against a working example for the selected connection. Keep the requested value separate from the returned URL.
5. For **Inherit parent permissions**, select **Yes** if the new site should follow the parent's access settings. Choose **No** only if the owner has planned separate permissions. Check actual access before storing documents.
6. Open **On success mapping** and choose **Add mapping**. Map **Site properties > Site Url** to **Created site URL** and **Site Id** to **Created site ID**. Choose each destination under **Form field** and its source under **Data source field or text**. **Site Name** is also available.
7. Use [Edit conditions](/platform/rules/general/conditions/) to require approval, completed inputs and an empty **Created site ID**. Configure [On error mapping](/platform/rules/general/mappings/) to flag a failed request. Select **OK**.

![Blank Site selected as the template and Yes selected for Inherit parent permissions.](/images/sp-site-template.jpg)

*This example assumes the parent already has the right audience. Confirm the address and permissions for your own project.*

### Check the result

After an authorised test, open the returned URL. Confirm the parent location, site title and effective permissions with the site owner. If access differs from the plan, pause before adding files or sharing the address.

### User tip ![Target icon](/images/05.png)

If the URL is missing, check whether the site already exists before retrying. Review the success mappings if it exists. Otherwise check the template, requested address and creation permissions with the owner.

## What's next  ![Idea icon](/images/18.png)

[Create a list](/platform/rules/sharepoint/create-a-list/) on the verified site or return to [SharePoint rules](/platform/rules/sharepoint/).
