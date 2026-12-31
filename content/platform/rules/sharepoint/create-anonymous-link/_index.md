---
title: "Create an anonymous link"
typora-root-url: ..\..\..\..\..\static
---

**Create anonymous link** generates a link that someone can use to open a SharePoint file without signing in. The rule puts the link into a Kianda field so a later step can deliver it. Check the file, the intended audience and the expiry before sending it.

**Example — share a site map**

A contractor needs the public access map for a site visit. Create a temporary link for that map and check which message will deliver it.

## When to use

Use this rule only for a file approved for anyone who receives the link, including someone who receives a forwarded copy. If access must be limited to a named reviewer, use authenticated sharing. If someone needs to complete a form, see [Anonymous form link](/platform/rules/communications/anonymous-form-link/).

![Illustration showing how a forwarded link can give a second person access to the same map.](/images/sp-link-audience.svg)

*Illustration of the audience for a valid anonymous link. Check the file and its sharing policy before generating a link.*

## Before you get started

Ask the site owner whether the [SharePoint connection](/platform/connectors/sharepoint/) can share this file and whether the organisation and site allow [unauthenticated sharing](https://learn.microsoft.com/en-us/microsoft-365/solutions/best-practices-anonymous-sharing). Use an isolated test library and a fictional map.

With **Administrator** or **Design business process** access, open the process in **Administration > Designer**. Prepare and save these fields.

| Form field | Purpose |
| --- | --- |
| **Visitor map** | A SharePoint-backed [File](/platform/controls/input/file-upload/) field holding one approved PDF. |
| **Access hours** | An optional [Number](/platform/controls/input/number/) or Text box field for the requested duration in hours. Use `2` for this example. |
| **Map link** | An empty [Text box](/platform/controls/input/textbox/) for the result. Limit access to the people authorised to handle the link. |

## How to use

1. Select the button that an authorised operator will use to generate the link. Choose **Add a rule > SharePoint > Create anonymous link**. Set **Title** to **Create visitor map link**.
2. In **Select a file field with files to create anonymous link(s)**, choose **Visitor map**. Check that the field holds only the intended file.
3. In **Link duration in hours**, select **Access hours**. The dialog shows a default of **6 hours**. Check the permitted duration with the site owner.
4. In **Select a field to store resulting anonymous link(s)**, choose **Map link**. This field receives the result directly.
5. Use [Edit conditions](/platform/rules/general/conditions/) to require approval for sharing and a populated source field. Select **OK**.

### Check the result

In an authorised test, start with an empty **Map link**. Confirm that the new link opens the correct map without a sign-in and that access ends when expected. Keep real links out of screenshots, logs and support messages.

If there is no new link, check the file's storage location, the selected output field and the site's sharing restrictions. Stop before sending anything. A value left from an earlier request could point to a different file.

### User tip ![Target icon](/images/05.png)

Hiding the output field only changes what appears on the form. Treat the URL itself as access to the file. If it reaches the wrong audience, contact the site owner to revoke access.

## What's next  ![Idea icon](/images/18.png)

For a different file source, compare [Create a file anonymous link](/platform/rules/files/create-a-file-anonymous/). Return to [SharePoint rules](/platform/rules/sharepoint/).
