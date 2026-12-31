---
title: "Rule debugger"
weight: 10
typora-root-url: ..\..\..\static
---

## Introduction

The **Rule debugger** lets a designer pause a process preview and follow the rules as they run. Use it to find the event that triggered a rule, check the order of execution and see when a field changes.

Preview can run real actions. Check for writes, messages and external calls before you start. To investigate a change that has already been saved, inspect the record's history and rule diagnostics.

**Example — investigate a temporary message**

You enter a valid supplier code and briefly see `No supplier matched`. Is the lookup broken? Use the **Rule debugger** in preview to pause before each rule. You can see which rule wrote the message and whether the lookup has had a chance to replace it.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/debug-lookup-example.gif">
  <img src="/images/debug-lookup-example-still.png" alt="For SUP-001 the result starts empty, reads No supplier matched before Find items and changes to Alder Office Demo after the lookup." style="max-width:100%;height:auto">
</picture>

*Captured preview states with explanatory labels. The middle frame shows the value between two rules.* [Replay the GIF](/images/debug-lookup-example.gif) · [View the still](/images/debug-lookup-example-still.png)

If the problem concerns a record that someone has already saved, start with [Rule diagnostics](/troubleshooting/rule-diagnostics/). The design you are previewing may differ from the version used for that record.

## Prerequisites

Open a test design in **Administration** > **Designer** with **Administrator** or **Design business process** access. To follow the example, use the [two supplier rules](/platform/rules/general/mappings/#how-to-use) on **Test supplier code** and an account that can read the sample directory.

- **Reset before supplier lookup** writes `No supplier matched` to **Lookup result**.
- **Test supplier code match** looks up the code and writes the returned supplier name to the same field.

**Check the actions before you preview.** Rules can run as soon as the process loads. Use a test design with safe data and no live notifications, submissions or external writes. **Stop debug** resumes execution, so it cannot be used to cancel a pending action.

## How to get started

### Turn on debugging in preview

1. Select **Run** to [preview the process](/platform/designer/#preview-a-process).
2. On the preview toolbar, select the bug icon labelled **Enable / Disable Rule debugging**. It is just to the left of the desktop icon.
3. Watch the lower-right corner. An on-load rule can appear before you enter anything. For example, a design that caches the directory may pause at **Cache supplier directory**. Check the rule name and use **Execute rule** to step through any expected load actions first.

![The bug button is between the open-window button and the desktop preview button. The cross at the right exits preview.](/images/debug-preview-controls.jpg)

### Step through a known match

1. Enter `SUP-001` in **Test supplier code** and press **Tab**. When the debugger pauses, read **Rule** and **Field**. The first rule should be **Reset before supplier lookup** on **Test supplier code**.

![The debugger pauses at Reset before supplier lookup on Test supplier code with zero conditions.](/images/debug-pause-reset.jpg)

2. Select **Execute rule** once. The result should now read `No supplier matched`. The next pause should show **Test supplier code match**. The result on screen still belongs to the reset.

![The next pause shows Test supplier code match on the same field. Execute rule, Resume and Stop debug are available.](/images/debug-pause-find.jpg)

3. Select **Execute rule** again. Wait for the lookup to finish. **Lookup result** should change to `Alder Office Demo`. When there are no more rules for this change, the debugger panel disappears.
4. In the same preview, change the code to `SUP-MISSING`. Step through both rules again. This time the reset text should remain after the lookup. If the old name stays instead, check the reset rule's destination and order.

**Read the conditions separately from the filter.** In this example, **Conditions (0)** means there are no conditions on the rule. **Find items** still uses its data source filter. Use the funnel beside **Conditions** to inspect or adjust [rule conditions](/platform/rules/general/conditions/) for a test. Keep them unchanged for this example. Check the supplier code comparison in the rule's **Data source filter** in Designer.

### Choose how to continue

![Execute rule steps to the next rule. Resume continues with debugging enabled. Stop debug continues with debugging off.](/images/debug-resume-choices.svg)

- **Execute rule** runs the current step and pauses at the next rule, if there is one. Use it to find the first unexpected value.
- **Resume** continues through the current group. Debugging stays on for a later event, such as another change to the code.
- **Stop debug** resumes execution and disables debugging. You stay in preview.

For example, enter `SUP-002`, execute the reset and pause at **Test supplier code match**. Choose **Stop debug**. The panel closes and the lookup still returns `Birch AV Demo`.

![After Stop debug, Test supplier code is SUP-002 and Lookup result is Birch AV Demo.](/images/debug-lookup-birch.jpg)

### If you do not reach the expected pause

| What you see | What to check |
| --- | --- |
| No panel appears | Enable debugging before the event. Change the code, press **Tab** and check that the rule is enabled on the input field. |
| A new field is missing | Check that the design was saved, reload Designer and select **Run** again. |
| A different rule appears first | Read **Field** and **Rule**. Check for an on-load action or an earlier rule on that field. |
| A submit action stops before ordinary rules | Check validation. If a **Validate input** rule applies, execution ends before the ordinary rules, saving or closing. |
| The name appears and then disappears | Step through later rules that write to the same destination. Put the reset before the lookup. |

When the test is complete, use **Exit preview mode** (the cross on the right) to return to Designer. This exercise needs no submission. Make any design changes there, save and repeat the same test.

### What's next  ![Idea icon](/images/18.png)

[Review rule order](/platform/rules/general/multiple-rules/), [check a saved instance](/troubleshooting/rule-diagnostics/) or [debug a custom widget](/troubleshooting/custom-widget-debugging/).
