---
title: "Publish your process and create a page"
linkTitle: "4. Publish and reopen"
description: "Publish a test process, create a dashboard with a List widget and reopen a completed purchase by its ID."
weight: 4
typora-root-url: ..\..\..\static
---

[Quick start](/quick-start/) · **Step 4 of 4** · Back to [The supplier rule](/quick-start/plan-your-process/)

<a id="1-introduction"></a>

Give the buyer one place to **start a request** and **find it again**. First publish the process in Designer. Then create a dashboard page with a List widget. Your last test is to close the form, refresh the page and open the correct request by ID.

A **List on the form** holds the supplier choices. A **List widget on the dashboard** shows records. The same word describes two different jobs.

## Publish the process in Designer

Continue with the same **Practice purchase request** draft from step 3. Use a test account allowed to publish and create pages. Stop before publishing if you cannot restrict the exercise to the intended audience. You can still [try the outcome](/quick-start/#try-it-here) without creating a record.

1. In **Administration** > **Designer**, open **Practice purchase request**. Check the form owner is your test account. Keep this exercise to one form with no outbound messages or external actions.
2. Under **Settings**, confirm that [process security](/platform/designer/#security) still restricts creation, viewing and updating to your test account. Keep assignment notifications off.
3. On the form, inspect the existing **Submit** button. Keep **Perform validation** enabled, the supplier check from step 3 and the usual [Submit form](/platform/rules/form-actions/submit-form/) → [Save form](/platform/rules/form-actions/save-form/) → [Close form](/platform/rules/form-actions/close-form/) actions. Use **Auto (Current form title)** for the status on **Submit form**.
4. **Save** the design. Select **Publish** in Designer. If asked, enter a publication comment and leave bulk updates to existing records at **No**. Confirm and check **Version history** for the first published version, **1.0**.

**Why did my last change disappear?** Saving a change after version 1.0 creates a draft such as 1.1. New requests continue using the published version. Check the [design version](/platform/designer/#version-history) before changing the dashboard.

<a id="2-creating-a-new-page"></a>

## Create a page for your test account

1. From **Home** or a dashboard, select **Create a new page** (the plus in the top toolbar).
2. Enter `Practice purchases` as the **Title**. Check the generated **Name**. It forms part of the address and must be unique. Use a distinct name if necessary.
3. Under **Visible to**, select your test account. Leaving it blank adds no page audience restriction. Select **OK** to enter the page editor.

![Create dashboard page with the title Practice purchases and the generated name practice-purchases. Visible to awaits a selection.](/images/quick-start-page.jpg)

*Select the audience before confirming. The page audience controls who can open the page. Process security controls access to the records.*

<a id="3-understanding-page-widgets"></a>
<a id="list-widget"></a>

## Build the purchase register

Select **List** on the widget toolbar. Set **Title** to `Purchase requests`, use **12** layout columns and keep **Show header** on. Select **OK**. If the widget is already on the page, its pencil opens **Update configuration**. Its cog changes the widget settings.

![Page editor toolbar with List between Tile and Chart.](/images/page-guide-toolbar.jpg)

In the List configuration, make these choices.

| Setting | Choose | Reason |
| --- | --- | --- |
| **Data from** | **Process** | Read Kianda records. |
| **Business process** | **Practice purchase request** | Use the design you published. |
| **Show processes** | **Matching condition and created by current user** | Keep the buyer's own requests visible after completion. Leave additional filters empty. |
| **Show 'Add process' button?** | **Yes** | Let the buyer start a request from the list. |
| **'Add process' button text** | `New purchase request` | Describe what the button starts. |
| **Add … by default?** | **Yes** for your practice process | Open the correct design. |

Leave the delete button and data export off. These settings control the interface. Keep the underlying record permissions in place.

1. Under **List view fields**, use **Common fields** to include **ID**, **Status** and **Modified**. Keep any already present.
2. Under **Design fields**, expand **Purchase request** and add **Item or service**, **Estimated cost (EUR)** and **Supplier**.
3. Expand **List fields** to check the selected columns. Put **ID** and **Item or service** first. Confirm the widget with **OK**.
4. Select **Save** in the **page toolbar**. Look for **Page saved successfully**. Return to **View mode** and refresh the results. An empty list is normal before your first record.

![The New purchase request button and refresh control in a List widget header.](/images/quick-start-launch.jpg)

## Submit once and open the same ID

This exercise deliberately creates a test record. Use fictional answers.

1. Select **New purchase request**. Enter `Conference microphones` and `1000`. Leave **Supplier** blank and select **Submit**. Expect the message from step 3. If the form closes, check the register before starting another request.
2. On that same open form, choose **Birch Audio** and select **Submit**. Wait for the form to close. Return to **Practice purchases** and refresh the list before trying another submission.
3. Find the row by item and supplier. Note its **ID**. With the single form and automatic status, expect **completed**.
4. Reload the page. Select that **ID**, then check the item, cost and supplier. The completed form should be read-only. Your ID will depend on the process settings.

**You have built a working process.** Someone can start a purchase, fix a missing detail and find the completed request. Selecting **New purchase request** again starts another record. Selecting an **ID** opens the one you already have.

### If the request is missing

| Symptom | First check |
| --- | --- |
| The process is missing from the picker | Confirm publication and process access for the editor. |
| The button is missing | Check View mode, the List header, **Show 'Add process' button?** and the saved page. |
| The request disappeared after submission | Check **created by** versus **assigned to**. Completed requests may leave an assignment queue. Clear filters, refresh, then check process access. |
| A column is empty | Open the ID. If the value is there, compare the selected design field with the field on the form. Otherwise check the saved answers and design version. |

<a id="quick-start"></a>

## Your next build

**Change the purchasing policy.** Suppose the threshold rises to €1,500. Before opening the [conditions editor](/platform/rules/general/conditions/), write down what should happen at €1,499.99 and €1,500. Which two parts of the supplier rule need editing?

<details><summary>Check your answer</summary>
<p>Change the comparison value to 1500 and update the amount in the error message. With Supplier blank, the lower amount passes and exactly €1,500 stops. At €1,500 with Birch Audio selected, the check passes. Test these cases on a practice copy.</p>
</details>

**Add a reviewer.** In a new draft, use [Add form](/platform/designer/forms/#new-form-creation) to create **Review** after **Purchase request**. Keep your test account as the owner of both stages, leave **Activate with** blank and use **Only this form**. Add a required **Decision** List with `Approved` and `Rejected`. Add an initially optional **Reviewer comments** text box.

Try [Make required](/platform/rules/workflow/make-required/) on **Decision**. Target **Reviewer comments**. Choose **Required** when **Decision** equals **Rejected**, then use **Add otherwise action** to set **Not Required** on the same field. Test a change from Rejected to Approved. Publish only to your test audience for new records. On a fresh request, check that the first submission moves the **same ID** to Review and the second completes it.

[A designer's guide to forms](/platform/designer/forms/) · [Choose who owns a stage](/platform/designer/forms/owners/) · [Return to Quick start](/quick-start/)

<a id="4-customizing-layout-with-bootstrap-grid-system"></a>
<a id="example-layouts"></a>

## Adapt the dashboard to the audience

Keep the register at 12 columns while it is the main task. Later, try two six-column widgets above it. Check the page at tablet and phone widths before sharing.

- <span id="tile-widget"></span>Use a [Tile](/platform/pages/tile/) for a count and a <span id="chart-widget"></span>[Chart](/platform/pages/chart/) for a trend. Check both against the same set of records.
- <span id="filter-widget"></span>Use a [Filter](/platform/pages/filter/) when a person needs to narrow the results. <span id="link-widget"></span>Use a [Link](/platform/pages/link/) for a separate launcher if several processes share the page.
- <span id="rich-text-widget"></span>Add [Rich Text](/platform/pages/richtext/) for short instructions or a <span id="walk-through-widget"></span>[Walk-through](/platform/pages/walkthrough/) to guide a first visit.

<a id="5-best-practices-for-designing-pages"></a>

**Before sharing a team page**

- <span id="user-centric-design"></span><span id="effective-use-of-widgets"></span>Watch a test user start a request and find an old one without help. Check [page and widget visibility](/platform/pages/#who-can-use-the-page) separately from process access.
- <span id="performance-optimization"></span>Use pagination and a small set of useful columns. Test with enough records to reach a second page.
- <span id="consistent-styling"></span><span id="accessibility-considerations"></span>Use consistent labels, readable contrast and descriptive button text. Check that the launcher and record links are reachable with the keyboard.
- <span id="regular-maintenance-and-updates"></span>After changing a design, reopen a new and an older record. Check both against the [List configuration](/platform/pages/list/).
