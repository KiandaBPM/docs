---
title: "Build the approval inbox and trace a decision"
linkTitle: "8. Build the approval inbox"
weight: 8
typora-root-url: ..\..\static
description: "Use SQL views to list open review tasks and previous decisions. Trace Packaging film from parallel reviews to Quality Assurance by TaskID and RevisionID."
---

When someone returns to work tomorrow, the app needs to know what is waiting for them. In this example **SQL holds the assignments**. One material can have several revisions, several reviewers and several rounds. The key that identifies a reviewer’s work is **TaskID**.

Start with read-only pages. You can learn the review pattern from the seeded records without sending a message or approving anything.

## Create PLM > Material approvals

1. [Create a page](/platform/pages/) called **Material approvals**. Choose **PLM** under **Group** and restrict **Visible to** to your pilot team.
2. Add a **List** widget. Give it the title **Pending material reviews**. Set **Data from > Data source** and select **Kianda PLM Pilot > your database > Views > dbo.vwApprovalInbox**.
3. Under **Design fields**, choose `MaterialCode`, `MaterialName`, `RevisionNumber`, `Department`, `ReviewRound` and `TaskID`. Add `AssignedTo` and `DueDate` if you want to compare assignments. Include `RevisionID` for a later drill-down. Hide technical columns once you have checked them.
4. Turn off add and delete actions. Save the page and check the fresh pilot. The unfiltered view has **12 pending tasks**. Find `MAT-00124`. Expect **one** row for revision **2**, **Quality Assurance**. Note its `TaskID`.

The view includes pending tasks for revisions **Under review** that have no decision yet. Two reviewers on one revision can legitimately create two rows. Grouping by material alone would hide someone’s assignment.

## Explain how the film got here

Add a second [List](/platform/pages/list/) called **Review history** on your practice page. Select **dbo.vwApprovalHistory**. For this exercise, set **Data source filter** to `MaterialCode` **Equals** `MAT-00124`. Show `RevisionNumber`, `ReviewRound`, `Department`, `Decision`, `Comments`, `DecidedBy`, `DecisionDate` and `TaskID`. Sort by decision date. Compare it with the pending task.

| Film revision | Decisions already recorded | Outstanding |
| --- | --- | --- |
| 1 | Commercial, R&D and Quality Assurance approved | None |
| 2 | Commercial and R&D approved | Quality Assurance |

That explains all five decisions. The **Commercial** and **R&D** reviewers can work in parallel. In this example, **Quality Assurance** follows both. The earlier Quality decision cannot approve the new specification. In a reusable history view, replace the fixed example filter with a selected material or revision key and retest it.

## Open the right task

For a read-only review form, repeat the [custom column pattern](/build-with-sql/materials-page/). Create a separate design, for example **PLM Review**, with the default save and submit actions removed. Confirm its new-form address using a Link widget in your practice area. If the ID is `plm-review`, a custom column could contain this template.

```html
{{#if row.properties.TaskID}}
  <a href="/forms/plm-review?isNew=1&amp;taskId={{row.properties.TaskID}}">Review</a>
{{/if}}
```

1. Capture `QueryString('taskId')` in a hidden **Requested task ID** field on load. Apply the same [numeric check](/build-with-sql/load-material/) as for a material.
2. Use **Find items** on the authorised inbox, filtered by `TaskID` **Equals** **Requested task ID**. Map the returned `TaskID`, `RevisionID`, `MaterialID`, `Department` and `ReviewRound` into separate read-only fields. If the task is absent, show **This review is no longer available** and stop.
3. Read **dbo.vwMaterialRevisions** and **dbo.Specifications** using the **returned RevisionID**. Compare the proposal with **dbo.vwReleasedMaterials** filtered by the **returned MaterialID**. For this task the proposal is **55 µm** and the current film is **60 µm**.

## Before calling it My approvals

The example assignments use `example.invalid` addresses. Keep email disabled. Map assignments to real test identities in a separate test dataset. Match `AssignedTo` to a trusted value for the signed-in person. Check [connection users and server-side filtering](/platform/connectors/connection-security/) for the chosen resource and operation.

A page filter can make a short list convenient. The service that reads and acts on a task must also enforce the assignment. Test the direct link as another reviewer and after the task has been completed. Neither visit should allow a decision. If the connector cannot enforce the required restrictions, keep the page restricted to the test team and use an authorised service before wider rollout.

[Next, decide when the new revision can reach Production](/build-with-sql/release/).
