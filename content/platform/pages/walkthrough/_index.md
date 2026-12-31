---
title: "Walk-through widget"
typora-root-url: ..\..\..\..\static
weight: 8
---

A **Walk-through** guides a reader through a dashboard or a task in a process. It presents a sequence of steps. A step can explain something, point out a control, open a destination or click an element. A short tour can help someone find the right record or understand how several widgets work together.

Choose a Walk-through when the order matters or when the reader needs to see each control in context. For a reminder that should always be visible, use [Rich Text](/platform/pages/richtext/). For a single destination, use a [Link](/platform/pages/link/). Put required checks and routing in the [process](/platform/designer/) and its [rules](/platform/rules/). A reader can end a tour early.

## Plan a route the reader can follow

Start with one outcome. Walk through the task as a member of the audience and name the starting page, the controls they will see and the point where they should take over. Check what happens when the List is empty or a widget is hidden on a phone.

| What should happen next? | Step type | What you supply |
| --- | --- | --- |
| Explain the current screen | **Popup** | A title and content. Leave the selector empty for a general introduction. |
| Draw attention to a particular control | **Popup** | Content, an **Element selector** and an optional position. The reader decides whether to act. |
| Take the reader to a known destination | **App Navigation** | The **Destination URL**. Check the destination with the reader's access. |
| Operate an existing control as part of the tour | **Element click** | A selector that identifies one safe, available control. Consider the effect of clicking it. |

Use the least intrusive step that teaches the task. For consequential actions such as submitting a form, deleting a record or sending a notification, explain the action in a Popup and leave the decision to the reader.

## How to get started

You need permission to edit the [dashboard](/platform/pages/). Check that readers can open the starting page, see each target widget and reach any other page or process in the tour. Setting **Visible to** on the tour cannot grant [access to those destinations](/security/process-level-security/).

1. Choose **Edit current page** > **Walk-through**. Give the widget a title that describes the task. Readers use the widget to start an on-demand tour.
2. Choose **Layout columns**, **Colour scheme** and **Show header**. Select a **Layout container** if available. Place the tour where a new reader can find it.
3. Review **Visible to** for users and groups, and **Device visibility**. All device and connection options are initially selected. Compare these with the audience and device settings of the widgets you plan to explain.
4. Select **OK** to open **Walk-through steps**. Check the tour title and select **Add step**. In **Edit step**, enter a short **Title**, select a **Step type** and complete its fields. Select **OK** to add it to the sequence.

### Popup Steps

Write the instruction in **Popup content**. Put one idea in each popup. Use a short title, explain why the information matters and describe what to do next. Leave **Element selector** empty if the message applies to the whole page.

To highlight a control, enter a selector. **Position** then offers **Top**, **Bottom**, **Right** or **Left**. Leave room for the text without covering the value or action the reader needs.

#### How to find the name of an element to insert

An element selector is a CSS expression that identifies part of the rendered page. A caption such as “Open requests” is what the person reads. The selector identifies the element on screen.

1. Open the dashboard in View mode. Right-click the target and choose **Inspect** in your browser.
2. Identify the element containing the control. Look for a stable, distinctive class or ID. A class selector starts with a dot and an ID selector starts with `#`. Avoid IDs that change on reload.
3. Use the browser's Elements search to check that the selector matches exactly one intended element. A class shared by several buttons needs a more specific selector. If you cannot identify a reliable target, use an untargeted Popup.
4. Paste the selector into **Element selector**, choose a position if needed and check the highlight after reloading the page. Repeat at a narrow width and with the intended audience.

### App Navigation steps

Choose **App Navigation** and enter **Destination URL**. Open the intended destination first and check the address. Prefer a stable page address. Avoid copying a personal record ID, a session value or a temporary link.

![Edit step with App Navigation selected shows the Destination URL field.](/images/widget-guide-tour-nav.jpg)

*Use a navigation step for a known destination. Check access to that destination independently of the tour.*

### Element click steps

Choose **Element click** and supply the selector for the control the tour should click. This can operate a control, so check the effect before including the step. A reversible action such as expanding a collapsed help section is easier to test than an action that changes data. Test what a second click does if the section is already open.

![Element click uses an Element selector to identify the control to operate.](/images/widget-guide-tour-click.jpg)

### Choose when the tour starts and ends

- **Auto start** defaults to **No**. Readers can launch the tour from the widget. Choose **Yes** to launch it when the dashboard opens. Consider how often people revisit the page.
- With **Auto start** set to **Yes**, **Auto start for administrators only** appears. Use this to restrict automatic launch while checking a tour. Review the widget audience separately.
- **On tour end return to starting page** defaults to **No**. Choose **Yes** to bring the reader back after completing a tour that moves between pages. Leave it off when the reader should continue at the destination.

![Enabling Auto start reveals Auto start for administrators only. The return option is a separate setting.](/images/widget-guide-tour-auto.jpg)

### Saving changes

Confirm each step with **OK**. Review the order, select **OK** in **Walk-through steps**, then **Save changes** in the dashboard toolbar. Use **Close** to leave a dialog without confirming its changes. Check the saved tour from View mode.

## Worked example — explain a supplier dashboard

A dashboard has three [Tiles](/platform/pages/tile/), a payment terms [Filter](/platform/pages/filter/) and a [List](/platform/pages/list/). Only the List follows the Filter. Build an optional two-step tour that explains the figures before asking the reader to try a selection.

### Example - Pop-up step

1. Add **Explore the supplier directory**. Leave **Auto start** and **On tour end return to starting page** at **No**.
2. Add a **Popup** titled **Read the totals**. Enter “Total suppliers counts all supplier records you can see. The other tiles count records with each payment term.” Leave **Element selector** empty and select **OK**.

![The first Popup contains a short explanation of the three totals and an empty Element selector.](/images/widget-guide-tour-step.jpg)

3. Add a second **Popup** titled **Narrow the list**. Enter “After the tour, select 14 days to narrow the Supplier directory. The totals above stay the same.” Again leave the selector empty.
4. Confirm the step, review the order, confirm the tour and save the page. In View mode, start the tour from its widget and advance through both messages.

![Read the totals appears before Narrow the list. Auto start and return to the starting page are both No.](/images/widget-guide-tour.jpg)

**Expected result.** The reader sees the two explanations in order. Neither step changes the selection. With one visible supplier on each term, choosing **14 days** after the tour narrows the List to one row. The three tiles still show **2**, **1** and **1**.

### Optional variations for a procurement dashboard

#### Example - Element Selector

To point out a **New Procurement Process** link, use a Popup with a verified selector. This example uses `.widget-link-text`. This class can occur on several links, so check the match on your page before using it. Explain what starting the process will do and let the reader choose whether to proceed.

![A procurement Popup has a selector for link text and a separate Position menu.](/images/dashboard-walkthrough-element-selector.jpg)

#### Example - App Navigation

To show readers where to find existing requests, first open the procurement dashboard in View mode. Copy its page address into **Destination URL** in an **App Navigation** step. Add a Popup there explaining how to find a request in the List. Check that the reader reaches the register and can return to the starting page when intended.

## If a step does not work

| Symptom | Check |
| --- | --- |
| A reader cannot start the tour | Check the page audience, widget visibility, device settings and whether the page was saved. |
| Only an administrator sees the automatic launch | Check **Auto start for administrators only** and the general **Auto start** setting. |
| The highlight is missing or on the wrong control | Inspect the target in View mode. Check for multiple matches, a hidden layout or an element that appears only after a prior action. |
| A navigation step fails | Open the destination directly as the intended reader. Check the address and access before changing the tour. |
| The tour finishes on an unexpected page | Check the last navigation step and the return setting. Test normal completion separately from ending early. |

### How to edit Walk-through widgets

Choose **Edit current page** > **Update configuration** (the pencil). Select a step title to edit it. Use the handle beside a step to change its order or the bin beside it to remove that step. Confirm the sequence, save the page and retest the steps that follow.

### How to edit Walk-through widget settings

Use **Update widget settings** (the cog) for the title, header, colour, layout or audience. Select **OK** and save.

### How to move Walk-through widgets

Use the widget's drag handle or **Move** to relocate the tour launcher. Save the dashboard and check that readers can find it on each supported device.

### How to delete Walk-through widgets

Use **Remove widget** on the launcher to remove the whole tour. Choose **OK** in **Delete widget** or **Cancel** to keep it. Save the dashboard.

<a id="whats-next--idea-icon"></a>

## What's next

Use [Rich Text](/platform/pages/richtext/) for lasting instructions, [Link](/platform/pages/link/) for a shortcut or [Dashboard widgets](/platform/pages/#dashboard-widgets) to plan the reader's next task.
