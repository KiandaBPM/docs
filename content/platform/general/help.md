---
title: "Help"
weight: 2
typora-root-url: ..\..\..\..\static
description: "Choose a guide, trace an unexpected result and send a product suggestion through Support."
---

Start with what you were trying to do and where you were working. A field on a form and a widget on a dashboard can share a name. To suggest a change to Kianda, [send a request through Support](/platform/general/support/#suggest-a-product-change).

## How to get started

Use **Search this site** in the documentation. Search for the label you can see, such as `Validate input`, or combine a control name with its location, such as `List widget`. Check the guide's purpose and expected result before changing a setting.

| What are you trying to do? | Start here |
| --- | --- |
| Build a first application | [Try the purchase exercise](/quick-start/#try-it-here) without an account or [build it in Designer](/quick-start/form-controls-layout/). |
| Find a dashboard or a missing menu | Check [Your workspace](/platform/general/) and the [Administration menu](/platform/administration/). |
| Offer choices based on an earlier answer | See [cascading dropdown lists](/how-to/create-cascading-dropdown-lists/) for a SharePoint example. |
| Find out why a rule ran in preview | Step through it in the [Rule debugger](/troubleshooting/rule-debugger/). Use an isolated test design. Preview can run real actions. |
| Find out what happened on a saved record | Use [Rule diagnostics](/troubleshooting/rule-diagnostics/) for execution and [Process history](/troubleshooting/version-history-and-auditing/) for saved values. |

**If your workspace offers More > Help**, you can also browse its FAQs. Choose **Select a topic**, such as **Rules** or **Data Sources**, then enter keywords in **Filter help**. Open a matching question for instructions and any accompanying video. Clear the keyword or broaden the topic if you get no matches. **Get Started**, where available, opens the introductory video. You can use these documentation links even when that menu is absent.

## Worked example — two different lists

A buyer can select **Birch Audio** on the purchase form. After submitting, they want to see the supplier beside each request on the dashboard. Where should the designer look?

1. Search for `List widget` and open the [List widget guide](/platform/pages/list/).
2. Find [List view fields](/platform/pages/list/#list-view-fields). Check whether the designer included **Supplier** from the **Purchase request** form.
3. On the dashboard, look for the **Supplier** column. Open a known ID and compare the saved value with the row. If the column exists but the answer was never saved, inspect the record's history.

<details><summary>What if Birch Audio is missing from the dropdown instead?</summary>
<p>Inspect the field on the form. In Quick start, check the <a href="/quick-start/connect-your-data/">fixed supplier choices</a>. A connected list can depend on a source, a filter and the user's access. Changing the dashboard columns cannot add a choice to the form.</p>
</details>

## Suggest a change to Kianda

Send product suggestions only through **Administration** > **Support** > **New Ticket**. Choose **Request** under **Ticket Type**. [See a sample suggestion](/platform/general/support/#suggest-a-product-change). If you cannot open Support, ask your workspace administrator to submit the suggestion there on your behalf.

For something that appears broken, [report the problem](/platform/general/support/#to-create-a-new-ticket) with the steps you took and what happened.

## Correct a documentation error

On the affected guide, select **Create a new documentation issue** where shown, or [open a documentation issue on GitHub](https://github.com/KiandaBPM/docs/issues/new). Include the public guide URL, the heading and a correction. For example, “In Create a new page, please show when to use OK and when to use Save.”

**GitHub issues are public.** Use them only for the documentation. Leave out personal details, workspace addresses, credentials, record links, business data and log entries.

<a id="whats-next--idea-iconimages18png"></a>

### What's next

[Prepare a support request](/platform/general/support/#to-create-a-new-ticket) · [Explore the platform](/platform/) · [Open Designer](/platform/designer/)
