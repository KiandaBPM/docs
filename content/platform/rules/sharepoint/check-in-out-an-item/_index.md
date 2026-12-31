---
title: "Check in or out an item"
typora-root-url: ..\..\..\..\..\static
---

**Check in / out an item** works with a document in a SharePoint library. Check-out reserves the document for editing. Check-in returns the saved revision to the library. Choose the action that matches the point the document has reached in the editing process.

**Example — revise an inspection plan**

A coordinator needs to revise an inspection plan. Check out the document before editing, then check it back in after saving the revision.

## When to use

Use this rule when the library's editing process calls for [SharePoint check-out and check-in](https://support.microsoft.com/en-us/sharepoint/documents-and-library/check-out-check-in-or-discard-changes-to-files-in-a-sharepoint-library). For a file attached to a task in a list, see [Get attachments](/platform/rules/sharepoint/get-attachments/).

## Before you get started

- Ask the site owner to confirm that the [SharePoint connection](/platform/connectors/sharepoint/) can perform the operation in the test library. Agree who will edit and check in the document. Check the current check-out status.
- With **Administrator** or **Design business process** access, open the test process in **Administration > Designer**. Save two [Text box](/platform/controls/input/textbox/) fields. **Document ID** holds the document's item ID in the library, for example `17`. **Revision note** holds a comment such as `Updated the inspection date`.
- Add separate **Check out plan** and **Check in plan** buttons. Keep the site, library and item ID together. A filename or a Kianda process reference alone cannot identify the library item.

## How to use

1. Select **Check out plan**. Choose **Add a rule > SharePoint > Check in / out an item**. Give the rule a descriptive **Title**.
2. Select the SharePoint data source. Under **List**, choose the document library containing the plan, for example **Documents**.
3. Set **Operation** to **Check out**. In **Item Id field**, select **Document ID**.
4. Use [Edit conditions](/platform/rules/general/conditions/) to require an identified document. Configure [On error mapping](/platform/rules/general/mappings/) to flag a failed operation. Select **OK**.
5. On **Check in plan**, add the same rule with the same data source, library and ID field. This time choose **Check in**. In **Check in comment field**, select **Revision note**. Check the conditions and error handling, then select **OK**.

![Operation set to Check out in the SharePoint rule.](/images/sp-checkout-choice.jpg)

*Check out hides the comment field. Select Check in to map the revision note.*

### Check the result

In an authorised test, check out a sample plan. Confirm the document and the check-out owner in SharePoint before editing. After the authorised editor saves the revision, check in that same item. Verify the check-out has ended and check the revision against the library's version and approval settings.

### User tip ![Target icon](/images/05.png)

If the operation fails, check the selected library, item ID and current check-out owner. If someone else has the file checked out, contact them before proceeding. Discarding a check-out can lose their work.

## What's next  ![Idea icon](/images/18.png)

See [Multiple rules](/platform/rules/general/multiple-rules/) for actions on the same button. Keep check-out and check-in on separate buttons so there is time to edit. Return to [SharePoint rules](/platform/rules/sharepoint/).
