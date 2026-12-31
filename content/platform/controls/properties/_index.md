---
title: "Control properties"
weight: 1
typora-root-url: ..\..\..\..\static
---

The right-hand pane in [Designer](/platform/designer/) changes with your selection. To change the width of **Asset code**, for example, select the text box itself. Selecting the surrounding panel changes the width of the whole card.

Open a test process in **Administration** > **Designer** with **Administrator** or **Design business process** access. Start by checking the heading in the right-hand pane.

| To change… | Select… | Check for… |
| --- | --- | --- |
| The width of the entire process | The process when you open the design | **Process properties** |
| The Request tab or its information area | The **Request** form | **Form properties** |
| A white card and all the space available to its inputs | The panel's outer handle | **Field properties** with **Field type** set to **Panel** |
| One input inside the card | The input's own handle | **Field properties** with **Field type** set to **Text box** |
| The wording in a blue heading | The [Richtext](/platform/controls/layout/richtext/) above the panel, then its pencil | The **Richtext** editor |

## Process properties

When you open a design, check **Title** and **Page Layout**. Use **Wide** ![Outward arrows](/images/wide-resized.png) or **Narrow** ![Inward arrows](/images/narrow-resized.png) to change the space available to the process. Use [field widths](#field-properties) if you only need to rearrange controls inside one section.

## Form properties

Select the form tab, for example **Request**. Expand **Form properties** if the section is closed.

![Form properties for Request with Visible selected, Show info clear and Form submit rules below.](/images/layout-guide-form.jpg)

- **Title** identifies the form. To change a section heading in the form, select its Richtext field instead.
- **Visible** controls whether the form appears. Check the workflow and ownership as well if a person cannot use it.
- **Show info** displays details at the bottom of the form, such as the owner, design version and start or completion information.

**Form submit rules** belong to this form. To check a rule that opens help when someone selects **View instructions**, select the [button](/platform/controls/layout/dialog/#open-the-dialog-from-a-button) and expand its **Rules**.

## Field properties

Select a field by its label or handle. Check **Field type** and **Title** before making changes. The available settings depend on the control.

| Setting | What to check in the running form |
| --- | --- |
| **Show title** | Does the field need a label? A [Richtext heading above a panel](/platform/controls/layout/panel/#build-two-sections-on-one-form) already supplies the section title. Leave both extra titles off and keep the input labels visible. |
| **Required** | A mandatory input has an asterisk. Check the [button's validation settings](/platform/controls/actions/button/#decide-when-to-submit-and-close) before relying on the check. |
| **Enabled** | Can the intended person change the answer? Clear this for a value they should only read. |
| **Visible** | Should the field appear at this point? If a rule changes visibility, try both outcomes. |
| **Layout** | How much of the available row should this field use? Expand the arrow to check **Mobile Layout** separately. |

Use the pencil for settings specific to the control, including **Custom CSS class name**. For a blue heading above a white card, put `section-title` on the Richtext and choose its blue **Colour scheme**. Put `panel-card` on the Panel. The width bars set how much space each control uses.

### Put two fields side by side on desktop

1. Place **Asset code** and **Location** inside a 12-column **Equipment details** panel.
2. Select **Asset code**. On the **Layout** bar choose **6**. Expand the layout options and choose **12** on **Mobile Layout**.
3. Repeat for **Location**. Keep the panel at **12** on both bars.

![Field properties for the Asset code text box. Layout uses 6 columns and Mobile Layout uses 12.](/images/layout-guide-widths.jpg)

*Each field uses half the card on desktop. In Mobile preview, each uses a full row. If the whole card shrinks, check the selected field type and restore the panel to 12.*

## Saving changes and version history

Select **Save** in Designer and choose **Run**. Compare **Desktop preview**, **Tablet preview** and **Mobile preview**. Use fictional data and exit the preview without saving or submitting the form to avoid creating a record. Use [Version History](/platform/designer/#version-history) to review earlier designs before reverting.
