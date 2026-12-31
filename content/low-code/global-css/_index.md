---
title: "Global CSS file"
weight: 4
description: "Customize Kianda’s look site-wide by adding global CSS to style elements and define reusable classes"
typora-root-url: ..\..\..\static
---

The **Global CSS** file is the shared stylesheet for a Kianda workspace. A change can affect every open form or dashboard whose elements match your selector when the new stylesheet loads. You control the reach of a style by deciding which elements match.

## Why Use the Global CSS File?

Use it for a treatment that should look the same in several designs, such as a prominent review panel. One definition can supply its spacing, border and background. A designer opts in by applying a class. A broad selector such as `button` can also change unrelated controls, including buttons in dialogs.

For a single layout, try the [Panel](/platform/controls/layout/panel/) and [Richtext](/platform/controls/layout/richtext/) settings first. Layout columns control width. A colour scheme supplies a background. An extra CSS class adds styling without changing the saved answers.

## Before You Begin

Use a test workspace and an account with permission to edit global code under **Administration** > **Developer**. If the editor is missing, check access with your administrator. Keep a copy of the current file, identify two designs to compare and agree on the change before updating shared code.

**Try the default classes first.** For a form with repeated sections, use this pattern for each section.

1. Place a **Richtext** field above the group. Enter `Equipment details` in its body and `section-title` in **Custom CSS class name**. Select the dark blue **Colour scheme** and leave **Show title** clear.
2. Place a **Panel** underneath. Use `panel-card`, the white colour scheme and **Card design?** set to **No**. Put the equipment fields inside it.
3. Repeat with `Inspection details` and its own panel. Choose **Run** and check both sections on a phone-sized preview.

The heading class changes the text treatment. The field's colour scheme supplies the blue background. The panel class and **Card design?** are separate settings. Workspaces can override the default classes, so check the result before adding more styles.

![Richtext with section-title, Equipment details in the editor and a dark blue background selected.](/images/layout-guide-heading.jpg)

![The following Panel has panel-card and a white background, with Card design set to No.](/images/layout-guide-panel.jpg)

## Where to Find and Edit the Global CSS File

1. Open **Administration** > **Developer** and select **Global CSS**. The editor opens on the **Global CSS** tab.
2. Search the file for the class you intend to use. Check for an existing rule that already provides the treatment. Preserve the existing file when adding your own block.
3. After checking the change, choose **Update**. Use **Close** to leave the editor. Reload the test page and check the result. If you only wanted to inspect the file, close it without updating.

![Global CSS toolbar with Format, History, More, Update and Close.](/images/developer-css-controls.jpg)

## Effective Use of CSS Classes

**Worked example — mark one panel for review.** Start with the two panels above. Give the inspection panel a stronger left border without changing the equipment panel. Add this block to the test stylesheet.

```css
/* Inspection panels that need a review heading. */
.panel-card.form-group.inspection-review {
  border-left: 5px solid #185a9d;
  padding-left: 16px;
  overflow-wrap: anywhere;
}
```

1. Update the stylesheet and reload Designer. In the inspection panel's **Custom CSS class name**, enter `panel-card inspection-review`. Keep any unrelated class names already there.
2. Leave the equipment panel as `panel-card`. Choose **OK**, save the test design and run it.
3. Expect a blue left border on the inspection panel alone. Remove only `inspection-review` and preview again. The standard card should remain.

The three class selectors in `.panel-card.form-group.inspection-review` mean **all three classes on the same element**. The standard panel wrapper supplies `form-group`. Type the two extra names with a space and no dots in Designer. A space *in the CSS selector* would instead target a descendant. Inspect the rendered wrapper if your workspace uses different markup.

## Beyond Look and Feel: Using CSS for Functionality

Use CSS for visual cues. Pair the border with words such as **Inspection details** so the meaning is still clear without colour. Use a [Field Display mode rule](/platform/rules/form-actions/field-display-mode/) for conditional visibility or editing. Apply access restrictions through [process security](/security/process-level-security/). A hidden button or field does not protect the data behind it.

## Working with Bootstrap

Kianda layouts use Bootstrap conventions. Check which classes your workspace includes before relying on a utility. For example, `text-center` centres text in [Bootstrap 3](https://getbootstrap.com/docs/3.4/css/). Avoid replacing shared definitions such as `.form-group` or `.btn`. Choose layout columns in Designer and test long labels, wrapping and focus at narrower widths.

## Using Font Awesome Icons

Use the control's icon picker when available. If you add a decorative Font Awesome icon in CSS, check the installed font family, weight and glyph in that workspace and scope the pseudo-element to your class. Keep the action's visible text. A rule targeting `a::before` would affect links throughout the workspace. Check the label is still understandable when the font fails to load. Use the [Font Awesome cheatsheet](https://fontawesome.com/cheatsheet) for the version available to your team.

## Local vs. Global CSS

A `<style>` element added through **Code View** in Richtext, where allowed, can still match other content in the same document. Its position inside a field does not isolate the selectors. For a one-off treatment, give the intended wrapper a unique class and restrict every selector to it. For shared treatments, keep one definition in Global CSS and apply it by name.

## Naming Conventions and Maintenance

Choose a name that explains the purpose, such as `inspection-review`. Keep related selectors together. Record where they are used and why an override is needed. Before renaming a class, check both form controls and dashboard widgets for existing uses. If you need to undo a change, compare with the saved copy and revert only your block so later edits are preserved.

## Testing and Iteration

| What you see | What to check |
| --- | --- |
| Neither panel changes | Reload the page. Inspect the panel wrapper in **Elements**. Check spelling, spaces and whether the stylesheet loaded. |
| The rule appears crossed out | Compare the winning declaration in **Computed** and its selector. Narrow the selector before reaching for `!important`. |
| Both panels change | Check which elements have the extra class. Inspect any rule targeting just `.panel-card`. |
| The heading is plain or has no blue strip | Check `section-title` on Richtext and the field's **Colour scheme** separately. |
| The mobile layout clips text | Remove fixed widths. Test a long heading, zoom and keyboard focus. |

Finally open an unrelated form and a dashboard. Check that their original buttons, links and focus indicators still look and work as expected.
