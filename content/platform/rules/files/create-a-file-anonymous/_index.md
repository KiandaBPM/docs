---
title: "Create a file anonymous link"
typora-root-url: ..\..\..\..\..\static
weight: 7
---

## Introduction

Use **Create a file anonymous link** to give someone temporary access to a file without signing in to Kianda. The rule takes a **File** field as its source and writes the result to a **Text box**.

**Anyone with a valid link can open the file**, including someone who receives a forwarded message. If access must be limited to named people, use an authenticated way to share the document.

![An anonymous link to a review PDF can be used by the intended recipient and anyone they forward it to.](/images/file-link-access.svg)

*Check the contents of the file before you create the link. An expiry time limits how long the link works. It cannot recall copies already downloaded.*

## When to use

Use this rule for a document approved for anonymous access, such as a sample review PDF stored through a supported file connector.

- If someone needs to **fill in a form**, see [Anonymous form link](/platform/rules/communications/anonymous-form-link/).
- For the **SharePoint** sharing rule, see [Create an anonymous link](/platform/rules/sharepoint/create-anonymous-link/).

You can add the rule to a field, a form on submission or the process on load. Use a dedicated button for the first test. This lets you check the document before you create a link.

## Before you get started

Open an isolated test process in **Administration > Designer**. You need administrator or **Design business process** access to edit it. Check that the storage connection supports the action and that your organisation permits anonymous sharing of the chosen document.

Add the following controls to **Purchase request**. Keep the test fields visible and leave email and submission actions off the button.

| Name | Control | Purpose |
| --- | --- | --- |
| **Review document** | [File](/platform/controls/input/file-upload/) | Holds the PDF you intend to share. Start with one file. |
| **Review link** | [Text box](/platform/controls/input/textbox/) | Receives the result. Use a dedicated, empty field so you can recognise a new value. |
| **Create review link** | [Button](/platform/controls/actions/button/) | Runs the rule when selected. |
| **Hours valid** (optional) | [Number](/platform/controls/input/number/) or Text box | Supplies a duration in hours if it varies by request. Start with a fixed value for this test. |

Use **Controls > Input** for the fields and **Controls > Actions > Button** for the button. Download the fictional [purchase-review.pdf](/downloads/document-generation/purchase-review.pdf) for testing. It has a large **A** on the page.

## How to get started

1. Select **Create review link** in Designer. Choose **Add a rule > File management > Create a file anonymous link**.
2. Enter **Share review for two hours** as the **Title**. Use [Edit conditions](/platform/rules/general/conditions/) if the rule should run only after an approval.
3. Under **Select a file field to create anonymous link(s) for**, expand **Purchase request** and select **Review document**.
4. In **Link duration in hours**, enter `2`. The dialog shows a default of **6 hours** if you leave this setting blank. To vary the duration, select **Hours valid** and check its value before running the rule.
5. Under **Select a field to store resulting anonymous link(s)**, select **Purchase request > Review link**.
6. Select **OK**, save the design and reopen the rule. Check the source, duration and output. Use **Close** to exit the dialog.

![The source picker offers Review template and Review document in the Purchase request form.](/images/file-link-picker.jpg)

*Select the finished document. Open it first if the template and completed file have similar names.*

![Review document is selected, the duration is 2 hours and the lower selector is empty.](/images/file-link-duration.jpg)

*One step remains in this screenshot. Choose Review link in the bottom selector to store the result.*

### Check access and expiry

1. On a fresh test request, attach `purchase-review.pdf` to **Review document** and check the **A** marker. Save and reopen the request. Confirm that **Review link** is empty.
2. Select **Create review link** once. Note the time and check that **Review link** contains a value. Keep the test link private.
3. Open the link in a private browser window where you are signed out of Kianda. Check that the expected review opens. Close the window.
4. After the duration has elapsed, open the same link in a fresh private window. The link should no longer give access. Test the link itself, since a previously downloaded PDF can still open.

The clock starts when the link is **created**. A two-hour link created at 09:00 expires at 11:00, even if the recipient first reads the email at 10:30.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/link-window-example.gif">
  <img src="/images/link-window-example-still.png" alt="A two-hour link created at 09:00 has 30 minutes remaining at 10:30 and reaches expiry at 11:00." style="max-width:100%;height:auto">
</picture>

*Illustration of the access window for a two-hour link.* [Replay the GIF](/images/link-window-example.gif) · [View the still](/images/link-window-example-still.png)

### When the field contains several files

If the field allows [multiple uploads](/platform/controls/input/file-upload/#control-replacement-and-removal), check **every file** in it. The result can contain several links separated by commas inside square brackets. For example, `[link A,link B]` represents two links. Open each address separately to confirm which document it gives access to.

If only one document should be shared, put it in a dedicated File field and generate a link for that field.

### If the link is missing or incorrect

| Symptom | Check |
| --- | --- |
| **Review link** stays empty | Open the source PDF, confirm the destination Text box and check the rule switch and conditions. Check connector support with your administrator. |
| The link opens a form or asks for sign-in | Verify the rule type and use the newly generated value in **Review link**. Check that you copied one complete address. |
| The recipient reports an expired link | Compare the time the rule ran with the duration in hours. Recheck approval and the document before creating another link. |
| A different document opens | Stop sharing. Check all source attachments and the selected field. If a link was sent in error, contact your administrator promptly. |

### Editing, deleting or duplicating rules

Select **Create review link** and find the title under **Rules**. Select it to edit, use the switch to disable it or choose **Duplicate** to copy it. The bin beside the rule removes it. Do not rely on editing the rule or clearing the Text box to revoke a link already shared.

### User tip ![Target icon](/images/05.png)

If you add [Send email](/platform/rules/communications/send-email/#expression-builder), run the file link rule **before** the email rule. Insert **Review link** in **Body** using the expression builder. Check the recipients, the resulting value and how much time remains before sending. Keep the email rule disabled while testing link creation.

### What’s next ![Idea icon](/images/18.png)

[Check rule order](/platform/rules/general/multiple-rules/) or [compare the file management rules](/platform/rules/files/).
