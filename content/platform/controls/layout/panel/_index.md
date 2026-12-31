---
title: "Panel layout control"
typora-root-url: ..\..\..\..\..\static
---

A **Panel** groups controls into a section of a form. Add the Panel first, then select it before inserting the fields that belong together. The Panel sets the space available to the section, and each field has its own width within it.

Use multiple Panels to organise one task. If a section needs its own owner or a separate submission, consider a separate form. A Richtext heading placed above a Panel is a separate control, so include both when moving or hiding the section.

**Example — group equipment and access details**

On an equipment request, **Asset code** and **Location** describe the equipment. **Access notes** tell the person visiting the site how to get in. Put those details in two separate cards, each with a blue heading above it.

![Desktop preview with Equipment details above the asset code and location, then Site access above the access notes.](/images/layout-guide-sections.jpg)

*The blue headings are Richtext controls. The white cards are Panels. The [asset prompt](/platform/controls/layout/richtext/#include-a-value-from-the-form) and [View instructions button](/platform/controls/layout/dialog/#open-the-dialog-from-a-button) are optional.*

## How to get started

In **Administration** > [Designer](/platform/designer/), open a test process you can edit. You need **Administrator** or **Design business process** access. Select the form that will hold both sections. This example calls it **Request**.

### Build two sections on one form

1. Select **Request** and choose **Controls** > **Layout** > [Richtext](/platform/controls/layout/richtext/). Give the field the **Title** `Equipment heading`. Type `Equipment details` in the **Richtext** editor. This is what the reader will see.
2. Enter `section-title` in **Custom CSS class name**. Under **Colour scheme**, select the dark blue swatch. Select **OK**. Leave **Show title** clear.
3. Select **Request** again. Choose **Controls** > **Layout** > **Panel**. Select the new panel by its handle, choose the pencil and enter `Equipment details` as its **Title**.
4. Enter `panel-card` in **Custom CSS class name**. Keep **Card design?** at **No**, set **layout columns** to **12** and use the white **Colour scheme**. Select **OK**. Leave **Show title** clear on the panel too.
5. Select the **Equipment details** panel. Add **Asset code** and **Location** using **Controls** > **Input** > [Text box](/platform/controls/input/textbox/). Use each box's pencil to set its **Title** and check **Name (Unique)**. Name the first box `assetCode` for the prompt example. Select the panel again before adding the second box.
6. **Return to Request**. Repeat steps 1–4 with `Access heading` as the Richtext title and `Site access` as both the editor text and panel title. Select this new panel and add an **Access notes** text box.

![The Panel editor shows panel-card, Card design set to No, 12 columns and the white colour selected.](/images/layout-guide-panel.jpg)

*Enter each class without a leading dot. The panel's separate **Card design?** option lets you set corner radii yourself. The example uses the existing class for the rounded card.*

### Check which fields belong to the panel

Select the outer handle on the white card. **Field type** should say **Panel**. Each input has its own handle inside the card. The blue strip has a separate handle above it.

![In Designer the selected white panel surrounds the two inputs, prompt and button. The Equipment details heading has its own handle above the panel.](/images/layout-guide-designer.jpg)

If **Site access** appears inside the first card, select the misplaced Richtext field, choose **Move** > **Move Before**, select the **Site access** panel itself and confirm with **OK**. If the second panel is inside the first as well, move that panel **after** the first panel before moving the heading.

### Fit the fields on a phone

Select each control and use **Layout** in [Field properties](/platform/controls/properties/#field-properties). Expand the arrow to set **Mobile Layout**. Each width is a share of the space in the control's own container.

| Control | Layout | Mobile Layout |
| --- | --- | --- |
| Each heading and each panel | 12 | 12 |
| Asset code | 6 | 12 |
| Location | 6 | 12 |
| Access notes | 12 | 12 |

Select **Save** in Designer, then **Run**. In **Desktop preview**, the first two boxes should share a row. In **Mobile preview**, **Location** should follow **Asset code** on its own line. Scroll past **Site access** and check that you can reach **Access notes**. Check **Tablet preview** too.

![Mobile preview shows Asset code above Location in one white card, then the blue Site access heading.](/images/layout-guide-mobile.jpg)

*If the two boxes are still cramped, check the width of each text box. Widening the panel alone leaves the boxes at their existing widths.*

### How to edit, move and delete Panels

#### How to edit a Panel

Select the panel's handle and choose the pencil. Check **Title** and **Name (Unique)** before changing settings. Use **OK** to apply your changes or **Close** to leave the editor. For a simple section without a separate Richtext heading, select **Show title** on the panel. **Help text** supplies guidance beside a visible title.

To set your own corner sizes, choose **Yes** for **Card design?**. Enter one radius in pixels for all corners or choose individual corners and enter four values.

![Individual corner settings let you set each radius in pixels.](/images/card-design-individual-pixels.jpg)

#### How to add fields to a Panel

Select the panel before choosing a control. For example, select **Site access** before adding a text box for **Gate number**. An input next to the card may look correctly aligned on desktop but stay behind when you move the panel. Check the boundary in Designer.

Use a [Table](/platform/controls/input/table/) if users need to add a row for each of several assets. Use separate panels for distinct parts of one request.

#### How to move a Panel

Drag the panel by its handle or use **Move** and choose a destination. Its contents move together. Move the separate heading immediately before the panel, then check the order in **Run**.

#### How to delete a Panel

**Deleting a panel removes every field inside it.** Move out any fields you want to keep. Check rules and references, select the panel's bin and confirm with **OK**. Choose **Cancel** to keep it. A heading outside the panel needs separate attention.

### How to edit Panel Field properties

Select the panel to check its **Title**, **Show title**, **Visible** and **Layout**. If a [visibility rule](/platform/rules/workflow/hide-or-disable/) controls a whole section, include both the heading and the panel in its **Show** and **Hide** actions. Test both outcomes so a heading never appears above an empty space.

For restricted sections, open the panel's pencil editor and choose **Enable panel security** > **Yes**. Select **Add security** and choose who should see the panel.

| Field security | Who can see the panel |
| --- | --- |
| **User or group** | The people or groups you select |
| **User picker field** | The people selected in that field on the record |
| **Form owner(s)** | The owners of the form you select |

![Panel visibility includes User or group, User picker field and Form owner(s), with a separate Allow anonymous link setting.](/images/panel-add-security.jpg)

Check **Allow anonymous link** separately if the form has an [anonymous link](/platform/rules/communications/anonymous-form-link/). A heading outside the panel can still reveal the topic. Use a neutral heading or the panel's own title and test with each intended audience. Check access to the process and records separately.

### Saving changes and version history

Choose **Save** in Designer to save the design. You can check the layout in **Run** without saving or submitting a record. Use [Version History](/platform/designer/#version-history) to review earlier designs before reverting.
