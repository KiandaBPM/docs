---
title: "Table rules"
typora-root-url: ..\..\..\..\..\static
weight: 6
---

**Table rules** work with rows and columns in a Table control. Choose a rule by what should change. You can add or remove a row, apply an operation to matching rows, summarise a column into one value or change the way the table is displayed.

Distinguish a condition that decides whether the rule runs from a row filter that decides which entries it affects. Before a bulk change, check the filter with rows that should match and rows that should stay untouched.

**Example — choose what happens to small orders**

A purchase request has two lines with fewer than three units. Should the buyer remove those lines or send a copy to a second team for review? Both rules can use the same test, **Qty Less than 3**. The choice of rule determines what happens to the original rows.

![Add creates one row. Remove uses the position of the trigger. Clear removes matching rows. Copy writes selected fields to a destination.](/images/rows-choose-rule.svg)

## Getting started with Table rules

Open a test process in **Administration > Designer** with **Administrator** or **Design business process** access. Add a [Table](/platform/controls/input/table/) before setting up the rule. Select the field, form or process that should run it, then choose **Add a rule > Tables** in the left pane.

![The Tables menu lists twelve rules, from Loop table to Hide / Show column.](/images/rows-designer-menu.jpg)

*For the examples below, select a [Button](/platform/controls/actions/button/) first. Check the name in the rule dialog before you enter the settings.*

A button runs its rules when clicked. A form rule runs on submission and a process rule runs on load. Check the [order of rules](/platform/rules/general/multiple-rules/) before combining actions. For example, copying lines for review must happen before clearing those lines from the source.

### Choose a rule

| What do you want to do? | Choose | What to check |
| --- | --- | --- |
| Create one line with starting values | [Add table row](/platform/rules/tables/add-table-row/) | Map each value to a column in the new row. |
| Remove one line | [Remove table row](/platform/rules/tables/remove-table-row/) | Inside a row, the rule removes that row. Outside a row, it removes the first row. |
| Remove all lines or a matching set | [Clear table rows](/platform/rules/tables/clear-table-rows/) | Without row criteria, every row is cleared when the rule runs. |
| Send selected values to another table | [Copy table rows](/platform/rules/tables/copy-table-rows/) | Choose the source rows and map the columns to copy. |
| Change values on existing lines | [Update table values](/platform/rules/tables/update-table-values/) | Specify which rows and columns should change. |
| Run a sequence of actions for each line | [Loop table](/platform/rules/tables/loop-table/) | Check which actions repeat for each row. |
| Find a value on a matching line | [Lookup value from table](/platform/rules/tables/lookup-value-from-table/) | Choose the search criteria and the value to return. |
| Calculate a total, average or count | [Aggregate table](/platform/rules/tables/aggregate-table/) | Count rows to count lines. Sum **Qty** to count units. |
| Change the order of lines | [Sort table](/platform/rules/tables/sort-table/) | Choose the column and the sort direction. |
| Change which columns people see | [Hide / Show column](/platform/rules/tables/hide-show-column/) | Choose the table, columns and visibility. |
| Load rows from a file | [Import CSV](/platform/rules/tables/import-csv/) | Match file columns to table fields. Check the format before importing an Excel workbook. |
| Save the table contents as a CSV file | [Export CSV](/platform/rules/tables/export-csv/) | Check the exported headings and values. |

### Try the same purchase in each guide

Use an isolated test process with notifications and external actions disabled. Submitting from Designer preview can create a real record. You can compare the rows in these exercises without submitting the form.

In **Purchase lines**, use a text field for **Description** and number fields for **Qty** and **Unit price**. Enter the rows in this order. If the table starts with a blank row, fill it first.

| Description | Qty | Unit price (€) |
| --- | ---: | ---: |
| Lamps | 3 | 19.95 |
| Cables | 2 | 7.25 |
| Stands | 1 | 30.00 |

Start each test with a fresh copy of the three rows. For **Add table row**, start with just **Lamps**. For **Copy table rows**, also create an empty table called **Review lines**.

- Use **[Edit conditions](/platform/rules/general/conditions/)** to decide whether the rule runs at all.
- Use **Criteria to delete rows** or **Copy row conditions** to test each row. With **Qty Less than 3**, Cables and Stands match. Lamps is exactly at the boundary and stays out of the selection.
- Use **mapping** to decide what goes into each column. Check the headings carefully. Add puts the destination on the left. Copy puts it on the right.

### Sort a table by price

In this separate example, the buyer wants the largest amount first. Attach **Sort table** to a button, choose **Total Price** and select descending order. Check that the quantity travels with its price.

![Before sorting, the first price is 25.00 and the fourth is 120.00 with a quantity of 2.](/images/table-rules-table-example.jpg)

*Before sorting, the highest price is on the fourth row.*

![After sorting, prices run from 120.00 down to 25.00. The quantity beside 120.00 is still 2.](/images/table-rules-result-table.jpg)

*After sorting, 120.00 and 2 appear together at the top. All five rows remain.*

### What's next  ![Idea icon](/images/18.png)

Start with [Add table row](/platform/rules/tables/add-table-row/), compare the two [Remove table row](/platform/rules/tables/remove-table-row/) buttons, then try the same quantity test in [Copy](/platform/rules/tables/copy-table-rows/) and [Clear](/platform/rules/tables/clear-table-rows/).
