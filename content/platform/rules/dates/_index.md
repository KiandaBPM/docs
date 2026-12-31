---
title: "Date rules"
weight: 7
typora-root-url: ..\..\..\..\..\static
---

**Date rules** work with dates and times already available to a process. Choose by the result you need. **Add time to date** produces a date, **Calculate time** measures an interval, **Compare dates** distinguishes outcomes and **Format date** produces text for display or export.

Keep a Date field for later calculations, even if a document needs a formatted copy.

**Example — choose a delivery calculation**

A supplier promises delivery at **15:45** on Friday 15 January 2027. The buyer needs the order by **14:00** that day. Choose a [rule](/platform/rules/) by what you want to put on the purchase request.

| What the buyer needs | Choose | Result in this example |
| --- | --- | --- |
| A follow-up date two working days after the deadline | [Add time to date](/platform/rules/dates/add-time-to-date/) | Tuesday 19 January, skipping the weekend |
| The difference between the two times | [Calculate time](/platform/rules/dates/calculate-time/) | 1.75 hours |
| A status for the purchase request | [Compare dates](/platform/rules/dates/compare-dates/) | Late |
| The deadline written month first | [Format date](/platform/rules/dates/format-date/) | `01/15/2027` |

## Getting started with Date rules

In **Administration > Designer**, select the button, field, form or process that should run the rule. Open **Add a rule > Dates**.

![The Dates menu lists Add time to date, Calculate time, Compare dates and Format date.](/images/delivery-dates.jpg)

*Each rule answers a different question. You can try any one of them on its own.*

### Set up the delivery example

Open an isolated test process with **Administrator** or **Design business process** access. On the **Purchase request** form, choose **Controls > Actions > [Button](/platform/controls/actions/button/)**. Name it **Check delivery**. Use a button with no submission, save or notification rules.

Add the inputs you need under **Controls > Input > Date**. Choose **Date and time** as the **Display format** and use the same time zone for both. See [Date control](/platform/controls/input/date/#set-up-a-timed-review) for the time settings.

| Field | Value to enter on the test form |
| --- | --- |
| **Needed by** | 15 January 2027 at 14:00 |
| **Promised for** | 15 January 2027 at 15:45 |

**Add time to date** and **Format date** only need **Needed by**. **Calculate time** and **Compare dates** use both inputs. Each guide shows which output field to add. If you try all four rules on one button, give each rule its own destination.

### Decide when to update the result

- **Button.** Click **Check delivery** after entering the dates. Click it again after changing either value.
- **Field.** To update as the buyer edits a date, attach the rule to the field that changes. For a comparison, consider both inputs and use [conditions](/platform/rules/general/conditions/) to wait until both have values.
- **Form or process.** Use a [form rule for a calculation on submission](/platform/rules/general/multiple-rules/#what-runs-first) or a process rule to refresh on load. Check that the input dates are available when the rule runs.

Before testing, check the [rules on each destination](/platform/rules/general/multiple-rules/#prevent-infinite-loops). A field change can trigger more rules. Kianda does not prevent an infinite loop if a later rule writes back to the original input. Break that cycle in Designer first.

To **block** a late submission, use [Validate input](/platform/rules/form-actions/validate-input/) with a condition on the dates. Validation runs before ordinary button rules, so it cannot use a status that the same click has yet to calculate.

### What's next  ![Idea icon](/images/18.png)

Start with [Compare dates](/platform/rules/dates/compare-dates/) to show the status or [Calculate time](/platform/rules/dates/calculate-time/) to show the difference. To plan the follow-up, [calculate the date](/platform/rules/dates/add-time-to-date/) and [format it for a message](/platform/rules/dates/format-date/).
