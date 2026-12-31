---
title: "Sub-Form control"
linkTitle: "Sub-Form"
description: "Display a child record on a form or link a Sub-Form to a table so each row is a separate record."
typora-root-url: ..\..\..\..\..\static
---

A **Sub-Form** displays a record from another process inside the form you are designing. The containing record is the **parent**. The linked record is the **child**. Use this control when an item needs its own record as well as a place in the parent form.

For repeating answers that only belong to the parent, consider a Table. For a separate record per row, link a Sub-Form to the Table.

**Example — keep separate certificate records**

A subcontractor supplies two insurance certificates with a pre-qualification questionnaire (PQQ). Each certificate needs its own expiry date and verification status. Display both child records inside the questionnaire. Changing a displayed certificate's status changes that certificate.

## Choose a layout

| What does the user need? | What to add |
| --- | --- |
| One certificate on the questionnaire | A **Sub-Form** on the parent form |
| A variable number of certificates, each with its own record | A [Table](/platform/controls/input/table/) linked to a **Sub-Form** |
| A list of values that belong only to the questionnaire | An ordinary **Table** with a field for each column |
| Answers from another form in the same process | A [Field group](/platform/controls/layout/field-group/) |

![The PQQ has two rows. The first displays certificate INS-101 and the second displays INS-202.](/images/subform-records.svg)

*The questionnaire holds the two rows together. Each reference identifies a different certificate.*

## Create the child process first

Use a test workspace where you have **Administrator** or **Design business process** access. In **Administration** > [Designer](/platform/designer/), create a process called **Subcontractor Certificate**. Add the following fields to its first form and save the design.

| Field in Subcontractor Certificate | Control | First example | Second example |
| --- | --- | --- | --- |
| Certificate type | [Text box](/platform/controls/input/textbox/) | Public liability | Employers’ liability |
| Reference | Text box | INS-101 | INS-202 |
| Expiry date | [Date](/platform/controls/input/date/) | 30 June 2027 | 31 December 2027 |
| Verification status | Text box | Pending | Pending |

These are sample fields and values. The references help you check which record you are viewing. Enter **Pending** as the starting value in this exercise. In a live process, restrict changes to verification details to authorised reviewers.

Create or open the parent process, **Subcontractor PQQ**. Use its **Insurance** form for this exercise. Choose **one** of the two setups below. Follow the [table setup](#use-a-sub-form-in-a-table) for the two-certificate approval exercise.

### Display one certificate

1. Select the **Insurance** form on the PQQ. Choose **Controls** > **Layout** > **Sub-Form**.
2. Enter a **Title**, for example `Certificates`. Check the generated **Name (Unique)**.
3. [Select the child process and fields](#select-the-child-process-and-fields), review the display settings and click **OK**. Save the parent design.

![New field dialog for a Sub-Form titled Certificates with the Select a process design button](/images/subform-new.jpg)

*Use Select a process design to choose the child process.*

### Use a Sub-Form in a table

1. On **Insurance**, choose **Controls** > **Input** > **Table**. Name the table `Certificates`. Set **Add row text** to `Add certificate` and **Enable adding rows** to **Yes**. Click **OK**.
2. Start with an empty table layout. On a new table, remove the default **Text 1** and **Text 2** fields. Use a fresh table if an existing one already contains fields you need.
3. Select the **table itself** by its title or drag handle. With the table selected, choose **Layout** > **Sub-Form**. Give the new field the title `Certificate`.
4. [Select the child process and fields](#select-the-child-process-and-fields). Review the display settings, then click **OK** in the Sub-Form dialog.
5. When Kianda asks whether to link the Sub-Form to the table, **confirm the link**. Save the parent design.

A certificate instance now takes the place of the ordinary row layout. Each new row represents another certificate. If you miss the link prompt, check that you selected the table before adding the Sub-Form. Placing the two controls next to one another leaves them separate.

### Select the child process and fields

Use these settings in either setup while the **New field - Sub-Form** dialog is open.

1. Click **Select a process design**. Under **Select a sub-form process**, choose **Subcontractor Certificate**.
2. Expand the child form and any panels with **+**. Select **Certificate type**, **Reference**, **Expiry date** and **Verification status**. The selected fields turn blue.
3. Under **Sub-Form fields overrides**, drag the fields into display order. Use the pencil to adjust **Field title** or **Layout** for this view. For example, put **Reference** first to help the approver distinguish similar certificates.
4. Click **Save Changes** to return to the Sub-Form settings. To change the selection later, edit the Sub-Form and use **Select Subcontractor Certificate fields to display**.

If a field is missing, check the selected process and expand the panel containing the field. The selection references existing child fields. You do not need matching text boxes on the PQQ.

### Choose how the child form opens

![Sub-Form settings with form tabs, footer buttons, edit display mode and cascade delete set to No and the default form left blank](/images/subform-options.jpg)

*Leave Default form to display empty to open the child record's current form. Choose a particular form if reviewers should always start there.*

Keep **Show form tabs**, **Show form footer buttons** and **Allow edit display mode** at **No** for this exercise. Use the first two options to show the child form's tabs or footer buttons when the user needs them.

> **Check before enabling cascade deletion.** With **Cascade delete child records** set to **Yes**, deleting a parent also deletes all its related child records. Leave it at **No** for certificates that must remain available independently.

Expand **Sub-Form buttons** to change the labels users see. For example, you can rename **Edit record** to **Edit certificate**. Keep the labels shown here to follow the exercise.

![Sub-Form buttons showing Edit record, Save and close, and Close as the three dialog labels](/images/subform-labels.jpg)

*The dialog's OK button is labelled Save & close. The parent still needs to be saved.*

## Save and check the certificates

Use fictional records in a test process. Saving or submitting in Preview can create records. For end-user testing, publish the test designs and check the test account's access to both processes.

1. Start a test PQQ. In the table version, use the first row or add one if the table is empty. Enter the details for **INS-101**. If you use **Edit record**, select **Save & close** to return to the PQQ.
2. In the table version, select **Add certificate** to create a second row and enter **INS-202**. Check the different expiry dates before continuing.
3. **Save the PQQ as a draft**. Kianda saves the child records only when the parent is saved, either as a draft or on submission. Closing a child dialog alone does not save a separate certificate record.
4. Reopen the PQQ. Check each reference, expiry date and **Pending** status. With access to the child process, check the same references in **Subcontractor Certificate**. Expect one record for the standalone setup and two for the table.

### What's next  ![Idea icon](/images/18.png)

Use [Set subform field](/platform/rules/data/set-subform-field/) to mark both certificates as **Verified** when the approver accepts the complete set.
