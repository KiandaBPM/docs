---
title: "Create a material and update it on the next save"
linkTitle: "5. Create and update"
weight: 5
typora-root-url: ..\..\static
description: "Map four values to dbo.Materials, capture the identity from Create item and use a filtered Update item on the next click. Check for duplicate or missing writes."
---

A user saves a new sleeve, spots a spelling mistake and saves again without closing the form. The database should now contain one sleeve with the corrected name. To edit again in the same form, the first click must return its generated key. [Try both clicks in the simulation](/build-with-sql/#try-it-here) before editing the design.

Start with the [two ID fields and the lookup](/build-with-sql/load-material/). Put the following rules on **General > Save material**. Keep **Perform validation** selected. Leave **Save form**, **Submit form** and automatic closing off this button.

## Choose the branch

| Requested ID | Material ID | What the button should do |
| --- | --- | --- |
| Empty | Empty | **Create item** after validation |
| Empty | Returned by a successful create | **Update item** for that new row |
| From the link | Returned by a successful lookup | **Update item** for that loaded row |
| From the link | Empty | Stop. The requested row could not be loaded. |

Add **Form actions > Validate input** with the last condition, **Requested ID Not blank** **And** **Material ID Is blank**. Use a message such as `Return to Materials and reopen the row before saving.` [Validation](/platform/rules/form-actions/validate-input/) can stop normal rules before they run. Keep the two write conditions as well.

## 1. Add Update item first

Select the button and choose **Add a rule > Data > Update item**. Name it **Update the loaded material**.

1. In **Edit conditions**, select **General > Material ID** and **Not blank**. This rule must skip a brand new material.
2. Select **Kianda PLM Pilot > your database > Tables > dbo.Materials**.
3. In **Data source filter**, choose **Add a conditions group**. Set SQL `MaterialID` **Equals** **General > Material ID**. Confirm and read the filter summary. **Never test an update without this row filter.**
4. In **Input mapping**, add the four pairs below. Leave `MaterialID` out of the input. It selects the row and SQL owns its value.

| Form field or text | Data source field |
| --- | --- |
| General > Material code | `MaterialCode` |
| General > Material name | `MaterialName` |
| General > Category | `CategoryID` |
| General > Unit of measure | `UnitOfMeasure` |

[![Update item with Material ID Not blank, a MaterialID equality filter and the four form-to-SQL input mappings.](/images/plm-update-mappings.jpg)](/images/plm-update-mappings.jpg)

*Check the two summaries above Input mapping. One permits the rule to run. The other selects the database row.*

Leave optional columns you do not edit, such as `Description`, out of the mapping. If you later add optional inputs, decide whether an empty input should clear a value or [skip that mapping](/platform/rules/data/update-item/).

## 2. Add Create item second

1. Choose **Add a rule > Data > Create item**. Name it **Create a new material**. Under **Edit conditions**, use **Material ID Is blank** **And** **Requested ID Is blank**.
2. Select the same **dbo.Materials** table and the same four **Input mapping** pairs. See [Create item](/platform/rules/data/create-item/) for a second example using SharePoint. Omit identity columns and let SQL set `CreatedDate`.
3. Under **On success mapping**, choose **General > Material ID** on the left. Select the returned data source field `MaterialID` on the right. Select the column from the picker so you get its value. Leave **Requested ID** alone.

[![Create item has two blank-ID conditions and maps the returned MaterialID to the form’s hidden Material ID on success.](/images/plm-create-output.jpg)](/images/plm-create-output.jpg)

**Check the returned key on your connection.** In a private test, temporarily show **Material ID** as read-only and unhide the key in the register. Compare them after one insert. If your setup cannot return the key, add a blank **Created** field, map the text `Yes` to it on create success and add **Created Is blank** to the create conditions. This prevents a second insert in the same form. Reopen the confirmed row from the register to edit it. Never infer a key from the highest ID.

**Why this order?** On the first click, Update sees an empty key and skips. Create supplies the key. If Update came later it could see that new key and run on the same click. The next click starts with the key already filled, so Update runs and Create skips. See [running multiple rules](/platform/rules/general/multiple-rules/).

## 3. Make the outcome visible

For a working editor, add a read-only **Save message** field. Reset it before each write attempt with **Set form field**. Add a text mapping under **On success mapping** on each rule, such as `Material created` or `Update sent. Refresh the register to check it.` Map a recovery message under **On error mapping**. Leave the entered values on screen.

A timeout can leave the result uncertain. Look up the unique code before retrying an insert. For updates, read the row back by ID before treating it as changed. A response alone may not tell you whether the row still existed. If a separate **Submit for review** button sends notifications, require a confirmed write and a current review task first. Keep email off during the pilot.

## 4. Prove it with a carton sleeve

1. Save and test the design. Note the register count. Choose **New material**. Try **Save material** with empty fields. Expect validation and no new row.
2. Enter `MAT-TEST-01`, **Pilot carton sleeve**, **Paper and board**, **each**. If the code exists, choose another unused practice code. Select **Save material** once. Keep the form open.
3. Refresh the register in a separate tab or, for the SQL Server pilot, run the last query in `03_Check_Pilot.sql` with your code. The count should increase by one. Empty revision columns are expected. Continue in the open form only if its **Material ID** matches the generated key.
4. In the still-open form, change the name to **Pilot carton sleeve - revised**. Save again. Refresh the register. Expect the **same ID**, a changed name and **no further increase** in the count.
5. Close the editor. Choose **Open** on the new row. Check the name, category and unit. If another insert was attempted, check the [success mapping](/platform/rules/general/mappings/) and the conditions before retrying.

[Next, use the returned key to display Safety and Actions](/build-with-sql/safety-actions/).
