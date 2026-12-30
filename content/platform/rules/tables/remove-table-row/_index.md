---
title: "Remove table row"
typora-root-url: ..\..\..\..\..\static
weight: 3
---

## Introduction

**Remove table row** removes one row from the selected table. **Where the rule starts determines which row goes.** If the button is inside a row, clicking it removes that row. If the rule starts outside a row, it removes the **first row**. An empty table stays empty.

![From Lamps, Cables and Stands, a button inside Cables leaves Lamps and Stands. A button outside the rows leaves Cables and Stands.](/images/rows-remove-position.svg)

*Illustrated example. Both buttons target Purchase lines. Each test starts with the same three rows.*

## When to use

- To let a buyer remove a particular line, put a **Remove this line** button **inside the table**. For simple manual removal, the table's built-in row bin may already do what you need.
- To take the first item off a list, put a **Remove first line** button **outside the table**. Make its effect clear in the label.
- To delete lines by value, such as every row with **Qty Less than 3**, use [Clear table rows](/platform/rules/tables/clear-table-rows/) with row criteria.

## Before you get started

Open an isolated test process in **Administration > Designer** with **Administrator** or **Design business process** access. Disable notifications and external actions. Use the [Purchase lines example](/platform/rules/tables/#try-the-same-purchase-in-each-guide) with three different descriptions. With just one row, both button positions give the same result.

## How to get started

1. Select the **Purchase lines** [table](/platform/controls/input/table/). Choose **Controls > Actions > [Button](/platform/controls/actions/button/)**. Set **Title** to `Remove this line` and click **OK**. Check that the button is a column in the table.
2. Select the button itself. Choose **Add a rule > Tables > Remove table row**. Check that the dialog names the button.
3. Set **Title** to `Remove this purchase line`. Under **Select a table**, choose **Purchase request > Purchase lines**.

![Select a table points to the Purchase lines table on the Purchase request form.](/images/rows-remove-target.jpg)

*This setting chooses the table. The position of the button determines the row.*

4. To restrict when the button can remove a line, use **[Edit conditions](/platform/rules/general/conditions/)**. For example, if the form has a **Status** field, allow the rule to run only when **Status Equals Draft**. Leave conditions empty for the first test.
5. Click **OK** and save the test design. To compare the second behaviour, select the form outside the table and add a separate button called **Remove first line**. Repeat steps 2 to 4 on that button, name its rule `Remove first purchase line` and select the same table. Confirm with **OK** and save.

### Test both positions

Use disposable rows and reset the table before each test. You can inspect the result without submitting the form.

| Starting rows, in order | Action | Rows left, in order |
| --- | --- | --- |
| Lamps, Cables, Stands | Click **Remove this line** beside Cables | Lamps, Stands |
| Lamps, Cables, Stands | Click **Remove first line** outside the table | Cables, Stands |
| Lamps, Cables, Stands | Click either button with a rule condition that is false | Lamps, Cables, Stands |
| Empty table | Click **Remove first line** | Empty table |

If you also set up the [request total](/platform/rules/tables/aggregate-table/), start at **€104.35**. After removing Cables, check for **€89.85**. Reset the three rows and remove the first line instead. The expected total is **€44.50**. If the rows change but the amount stays the same, check **Auto update result?** on the table’s **Sum** rule.

If the first line disappears when you intended to remove Cables, check that the rule belongs to the button **in the Cables row**. A button just below the table is outside every row. **Edit conditions** can stop the rule from running, but it does not select a different row.

### Editing, deleting or duplicating rules

Select the button and open **Rules**. Click the rule name to edit it or use its switch to disable it. The copy icon opens **Duplicate Rule**. Check the new button's location and table before enabling a copy. Two active removal rules can remove more than one line. The bin beside the rule deletes the rule from the design.

### What’s next ![Idea icon](/images/18.png)

Compare [Clear table rows](/platform/rules/tables/clear-table-rows/) for filtered deletion, [Add table row](/platform/rules/tables/add-table-row/) for new lines or [all Table rules](/platform/rules/tables/).
