---
title: "Success/Error Mapping"
typora-root-url: ..\..\..\..\..\static
weight: 3
---

## Introduction

A **mapping** pairs a value with the field that should receive it. Input mappings send values to an operation. Success or results mappings bring returned values into the form. An error mapping can capture a reported failure for diagnosis.

Plan for a successful operation that returns no matching data as well as an operation that fails. An error mapping alone cannot tell you that a lookup found no rows.

**Example — distinguish no match from an error**

A buyer enters a new supplier code and the previous supplier's name stays on the form. What went wrong? **Find items** can finish without returning a row. In that case there is no new name to map, and the previous value can remain. Reset the result before each lookup and handle a reported error separately.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/mapping-supplier-example.gif">
  <img src="/images/mapping-supplier-example-still.png" alt="A returned name replaces the reset text. No row leaves the reset text in place. A reported error can display a separate message." style="max-width:100%;height:auto">
</picture>

*Illustration of three outcomes. Lookup unavailable is example text you can configure for an error.* [Replay the GIF](/images/mapping-supplier-example.gif) · [View the still](/images/mapping-supplier-example-still.png)

## When to use

Read the arrow on the mapping panel before selecting the fields. Check which side supplies the value and which side receives it.

![Input mapping sends a form value to the data source. Results and error mappings put returned values or a message into form fields.](/images/mapping-value-direction.svg)

| Panel | What to choose |
| --- | --- |
| **Input mapping** | Choose the form value or text on the left and the data source field to receive it on the right. |
| **Results mapping** or **On success mapping** | Choose the destination form field on the left and the returned value or text on the right. |
| **On error mapping** | Choose the destination form field on the left and an error message or your own text on the right. |

The panels depend on the rule and data source. For example, [Create item](/platform/rules/data/create-item/) can send input and map a response. [Find items](/platform/rules/data/find-items/) uses a filter to select rows and **Results mapping** to read them.

![Create item shows Input mapping with a right arrow, On success mapping with a left arrow and On error mapping with a warning symbol.](/images/mapping-create-panels.jpg)

*Use Create item as a reference for the panel labels. The exercise below only reads the supplier directory.*

## How to use

Open a test design in **Administration** > **Designer** with **Administrator** or **Design business process** access. Work online. Use an account that can read the **Supplier Directory** process and the test records below. Substitute your own field names and unique codes if needed. Leave `SUP-MISSING` out of the directory.

| Supplier code | Supplier name |
| --- | --- |
| `SUP-001` | Alder Office Demo |
| `SUP-002` | Birch AV Demo |

1. On the test form, add two [Text box](/platform/controls/input/textbox/) fields, **Test supplier code** and **Lookup result**. Keep the result visible and turn off **Enabled** on that field.
2. On **Test supplier code**, [add the reset rule](/platform/rules/general/#how-to-add-a-rule) if you have not already done so. Use **Set form field** to write `No supplier matched` to **Lookup result** on each change.
3. Select **Test supplier code** again. Choose **Add a rule** > **Data** > **Find items**. Name the rule **Test supplier code match**. Leave **Edit conditions** empty for this exercise.
4. Choose **Select data source** > **Kianda** > **Processes** > **Supplier Directory**.
5. In **Data source filter**, set **Supplier code** **Equals** **Test supplier code**. On the right, pick the form field so Kianda compares the entered code. Typing the field name as text would search for those words.
6. Set **Map results to table** to **No** and **Max rows** to **1**. Use unique codes so only one supplier can match.

### On Success Mapping

For this **Find items** rule, open **Results mapping**. Select **Add mapping** if you need a row.

1. In **Form field** on the left, choose **Lookup result**.
2. In **Data source field or text** on the right, select **Supplier name** from the directory.
3. Leave the rule open to add the error mapping below.

![Find items maps Supplier name to Lookup result in Results mapping and Error message to Lookup result in On error mapping.](/images/mapping-lookup-result.jpg)

*Both rows use the same destination in this test. Only a returned name or a mapped error should replace the reset text.*

Use **Add mapping** for each additional value. The bin beside a row removes that mapping. If you also return payment terms, reset that field before the lookup too. Otherwise the terms from the previous supplier may stay on screen.

For [Update item](/platform/rules/data/update-item/), [Delete item](/platform/rules/data/delete-item/) or a [SharePoint rule](/platform/rules/sharepoint/), check the outputs in the selected rule. For example, [Create a site](/platform/rules/sharepoint/create-a-site/) can return **Site properties** such as the site name, ID and URL. Select a form field that can hold the value you want to keep.

### On Error Mapping

1. Open **On error mapping**. Select **Add mapping** if you need a row.
2. In **Form field**, choose **Lookup result** for this test.
3. In **Error message or text**, select **Error message** to inspect a reported error in a private test. For a user-facing form, enter a message such as `Lookup unavailable` to avoid exposing technical details.
4. Select **OK**. In the **Rules** pane, check that **Reset before supplier lookup** comes before **Test supplier code match**. Save the design and select **Run**.

If you need to keep a name and a message separately, map errors to a second text field. Reset both destinations before every attempt so a previous error cannot appear beside a new match.

### Test a match, a missing code and a second match

Stay in the same preview. Change **Test supplier code** in this order, press **Tab** each time and wait for both rules to finish. There is no need to submit the form.

| Enter | Expected value in Lookup result |
| --- | --- |
| `SUP-001` | `Alder Office Demo` replaces the reset text. |
| `SUP-MISSING` | `No supplier matched` stays in place. The previous name has gone. |
| `SUP-002` | `Birch AV Demo` replaces the reset text. |

### If the result is unexpected

- **The previous name remains.** Check that the reset runs on the same field change and writes to the same destination as the lookup.
- **The reset text remains for a known code.** Check read access, the selected process and the filter. Use the [Rule debugger](/troubleshooting/rule-debugger/) to see whether the lookup ran and whether another rule overwrote the name.
- **A missing code produces no error message.** A search returning no rows does not by itself trigger error mapping. The fallback is text your first rule supplied. It cannot tell you why a name was unavailable.

## What's next  ![Idea icon](/images/18.png)

[Check the order of multiple rules](/platform/rules/general/multiple-rules/) or [inspect a saved record](/troubleshooting/rule-diagnostics/).
