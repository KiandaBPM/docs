---
title: "Link a lab request to one material revision"
linkTitle: "4. Link a SQL revision"
weight: 4
typora-root-url: ..\..\..\..\static
description: "Extend the PLM materials app with a Laboratory tab. Load a revision by key, keep test requests separate and plan how to reopen them."
---

Two films in the [materials app](/build-with-sql/) share one material code. Revision 1 is released at **60 µm**. Revision 2 is under review at **55 µm**. A tensile test on the thinner film belongs to revision 2 even if someone changes which revision appears first in the register.

This optional extension uses the pilot's existing read view and the [laboratory form](/platform/connectors/rest/laboratory-request/). The four REST calls were tested on a separate practice form. The integrated tab and a permanent link to a lab system are design steps for your own app. The SQL pilot does not include a laboratory table.

## Keep the keys separate

| Value | What it identifies | Where to use it |
| --- | --- | --- |
| `MaterialID` | One material across all revisions | Filter the revision choices for the open material. |
| `RevisionID` | A particular revision row | Identify the revision inside the PLM database. |
| `MaterialCode` and `RevisionNumber` | The business reference, such as `MAT-00124` and `2` | Display it to Quality. Use these two fictional values in the practice request. |
| Lab request ID | One test ordered from the lab | Address the specific test for a read or a change. |

A second test on revision 2 has its own lab ID. Storing one lab ID on the material would lose that distinction.

## Add a Laboratory tab

Work in a training copy of **PLM Material**. Use only a fictional pilot database. For other data, use a private, approved laboratory service with its own access controls. Never connect live material data to the public example.

1. Use the [General, Safety and Actions pattern](/build-with-sql/safety-actions/). Choose **Add form**, name it **Laboratory** and set **Activate with** to **General**. Remove the new form's default Save and Submit actions. Keep the existing material buttons on General unchanged.
2. Add **Choose revision** as a [List](/platform/controls/input/list/). Select **Kianda PLM Pilot > your database > Views > dbo.vwMaterialRevisions**. Filter `MaterialID` **Equals** **General > Material ID**, the key [returned by SQL](/build-with-sql/load-material/#2-read-the-row). Display `RevisionNumber` and store `RevisionID` as the value. Leave the initial selection empty.
3. Create separate read-only fields **Verified revision ID**, **Lab material code** and **Lab revision number**. Prefix the laboratory controls' unique names to avoid collisions with fields on other forms. Add the other request inputs and the three response and path fields from [the practice form](/platform/connectors/rest/laboratory-request/#build-a-test-form).
4. When **Choose revision** changes, first use **Set form field** to clear the previous verified fields, external ID and reply. Let the request path recalculate. Require both the loaded material and the selection before calling **Find items** on the same view. Leave **Map results to table** at **No**.
5. In **Data source filter**, join `MaterialID` **Equals** **General > Material ID** and `RevisionID` **Equals** **Choose revision** with **And**. Map `RevisionID`, `MaterialCode` and `RevisionNumber` into the three verified fields. A failed lookup must leave the order action unavailable.

[![General, Safety and Actions on the existing materials editor, with one packaging film loaded.](/images/plm-general.jpg)](/images/plm-general.jpg)

*The existing editor before the extension. Laboratory joins the same group so Quality can check the selected material while requesting a test.*

## Use the verified values

For a public practice run, keep a single visit open and configure [the cleanup action](/platform/connectors/rest/laboratory-amend/#remove-only-the-practice-request) before writing. On **Request test**, require a populated **Verified revision ID** equal to **Choose revision**, a populated material key and an empty lab ID. Map **Lab material code** to `requestBody > data > materialCode` and **Lab revision number** to `requestBody > data > revision`. Keep the [other four inputs](/platform/connectors/rest/laboratory-request/#request-test-with-post). Capture the returned lab ID separately.

When reading a test in this version, map the returned code and revision to **Returned code** and **Returned revision**. Compare these with the verified SQL values and compare the two lab IDs. Leave the SQL fields intact. A mismatch should stop changes and prompt a fresh lookup. A lab status of **Requested** says nothing about whether [Production can use the film](/build-with-sql/release/).

## Reopen a request later

The pilot editor opens a fresh form on every visit. Before relying on that pattern for repeat work, plan where the relationship will live. One option is a separate SQL table with a key for each link, a foreign key to `RevisionID`, the laboratory service, its external ID and the test type. Make the pair of service and external ID unique. Allow more than one test per revision.

- After a successful POST, use a separate **Create item** on the link table only when the returned ID and verified revision are present. If this write fails, preserve the returned ID for reconciliation. Repeating the POST could order a second test.
- On a later visit, look up links for the verified revision. Let Quality choose a test. Read the chosen external ID and compare the returned business reference before enabling an amendment. Keep unavailable or unresolved links visible for investigation.
- When switching revisions in the single-visit exercise, clean up your practice object first. Clearing the form cannot remove an external request.

## Check the result

Open `MAT-00124` from the register. Compare [the two revisions](/build-with-sql/revisions/). Select revision 2 and expect the lab inputs to show `MAT-00124` and `2`. With no outstanding practice request, switch to revision 1. The previous lab reply should disappear. The released thickness must remain **60 µm** throughout. Try a material with no revisions. It should offer no test until a revision exists.

[Return to the materials app](/build-with-sql/) or [practise the four REST calls again](/platform/connectors/rest/laboratory-tests/#try-it-here).
