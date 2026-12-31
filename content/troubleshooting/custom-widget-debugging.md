---
title: "Custom widget debugging"
weight: 13
typora-root-url: ..\..\..\static
---

## Introduction

A custom widget can fail at several points. A button might never run its rule, a rule might read the wrong field, or a dashboard might receive the correct rows but display the wrong total. Find the first place the actual result differs from the expected one. That tells you which editor or debugger to open.

| Question | First check |
| --- | --- |
| Did the event reach my rule? | [Rule debugger](/troubleshooting/rule-debugger/) in Designer preview |
| What did the JavaScript read and write? | **Sources** in browser developer tools |
| Did the widget render the expected text or style? | **Elements**, **Computed** and [Ember Inspector](/low-code/emberjs/#inspecting-the-app-with-ember-inspector) |
| What did the service return? | **Network** for that request and the service's reported result |
| What ran on a saved record and what persisted? | [Rule diagnostics](/troubleshooting/rule-diagnostics/) and [Process history](/troubleshooting/version-history-and-auditing/) |

## Prerequisites

Work in a test design with fictional values. Check load rules, field rules and button actions before previewing. Preview can create records and call services. Use a button with no submission, save, email or external actions for the first check. **Stop debug** continues execution with debugging off.

You can inspect a page that you can open. To change the widget, you also need access to **Administration** > **Developer** > **Widgets**. Updating a shared definition can affect other placements. Prefer a browser breakpoint over a change to shared source.

## Custom widget debugging practices

**Worked example — the output still says “inspection due”.** Use the [Format text exercise](/low-code/rule-widget/#configure-and-test-the-rule). Set **Text to format** to **Source text**, **Letter case** to **Uppercase** and the destination to **Formatted text**. Enter `  inspection due  `. Select **Format** once. Expect `INSPECTION DUE` in the destination and an unchanged source.

![Trace one Format click from the rule queue to execute, the destination field and, separately, a later save.](/images/developer-debug-path.svg)

1. In Designer, choose **Run** and **Enable / Disable Rule debugging**. Enter the test text and select **Format**. Confirm that the pause names the expected rule and button. If it never appears, check the selected button, the rule's enabled state, conditions and any validation that runs first.
2. Open browser developer tools before choosing **Execute rule**. In **Sources**, set a breakpoint where the code reads `sourceText`. Choose **Execute rule** in Kianda. The browser should now pause inside the rule.
3. Step over the read. Check the source text, the saved case mode and the destination reference. The picker label **Source text** is the field's title. The value to transform comes from `process.getFieldRefText(sourceRef)`.
4. Pause at `await process.setField(destination, result)`. Expect `result` to be `INSPECTION DUE`. Step past the update and resume the browser. If the destination was correct briefly, check the next Kianda rule, including rules on the destination field itself.
5. Turn off debugging and repeat normally. Test persistence separately in a process with a deliberate [Save form](/platform/rules/form-actions/save-form/) action. Check the same record after reopening it.

![Example of a Kianda rule pause showing the current rule, field, Execute rule, Resume and Stop debug.](/images/debug-pause-find.jpg)

*This pause is from a supplier lookup. In the formatting exercise look for Format text on the Format button. The browser's Resume control and Kianda's Resume act on different pauses.*

### Developer console

Open the affected page, right-click the element and choose **Inspect**. Use **Console** to check a small fact about the current view. For example, a dashboard FAQ might use the class `accordionTrainingDashboard` for each question. First check whether the third question exists.

```javascript
(() => {
  const questions = document.getElementsByClassName("accordionTrainingDashboard");
  const third = questions[2];
  return {
    count: questions.length,
    thirdPresent: Boolean(third),
    display: third ? getComputedStyle(third).display : null
  };
})()
```

An empty page returns a count of zero and `null` for the display. A collection starts at index zero. With several widgets on the page, narrow the search to the intended wrapper first. Inspect `attributes` for the element's attributes and `style` for inline styles. **Computed** shows the result after stylesheets apply. Calling `focus()` changes keyboard focus and cannot make a hidden element visible.

### Console.log() method

Use a logpoint or a temporary message in a test copy. For example, after resolving the destination in `execute()`, log only whether it was found.

```javascript
console.log("Format text destination resolved", Boolean(destination));
```

A `true` result proves that a model was found. Check the selected field name separately to confirm it was the intended model. Avoid printing whole process objects, file links, request headers and personal data. Remove temporary messages when finished.

### Debugger function

The JavaScript statement `debugger;` pauses at that line when an attached debugger is active. A [line breakpoint in Chrome DevTools](https://developer.chrome.com/docs/devtools/javascript/breakpoints/) lets you pause without editing the widget. Open **Sources**, find the authored file through its source map and select the line number. Reproduce the event. Use **Scope** to inspect local values and **Call Stack** to see how you arrived there.

![Browser Sources example showing Resume, a paused debugger statement, the current value in Scope and exception breakpoints.](/images/sources-tab4.png)

*In this arithmetic example the browser has calculated 75. Resume (1) continues from the paused line (2). Inspect variables in Scope (3). Exception breakpoints (4) pause at thrown errors.*

- **[Field widget](/low-code/field-widget/)** — pause in the input action. Check the display mode, then inspect the displayed text and underlying value before the attached rule runs.
- **[Rule widget](/low-code/rule-widget/)** — pause in `execute()`. Its settings template runs in Designer. A breakpoint in a rendering hook will miss runtime execution.
- **[Dashboard widget](/low-code/page-widget/)** — check whether you are in settings or on the page. Select a second filter value and compare request order with the result on screen.

If the breakpoint stays inactive, check the loaded script version, source map and selected page or preview frame. A scheduled rule or server-side [connector microservice](/low-code/connector/create-microservice/) cannot be stepped through from the dashboard's browser tab.

### Other debugging practices

| Symptom | Next check |
| --- | --- |
| Service returned HTTP 200 but there are no rows | Check the application success flag, result count, filter and mappings. A successful empty result differs from an error. |
| A later rule sees the old value | Check that `execute()` awaits the request and the field assignment. Check the error path before relying on an earlier value. |
| The browser shows an old total after a rapid filter change | Use **Network** throttling on test data. Compare the order requests started and finished. Check whether an older reply replaced the latest result. |
| One action runs twice after revisiting the page | Look for a handler registered twice or left attached after teardown. Use **Performance** to inspect repeated work. |
| A style is missing | Inspect the element's classes, the winning declaration and the loaded [Global CSS](/low-code/global-css/). |

Use `console.error` for a concise diagnostic. If a failed operation should fail the rule, handle it or rethrow a useful error. A catch block that logs and returns can make a failed operation look successful. Check the condition on later actions because a custom rule error alone does not stop the sequence.

### What's next  ![Idea icon](/images/18.png)

Remove temporary logging and breakpoints. Retest once with a known input and once with a blank value. If only a saved record differs, compare [Rule diagnostics](/troubleshooting/rule-diagnostics/) with [version history](/troubleshooting/version-history-and-auditing/) before rerunning any action.
