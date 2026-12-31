---
title: "Calculate time"
weight: 2
typora-root-url: ..\..\..\..\..\static
---

## Introduction

**Calculate time** measures the interval between a start and an end and writes the result to a numeric field. Choose the unit and decide whether the calculation should include all elapsed time or only business hours. If partial hours matter, check the setting for counting full hours.

**Example — measure a delay in hours**

The buyer needs an order by 14:00. The supplier promises it for 15:45 on the same day. **Calculate time** can put the difference, **1.75 hours**, in a Number field. The 45 minutes are three quarters of an hour.

![From Needed by at 14:00 to Promised for at 15:45 is one full hour plus 45 minutes, or 1.75 hours.](/images/delivery-duration.svg)

*Illustrated calculation. The decimal part of an hour is a fraction of 60 minutes.*

## When to use

Use this rule to measure an interval. Choose [Compare dates](/platform/rules/dates/compare-dates/) for a status such as **Late**, or [Add time to date](/platform/rules/dates/add-time-to-date/) to set a future date.

## Before you get started

In **Administration > Designer**, [prepare Check delivery and the two Date fields](/platform/rules/dates/#set-up-the-delivery-example). Use **Date and time** on both. Add a [Number](/platform/controls/input/number/) field called **Hours from deadline** and set **Decimal places** to `2`.

## How to get started

### Choose the start and end

1. Select **Check delivery** and choose **Add a rule > Dates > Calculate time**. Enter `Measure the delivery difference` in **Title**.
2. Under **Calculate time between dates**, set **Time unit** to **Hours**. Choose **Purchase request > Needed by** for **From date**.
3. For **To date**, choose **Date field**. The **Select form field** box appears.

![Calculate time shows Hours and From date set to Needed by. Date field is selected and the second field picker is empty.](/images/delivery-calculate-from.jpg)

*Complete the empty box on the right with Promised for. Here To date means the end of the interval.*

4. Select **Promised for** under **Select form field**. Under **Destination field**, select **Hours from deadline**.
5. Leave **Use business hours?** clear. Select **Include Weekends**. Choose **No** for **Count only full hours?**, then **No** for **Round result hours?**.

![Include Weekends is selected. Count only full hours and Round result hours are both set to No.](/images/delivery-calculate-options.jpg)

*Choose No on the left to reveal the rounding question on the right.*

6. Leave **[Edit conditions](/platform/rules/general/conditions/)** empty for this test. Click **OK** and save the test design.
7. Enter **15 January 2027** in both fields on the test form. Set **Needed by** to **14:00** and **Promised for** to **15:45**. Click **Check delivery** and look for **1.75** in **Hours from deadline**.

### Choose how to handle part of an hour

Try the same times with each setting. The rounding question appears only when you choose **No** for full units.

| Count only full hours? | Round result hours? | Expected hours |
| --- | --- | ---: |
| Yes | Hidden | 1 |
| No | Yes | 2 |
| No | No | 1.75 |

For the same example, change **Time unit** to **Minutes** and check for **105**. Rename the destination to show the new unit. You can also choose **Days**, **Weeks**, **Months** or **Years**.

### Check the direction of the calculation

The interval runs from **From date** to **To date**. With both fields set to 14:00 on the same date, expect zero. If the result has an unexpected minus sign, check which date comes first.

For a changing reference point, choose **Now()** for the time the rule runs or **Today()** for midnight at the start of that day. With a future deadline in **From date** and **Now()** as the end, the result can be negative. A button calculates a value when clicked. Click again to refresh it.

### Count only the time you need

| Date calculation settings | Time to count |
| --- | --- |
| **Include Weekends** | All days |
| **Exclude Weekends** | Weekdays |
| **Exclude Weekends and Special dates** | Weekdays except listed closures |
| **Weekends only** | Only the weekend portion of the interval |

To omit a closure, choose **Exclude Weekends and Special dates** and use **Add special date**. Enter the label and date or use **Load special dates** to reuse a list. See the [warehouse closure example](/platform/rules/dates/add-time-to-date/#allow-for-a-warehouse-closure) for the controls.

For working hours, select **Use business hours?** and enter the start and end of the working day. Test a known interval within that window, then one that extends beyond it.

### Editing, deleting or duplicating rules

Select **Check delivery** and open **Rules**. Select the rule name to edit it, use the switch to disable it, the copy icon to duplicate it or the bin to delete it. On a copy, check the field order, unit and rounding settings.

### User tip ![Target icon](/images/05.png)

If the result is 1 or 2 when you expect 1.75, check both rule settings and the Number field’s decimal places. If you see zero, check that the two Date fields include times.

### What's next  ![Idea icon](/images/18.png)

[Flag late deliveries](/platform/rules/dates/compare-dates/) or [choose another Date rule](/platform/rules/dates/).
