---
title: "Decide which revision Production can use"
linkTitle: "9. Review and release"
weight: 9
typora-root-url: ..\..\static
description: "Separate a reviewer’s decision from a release. Try the film change, build a released-only page and plan how to handle rejected changes and simultaneous decisions."
---

Imagine a Quality reviewer approves the 55 µm film. The supporting document check is still in progress. Should the production line switch? In this example it must wait. A department’s decision, a safety assessment and a release are different events.

## Try the release decision

Try approving before you finish the safety work. Then complete the checks and try releasing again. Choose **Request changes** to see a different outcome. This exercise runs in your browser and leaves the database alone.

{{< plm-lab "review" >}}

The release conditions here are an **example policy**. Agree on the actual checks with the team that owns the product. The pilot scripts seed records and define views and constraints. They do not automatically route a review, decide whether an action is blocking or release a revision.

## Give Production a separate page

1. Add **Released materials** to the **PLM** [page group](/platform/pages/). Choose a read-only **List > Data from > Data source** and select **dbo.vwReleasedMaterials**.
2. Include `MaterialCode`, `MaterialName`, `RevisionNumber`, `RevisionID`, `UnitOfMeasure` and `DocumentRef`. Omit internal cost fields if the audience does not need them. Turn off add and delete actions.
3. Save and find **Packaging film**. Of the 50 starting materials only **37** have releases. The film should appear once, at **revision 1**, even though the [editor](/build-with-sql/revisions/) also shows revision 2.
4. For a specification detail, use the `RevisionID` returned by this released view to look up `dbo.Specifications`. Confirm **Thickness = 60 µm**. Do not select the largest revision number. If there is no released row, show **No released specification**.

A change to the shared material name or unit affects both versions. If your organisation also approves changes to those values, store them with the revision before relying on this model for historical reporting.

## Plan the decision write

The [approval inbox](/build-with-sql/approvals/) and released page work with the supplied views. The following is a design for extending the pilot. Establish a trusted operation for multi-table changes before enabling a real **Approve** button.

| Event | Database changes to perform together |
| --- | --- |
| Submit a draft | Check the revision and its required data. Change `MaterialRevisions.Status` to **Under review**. Create a pending `ApprovalTasks` row for each of Commercial and R&D with the same `RevisionID` and `ReviewRound`. |
| Record a decision | Recheck the authenticated actor, assignment, pending task, current round and revision status. Insert one `ApprovalDecisions` row with `TaskID`, `Decision`, `Comments` and trusted `DecidedBy`. Set that task to **Completed**. |
| Both first reviews approve | Create one pending Quality Assurance task for that revision and round. Recheck both decisions under the same concurrency controls. |
| Request changes | Mark the revision **Changes requested**. Cancel remaining pending tasks for that round. Keep decisions. When resubmitted, allocate a new `ReviewRound` with new tasks. |
| Reject the proposal | Set the revision to **Rejected** and cancel remaining pending tasks. Keep the existing release in use. |
| Release an approved proposal | Recheck all required approvals in the current round, the safety review and any blocking actions. Mark the old release **Superseded** before marking the selected revision **Released**. Commit both changes together. |

Use **Create item** and **Update item** for individual writes such as adding a practice action or updating a reference. A sequence of separate rules can leave one successful write behind if the next fails. For the grouped changes above, use a server-side operation that can authorise the caller, check the current state and commit or roll back the whole change in one transaction. If a button calls that operation, refresh from the views after confirmation. Send notifications only for committed work.

## Test a repeated decision

The schema allows one decision per task, one task per department per revision and round, and at most one released revision per material. Those constraints alone cannot decide who may approve or whether all checks passed.

In an isolated test of your extension, open a pending task twice. Complete it in the first tab. The second tab should report that the task is no longer pending. Expect one history row for that task, no duplicate next-stage task and no second notification. Run check 6 in `03_Check_Pilot.sql`. An empty result means the task/decision pairs passed that check. Verify the release and the safety status separately.

[Next, practise a controlled deletion](/build-with-sql/delete-material/) or [run the acceptance checks](/build-with-sql/checks/).
