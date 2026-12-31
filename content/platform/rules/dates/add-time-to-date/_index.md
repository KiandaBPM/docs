---
title: "Add time to date"
weight: 1
typora-root-url: ..\..\..\..\..\static
---

## Introduction

**Add time to date** calculates a new date from a starting value and an interval. Choose the unit of time and check which days count. A calendar deadline may include weekends, while a working-day deadline may exclude weekends and specified closure dates.

**Example — allow two working days**

A buyer follows up two working days after an order is due. With **Needed by** set to Friday 15 January 2027, the follow-up falls on **Tuesday 19 January**. If the warehouse is closed on Monday, it moves to **Wednesday 20 January**.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/delivery-follow-up.gif">
  <img src="/images/delivery-follow-up-still.png" alt="Starting on Friday 15 January, the second day is Sunday if all days count, Tuesday if weekends are skipped and Wednesday if Monday is also excluded." style="max-width:100%;height:auto">
</picture>

*Illustrated example. Friday is the starting date. Each row counts the next two eligible days.* [Replay the GIF](/images/delivery-follow-up.gif) · [View the still](/images/delivery-follow-up-still.png)

## When to use

Use **Add time to date** when the result should be another date. To send a reminder at that time, configure [Schedule a rule](/platform/rules/workflow/schedule-a-rule/) separately. For a number of days between two dates, use [Calculate time](/platform/rules/dates/calculate-time/).

## Before you get started

In **Administration > Designer**, [prepare the test button and Needed by field](/platform/rules/dates/#set-up-the-delivery-example). On **Purchase request**, add a separate [Date](/platform/controls/input/date/) field called **Follow up on**. Choose **Date and time** for both fields. Leave **Default date** set to **No** on the result.

## How to get started

### Add two days to the deadline

1. Select **Check delivery** and choose **Add a rule > Dates > Add time to date**. Enter `Set the follow-up date` in **Title**.
2. Enter `2` in **Time to add or a field** and select **Days** in **Time unit**. For a variable interval, choose a [Number](/platform/controls/input/number/) field instead of entering a fixed value.
3. Under **To date**, choose **Date field**. Under **Select form field**, select **Purchase request > Needed by**.

![Time to add or a field contains 2. Days and Date field are selected with Needed by as the starting date.](/images/delivery-add-start.jpg)

*To date is the starting point for this rule. The result goes in the next field.*

4. Under **Destination date field**, select **Follow up on**. Keep **Needed by** unchanged so another click starts from the same deadline.
5. Under **Date calculation settings**, select **Exclude Weekends**. Leave **[Edit conditions](/platform/rules/general/conditions/)** empty for the example. Select **OK** and save the test design.
6. In a fresh test form, enter **15 January 2027 at 14:00** in **Needed by**. Click **Check delivery**. Check that **Follow up on** shows **19 January**. Click again and check that the date stays the same.

### Allow for a warehouse closure

Select **Check delivery** and click **Set the follow-up date** under **Rules**. Select **Exclude Weekends and Special dates**, then click **Add special date**. Enter `Warehouse closed` on the left and choose **18 January 2027** on the right.

![Exclude Weekends and Special dates is selected. Warehouse closed is entered beside 01/18/2027. The save and load icons appear on the right.](/images/delivery-add-calendar.jpg)

*The picker shown here displays the month first. The warehouse closes on Monday 18 January.*

Select **OK**, save the test design and repeat the same test. Compare the results below. Each row starts on Friday 15 January and adds two days.

| Date calculation settings | First day counted | Follow up on |
| --- | --- | --- |
| **Include Weekends** | Sat 16 Jan | Sun 17 Jan |
| **Exclude Weekends** | Mon 18 Jan | Tue 19 Jan |
| **Exclude Weekends and Special dates** with Monday closed | Tue 19 Jan | Wed 20 Jan |
| **Exclude Special Dates** with only Monday closed | Sat 16 Jan | Sun 17 Jan |

Add one row per closure. Use **Save special dates for reuse** to keep the list and **Load special dates** to bring it into another calculation. Check the year of each entry. The bin beside a date removes that row.

### Choose a different starting point or unit

- **Now()** starts at the time the rule runs. At 14:00, adding two hours gives 16:00 with no restrictions.
- **Today()** starts at midnight. The same two hours give 02:00.
- **Date field** starts from a value on the form, such as **Needed by**.

The units are **Minutes**, **Hours**, **Days**, **Weeks**, **Months** and **Years**. For **Minutes** or **Hours**, select **Use business hours?** to enter a working day start and end, such as 09:00 and 17:00. Check that the destination displays the time.

### Editing, deleting or duplicating rules

Select **Check delivery** and open **Rules**. Select the rule name to edit it, use the switch to disable it, the copy icon to duplicate it or the bin to delete it. On a copy, check the destination and the list of excluded dates.

### User tip ![Target icon](/images/05.png)

If the result is Tuesday when you expected Wednesday, check both the selected calendar option and the closure date. **Exclude Weekends** alone still counts Monday.

### What's next  ![Idea icon](/images/18.png)

[Measure the delivery delay](/platform/rules/dates/calculate-time/) or [choose another Date rule](/platform/rules/dates/).
