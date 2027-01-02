---
title: "Show Safety and Actions alongside General"
linkTitle: "6. Add Safety and Actions"
weight: 6
typora-root-url: ..\..\static
description: "Group three forms with Activate with. Use two filtered Find items rules to show revision safety reviews and material actions in read-only tables."
---

The buyer checking a material needs to know whether a review is outstanding and what someone still has to do. Use **Activate with** when the same person needs to switch between those details during one visit. A separate approval stage would have a different trigger and owner.

Start with [General and its returned Material ID](/build-with-sql/load-material/). Each tab will read SQL with the same material key. **Activate with** makes the forms available together. The data rules load their rows.

## Put three forms in one group

1. Open **PLM Material** in Designer. Select **Add form**. Set **Title** to **Safety** and **Activate with** to **General**. Confirm with **OK**.
2. Repeat for **Actions**, also activating it with **General**. Check [owners and display modes](/platform/designer/forms/) so the test user can see both tabs as soon as the editor opens.
3. On the two new forms remove any default Save and Submit buttons and their rules. Leave only **Close** with the close action. Keep the material write button on **General**.
4. On **Safety**, choose **Input > Table**. Name it **Revision safety reviews**. On **Actions**, add **Material actions**. For both, set **Enable adding rows**, **Enable removing rows** and **Add first row onload** to **No**. Clear **Enabled** to make the tables read-only.
5. Rename the two initial text columns in each [Table](/platform/controls/input/table/). Select the table and add a **Text box** for each further column. Use the headings below.

## Fill the tables after the parent lookup

Return to the **process title > On load rules**. Add two **Data > Find items** rules after **Read the material link** and **Load the material**. Configure these shared settings for each rule.

| Setting | Value |
| --- | --- |
| **Edit conditions** | **General > Material ID Not blank** |
| **Select data source** | **Kianda PLM Pilot > your database > Views**, then the view for the tab |
| **Data source filter** | `MaterialID` **Equals** **General > Material ID**. Use the key returned by SQL. |
| **Map results to table** | **Yes**. Under **Select a table**, choose the matching table on the form. |
| **Existing rows behaviour** | **Override** for a fresh result set. **Append** can repeat rows on a second load. |
| **Max rows** | Allow multiple results. Use `50` for these small pilot queries. Leave server paging and offline cache off here. |

### Safety

Choose **dbo.vwMaterialRevisions** and **Safety > Revision safety reviews**. Map the following pairs in **Results mapping**.

| Table column | Returned column |
| --- | --- |
| Revision | `RevisionNumber` |
| Safety review | `SafetyReviewStatus` |
| Document reference | `DocumentRef` |
| Revision status | `Status` |

[![Safety shows revision 1 Reviewed and Released and revision 2 Pending and Under review, with different document references.](/images/plm-safety.jpg)](/images/plm-safety.jpg)

*For Packaging film, the first review belongs to revision 1. Its document cannot stand in for the pending review of revision 2.*

### Actions

Choose **dbo.vwMaterialActions** and **Actions > Material actions**. Map **Action** from `Title`, **Action status** from `Status` and **Due date** from `DueDate`. The sample text column displays the returned date and time. For a shorter display, use a date control and check its date format.

[![Actions shows the document check in progress and the check of both supplier references completed.](/images/plm-actions.jpg)](/images/plm-actions.jpg)

*The completed supplier check applies to the whole material. The document check applies to one revision. Filtering only by revision would drop the supplier check.*

## Check the group

Save and open `MAT-00124` from **Materials**. Switch tabs without submitting General. Expect two revisions and two actions in the fresh pilot. Then open the carton sleeve in a new form. Its tables should be empty until you add related records.

If either table has one row, check **Max rows** and **Map results to table**. If it has an extra empty row, check **Add first row onload**. On a new insert, the on-load queries have already run. Reopen the row from the register or add a refresh action that repeats the filtered reads. Clear old results before reusing a table for another material.

[Next, follow each revision to its specification and suppliers](/build-with-sql/revisions/).
