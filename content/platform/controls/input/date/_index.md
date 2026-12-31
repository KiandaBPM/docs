---
title: "Date control"
weight: 1
typora-root-url: ..\..\..\..\..\static
---

Use a **Date** control to capture a calendar date, with a time if the task needs one. **Display format** determines what users see. **Manual date entry** governs whether they may type a value as well as use the picker. A default supplies a starting value. Check what happens when an existing record is reopened before applying one.

**Example — choose the precision of a deadline**

A delivery deadline might need only a day. For a meeting, use separate start and end fields with times so that a rule can tell how long it lasts.

![Needed by uses Date only. Review starts and Review ends each use Date and time.](/images/date-choice.svg)

## How to get started

Open a test process in **Administration > Designer** with administrator or **Design business process** access. Select the form or panel where the field belongs.

1. Choose **Controls > Input > Date**. Select the new field and click the blue pencil to open its settings.

![The selected Needed by field has a blue pencil between Move and the red bin.](/images/date-field-tools.jpg)

*Use the pencil to edit the field. This example shows the field after you name it.*

2. Enter **Needed by** as the **Title**. Check **Name (Unique)**. Designer suggests a name based on the title.
3. In **Help text**, enter `Choose the day the items must arrive.` The user can open this hint from the question mark beside the title.
4. Choose **Date only** under **Display format**. Set **Default date** to **No** so the requester chooses the deadline.
5. Set **Manual date entry** to **Yes** to allow typing as well as the calendar. Choose **No** to use the picker alone. For phone users, check **Mobile date picker** on a device they use.

![Date settings with Date only selected, Manual date entry set to Yes and Default date set to No.](/images/date-needed-by.jpg)

*With these settings, the requester can type a date or use the calendar. The field starts blank.*

6. Click **OK**. In **Field properties**, select **Required** if every purchase must have a delivery date.

### Check the date when you reopen a request

In an isolated test process, start a new request with **Run**. Check that **Needed by** is empty.

![The calendar icon at the right of a Date field opens the day picker.](/images/date-field-expanded.jpg)

*Select the calendar icon to open the day picker.*

Select a future date, save the test request and reopen that same request. The date you entered should still be there. Opening another new request tests the default again.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/date-return-example.gif">
  <img src="/images/date-return-example-still.png" alt="A blank delivery field is set to 12 May and still shows 12 May when the same request is reopened." style="max-width:100%;height:auto">
</picture>

*Illustrated check for a deadline the requester chooses.* [Replay the GIF](/images/date-return-example.gif) · [View the still](/images/date-return-example-still.png)

### Choose a default for a different date field

For a field such as **Requested on**, set **Default date** to **Yes** and explicitly select **Default date value**. With **Date only**, you cannot see a difference in the time of day. Use **Date and time** to check it.

| Choice | Example when the form opens at 10:15 on 12 May |
| --- | --- |
| **Now** | 12 May at 10:15 |
| **Today** | 12 May at 00:00 |
| **Relative from now** | For 1 day, 2 hours and 0 minutes, 13 May at 12:15 |

Select **Relative from now** to display the three offset boxes.

![Date and time with Default date set to Yes and Relative from now selected. Days, Hours and Minutes are ready for input.](/images/date-relative-settings.jpg)

*For the example above, enter `1` in **Days**, `2` in **Hours** and `0` in **Minutes**. The example assumes no clock change.*

Leave **Always set default date** clear to keep an existing value. Select it only if you intend to reapply the default when the form opens, even when the field already has a value. If a date changes on reopening, check this setting and any rules that write to the field.

### Set up a timed review

1. Add two **Date** fields called **Review starts** and **Review ends**. Choose **Date and time** for each and make both required.
2. Check **Default time** if the review normally starts at a set time. For this test, enter both times yourself. Use 10:00 and 10:30 on the same future day.
3. Check that the end is later than the start. In [Meeting request](/platform/rules/communications/meeting-request/), map **Start time** to **Review starts** and **End time** to **Review ends**. Keep the invitation rule disabled while checking the fields.

If reviewers work in different time zones, check **Adjust to user timezone** and **Store value timezone offset** separately on both fields. Record the expected local time for each reviewer. Compare the same saved request in both time zones, including a meeting near midnight. If the date shifts, check the field settings and the calendar time zone before changing the meeting time.

### How to edit, move and delete Date fields

Select the field and click the pencil to edit it. Use **OK** to apply your changes or **Close** to leave the editor. Drag the field by its handle to reposition it. Before deleting, check which conditions and rules use the date. Update those references, then select the bin and confirm with **OK**.

### How to edit Date field properties

Select the field to open [Field properties](/platform/controls/properties/#field-properties). Check **Show title**, **Required**, **Enabled** and **Visible** together. A requester needs an editable, visible field to supply a missing date. Use **Layout** to adjust the width and expand it for the mobile layout. For custom styling, enter a **Custom CSS class name** in the editor that matches your [Global CSS](/low-code/global-css/).

### Saving changes and version history

Select **Save** in Designer to keep the design changes. The version button at the top right opens **Design Version History**. See [Manage process versions](/how-to/manage-process-versions/). Saving the design and saving a test request are separate steps.
