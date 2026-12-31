---
title: "Format date"
weight: 4
typora-root-url: ..\..\..\..\..\static
---

## Introduction

**Format date** turns a date or time into text using a pattern you choose. Use it when a document, message or destination field needs a particular representation. Keep the original Date field for comparisons and calculations.

**Example — match a supplier’s date format**

A buyer needs the order on **15 January 2027**. The supplier expects **01/15/2027** on the purchase document. Write that text to a separate field.

![15 January 2027 written as 15/01/2027 with DD first and 01/15/2027 with MM first. The year stays last.](/images/delivery-patterns.svg)

*Illustrated example. Choosing a day above 12 makes it easy to see which number is the month.*

## When to use

Use **Format date** for a label in a message, document or report. To let the buyer enter a time alongside the date, change **Display format** on the [Date control](/platform/controls/input/date/) itself. If a data source gives you text, check how the source maps to a Date field before formatting it.

## Before you get started

In **Administration > Designer**, [prepare Check delivery and Needed by](/platform/rules/dates/#set-up-the-delivery-example). On **Purchase request**, add a [Text box](/platform/controls/input/textbox/) called **Delivery label**. You only need one source date.

## How to get started

### Write the date month first

1. Select **Check delivery** and choose **Add a rule > Dates > Format date**. Enter `Create the supplier date label` in **Title**.
2. Under **Select a date field**, choose **Purchase request > Needed by**.
3. Open the arrow beside **Define a format or select a predefined value**. Choose `MM/DD/YYYY`. You can also type a pattern in the box.

![Needed by is the selected source. The format box to its right contains MM/DD/YYYY.](/images/delivery-format-source.jpg)

*Check the pattern in the box before selecting the destination below it.*

4. Choose **Delivery label** as the destination for the formatted date. Leave **[Edit conditions](/platform/rules/general/conditions/)** empty for this test. Click **OK** and save the test design.
5. On the test form, enter **15 January 2027 at 14:00** in **Needed by** and click **Check delivery**. Expect `01/15/2027` in **Delivery label**. The original **Needed by** field should still contain the time.

### Choose a preset

![The format picker lists six day-first patterns, three with a time, and one month-first pattern.](/images/delivery-format-presets.jpg)

*All seven examples use the same deadline. The seconds are zero.*

| Pattern | Delivery label |
| --- | --- |
| `DD/MM/YYYY` | `15/01/2027` |
| `DD-MM-YYYY` | `15-01-2027` |
| `DD.MM.YYYY` | `15.01.2027` |
| `DD/MM/YYYY HH:mm:ss` | `15/01/2027 14:00:00` |
| `DD-MM-YYYY HH:mm:ss` | `15-01-2027 14:00:00` |
| `DD.MM.YYYY HH:mm:ss` | `15.01.2027 14:00:00` |
| `MM/DD/YYYY` | `01/15/2027` |

### Check a label that includes the time

Use `DD/MM/YYYY HH:mm:ss` and try **15 January 2027 at 14:35**. The expected label is `15/01/2027 14:35:00`. Uppercase `MM` gives the month, `01`. Lowercase `mm` gives the minutes, `35`.

- **The label is out of date.** Run the rule again after changing the source. If a document uses the label, [run Format date before the document rule](/platform/rules/general/multiple-rules/#what-runs-first).
- **The time is missing.** Check that the source uses **Date and time** and the pattern includes the time.
- **The day changed.** Check the source date, time and [time zone settings](/platform/controls/input/date/#set-up-a-timed-review) before changing the pattern.

### Editing, deleting or duplicating rules

Select **Check delivery** and open **Rules**. Select the rule name to edit it, use the switch to disable it, the copy icon to duplicate it or the bin to delete it. If you need a second format, give the copy its own destination.

### User tip ![Target icon](/images/05.png)

Try a second value such as 5 April 2027. With the month-first pattern, check for `04/05/2027`. Ask the recipient which date they read. A day and month below 13 can be read in either order.

### What's next  ![Idea icon](/images/18.png)

Use the original **Needed by** field to [compare delivery dates](/platform/rules/dates/compare-dates/) or [set a follow-up date](/platform/rules/dates/add-time-to-date/).
