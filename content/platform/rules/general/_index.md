---
title: "General rule concepts"
weight: 1
typora-root-url: ..\..\..\..\..\static
---

A **rule** describes an action Kianda should take in response to an event. Start with the item that triggers the rule, then choose the action and what it should affect. A button can trigger a rule that changes another field.

- **Event** — The process opens, a form is submitted, a field changes or someone clicks a button.
- **Condition** — An optional test determines whether the action applies. Some rules also support an alternative when the test fails.
- **Action** — The operation to perform, such as changing a value or assigning a form.
- **Mapping** — Where supported, a mapping tells Kianda which values to send or where to put returned values.

**Example — clear an old supplier name**

When a buyer changes a supplier code, the previous supplier's name should disappear. Start by attaching one rule to the field the buyer **changes**. Tell the rule which field to **update**. You can try this first step without a data source.

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/rules-trigger-example.gif">
  <img src="/images/rules-trigger-example-still.png" alt="Changing Test supplier code runs Set form field and writes No supplier matched into Lookup result." style="max-width:100%;height:auto">
</picture>

*Illustration of the first rule on its own. The code starts the action. The result field displays the text you chose.* [Replay the GIF](/images/rules-trigger-example.gif) · [View the still](/images/rules-trigger-example-still.png)

## Categories of rules

Choose a category under **Add a rule** according to what the action should do. The available choices depend on what you select in Designer.

| To do this | Open this category |
| --- | --- |
| Set a field or look up a record | [Data](/platform/rules/data/) |
| Check input, submit or save a form | [Form actions](/platform/rules/form-actions/) |
| Assign a form or make a field required | [Workflow](/platform/rules/workflow/) |
| Send an email or a user alert | [Communications](/platform/rules/communications/) |
| Look up a user or a property | [Users](/platform/rules/users/) |
| Generate a document or convert it to PDF | [File management](/platform/rules/files/) |
| Add, sort or copy rows | [Tables](/platform/rules/tables/) |
| Add time to a date or compare dates | [Dates](/platform/rules/dates/) |
| Create a SharePoint site or list | [SharePoint](/platform/rules/sharepoint/) |
| Analyse text | [Kianda AI](/platform/rules/kianda-ai/) |

## Working with rules

Open a test process in **Administration** > **Designer** with **Administrator** or **Design business process** access. Use a form you can safely change and preview. Check any existing rules before testing, especially actions that send messages or write data.

### When to add a rule

Choose the event first. It determines where you add the rule and where to look for it later.

| When the action should start | Select |
| --- | --- |
| A value changes | The input field, such as **Test supplier code** |
| Someone clicks a button | That button |
| Someone submits a form | The form |
| The process loads | The process for an on-load rule |

### How to add a rule

1. Add two [Text box](/platform/controls/input/textbox/) fields. Name them **Test supplier code** and **Lookup result**. Keep the result visible and turn off **Enabled** on that field so the buyer cannot type over it.
2. Select **Test supplier code**. In the left pane, choose **Add a rule** > **Data** > [Set form field](/platform/rules/data/set-form-field/).

![The Data category in Add a rule contains Set form field.](/images/rules-data-menu.jpg)

3. In **Title**, enter **Reset before supplier lookup**. Leave **Edit conditions** empty so the reset runs on each change.
4. Under **Field value mapping**, choose **Lookup result** for **Form field to set**. Type `No supplier matched` as plain text in **Value or expression**.
5. Select **OK**, then **Save** in Designer. Select **Run**, enter `SUP-001` and press **Tab** to leave the field.

**Check the result.** You should see `No supplier matched` even for a valid code. So far you have only set a starting value. [Add the lookup](/platform/rules/general/mappings/#how-to-use) to replace that text when a supplier matches.

If the field stays blank, return to Designer. Check that the rule appears under **Test supplier code**, points to **Lookup result** and is enabled. Change the code when you try again.

### How to view a rule

Select the field or form that starts the action. The **Rules** pane on the right shows the count and titles. Select a **rule title** to inspect **Edit conditions** and **Action**. Choose **Close** to leave without applying changes.

![The Rules pane shows two enabled rules. Each row has a title, an on or off switch, a copy button and a bin.](/images/rules-field-order.jpg)

*After you add the lookup, the count is two. Select the title to read the settings. The switch changes whether the rule runs.*

### How to copy a rule

Select the original field. Beside the rule, select **Duplicate rule** and choose a **Clone Mode**.

![Duplicate Rule offers Duplicate, Copy To Another Field and Copy To On Load.](/images/rules-copy-options.jpg)

- **Duplicate** adds another copy on the same field.
- **Copy To Another Field** lets you select a different field to start the action.
- **Copy To On Load** places the copy on the process load event.

Select **OK**. Find the copy at its destination, rename it and check each condition and mapping. For example, a copy for a second supplier code needs its own result field. Check for duplicate actions before you run the design.

### How to edit a rule

Open the rule by title. Change **Title**, **Edit conditions** or **Action**. Where available, use the [Expression builder](/platform/rules/general/expression-builder/) for calculated values. Select **OK**, save the design and run the same test again.

### How to disable a rule

In **Rules**, switch off the rule beside its title. It stays in the list. Save and run the test with a different code. Switch the rule back on and save when you finish. Disabling the rule and disabling the result field are separate settings.

### Where to place a rule in a list of rules

Select the field and drag its ordinary rules into the order needed. On **Test supplier code**, put **Reset before supplier lookup** above **Test supplier code match**. Reversing them would erase a name just returned by the lookup.

Wait for the list to settle, save and reopen the field. If the order has not changed, check the [steps for reordering multiple rules](/platform/rules/general/multiple-rules/). Confirm there is just one enabled copy of each action before testing again.

On a **Submit** button with **Perform validation** enabled, validation runs first. If the conditions on a [Validate input](/platform/rules/form-actions/validate-input/) rule apply, execution ends. Moving a normal rule higher cannot make it run before validation.

![When a validation rule applies, execution stops before normal rules, saving or closing. Otherwise the rules run before configured save and close actions.](/images/rules-validation-stop.svg)

## Conditions

Open **Edit conditions** to decide **whether** a rule should run. Group related checks when you need more than one condition. A **Data source filter** has a different job. It decides **which records** a lookup should return. Keep the reset unconditional so it clears the old name even when the lookup is skipped.

## Custom rules

If your workspace has custom rules, check whether one already performs the action you need. A developer can build a reusable [rule widget](/low-code/rule-widget/) for an action the standard categories do not cover.

### What's next  ![Idea icon](/images/18.png)

- [Map the supplier name and handle errors](/platform/rules/general/mappings/).
- [Test the order of multiple rules](/platform/rules/general/multiple-rules/).
- [Add and group conditions](/platform/rules/general/conditions/).
- [Step through the rules in preview](/troubleshooting/rule-debugger/).
