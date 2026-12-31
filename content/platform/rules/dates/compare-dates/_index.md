---
title: "Compare dates"
weight: 3
typora-root-url: ..\..\..\..\..\static
---

## Introduction

**Compare dates** tests one date or time against another and lets you store a result for each outcome. Define what should happen when the two values are equal. Include times if two events on the same day can lead to different decisions.

**Example — decide whether a delivery is late**

A buyer considers delivery late only **after** the deadline. For a 14:00 deadline, a promise of 14:00 should write **On time** and 14:01 should write **Late**.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/delivery-deadline.gif">
  <img src="/images/delivery-deadline-still.png" alt="Is after date returns false for 13:59 and 14:00 against a 14:00 deadline. It returns true for 14:01." style="max-width:100%;height:auto">
</picture>

*Illustrated test. The question is whether the supplier’s time is later than the buyer’s deadline.* [Replay the GIF](/images/delivery-deadline.gif) · [View the still](/images/delivery-deadline-still.png)

## When to use

Use **Compare dates** for a status that the buyer can see or a later rule can use in a [condition](/platform/rules/general/conditions/). Use [Calculate time](/platform/rules/dates/calculate-time/) to show how many hours separate the dates.

> **A status alone cannot stop submission.** To block a late delivery, enable **Perform validation** on the submission button and use [Validate input](/platform/rules/form-actions/validate-input/#how-validation-affects-rule-execution) to check the dates directly. Validation runs before ordinary rules. A comparison on that same button would update the status too late for the check.

## Before you get started

In **Administration > Designer**, [prepare Check delivery, Needed by and Promised for](/platform/rules/dates/#set-up-the-delivery-example). Use **Date and time** on both dates. Add a [Text box](/platform/controls/input/textbox/) named **Delivery status**. Leave it empty so the first result is easy to spot.

## How to get started

### Flag a late delivery

1. Select **Check delivery** and choose **Add a rule > Dates > Compare dates**. Set **Title** to `Check the delivery promise`.
2. Under **Date to compare**, select **Promised for**. Under **Compare function**, select **Is after date**. Set **Compare to date** to **Needed by**.
3. Read the test aloud. **Is Promised for after Needed by?** If the question is backwards, swap the fields.
4. Under **Result**, select **Delivery status** as the **Destination field**. Replace the initial **Yes** and **No** with `Late` for **Value when true** and `On time` for **Value when false**.

![Value when true contains Late and Value when false contains On time.](/images/delivery-compare-labels.jpg)

*The comparison is true or false. The text box receives the label you entered for that outcome.*

5. Leave **Edit conditions** empty for this test. Click **OK** and save the test design.

### Test the deadline

On the test form, enter **15 January 2027 at 14:00** for **Needed by**. Set **Promised for** to the same date. Try each time below on the same form, clicking **Check delivery** after each change.

| Promised for | Is after date | Delivery status |
| --- | --- | --- |
| 15:45 | True | Late |
| 14:00 | False | On time |
| 13:59 | False | On time |
| 14:01 | True | Late |

A later rule checking **Delivery status** should test for the text `Late`. Put that rule [after the comparison](/platform/rules/general/multiple-rules/#what-runs-first). If the result stays the same, check that both dates include the time and that the comparison ran again.

### Check a delivery window

Choose **Is before date** if you only need to detect a promise earlier than a single cutoff. To check a window, use a separate test or change the same rule. Add a third Date field called **Window opens**. Choose **Date and time**.

Select **Is between dates**. This reveals **Compare from date** alongside **Compare to date**.

![Is between dates is selected. Compare from date appears to the left of Compare to date, which holds Needed by.](/images/delivery-compare-range.jpg)

*Keep Needed by as the end. Fill the two empty pickers with the promised delivery and the opening time.*

| Setting | Field | Test value on 15 January 2027 |
| --- | --- | --- |
| **Date to compare** | Promised for | 11:00 |
| **Compare from date** | Window opens | 09:00 |
| **Compare to date** | Needed by | 14:00 |

Change the true and false labels to `Inside window` and `Outside window`. An early delivery can be outside the window even though it meets the deadline. Select **OK**, save the test design and run the check again.

**Is between dates** includes both the start and the end. On 15 January, change **Promised for** and click **Check delivery** after each change.

| Promised for | Delivery status |
| --- | --- |
| 08:59 | Outside window |
| 09:00, 11:00 or 14:00 | Inside window |
| 14:01 | Outside window |

### Check the time on the end date

A date entered without a time starts at **midnight (00:00)**. If all three fields use **Date only**, a range from 1 to 10 January includes both 1 and 10 January.

If **Promised for** includes a time and **Needed by** is 10 January at 00:00, a delivery at **00:00** on 10 January falls inside the window. A delivery at **00:01** that morning falls outside. To accept deliveries until 17:00, choose **Date and time** for **Needed by** and set it to **10 January at 17:00**.

### Editing, deleting or duplicating rules

Select **Check delivery** and open **Rules**. Select the rule name to edit it, use the switch to disable it, the copy icon to duplicate it or the bin to delete it. On a copy, check the comparison and both result labels.

### User tip ![Target icon](/images/05.png)

Use **Edit conditions** to check that the inputs are populated before assigning a status. If users can clear a date, decide how to clear any earlier status so an incomplete request cannot appear to be on time.

### What's next  ![Idea icon](/images/18.png)

[Format the deadline for the supplier](/platform/rules/dates/format-date/) or [choose another Date rule](/platform/rules/dates/).
