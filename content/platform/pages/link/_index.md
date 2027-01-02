---
title: "Link widget"
typora-root-url: ..\..\..\..\static
weight: 7
---

A **Link** widget groups one or more buttons on a dashboard. Each button has its own destination. Use it to help people start work, open another dashboard or find supporting information without having to know where it sits in the menu.

Decide what the user expects to see after selecting the button. A person starting work needs a new form. Someone returning to an existing request needs a way to identify the right record. A team looking at several records needs a dashboard that shows the relevant list or summary.

## Choose a destination

| Reader's goal | Choose | What opens |
| --- | --- | --- |
| Start a new record | **New Process** | The starting form of the selected process, optionally in a dialog. |
| Find or review work | **Dashboard** | A selected Kianda page. Use its [List](/platform/pages/list/) to open an existing record by ID. |
| Read supporting material | **External** | The specified URL, optionally in a new window. |

If the user is already looking at the correct List, its **Add process** button may be all you need for new work. A Link widget is useful for several destinations or a starting point shared across processes. To open one of the records already listed, select its ID. A **New Process** link opens the starting form for a new instance.

![New purchase request and Purchase register appear side by side, with descriptions explaining the two destinations.](/images/page-guide-links.jpg)

*Use a verb for a new action and a recognisable page name for a register.*

## How to get started

You need permission to edit the [page](/platform/pages/). Check that the process is available to start, the target page exists or the external address works. Verify access for the intended audience. A visible button does not grant permission to use its destination.

1. Select **Edit current page** > **Link**. In **Add widget**, enter a title for the group of buttons, such as the activity they support. Choose the [layout, header, colour, visibility and device settings](/platform/pages/#how-to-add-widgets-to-a-dashboard-page).
2. Select **OK** to open **Edit button links**. Select the existing label or its pencil to open **Edit link**. Use **Add link** for each further destination.
3. Enter **Link text** for the button. Add a short **Link description** if it helps the reader distinguish similar actions. The widget title describes the group. Each link has its own label.
4. Choose the destination, display settings and audience for this link. Confirm it with **OK**. Review the list of links, confirm the widget and **Save** the page.

![Edit button links shows three individual links, a drag handle, pencil and bin for each, and Add link.](/images/page-guide-buttons.jpg)

*The pencil on a row edits one link. Use the handles to put frequent actions first.*

### Open a new process

Select **New Process**. Search **Target process** by name and select the process the user should start. Leave **Show in dialog?** clear for normal navigation. Select it to open the form in a dialog over the dashboard. Choose a dialog when the task fits comfortably in the available space. Check longer forms on a phone.

![New Process selected with a target process, Show in dialog, QueryString parameters and Append query.](/images/page-guide-process.jpg)

Opening a process can run its on-load rules. Check these rules before testing, especially if they create records or call another system.

For a SQL register, put a **New material** Link widget above the List and leave its query parameters empty. The [Open button in each row](/build-with-sql/materials-page/) uses the same starting form with a material ID.

### Open a dashboard

Select **Dashboard**, then choose the page under **Target dashboard**. Check the target's audience and whether readers should arrive with a particular filter already selected. A dashboard link can lead someone to a table of records even if the destination is hidden from the side menu.

![A link labelled Purchase register uses the Dashboard option and targets the Purchases page.](/images/page-guide-destination.jpg)

### Open an external site

Select **External** and enter the full **URL**, including the scheme. Use **Open in new window?** when the user should retain the current dashboard. Check the address and sign-in requirements with the intended audience.

![External destination with a URL field and Open in new window option.](/images/dashboard-link-external.jpg)

<a id="heading"></a>

## Pass values to a destination

A **query string** carries named values in an address. A process or dashboard can use a value to initialise a field or select a filter. The destination must be configured to read the same parameter name. Agree on the name and the values it accepts before creating the link.

| Setting | When to use it |
| --- | --- |
| **QueryString parameters** | Supply a specific value for a process or dashboard. Enter the pair as `stage=Review`. The grey `param1=value1` hint is an example of the format. |
| **Append query?** | Carry parameters from the current page to the destination. Leave it clear if the destination should open independently of the current page's address. |

For multiple pairs, separate the entries with `&`. Use different keys for predefined values and values passed from the current page. Check the resulting address. People can read, copy and change query strings. Keep sensitive data out of them, validate incoming values and enforce permissions at the destination.

### Set a dashboard filter

On the target dashboard, open the relevant [Filter settings](/platform/pages/filter/#default-values-and-query-strings). Enable query strings and enter a parameter name, such as `stage`. Connect the filter to the intended List. On the source page, choose **Dashboard** and enter `stage=Review` in **QueryString parameters**.

When the destination loads, the supplied value takes precedence over the configured default. Check that `Review` is an actual option value and matches the field stored on the records. **Auto update URL** on the destination filter controls later changes to its own address.

### Pre-fill a field in a new process

In a process, a parameter can supply an input to a rule. The mapping in the target process decides which field receives it.

1. In a practice process, identify the destination field. For a text field called **Asset code**, you could use `assetCode` as the parameter name. Using the field's unique name makes the relationship easy to follow.
2. In [Process Designer](/platform/designer/), add an **On load** [Set form field](/platform/rules/data/set-form-field/) rule. Choose the destination field and set its value using the [expression](/platform/rules/general/expression-builder/) `QueryString('assetCode')`.
3. Limit the mapping to the intended initial load. Check that the parameter has a value and the field is empty before setting it. An absent parameter returns an empty string. Protect values people have already entered when they reopen a record.
4. When the rule is available in the version being tested, use **New Process** and enter `assetCode=P-104` on the link. Open the link and check the field. Also check the ordinary entry route without the parameter.

**Expected result.** The parameterised link supplies `P-104` to the empty field. The ordinary route leaves it available for entry. Opening an existing record should preserve its saved value.

## Appearance and audience

Choose a **Link icon**, a readable **Text colour** and **Link size**. Expand **Layout columns** for the available screen sizes. For example, an individual button can use 4 of 12 columns on a wide screen and 12 on a phone. Set the width of the containing widget separately.

![Link size includes Layout columns. Individual links have administrator visibility and optional link security settings.](/images/page-guide-visibility.jpg)

Use **Link visible to administrators only?** for an administrator shortcut. Use **Link security (optional)** for the users or groups who should see that item. If you need to show an administrator shortcut to additional team members, use the named audience setting and check the combination with each intended account. Different buttons in the same widget can have different audiences.

Page access, widget visibility, individual button visibility and destination access are separate. A person needs to reach the source page, see the widget and button, and have access to the target. Check [dashboard security](/security/process-level-security/#dashboard-security) and the target's own permissions.

<a id="how-to-edit-link-text-widgets"></a>

### How to edit Link widgets

Use the Link widget's **Update configuration** (pencil), then select the button in **Edit button links**. Change **Link text**, the destination or other options. Select **OK** in both dialogs. Use **Close** to cancel a dialog.

### How to move Link widgets

Use **Move** or the widget's drag handle to reposition the group on the page. To move one button within the group, reorder links in **Edit button links**.

### How to delete Link widgets

Use the bin beside one link to remove that button. Use **Remove widget** and confirm **Delete widget** to remove the group from the page. The target process or dashboard remains available through its other entry points.

### How to edit Link widget settings

Use **Update widget settings** (cog) to change the title, header, layout container, width, colour scheme, audience, device visibility or **Custom class**. Check [Global CSS](/low-code/global-css/) for styles available in your workspace.

### Saving changes

Confirm the dialogs, then select **Save** on the page toolbar. Reopen the page in View mode. Check each label, destination, initial filter and the route back to the original page.

## Worked example — start a purchase or find an existing one

Suppose a purchasing team uses a purchase request process and a **Purchases** dashboard with a register. Users sometimes start a second request when they mean to check the first. Give them two clearly named buttons.

1. Add a Link widget called **Purchasing**. Edit its first button. Enter **New purchase request**, choose **New Process** and select the purchase request process.
2. Choose **Add link**. Enter **Purchase register**, select **Dashboard** and set **Target dashboard** to **Purchases**. Leave the query settings empty so the page uses its normal starting view.
3. Save the widget and the page. In a practice workspace, choose **Purchase register** and open the ID of a known request. Check the saved details.
4. Return to the starting page. After checking the on-load rules, choose **New purchase request**. Check the starting form and leave without submitting.

**Expected result.** The register button opens the Purchases dashboard. The ID opens a saved request. The new request button opens a fresh form with its configured defaults.

## If a link behaves unexpectedly

- **The group appears but one button is missing.** Check that item's administrator and user or group settings.
- **The button opens a fresh form instead of a saved request.** Check the destination type. Use a dashboard with a List for finding existing records.
- **The right page opens with the wrong selection.** Check the parameter key, returned value, incoming query and destination filter connection. Try the destination without parameters to see its normal default.

<a id="whats-next--idea-icon"></a>

## What's next

See [List widgets](/platform/pages/list/) for working with saved records, [Filter widgets](/platform/pages/filter/) for incoming selections and [Pages](/platform/pages/) for layout and navigation.
