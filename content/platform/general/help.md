---
title: "Help"
weight: 2
typora-root-url: ..\..\..\..\static
description: "Choose a guide, trace an unexpected result and send documentation feedback or a private support request to the right place."
---

Use this guide to find instructions, check an unexpected result or report a gap in the documentation. Start with what you were trying to do and where you were working. A field on a form and a widget on a dashboard can share a name.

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

## Feedback

Choose a destination based on what you want to share.

- **A documentation correction.** On the affected guide, use the speech bubble labelled **Create a new documentation issue**, where shown, or [open an issue on GitHub](https://github.com/KiandaBPM/docs/issues/new). Include the public guide URL, the heading, what was confusing and the wording you expected. For example, “In Create a new page, please show when to use OK and when to use Save.”
- **A feature idea or new FAQ.** If your workspace offers **More** > **Feedback**, select **Submit new**, give the suggestion a title and describe the task it would improve. Select **OK** to submit or **Close** to cancel. Otherwise ask your workspace administrator how your organisation collects requests.
- **An issue with your workspace.** Use your organisation's private support route or [Support tickets](/platform/general/support/#support-tickets). Include the steps and impact so the team can investigate.

**GitHub issues are public.** Keep names, login details, workspace addresses, links to records, screenshots of business data and log entries out of public feedback. Use a fictional example to explain the problem.

<a id="whats-next--idea-iconimages18png"></a>

### What's next

[Prepare a support request](/platform/general/support/#to-create-a-new-ticket) · [Explore the platform](/platform/) · [Open Designer](/platform/designer/)
