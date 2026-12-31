---
title: "Global JavaScript file"
weight: 5
description: "Add global JavaScript for custom logic and reusable functions available across your entire Kianda workspace"
typora-root-url: ..\..\..\static
---

The **Global JavaScript** file makes browser code available across a Kianda workspace. Use it for small functions that several widgets need, such as a common way of labelling an unfiltered dashboard. Loading the file defines the function. A widget still has to call it with the current value.

## Why Use a Global JavaScript File?

A shared function gives several designs the same behaviour and one place to maintain it. Changing that function can affect all its callers after they reload. Start with the smallest scope that meets the need.

| Requirement | Where to start |
| --- | --- |
| Set a field when a button is selected | A [Set form field rule](/platform/rules/data/set-form-field/) or a [custom rule](/low-code/rule-widget/) |
| Respond to a particular dashboard filter or update one chart | The [page widget](/low-code/page-widget/) that owns that view |
| Format the same label in several widgets | A shared function in Global JavaScript |
| Read an external service using a private credential | A [data connector](/platform/connectors/) with the appropriate server-side configuration |

A browser script is visible to the people who receive it. Keep service secrets, access tokens and decisions about who may read or change data out of this file. Keep critical workflow actions in the process so they also work when a browser view is absent.

## Getting Started

Use an account with permission to edit shared code and a test workspace. Ask the administrator if **Developer** is unavailable. Keep a copy of the current file and identify the pages that depend on the functions you plan to change.

1. Open **Administration** > **Developer** > **Global JavaScript**. The editor tab reads **Global JS**.
2. Check for an existing namespace, startup hook or function with the same name. Preserve unrelated code. For a first exercise, add the small function below under an unused name.
3. Review the change and choose **Update**. Close the editor, reload the test page and check for errors in the browser **Console**. Use **Close** without updating if you are only inspecting the file.

![Global JS editor toolbar with Format, History, More, Update and Close.](/images/developer-js-controls.jpg)

## Best Practices

- **Give shared code a clear boundary.** Use one organisation-specific object and document the expected arguments, return value and blank case. Keep each widget's current selection on that widget.
- **Let the view own its events.** A widget can appear twice or be recreated when someone leaves a page. Bind once per instance, retain the callback and remove the same handler on teardown. Check for a missing element before using it.
- **Render text as text.** Use Handlebars double braces or `textContent` for labels. Do not assign user input to `innerHTML`.
- **Treat startup code with care.** If the workspace already uses `window.kiandaApp`, check its existing `init` and `didInit` functions before changing it. Replacing the whole object can discard other startup behaviour. An application startup callback does not tell you when a particular dashboard widget is on screen. Use that component's lifecycle for view work.

## Example: Dynamic Interaction with a Dashboard

Two dashboards need to show the selected site above a list. A blank selection means **All sites**. We will put just the wording in the shared file. The widget will supply the selected text and render the result.

**Step 1. Add the shared function.** Check that `ReviewLabels` is unused or belongs to your own code. This example keeps any other functions on that object.

```javascript
(function (root) {
  const labels = root.ReviewLabels || {};
  labels.siteHeading = function (selection) {
    const site = selection == null ? "" : String(selection).trim();
    return site ? "Open reviews — " + site : "Open reviews — All sites";
  };
  root.ReviewLabels = labels;
})(window);
```

**Step 2. Check the function on its own.** After updating and reloading the test page, open the browser console. Run each line separately. These calls only return strings.

```javascript
window.ReviewLabels.siteHeading("  North  ")
window.ReviewLabels.siteHeading("")
window.ReviewLabels.siteHeading(0)
```

Expect `Open reviews — North`, `Open reviews — All sites` and `Open reviews — 0`. The last check catches an accidental loss of the numeric value zero.

**Step 3. Connect the view.** Here is a small, self-contained way to check the interaction in a test **Dashboard Widget**. Create one in [Developer > Widgets](/low-code/page-widget/#1-create-and-place-a-page-widget). Put this in **Widget UI**.

```handlebars
{{#if (eq this.displayMode "settings")}}
  <p>This example uses a temporary site name on the page.</p>
{{else}}
  <label>Site {{input value=siteText class="form-control"}}</label>
  <h2>{{siteHeading}}</h2>
{{/if}}
```

Put this module in **Widget Code**. The name `siteText` belongs to this example. In an existing widget, use the property your filter change handler actually updates.

```javascript
import Ember from "ember";

export default Ember.Component.extend({
  siteText: "",
  siteHeading: Ember.computed("siteText", function () {
    const labels = window.ReviewLabels;
    if (!labels || typeof labels.siteHeading !== "function") {
      return "Open reviews";
    }
    return labels.siteHeading(this.get("siteText"));
  })
});
```

**Step 4. Test two copies.** Update the widget, place it twice on a test dashboard, save the layout and open the page. Type `North` in the first copy. Only its heading should change. Clear the input and expect **Open reviews — All sites** again. The exercise changes a heading only. To change the records in a List, configure the [Filter widget](/platform/pages/filter/) and its target.

If you see only **Open reviews**, the fallback ran. Check the shared function in the console, fix the first script error and reload. If the console result is correct but the heading is stale, check the computed dependency and the property that the input updates. For a real dropdown, compare the selected label and stored ID before deciding which to pass.

## Additional Ideas

The same approach works for a shared date label or number formatter. If your widget wraps a third-party dropdown, bind to its documented change event after the control exists and remove the listener when the widget is destroyed. Avoid a page-wide selector that always takes the first dropdown.

Before deploying a change, leave the dashboard and return twice. Check for repeated handlers, test a second page that uses the function and open an unrelated form. If either breaks, restore just the changed function from your copy, update and reload. Use [Custom widget debugging](/troubleshooting/custom-widget-debugging/) to separate a loading failure from a value or rendering problem.
