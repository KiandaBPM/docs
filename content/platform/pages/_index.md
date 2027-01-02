---
title: "Pages"
weight: 5
typora-root-url: ..\..\..\static
---

A **page**, also called a **dashboard**, is a place to find work, start a process or see how work is progressing. You build a page from **widgets**. Each widget has a job, such as showing a list of records, counting them, or taking someone to a form.

In [Process Designer](/platform/designer/) you decide what information a process collects and who acts on it. Each individual case is a process instance, also called a record. Pages give people different ways to work with those records. A team member can have a page showing their assignments and a manager can have a page showing totals for the team. Both can use the same process.

Before creating a page, check **Dashboard** in the side menu. A process installed from the App Store may already include a useful dashboard. Edit an existing page if the same audience needs a better view. Create a separate page when people need a different starting point or different access.

## Plan the page around the work

Start with the question a person needs to answer. Decide what they should be able to do next, which records they need and which information should stay visible when they narrow the results.

| What the reader needs | How to design the page |
| --- | --- |
| Start work | Give each action a descriptive [Link](/platform/pages/link/) to the appropriate process. |
| Resume work | Show a [List](/platform/pages/list/) with a recognisable ID, relevant fields and the current status. |
| Monitor progress | Summarise records with [Tiles](/platform/pages/tile/) or a [Chart](/platform/pages/chart/). Name the population each figure counts. |
| Investigate a subset | Set a fixed [condition](/platform/pages/conditions/) for the scope of a widget. Add a [Filter](/platform/pages/filter/) when the reader should choose a value. |

### Who can use the page

Work with an administrator to set **Visible to**. Decide separately who may open the page, see each widget and access the underlying records.

| Setting | What it controls |
| --- | --- |
| Page **Visible to** | An administrator can restrict the page to selected users or groups. Someone outside that audience cannot load the restricted page, even with its address. Leaving it empty adds no audience restriction here. |
| Widget **Visible to** | Shows the widget to a subset of people who can already open the page. Giving someone access to a widget cannot override page access. The browser receives the page configuration, so keep confidential information out of hidden widgets. |
| Process or source permissions | Determine which records a user may access and what they can do with them. A filter, a hidden button or a hidden menu entry cannot secure the records. |

For membership changes, see [Users and groups](/platform/users-groups/). Check [dashboard security](/security/process-level-security/#dashboard-security), [widget visibility](/security/process-level-security/#widget-security) and [process security](/security/process-level-security/). Test with a member of the audience and an account outside it. Check the page address and a known record separately.

## Edit mode and View mode

### View mode

Use **View mode** to work with the page as a reader. Open a row, follow a link or change a filter. People with editing access can select **Edit current page** in the top toolbar. If the control is missing, check the page and your access with an administrator.

<a id="dashboards-edit-mode"></a>

### Edit mode

Use **Edit mode** to change the page. The widget menu appears above the content. The page toolbar applies to the whole dashboard. Each widget has its own controls.

![The widget menu includes Rich Text, Tile, List, Chart, Chart v2, Filter, Link and Walk-through.](/images/page-guide-toolbar.jpg)

- **Page settings** changes the page title, audience and navigation.
- **Update configuration** (pencil) changes what a widget does, such as which process a List uses.
- **Update widget settings** (cog) changes how and where it appears.
- **Remove widget** removes that widget from the layout. The bin in the page toolbar is for the entire page.

<a id="how-to-create-a-dashboard-page"></a>

## How to create a page

1. From **Home** or a dashboard, select **Create a new page** (plus) in the top toolbar. You need permission to create pages.
2. Enter a **Title** that describes the work. Check the generated **Name** before continuing. This unique name identifies the page in its address and is read-only in the page settings after creation.
3. Set the intended audience in **Visible to**. Choose an **Icon** for the menu. Use **Sort order** to position the entry and **Group** to place it under a menu heading or parent page.
4. Select **Enable favourites?** if readers should be able to save a shortcut. Select **OK** to enter the page editor or **Close** to cancel.
5. Add any layout containers and widgets, then select **Save** in the page toolbar. Look for **Page saved successfully** and check the page in View mode.

![Create dashboard page generates equipment-requests from the title Equipment requests. The audience, icon, order and group can be chosen separately.](/images/page-guide-name.jpg)

*Check the generated name before saving. Choose the audience for your own page.*

When favourites are enabled, open the saved page, select **Add to favourites** (star), check the title and any parameters, then select **Add favourite**. A star beside the menu entry identifies a favourite. A shortcut retains the page's access requirements.

### How to delete a Dashboard page

Check which menu entries, favourites and links lead to the page. If you only need to remove it from the menu, use **Hide from navigation**. To delete the dashboard, enter Edit mode, select the page bin and check that the dialog says **Delete page**. Choose **Cancel** to keep it. Confirm with **OK** only for the intended page and save if the editor remains open.

### How to add layout containers to a Dashboard page

A **layout container** groups widgets on a page, much as a [Panel](/platform/controls/layout/panel/) groups fields on a form. Containers are optional. Place widgets directly on a simple page. Use containers to keep related widgets together, especially when a wide layout needs to stack on a phone.

1. In Edit mode, select **Add layout container** (green plus at the bottom of the page).
2. Enter a descriptive name. Choose a width on the layout bar for each available device size. A full row has 12 columns. Two containers of 6 columns can sit side by side.
3. Select **OK**. Choose that **Layout container** when adding a widget, or use the cog on an existing widget to move it into the container. Save the page.

![A layout container has a name and separate width controls for desktop and tablet.](/images/dashboard-create-layout-container2.png)

**Naming tip.** In Kianda's default styling, a container named exactly `Content` hides a List's table header and all but its first column. This is useful for a custom card in the first column. For a conventional table, choose a name such as `Results`. Check any workspace style overrides.

#### How to edit and delete a layout container

Use **Edit layout container** on the container to change its settings. After renaming it, check the widgets assigned to it. Deleting a container moves its widgets to the end of the page. Reposition them and save. Use the drag handle or **Move** to change the order of individual widgets.

## How to add widgets to a Dashboard page

1. In Edit mode, select a widget from the menu. Give it a meaningful **Title** so that you can identify it when connecting other widgets, even if its header is hidden.
2. Choose **Layout columns**, **Colour scheme** and **Show header**. The colours include navy, green, blue, amber, red and white. The header is shown by default. Clear **Show header** to hide it, or use **Hide frame** to remove the surrounding panel. Expand the layout controls for different screen sizes. Assign a **Layout container** if you have created one. Use **Custom class** for [workspace styles](/low-code/global-css/).
3. Review **Visible to** and **Device visibility**. By default all device and connection options are selected. The device choices include Desktop, Tablet, Mobile, Online and Offline. Check that the reader can reach both a filter and the results it controls.
4. Select **OK**, complete the widget's own configuration and confirm it. Repeat for the other widgets. Save the page.

![Widget settings include a 12-column width, a custom class, header options, audience and five device and connection choices.](/images/page-guide-layout.jpg)

*The cog controls presentation. Use the pencil to change the data or connections.*

### Dashboard widgets

| Widget | When to use it |
| --- | --- |
| [Rich Text](/platform/pages/richtext/) | Add instructions, a heading, images or links. For a subtle section divider, try `widget-section-title` in **Custom class** with the default panel style. |
| [Tile](/platform/pages/tile/) | Show a count or another measure. Set a condition to count a particular subset. |
| [List](/platform/pages/list/) | Display individual records and let readers open them. |
| [Chart](/platform/pages/chart/) or [Chart v2](/platform/pages/chartv2/) | Compare categories or show how a measure changes over time. Check which chart types your chosen widget supports. |
| [Filter](/platform/pages/filter/) | Let one selection change one or more connected widgets. |
| [Link](/platform/pages/link/) | Start a new instance, open a dashboard or visit an external site. |
| [Walk-through](/platform/pages/walkthrough/) | Guide people through a sequence of steps. |
| [Custom dashboard widgets](/platform/pages/custom/) | Use an installed component for a requirement outside the built-in choices. |

### How to edit Dashboard page settings

Select **Edit current page** and then **Settings**. You can revise the title, icon, group, order, favourites and audience. **Display in mobile footer?** gives mobile users a shortcut. **Hide from navigation?** removes the side menu entry for everyone. Someone with access can still follow a direct link.

![Page settings show Group, Display in mobile footer, Enable favourites and Hide from navigation.](/images/page-guide-navigation.jpg)

Open **Version** to check who saved each version and when. **Restore page version** rolls back the widgets and page settings together. Later saved versions remain available. Before restoring, note the current version and check the intended audience, links and connections afterwards. Restoring a page changes its design and leaves the process records in place.

### Enabling data export from dashboards

Configure export on the relevant **List**. Use its pencil, set **Enable data export?** to **Yes**, select the required format and save the widget and page. In View mode, use **Export list data** in the List header. For a CSV export, open the file and compare the column names and records with the intended selection. Check the result using a permitted test account before enabling export on a shared dashboard. See [List options](/platform/pages/list/#filter-options) and [exporting OData](/how-to/exporting-odata/).

### Offline availability

Kianda can support work offline. Showing a widget while offline does not ensure that its data or linked process is available on the device. While online, prepare the required processes and data. Test the actual page, lookups and records on the intended device without a connection. After reconnecting, select **Refresh results** in the List and open the record before repeating an action. [Try an offline inspection](/low-code/pwa/#try-an-offline-inspection) and [prepare shared lookup data](/low-code/pwa/#prepare-a-shared-lookup).

### Saving changes

**OK** confirms a dialog. **Save** in the page toolbar saves the dashboard. **Close** cancels the current dialog. **Stop editing page** (cross) leaves the editor without saving outstanding page changes. Reopen the saved page and check it in View mode.

## Worked example — an equipment request dashboard

Suppose staff already use an equipment request process. They need to start a request and find the ones they created. The same process also serves reviewers. A personal list and a review queue need different scopes.

1. Create **Equipment requests** and set its audience to the intended staff. Use a practice workspace with a published process, sample records and an **Asset code** field like the one in [Process Designer](/platform/designer/#creating-your-first-process).
2. Add a **Link** labelled **New equipment request**. Choose **New Process** and select the equipment request process.
3. Add a **List** named **My requests**. Select the same process and choose **Matching condition and created by current user**. Include **ID**, **Asset code**, **Status** and **Modified**. Leave the List's Add button off to give staff one clear starting point.
4. Save the page. As a requester, find a known request and open its ID. Check that a request created by another person stays out of this list even if you have permission to read it.
5. If reviewers need their own queue, give that List an appropriate audience and use **Matching condition and assigned to current user**. Test with a record created by one person and assigned to another.

**Expected result.** The link opens a fresh request. The row opens the saved request. The creator can still find it after responsibility moves to a reviewer. The reviewer finds it in the assigned queue while it is assigned to them.

**Optional summary.** Add a Tile for the same process, use the same creator scope as **My requests** and select **Count**. Compare the number with the total number of matching records across all pages of that list. Check any filters that apply to only one widget.

## If the page looks wrong

- **No menu entry.** Check the group, navigation setting and page audience. Test a direct link with the intended user.
- **A widget is missing.** Check its audience, device settings and container. Verify that the page was saved.
- **The count and list disagree.** Compare their sources, query scopes, fixed conditions and filter connections. A total can deliberately cover more records than the list.

<a id="whats-next--idea-icon"></a>

### What's next

Start with the [List widget](/platform/pages/list/) to establish the records people can work with. Then choose [conditions](/platform/pages/conditions/), [filters](/platform/pages/filter/) and [links](/platform/pages/link/) for that audience.
