---
title: "Richtext control"
typora-root-url: ..\..\..\..\..\static
---

Use **Richtext** to show a heading, instructions or a message that includes a value from the form. If the person filling in the form needs to **write** a formatted answer, use a [Text box](/platform/controls/input/textbox/) in **Rich text** mode.

The field **Title** identifies the control in Designer. The editor contains the words and formatting you want people to see. If the editor already contains the heading, leave **Show title** clear to avoid displaying it twice.

## How to get started

Open a test process you can edit in **Administration** > [Designer](/platform/designer/). You need **Administrator** or **Design business process** access. On the **Request** form, add a blue **Equipment details** heading above the fields it introduces.

### Add a blue section heading

1. Select the **form**. Choose **Controls** > **Layout** > **Richtext**.
2. Enter `Equipment heading` in **Title** and check **Name (Unique)**. This title helps you find the control in Designer.
3. Enter `section-title` in **Custom CSS class name**, without a leading dot. Type `Equipment details` in the **Richtext** editor.
4. Under **Colour scheme**, select the dark blue swatch at the left. Choose **OK**. In **Field properties**, leave **Show title** clear and set **Layout** to **12**.

![The Richtext editor shows the section-title class, Equipment details in the body and the first dark blue colour swatch selected.](/images/layout-guide-heading.jpg)

*The class styles the heading. **Colour scheme** sets the background of the strip. The toolbar colour tool formats selected text.*

### Add the panel and repeat the section

1. Select the **form** again and add a [Panel](/platform/controls/layout/panel/#build-two-sections-on-one-form) below the heading. Use `panel-card` on the panel, keep its white background and leave **Show title** clear.
2. Select the panel to add **Asset code** and **Location**. Return to the form to add the next heading, **Site access**, followed by its own panel for **Access notes**.

![Two blue headings on the same form. Each heading sits above its own white panel.](/images/layout-guide-sections.jpg)

*The two headings use the same class and colour. Give each control its own name so you can select the right one in a rule.*

### Include a value from the form

An instruction under **Asset code** can repeat the code as the user types. This time, select the **Equipment details panel** so the prompt sits inside the card.

1. Select the **Asset code** text box and check **Name (Unique)** in its pencil editor. In this example the name is `assetCode`. Close the editor.
2. Select the panel and add another **Richtext** control. Give it the title `Equipment summary`. Leave **Show title** off and use the plain background.
3. Type `Check the asset tag` followed by a space in the editor. Insert the field reference using the ellipsis and [Expression builder](/platform/rules/general/expression-builder/). Select **Asset code** under **Request**. For this field name, the complete line is `Check the asset tag [assetCode]`.

![The Richtext editor contains the words Check the asset tag followed by the field reference in square brackets.](/images/layout-guide-token.jpg)

Confirm with **OK**, save the design and select **Run**. Start with **Asset code** blank. Enter `P-104`, then replace it with `P-105` and leave the box.

![Asset code contains P-105 and the text below it reads Check the asset tag P-105.](/images/layout-guide-prompt.jpg)

*With an empty box, the prompt still reads “Check the asset tag”. Choose wording that makes sense before anyone has entered a value.*

### Format longer instructions

Use a heading style to introduce a section, a numbered list for steps and a bulleted list for choices. Select a phrase before changing its emphasis, font, size or colour. The toolbar also lets you insert a table or add a link. **Select a picture** opens file storage. Choose an image the intended readers can access. **Code View** lets you inspect the HTML. **Help** lists keyboard shortcuts.

For instructions that only some people need, put the Richtext inside a [Dialog](/platform/controls/layout/dialog/) opened by a button. Keep instructions everyone needs beside the relevant field.

### How to edit, move and delete Richtext fields

Select the field's handle, then the pencil. Change the **Richtext** body to update what readers see. Choose **OK** to apply your changes or **Close** to leave the editor.

If the heading is inside the white card, select the heading and choose **Move** > **Move Before**. Choose the **panel** as the destination and select **OK**. Choosing the first input places the heading inside the panel. You can also drag the heading by its handle.

![Move field for Equipment heading with Move Before selected and the Equipment details panel on Request as the destination.](/images/layout-guide-move.jpg)

To remove the heading, select its bin and confirm with **OK** or choose **Cancel**. Check any rules that refer to the heading. A separate panel remains in place.

### How to preview your Richtext field

Save the design and choose **Run**. Compare **Desktop preview**, **Tablet preview** and **Mobile preview**. Each heading should appear once, immediately above the right card. Check the contrast and try a longer value in the prompt.

| What you see | What to check |
| --- | --- |
| A blank strip or only the Designer title | Put the words in the **Richtext** body. |
| Two labels above the same inputs | Clear **Show title** on both the Richtext and the Panel. Keep the text in the editor. |
| A heading with no blue background | Choose the blue **Colour scheme** below the editor. Check `section-title` in **Custom CSS class name** and any workspace [CSS overrides](/low-code/global-css/). |
| The prompt shows the wrong value | Check the field name and select the source again in the expression builder. |

## How to edit Richtext field properties

Select the heading to open [Field properties](/platform/controls/properties/#field-properties). **Visible** controls the whole Richtext field. **Show title** controls its extra label. Keep the heading and the panel the same width. If a rule hides the section, include both controls in the rule.

### Saving changes and version history

Choose **Save** in Designer. Use [Version History](/platform/designer/#version-history) to review earlier designs.

### What's next  ![Idea icon](/images/18.png)

[Show the same asset code on a review form](/platform/controls/layout/field-group/) and see what happens if the reviewer changes it.
