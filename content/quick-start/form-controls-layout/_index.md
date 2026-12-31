---
title: "Forms and controls"
linkTitle: "1. Build the form"
description: "Create a purchase request in Designer. Add a text box and a number, then test the layout on desktop and mobile."
weight: 1
typora-root-url: ..\..\..\static
---

[Quick start](/quick-start/) · **Step 1 of 4** · Next [Supplier choices](/quick-start/connect-your-data/)

<a id="1-introduction"></a>

Build the first screen of a purchase request. A buyer should be able to describe an item, enter a cost and read both answers on a phone. You will see this working in **Run** before you publish anything.

A **process** defines the work. A **form** is one stage of that work. A **control** is something on the form, such as a text box or a button. Each time a buyer saves a new request, Kianda creates a separate **record** from the same design.

<a id="2-accessing-the-form-builder"></a>

## Create a practice design

1. In a practice workspace, open **Administration** (the cog) > **Designer** > **Add new process**. If Designer is missing, check for **Administrator** or **Design business process** access.
2. Enter `Practice purchase request` as the **Process title**. Check **Process ID (unique)**. If someone has used the suggested ID, give your copy a distinct title and ID. Use that copy throughout.
3. Enter `Check the supplier before submitting a purchase.` as the **Description**. Select **Save**.

![Add new process with the practice title, suggested ID practice-purchase-request and description.](/images/quick-start-add.jpg)

**Check the first form.** Select **form 1**. In **Form properties**, change **Title** to `Purchase request`. Open the pencil on the tab. For this exercise keep only your own test account under **Default owner(s)**, leave **Activate with** blank and use **Only this form** for **Submit mode**. Confirm with **OK**.

The [form owner](/platform/designer/forms/owners/) works on an active form. The administrators of a design manage the design itself. One test account can do both jobs here.

<a id="3-understanding-controls"></a>
<a id="4-adding-controls-to-a-form"></a>

## Add the item and cost

Select the **Purchase request** tab. Expand **Controls** > **Input**. Select a control to add it. Then select the new field on the canvas to see **Field properties**. Use the pencil for settings that are not in the properties pane.

![Designer toolbar and Input menu showing Text box, List and Number.](/images/quick-start-inputs.jpg)

1. Add a **Text box**. Set **Title** to `Item or service`, keep **Single line of text** and select **Required**. This gives the buyer room for a short description.
2. Select the form again and add a **Number**. Set **Title** to `Estimated cost (EUR)`. Open the pencil and use `estimatedCostEUR` for **Name (Unique)**. Set **Display format** to **Default** and **Decimal places** to `2`. Confirm with **OK** and select **Required**.

![Number settings with Default display format and two decimal places.](/images/number-unit-price.jpg)

A number lets you compare the cost with a threshold later. Use a text box for an identifier such as `0042`, where the leading zeros matter.

**Check the canvas.** The tab should still say **Purchase request**. If it says **Item or service**, you renamed the form. Restore the tab title, select the text box itself and check the heading says **Field properties**.

<a id="5-making-forms-mobile-responsive"></a>

## Fit both fields on a phone

Kianda divides the available row into 12 columns. Select each input in turn. Set **Layout** to **6**, expand the arrow and set **Mobile Layout** to **12**. The inputs share a row on desktop and each takes a full row on mobile.

![Layout diagram. Item and cost each occupy six columns on desktop and a full row of twelve on mobile.](/images/quick-start-widths.svg)

<a id="7-testing-your-form"></a>

1. Use **Save** in the **Designer toolbar**. If prompted, describe the change and select **Save comments**. Select **Run**.
2. Enter `Conference microphones` and `999.99`. Use your workspace's decimal separator. Move out of the cost field and check the amount still has two decimal places.
3. Switch between **Desktop**, **Tablet** and **Mobile**. On Mobile, can you read the entire item and reach the buttons without scrolling sideways?
4. Use the red **X** on the preview toolbar to return to Designer. Discard practice entries if asked.

![Preview toolbar with Mobile selected and the red exit button on the right.](/images/designer-guide-preview.jpg)

**Keep the design, discard the answers.** The toolbar **Save** stores your design. The **Save** and **Submit** buttons inside a running form can create a record, even in preview. Leave them alone for this step.

**If the fields still sit side by side**, check **Mobile Layout** on both inputs and reopen the saved preview. [Control properties](/platform/controls/properties/#put-two-fields-side-by-side-on-desktop) explains how a parent panel changes the available width.

<a id="quick-start"></a>

**Checkpoint** · One form, two required fields and a mobile layout. [Next, give the buyer two suppliers to choose from →](/quick-start/connect-your-data/)

<a id="6-advanced-control-configuration"></a>

## When your form needs more

Use **Input** to collect answers, **Layout** to group them and **Actions** to let people do something. Explore [Custom controls](/platform/controls/custom/) when the built-in options cannot provide the interaction you need.

- <span id="textbox-control"></span>[Text box](/platform/controls/input/textbox/) supports longer answers such as a business justification. <span id="number-control"></span>[Number](/platform/controls/input/number/) supports precision and currency display.
- <span id="list-control"></span>[List](/platform/controls/input/list/) offers known choices. <span id="toggle-control"></span>[Toggle](/platform/controls/input/toggle/) suits a yes or no answer. <span id="user-picker-control"></span>[User picker](/platform/controls/input/user-picker/) selects a person or group.
- <span id="date-control"></span>[Date](/platform/controls/input/date/) gives a needed-by date. <span id="file-control"></span>[File](/platform/controls/input/file-upload/) lets someone attach a quotation.
- <span id="table-control"></span>Use a [Table](/platform/controls/input/table/) for multiple purchase lines on one request. Use a [Sub-Form](/platform/controls/layout/subform/) for a separate, linked record with its own lifecycle.
- <span id="dialog-control"></span>A [Dialog](/platform/controls/layout/dialog/) can hold an occasional task. <span id="button-control"></span>A [Button](/platform/controls/actions/button/) can launch it or run a rule.

<a id="panel-control"></a>

**Optional design challenge.** For a longer form, place a [Richtext](/platform/controls/layout/richtext/) heading above a [Panel](/platform/controls/layout/panel/#build-two-sections-on-one-form). Give the heading the `section-title` class and a dark blue colour scheme. Give the panel `panel-card`, a white background and 12 columns. Keep **Card design?** at **No**. Put the related controls inside the panel. Repeat for the next section of the same task. Add a separate form when another person needs to act.
