---
title: "Conditions"
typora-root-url: ..\..\..\static
weight: 10
---

A dashboard **condition** decides which records a widget includes. In a List it determines which rows appear. In a Tile it determines which records contribute to the figure. In a chart it changes the data behind the visual. The records themselves stay unchanged.

Use a [rule condition](/platform/rules/general/conditions/) when you want to decide whether an action runs in a process.

## Choose where the condition belongs

| What you want to control | Where to configure it |
| --- | --- |
| The records a widget should always include | Put a fixed condition on the [List](/platform/pages/list/), [Tile](/platform/pages/tile/), [Chart](/platform/pages/chart/) or [Chart v2](/platform/pages/chartv2/). |
| The records that match a reader's selection | Put the condition on a [Filter connection](/platform/pages/filter/#connect-a-filter-to-a-widget). Use the value supplied by the Filter. |
| The choices offered by a Filter | Set a condition on the Filter's source. This decides which options appear in the selector. |
| The work assigned to the reader | First check the [List's Show processes setting](/platform/pages/list/#choosing-data-from-a-process). Add a condition for any further restriction. |

A condition applies within the records available to the widget. Removing a filter leaves the underlying permissions and fixed conditions in force. Use [process security](/security/process-level-security/) to manage access to the records themselves.

## How to get started

You need permission to edit the dashboard and a configured source. Identify a record that should match and one that should stay out. Check the stored values and field types before you build the comparison.

1. Select **Edit current page** and use **Update configuration** (pencil) on the widget.
2. For a process List, Tile or Chart, select the conditions funnel beside the source. In Chart v2, use the conditions control for the data you are configuring. For a Filter, open the target connection and select **Add filter conditions**.
3. Choose **Add a conditions group**. In the first box, expand **Common fields** for values such as **Status** or **Modified date**. For a **Design field**, expand the form and any containing panel. Select the field that holds the value you need. Use the cross beside a field to replace it.
4. Choose an operator. If it needs a value, type a fixed value or select an available field or filter input. Check that the values you are comparing represent the same kind of information.
5. Use **Add condition** for another test in this group. Use **Add a conditions group** for a separate set of tests. Check how the rows and groups are joined before confirming.

### Choose the comparison

| Question | Operator or approach |
| --- | --- |
| Does the field store this particular value? | **Equals** or **Not equals**. Use the stored code if the user sees a label but the field holds a code. |
| Is the text part of a longer value? | **Contains** searches within text. **Starts with** tests its beginning. Use **Matches pattern** or **Does not match pattern** only with a pattern you have tested. |
| Has a value been supplied? | **Is blank** or **Not blank** needs no comparison value. Check a blank separately from zero. |
| Does a number reach a threshold? | **Greater or equal** includes the threshold. **Greater than** excludes it. The same distinction applies to the two less-than comparisons. |
| Is a date in a particular period? | Select a date field first. Relative options such as **Is Today**, **Is Before Today** or **Is This Month** move with the calendar. Use **Is Between Dates** for two fixed dates. For reader-selected limits, connect a [date range](/platform/pages/filter/#how-to-create-a-date-range-filter). |

For a [User picker](/platform/controls/input/user-picker/), the user or group membership comparison can match a person directly or through a selected group. Check both cases with representative accounts. A text comparison on a displayed name cannot establish group membership.

### Fixed values and filter values

A fixed value stays the same when the reader changes a control elsewhere on the page. A filter value comes from the associated Filter widget. These two conditions compare the same field in different ways.

![The fixed condition compares Payment terms with the literal text 14 days.](/images/page-guide-condition.jpg)

*Use a fixed value for a tile that should always count 14-day suppliers.*

![The connected condition compares Payment terms with the Filter value token.](/images/page-guide-filter-condition.jpg)

*Choose the Filter value token for a list that should follow the selected payment term. Typing its name as text creates a literal comparison.*

### Combine conditions and groups

**And** requires every joined test to match. **Or** allows any one of the joined tests to match. A group keeps related tests together. The connector on a subsequent group joins it to the preceding group.

Write the requirement as short alternatives. Keep tests that must both hold in one group joined with **And**. If either group is sufficient, join the groups with **Or**. This makes the intent explicit and avoids relying on the order of mixed operators in a single line.

Use the bin beside a comparison to remove just that condition. **Remove group** removes all tests in that group. Review the remaining expression before saving.

### Saving changes

Select **OK** in the conditions dialog. Check the summary, confirm the widget or connection and select **Save** on the page toolbar. **Close** cancels the current dialog. Reopen the saved page in View mode and compare the results with the unfiltered records.

## Worked example — two ways a request can need attention

Suppose a team needs a list of equipment requests that are either waiting for a laptop review or waiting for a projector to be issued. The process stores **Equipment type** and **Stage** as separate fields. Use these sample values or substitute equivalent fields and values from your process.

1. Start with a process List using **Matching condition**. Show **ID**, **Equipment type** and **Stage**. Clear other selections so you can see which records are available.
2. In the first group, set **Equipment type** > **Equals** > `Laptop`. Add **Stage** > **Equals** > `Review` with **And**.
3. Choose **Or** between groups and add a second group. Set **Equipment type** > **Equals** > `Projector` **And** **Stage** > **Equals** > `Issue`.
4. Read the expression as `(Laptop AND Review) OR (Projector AND Issue)`. Confirm and save. Check the records below.

| ID | Equipment type | Stage | Expected result |
| --- | --- | --- | --- |
| A | Laptop | Review | Included by the first group |
| B | Laptop | Issue | Excluded. It matches only part of each group. |
| C | Projector | Review | Excluded. It also mixes the two groups. |
| D | Projector | Issue | Included by the second group |
| E | Laptop | Complete | Excluded. The stage is outside both groups. |

**Expected result.** Only A and D appear. B and C are especially useful checks. A condition that accepts either equipment type and either stage independently would also include those two records.

## Check unexpected results

- **Too many rows.** Look for **Or** inside a group where both comparisons must match. Check that each alternative contains every required test.
- **No rows.** Check for **And** between mutually exclusive alternatives. Compare the stored field values with your entries and check the widget's current-user scope.
- **A tile and a list differ.** Check the source, scope, conditions and incoming connections for each widget. A filter connected to the list alone leaves the tile unchanged.

<a id="whats-next--idea-icon"></a>

### What's next

Use a [Filter widget](/platform/pages/filter/) when a reader should choose a value, or return to [dashboard widgets](/platform/pages/#dashboard-widgets) to decide where to present the results.
