---
title: "HTML widget"
linkTitle: "HTML widget"
typora-root-url: ..\..\..\..\static
weight: 3
---

The **HTML widget** is called **Rich Text** in the dashboard toolbar. Use it to put a heading, instructions, an image or a link next to the work it explains. You can format the content in a visual editor or work with the underlying HTML in **Code View**.

The content stays as you wrote it until someone edits the widget. That makes it useful for explaining what a figure means, which records a filter affects or how to request help. Use a [Tile](/platform/pages/tile/) for a changing total and a [List](/platform/pages/list/) for current records. Typing today's figure into a paragraph creates a figure someone must maintain.

## Decide where the guidance belongs

| Reader's need | Suggested approach |
| --- | --- |
| Identify a group of related widgets | Place a short Rich Text heading immediately above the group. |
| Understand a choice or exception | Put one or two sentences beside the relevant control. Keep important instructions visible. |
| Start a process or open a page | Use a [Link widget](/platform/pages/link/) for a prominent action. Use an inline link for supporting material within a sentence. |
| Learn an unfamiliar sequence | Use a [Walk-through](/platform/pages/walkthrough/) for guided steps. Keep any reminder people need every day on the page. |

A dashboard heading organises widgets. A Rich Text field inside a form belongs to that form. Choose the surface where the reader needs the guidance.

## How to get started

You need permission to edit the [dashboard](/platform/pages/). Check who will read the content and whether they can open any links and images you intend to use.

1. Choose **Edit current page** > **Rich Text**. Enter a useful **Title** even if you intend to hide the widget header.
2. Set **Layout columns**. Choose 12 for a heading across the full row or a smaller width for guidance beside a List. Choose a **Layout container** if you have created one.
3. Choose a **Colour scheme** and decide whether to **Show header**. The header displays the widget title by default. If the content already begins with the same heading, use it in one place. **Hide frame** removes the surrounding panel.
4. Review **Visible to** for users and groups, and **Device visibility**. All device and connection modes are initially selected. The page audience takes precedence. The browser receives the page configuration, so keep confidential information out of hidden widgets. Check the [page and widget access settings](/security/process-level-security/#dashboard-security).
5. Select **OK** to open **Edit content**.

![Add Widget Rich Text shows the title, a 12-column width, Custom class, colour scheme, header, audience and device visibility.](/images/widget-guide-rich-layout.jpg)

*Use the widget settings for the panel and the content editor for the information inside it.*

## Write and format the content

Start with the action or decision the reader needs to make. Keep the guidance close to the control it describes. Refer to the control by its label so that the instruction still works if the layout changes.

- Use **Style** for headings and paragraph styles. Use **Bold**, **Underline**, font size, family and colour sparingly. **Remove Font Style** helps remove unwanted formatting from pasted text.
- Use an ordered list for a sequence and an unordered list for alternatives. Use **Paragraph** to adjust alignment. Use **Table** for short comparisons and check that the columns fit on a phone.
- Select descriptive words and choose **Link** to add a destination. Test the link as a member of the page audience.

### Add a picture

Choose **Select a picture** to open file storage. Search for an existing image first. If you have permission, create a folder or upload a file and select it. Check the file's location and intended audience before using it. A reader who can see the page may have different access to the file.

Keep the instructions in text, including any information essential to understanding an image. Give meaningful images a text alternative. Size the image for the widget and check it on a narrow screen. When replacing a picture, check for other uses before deleting anything from storage.

### Work in Code View

Select **Code View** to inspect or edit the HTML. You can paste a prepared HTML fragment here. Use simple headings, paragraphs, lists and links. Keep scripts out of the HTML widget. Switch back to the formatted view and check the result before confirming.

![Code View shows a paragraph wrapped in opening and closing HTML paragraph tags.](/images/widget-guide-html.jpg)

*Code View and the visual editor describe the same content. A change in one affects the other.*

### Create a dashboard section heading

For a section that spans several widgets, put a full-width Rich Text widget before the group. Use a short heading in the body and clear **Show header** if it would repeat the title.

With the default panel style, enter `widget-section-title` in **Custom class** for a subtle bottom divider and a clear background. Check the result with your [workspace styles](/low-code/global-css/). For the separate form pattern using `section-title` and `panel-card`, see [Panel controls](/platform/controls/layout/panel/).

### Saving changes

Select **OK** in **Edit content** to return to the dashboard. Select **Save changes** in the top toolbar. **Close** leaves the dialog without confirming a change. Reopen the page in View mode to check formatting, links and placement.

## Worked example — explain why a total stays the same

A supplier dashboard has a **Total suppliers** tile, a payment terms [Filter](/platform/pages/filter/) and a **Supplier directory** List. The Filter is connected only to the List. Readers may wonder why the tile still shows two after they narrow the List to one supplier.

1. Add **Rich Text** and enter **Reading the supplier dashboard** as the title. Keep **Show header** selected.
2. In **Edit content**, write “Choose a payment term to narrow the Supplier directory. Total suppliers still counts everyone in the directory you can see.”
3. Select **OK**. Move the note above the Filter, save the page and select a term.

![Edit content contains a two-sentence explanation of the payment term filter and Total suppliers.](/images/widget-guide-note.jpg)

![The heading Reading the supplier dashboard appears once, with the short note beneath it.](/images/widget-guide-reading.jpg)

**Expected result.** The note stays visible when the List changes. It explains the independent total without repeating a value that can go out of date. If you later connect the Filter to the tile, update the wording at the same time.

## If the guidance is difficult to use

| Symptom | Check |
| --- | --- |
| The heading appears twice | Compare **Show header** with the first line of content. |
| The image appears only for the designer | Check the file location and the reader's access. Check that the file still exists. |
| A heading looks different on another page | Compare **Custom class**, the panel style, **Hide frame** and any workspace CSS. |
| A phone user sees the instruction without its control | Compare device visibility and the order of the widgets on a narrow screen. |

### How to edit Rich Text widgets

Choose **Edit current page** and the **Update configuration** pencil. Edit the body in **Edit content**, select **OK** and save the dashboard.

### How to edit Rich Text widget settings

Use **Update widget settings** (the cog) to change the title, width, header, class or audience. Confirm with **OK** and save.

### How to move Rich Text widgets

Use the drag handle or **Move** in Edit mode. Keep a section heading before its widgets when the layout stacks, then save.

### How to delete Rich Text widgets

Use **Remove widget** on the note, then **OK** in **Delete widget** or **Cancel** to keep it. Save the page. Manage shared files separately in file storage.

<a id="whats-next--idea-icon"></a>

## What's next

Explain a [Chart](/platform/pages/chart/), add a [Walk-through](/platform/pages/walkthrough/) or compare the other [Dashboard widgets](/platform/pages/#dashboard-widgets).
