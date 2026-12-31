---
title: "Introduction to Ember.js in Kianda"
linkTitle: "EmberJS"
description: "Learn about the emberjs in Kianda"
weight: 12
typora-root-url: ..\..\..\static
---

A Kianda widget combines a Handlebars template with JavaScript. **Widget UI** describes what the user sees. **Widget Code** supplies the Ember component that reads the model, prepares values and responds to actions. Kianda creates the component and gives it the model for the current placement.

Start by deciding where the behaviour belongs. If a standard [control](/platform/controls/), [rule](/platform/rules/) or [page widget](/platform/pages/) already does the job, you can configure it in the designer. Use a custom widget when a designer needs to reuse behaviour you supply in code.

| What the user needs | Widget to build | Where the template runs |
| --- | --- | --- |
| Enter or read an answer on a form | [Field](/low-code/field-widget/) | Design, settings, edit and display views of a field |
| Perform an action when a rule fires | [Rule](/low-code/rule-widget/) | In the settings editor. The engine calls `execute()` at runtime. |
| Show a result on a dashboard | [Dashboard Widget](/low-code/page-widget/) | Settings and page views of a placed widget |

The examples use the **classic Ember 2.18 component style** used by the Kianda widget editor. You need access to **Administration** > **Developer** to edit a definition. To follow the exercise, use a test dashboard you can edit. You can read the smaller snippets on their own.

## Handlebars: Templating Made Easy

Handlebars expressions use double braces. For a component with `firstname` set to `Ari` and `surname` set to `Lee`, this template displays **Ari Lee**.

```handlebars
<p>{{firstname}} {{surname}}</p>
```

The braces tell Ember which values to read. A change that Ember observes can update the rendered text without a second call to draw the paragraph. Ordinary double braces escape text for HTML. Keep them when displaying names and other entered values.

## Using Properties and Dot Notation

A path tells Ember which object holds a value. With the same names under a `person` property, write `{{person.firstname}} {{person.surname}}`. The first name in the path identifies the model Kianda supplies.

- `field.text` is the displayed text of a form field. For a List, the stored `field.value` might be an ID.
- `rule.settings.source` can hold a designer's selection. Resolve a field selection against the running process to get the current answer.
- `widget.settings.heading` can hold a heading for one dashboard placement. Another placement can have a different heading.

In classic component code, read a path with `this.get("widget.settings.heading")`. Use `this.set("expanded", true)` to change a component property that the template observes. Use the appropriate Kianda model API for business data. For example, a rule can call `await process.setField(destination, value)` to update a field and allow its attached rules to run.

## Built-in Helpers

Use `if` to choose what to display and `each` to render a collection. Inside the block, `person` means the current item. The outer `else` gives the reader a useful message when the list is empty.

```handlebars
<ul>
  {{#each employees as |person|}}
    <li>
      {{person.firstname}} {{person.surname}}
      {{#if person.manager}}(manager){{/if}}
    </li>
  {{else}}
    <li>No employees to show.</li>
  {{/each}}
</ul>
```

With a single item `{ firstname: "Ari", surname: "Lee", manager: true }`, the list contains **Ari Lee (manager)**. Set `manager` to `false` and the name stays visible. Supply an empty array and only the message remains.

## Creating Custom Helpers

A helper can format a value in several templates if the host application makes it available. Use a built-in helper first. For a value derived from one widget's settings, a [computed property](https://guides.emberjs.com/v2.18.0/object-model/computed-properties/) keeps the calculation with the widget and avoids needing to register a helper in the application.

## Inspecting the App with Ember Inspector

Install [Ember Inspector](https://guides.emberjs.com/release/ember-inspector/installation/) in a supported browser if your organisation permits it. Open the test page, open the browser's developer tools and select **Ember**. Select the rendered component in the component tree and compare its properties with what appears on screen. Routes and data views can help identify the surrounding page when available.

If the tab or a particular view is unavailable, use [browser breakpoints](/troubleshooting/custom-widget-debugging/#debugger-function). A running custom rule has no rendered settings component to select. Pause inside `execute()` instead.

## Components and Properties

**Worked example — a heading that belongs to one dashboard placement**

Create a **Dashboard Widget** called `Review heading` in **Developer** > **Widgets** > **Add new**. Use the [page widget setup instructions](/low-code/page-widget/#1-create-and-place-a-page-widget) if this is your first definition. The settings editor writes to `widget.settings.heading`. The page reads that setting and supplies a fallback for a blank heading.

1. Put this template in **Widget UI**.

```handlebars
{{#if (eq this.displayMode "settings")}}
  <label>
    Heading
    {{input type="text" value=widget.settings.heading class="form-control"}}
  </label>
{{else}}
  <h2>{{headingText}}</h2>
{{/if}}
```

2. Put this module in **Widget Code**. The string passed to `Ember.computed` declares the property that can change the result. The `eq` helper in the template is available in Kianda's widget environment.

```javascript
import Ember from "ember";

export default Ember.Component.extend({
  headingText: Ember.computed("widget.settings.heading", function () {
    const heading = this.get("widget.settings.heading");
    return typeof heading === "string" && heading.trim()
      ? heading.trim()
      : "Open reviews";
  })
});
```

3. Choose **Update**. On a test page, add **Review heading** twice. Set the first heading to `Site reviews` and leave the second blank. Save the page and reopen it in View mode.
4. Expect **Site reviews** and **Open reviews**. Clear the first setting and save again. Both headings should now read **Open reviews**.

The fallback changes the text the reader sees. It leaves the saved setting blank. The settings dialog and page can have different component instances, so a temporary property on the dialog would be the wrong place to keep the heading.

**If a heading stays blank**, check the spelling of `widget.settings.heading` in the input, the dependency and the getter. If both placements always change together, check for a global variable or a hard-coded heading. Check that you updated the widget definition and saved the page containing the individual settings.
