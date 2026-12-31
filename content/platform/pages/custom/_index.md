---
title: "Custom dashboard widgets"
typora-root-url: ..\..\..\..\static
weight: 9
---

A **custom dashboard widget** is a reusable view that a developer has built for your workspace. It can present information, connect a reader to a process or combine several results in a single view. You choose where it goes on a page, who can see it and which options to use for that placement.

First decide what the reader needs to do. A [Tile](/platform/pages/tile/) can show one total, a [List](/platform/pages/list/) can open the underlying records and a [Chart](/platform/pages/chart/) can compare groups. Consider a custom widget for a specialised view, such as a calendar that opens the corresponding form or a rate calculated from two processes.

## How to get started

You need permission to edit the [dashboard page](/platform/pages/#how-to-create-a-page) and a widget of type **Dashboard Widget** in the same workspace. Ask its developer which settings, processes and fields it needs, whether it responds to filters and how readers can refresh it.

1. Open the page and select **Edit current page** in the top toolbar. In [Edit mode](/platform/pages/#edit-mode), open the arrow in the widget menu and choose the custom widget by title.
2. In **Add widget**, choose the placement and audience using the settings below. Select **OK**.
3. In **Edit widget**, complete the options provided by the developer. For a report these may include a process, a calculation and conditions. A banner may offer only presentation choices. Select **OK** to confirm or **Close** to leave that dialog without applying edits.
4. Check the widget on the page. Select **Save** in the page toolbar and reopen the dashboard in View mode.

![An earlier dashboard menu lists Expenses dashboard and Welcome Banner under the arrow on the right.](/images/dashboard-select-custom.jpg)

*These names belong to one workspace. The custom choices depend on which dashboard widgets are installed.*

### Choose the placement and audience

| Setting | What to decide |
| --- | --- |
| **Title** | Use a name that will identify this placement when connecting filters, even with its header hidden. |
| **Layout columns** | Use the width bar to choose 1 to 12 columns. Six takes half a row and twelve takes the full row. Expand the layout options to check smaller screens. |
| **Show header**, **Colour scheme** and **Hide frame** | Choose navy, green, blue, amber, red or white for the header. Check where readers can refresh the widget before hiding the header or removing the surrounding panel. |
| **Layout container** and **Custom class** | Select an existing [layout container](/platform/pages/#how-to-add-layout-containers-to-a-dashboard-page) to group widgets. Use a class defined in your [workspace styles](/low-code/global-css/) if needed. |
| **Visible to** | Choose users, groups or both from the audience that can already open the page. Check [Users and groups](/platform/users-groups/) for membership. |
| **Device visibility** | Check Desktop, Tablet, Mobile, Online and Offline. The options start selected. A visible widget may still need an online connection to retrieve its data. |

Check [dashboard access](/security/process-level-security/#dashboard-security), [widget visibility](/security/process-level-security/#widget-security) and access to the underlying data separately. Someone outside the page audience cannot gain entry through a widget. A reader who can see the widget may have access to only some records. Test with the intended audience and keep confidential information out of hidden page content.

### How Custom dashboard widgets are created

In **Administration** > **Developer** > **Widgets**, a developer selects **Add new**, gives the definition a title, unique ID, icon and optional group, then chooses **Dashboard Widget** and selects **OK**. They build the settings and runtime views in **Widget UI** and the behaviour in **Widget Code**. **Update** compiles the shared definition. They can then close the editor and check the widget list.

![The Widgets list with Add new above an empty list of definitions.](/images/component-guide-list.jpg)

*An empty list explains why the designer has no custom choices. Field and Rule widgets also have their own destinations.*

Several placements can use one definition with different settings. A developer changing the code should check all the places that use it. See [Page widget development](/low-code/page-widget/) for the full implementation.

### How to edit Custom dashboard widgets

In Edit mode, select **Update configuration** (pencil) on the widget. Change the options specific to this placement, confirm with **OK** and save the page. If you change a process, check any number fields, conditions and filter connections against the new process.

![The pencil on a custom widget shows Update configuration.](/images/dashboard-custom-update-config.jpg)

*Use the pencil for what this widget does, such as which records it counts.*

### How to edit Custom dashboard widget settings

Use **Update widget settings** (cog) to reopen the presentation and audience options. For example, reduce **Layout columns** from 12 to 4 to use one third of the row. Confirm with **OK** and check the result at mobile width.

![The cog beside the configuration pencil shows Update widget settings.](/images/dashboard-custom-widget-settings.jpg)

*Use the cog for how this placement looks and who sees it.*

### How to move Custom dashboard widgets

In Edit mode, drag the widget by its handle. To group it with other widgets, check its **Layout container**. After moving a filter or its results, check that readers can reach both on a small screen.

### How to delete Custom dashboard widgets

Check which filters target the widget. Choose **Remove widget** (bin) on the placement and select **OK** in **Delete widget**, or **Cancel** to keep it. Review the connections and save the page. Removing a placement leaves the shared definition available in Developer.

### Saving changes

**OK** confirms a dialog. **Save** in the page toolbar keeps the page changes, including moves and removals. Leaving the editor without saving can lose those changes. Reopen the page as a reader and check its saved configuration.

## Worked example — put a welcome banner above a request list

Suppose the workspace includes a **Welcome Banner** widget with its own heading. Readers should see the introduction once, followed by instructions and the requests they can open.

1. Open a test dashboard with a [Rich Text](/platform/pages/richtext/) widget and a List. Select **Edit current page**, open the menu arrow and choose **Welcome Banner**.
2. Set **Title** to **Welcome**, choose **12** columns and clear **Show header**. Check the audience and confirm the dialog.
3. Complete the banner's own settings. Move it above the instructions and the list. Save the page and reopen it at desktop and mobile widths.

![An earlier Annual leave page with a full-width Welcome banner above information, a filter and a request list.](/images/dashboard-custom-example.jpg)

**Expected result.** The banner spans the row with a single heading. The instructions and list remain accessible below it. If the goal is simply to display formatted introductory text, you can build that with a Rich Text widget.

## Check a custom report against known records

For a data-driven test, use the [Summary metric example](/low-code/page-widget/#3-build-a-complete-summary-metric) if the developer has installed it. Leave **Show header** selected for **Refresh**. Use a test process with exactly three accessible records containing **2**, **3** and **7** hours in a number field.

1. Open the pencil, choose the process, **All accessible** and **Count**. Clear any conditions for the first check. Confirm, save and refresh. Expect **3** records.
2. Choose **Sum** and the hours field. Expect **12** hours. Change to **Average** for **4** hours per record. Refresh after each change.
3. Switch back to **Sum**. If a [Filter](/platform/pages/filter/) is connected, select a group containing just the first two records. Expect **5** hours. Clear the selection and check that **12** returns.

![Three requests of 2, 3 and 7 hours give a count of 3, a sum of 12 and an average of 4.](/images/widget-guide-measures.svg)

*The report uses the same three records throughout. A connected filter changes which records contribute to the answer.*

## If a custom widget looks wrong

| Symptom | First check |
| --- | --- |
| No custom entry appears | Check Edit mode, workspace, title and **Dashboard Widget** type with the developer. |
| A reader sees the page but no widget | Check **Visible to**, device and connection options. For missing rows, check record permissions and conditions. |
| The total ignores a filter | Check the target placement and field mapping. Confirm that this implementation reads the current conditions when refreshed. |
| A saved change seems to have disappeared | Confirm the page was saved after the dialog. Check whether you edited a different placement of the same type. |

<a id="whats-next--idea-icon"></a>

### What's next

Compare the [built-in widgets](/platform/pages/#dashboard-widgets), including [Chart v2](/platform/pages/chartv2/), [Link](/platform/pages/link/) and [Walkthrough](/platform/pages/walkthrough/). For custom behaviour, share the [developer verification checklist](/low-code/page-widget/#verify-a-widget-in-the-workspace) with the widget author.
