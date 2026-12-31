---
title: "Lookup value from table"
typora-root-url: ..\..\..\..\..\static
weight: 8
---

## Introduction

**Lookup value from table** searches a table on the form and returns values from the first row that matches the lookup conditions. Choose a key that identifies the intended row. If no row matches, the previous result can remain in the destination field. Clear it first when a blank should indicate no match.

**Example — check a unit price**

A buyer looks up **Cables** and sees a unit price of **€7.25**. The next search is for **Chairs**, which the order does not contain. Resetting the price before each lookup prevents the buyer seeing the Cables price for Chairs.

![Clear the result first. A search for Cables then writes 7.25. A search for Chairs finds no match and leaves the cleared result blank.](/images/lines-lookup-order.svg)

*Illustrated rule order. The first rule clears the price. The second writes a value only when it finds a matching row.*

## When to use

Use this rule to read one or more columns from the **first matching row** in a table on the form. Here, **Description** identifies the row and **Unit price** supplies the result. If you need all matching lines, use [Copy table rows](/platform/rules/tables/copy-table-rows/). For the sum of several lines, use [Aggregate table](/platform/rules/tables/aggregate-table/).

## Before you get started

Open an isolated test process in **Administration > Designer** with **Administrator** or **Design business process** access. Disable notifications and external actions. Use the [three purchase lines](/platform/rules/tables/#try-the-same-purchase-in-each-guide) with a text **Description** and a numeric **Unit price**.

Add these controls to the form **outside** the table. Use a separate result field so the lookup cannot overwrite the purchase total.

| Control | Title | Purpose |
| --- | --- | --- |
| [Text box](/platform/controls/input/textbox/) | Item to find | Holds the description to search for. |
| [Number](/platform/controls/input/number/) | Found unit price | Set **Decimal places** to `2`. Clear **Enabled** and leave the starting value blank. |
| [Button](/platform/controls/actions/button/) | Find price | Runs both rules in order. |

## How to get started

### Clear the previous result

1. Select **Find price** and choose **Add a rule > Data > [Set form field](/platform/rules/data/set-form-field/)**. Set **Title** to `Clear found price`.
2. Under **Field value mapping**, select **Found unit price** under **Form field to set**. Leave **Value or expression** empty. Keep the mapping pair.
3. Leave **Edit conditions** empty so this rule runs on every click, including when the search box is blank. Click **OK**.

A zero price can be a real value. Keeping the reset blank lets you distinguish a match at zero from a search that returned nothing.

### Find the row and map its value

1. Select **Find price** again. Choose **Add a rule > Tables > Lookup value from table**. Set **Title** to `Read purchase price`.
2. Under **Table to lookup value from**, choose **Purchase request > Purchase lines**. Open **Table lookup conditions** and select **Add a conditions group**.
3. Choose **row1 > Description**, then **Equals**. For a first check, type `Cables` in the last box. Click **OK**.

![The condition compares the row’s Description with the fixed text Cables using Equals.](/images/lines-lookup-test.jpg)

*This fixed test always looks for Cables. You will replace it with a form field below.*

4. Under **Lookup mapping**, click **Add mapping**. Set **Column to extract** to **Unit price**. In **Field to store extracted value**, choose **Found unit price** outside the table.

![Purchase lines is filtered by Description Equals Cables. Unit price is selected on the left and the result field on the right is still empty.](/images/lines-lookup-mapping.jpg)

*The selection is halfway complete. Choose **Found unit price** in the empty box on the right. To return another column from the same row, add another pair and include its result field in the reset rule.*

5. Confirm the rule with **OK** and save the test design. With the three lines entered, click **Find price**. Check for **7.25**, the price of one cable. The line total for two is **14.50**.

### Let the buyer change the search

1. Reopen **Read purchase price**. Under **Table lookup conditions**, remove the fixed text `Cables`. Use the picker to select **Item to find** on the form. Keep **Description** and **Equals**.
2. In **[Edit conditions](/platform/rules/general/conditions/)** on the lookup rule, set **Item to find Not blank**. This skips the search when the box is empty. The reset must still run.
3. Click **OK**. In **Rules** on **Find price**, check the [rule order](/platform/rules/general/multiple-rules/#changing-the-rule-order-of-multiple-rules). Put **Clear found price** first and **Read purchase price** second. Save the design.

### Test successive searches

Run these checks in order on the same form. Click **Find price** each time. You can inspect the results without submitting.

| Item to find | Expected result | What the test proves |
| --- | --- | --- |
| Cables | 7.25 | The rule reads the unit price from the matching row. |
| Chairs | Blank | A missing item cannot leave the Cables price on screen. |
| Lamps | 19.95 | A later match replaces the blank result. |
| Empty search box | Blank | The reset runs even when the lookup is skipped. |

For a duplicate test, add another Cables row at **8.50** below the original. The first matching row supplies **7.25**. Where descriptions can repeat, use a unique item code or add enough conditions to identify one row. A [sort](/platform/rules/tables/sort-table/) can change which match comes first.

If the same price appears every time, check for fixed text in the filter. If even a known item returns blank, check the rule order, the selected result field and the contents of the source row. When the search text changes, the button runs only on the next click. To refresh on an edit instead, put both rules on **Item to find** in the same order.

### Editing, deleting or duplicating rules

Select **Find price** and open **Rules**. Click a name to edit it, use its switch to disable it or use the copy icon to duplicate it. The bin beside a mapping removes one pair. The bin beside a rule removes that rule. When changing the output, update the reset as well.

### What’s next ![Idea icon](/images/18.png)

Use [Update table values](/platform/rules/tables/update-table-values/) to change matching rows or compare [Table rules](/platform/rules/tables/).
