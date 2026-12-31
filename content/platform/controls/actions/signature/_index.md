---
title: "Signature control"
linkTitle: "Signature control"
typora-root-url: ..\..\..\..\..\static
---

A **Signature** control captures a signature on a form. Choose the signing options that suit the people completing the form, then decide when they should sign and how the record will be saved. If signing is part of an approval, configure the approval action and its rules separately.

**Example — sign twice during an inspection**

An inspector signs the inspection after reviewing the notes and photo. When the same person signs a second field, Kianda can offer the drawing they used last time. **Auto save signature** remembers that drawing. The signing dialog still opens, and the inspector decides whether to use it.

## How to get started

Open a new test process in **Administration** > **Designer** with **Administrator** or **Design business process** access. For this exercise, the same test user signs two separate fields. Use a simple shape in place of a personal signature.

1. Select the inspection form and the area below the photo. If you are starting with a blank form, select the form itself. Choose **Controls** > **Actions** > **Signature**.
2. Enter `Inspector signature` for **Title** and check **Name (Unique)**, for example `inspectorSignature`. Under **Help text**, enter `Check the photo and notes before signing.`
3. Under **Signature Appearance**, try a pad height of **100** pixels, thickness of **2** pixels and a dark colour. Check the result on the smallest device your inspectors use.
4. Under **Behavior & Options**, set **Hide default signature tab** to **No** and **Auto save signature** to **Yes**. Set **Hide sign by textbox** to **Yes** for this example. Leave **Require user authentication** off for the drawing exercise in your isolated test process.
5. Under **Button Customization**, set **Start signing button text** to `Sign inspection` and **Re-Sign button text** to `Sign again`. Enter `Confirm signature` for **Sign dialog button text**. Select **OK**.
6. Add a second Signature called **Handover signature** with the same options. Leave the button labels at their defaults, including **Start Signing**. Save the design.

![Button Customization with Sign inspection and Sign again. The dialog button text box still shows its OK placeholder.](/images/action-guide-labels.jpg)

*Enter Confirm signature in the last text box to distinguish signing from submitting the inspection. You can also choose an icon, colour and button style.*

### Try the same drawing in two fields

1. Choose **Run** in the test design. Select **Sign inspection** and open **Draw or Upload**. Draw a V on the pad. Use **Clear** to try again, or **Upload handwritten signature** to choose a file.
2. Choose **Confirm signature**. The first field now offers **Sign again**. Use that button to replace the signature in that field.

![Inspector signature dialog with Draw or Upload selected, a V-shaped test mark, Clear and Confirm signature.](/images/action-guide-draw.jpg)

*The first drawing is ready to confirm. Clear removes the current drawing so you can start again.*

3. Select **Start Signing** on **Handover signature**. Wait for the **Signature** tab to load. It offers the V from the first field. The second field still needs confirmation.
4. Choose **Ok** to accept the proposed mark, or **Draw or Upload** to provide another one. To remove the remembered drawing, select **Reset** and confirm **OK** in **Reset signature**. The generated name returns on the **Signature** tab.

![A different field, Handover signature, opens on the Signature tab with the previous V, a Reset button and an Ok button.](/images/action-guide-reuse.jpg)

*The same user opened a new field. Reset changes the drawing offered for reuse. The first field still has its own Sign again button.*

If you see a generated name instead of the drawing, check that the first drawing was confirmed in a running form. Opening a signing dialog on the Designer canvas lets you inspect the controls. Use the process preview to test reuse.

### Choose how people sign

| In Behavior & Options | What to check |
| --- | --- |
| **Hide default signature tab** | **Yes** hides the generated signature and leaves **Draw or Upload**. It also hides **Auto save signature**. |
| **Auto save signature** | Choose **Yes** to remember a drawn signature for the next signing. Choose **No** if you do not want this field to save a new drawing for reuse. Keep a separate action to save the record. |
| **Show username & signing time** | Choose **Yes** to display the Kianda username and the time of signing. Check the account's local time settings. |
| **Require user authentication** | Choose **Yes** to require authentication when signing. This reveals **Authenticate via SSO**. Use **Yes** for configured single sign-on or **No** for a credentials prompt. Test with the intended sign-in method. |
| **Hide sign by textbox** | Choose **No** to show the **Sign by** name. Choosing **Yes** also hides **Allow override sign by**. |
| **Allow override sign by** | Choose **Yes** to allow the displayed name to change. **Default title of sign by** then lets you pick a source, such as a [User picker](/platform/controls/input/user-picker/). |

![With Hide default signature tab set to Yes, Auto save signature is absent. Allow override sign by reveals Default title of sign by.](/images/action-guide-override.jpg)

*This alternative configuration allows an editable name and requires a drawing or upload. Use authentication to check who is signing.*

If the inspector and a reviewer must each sign, give each person a separate field on the appropriate form. Check [form ownership](/platform/designer/forms/owners/) for both stages. Changing the **Sign by** text does not authenticate a different person.

### How to edit, move and delete Signature fields

Select the field by its handle and use the pencil to edit the options. Choose **OK** to apply them. Move the field by dragging the handle. Before using the bin and confirming **OK**, check for rules and reports that refer to this sign-off.

### How to view and edit Signature field properties

Select the field and check **Show title** to make it clear which signature is being requested. Use **Required** if the stage needs a signature before submission. Check **Visible**, **Enabled** and **Layout**. Make sure a required field is available to the person expected to sign.

### Saving changes and version history

Save in Designer. Use **Design Version History** to revisit an earlier design. In an isolated test, sign and save a draft with [Save form](/platform/rules/form-actions/save-form/). Reopen the record to check the signed field. Use [Submit form](/platform/rules/form-actions/submit-form/) when the stage is complete, followed by **Save form** to store the change.

### What's next  ![Idea icon](/images/18.png)

[Configure the handover button](/platform/controls/actions/button/) and check that an incomplete inspection stays open when validation fails.
