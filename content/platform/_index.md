---
title: "Platform"
weight: 2
typora-root-url: ..\..\static
description: "Learn how a process design, forms, rules, saved records and dashboard pages fit together. Try a purchase request and choose your next guide."
---

## What is Kianda?

Kianda is a low-code platform for building business applications. A **process** describes how work moves from start to finish. A **record** is one case going through that process. If two people request the same microphone, they use the same process design but each saved request has its own ID.

[Try a purchase request without signing in](/quick-start/#try-it-here) or [find your way around a workspace](/platform/general/).

## How does Kianda work?

Start with three questions. What information does someone need to give you? Who acts on it? How will they find that work again?

| What you build | What people use |
| --- | --- |
| A process design in [Designer](/platform/designer/) | A published version that people can use to start new requests. A draft lets you work on the next change. |
| [Forms](/platform/designer/forms/) with [controls](/platform/controls/) | A place to enter answers, read instructions and take actions. Each form can have its own [owners](/platform/designer/forms/owners/). |
| [Rules](/platform/rules/) and conditions | A check on a value, a calculation or a handover to the next person. |
| [Pages](/platform/pages/) with widgets | A dashboard to start work, reopen a saved record or compare results across many records. |

A process can start with one form. If a reviewer needs a separate decision, add a second form to the same process. Both people can work on the same record at different stages. A buyer's personal list and a reviewer's queue can show different selections of those records.

### The Kianda rules engine

You can attach rules to fields, forms or the process itself. A rule runs in response to an **event**, such as selecting a button. A **condition** limits when the **action** runs. Several rules can respond to one event, so order matters. For example, check the answers before saving a request or contacting an approver.

**Worked example — catch a missing supplier**

A team wants the buyer to choose a supplier for purchases of €1,000 or more. Smaller requests can go ahead without one. Leave **Supplier** optional and put a [Validate input](/platform/rules/form-actions/validate-input/) rule on **Submit**. Its condition describes the case to stop.

![On Submit, a cost of at least €1,000 and a blank supplier together stop submission. Otherwise the remaining rules can run.](/images/workspace-supplier-check.svg)

1. In the [Quick start simulation](/quick-start/#try-it-here), select **Try €1,000**. Leave **Supplier** blank for the conference microphones and select **Submit**. The message should leave the answers in place.
2. Choose **Birch Audio** and submit again. In the **Practice register**, select the new ID and check the saved cost and supplier.
3. Select **Try €999.99**. Check that the supplier is blank. Predict what happens, then select **Submit**.

<details><summary>Why does one cent change the result?</summary>
<p>Both tests must be true for the warning to appear. At €999.99 only the blank supplier test is true. At €1,000 with Birch Audio only the cost test is true. Both requests pass this check. Making Supplier required on the field would also block the smaller request.</p>
</details>

The simulation keeps the exercise in your browser. To build it in a test workspace, [create the form](/quick-start/form-controls-layout/), [add supplier choices](/quick-start/connect-your-data/), [build the check](/quick-start/plan-your-process/) and [publish a register](/quick-start/publish-your-process/).

### What's under the 'hood'?

Designer stores the forms, controls and rules in a process definition. A useful way to think about the model, view and controller (MVC) pattern is to separate the **data** in the record, the **view** that displays it and the **logic** that responds to user actions. Changing a column on a dashboard changes the view. Changing validation changes how the form behaves.

<a id="what-makes-kianda-great-is-the-simplicity-and-unbounded-flexibility-it-gives-citizen-developers-and-low-code-developers-alike-when-building-web-based-process-apps"></a>

## Where to go next

- **Use existing data.** Replace a fixed supplier list with an approved [data source](/platform/connectors/). Check which records the connection and the person using it may access.
- **Bring in another person.** [Assign a form](/platform/rules/workflow/assign-form/) to an internal reviewer. For an external participant, compare a [partner portal](/platform/portals/) with an [anonymous link to a particular form](/platform/rules/communications/anonymous-form-link/). Review access before sharing.
- **Extend the platform.** When standard controls and rules cannot provide the behaviour you need, use [Developer](/low-code/) to build reusable fields, rules or page widgets with [Ember and Handlebars](/low-code/emberjs/). For a separate application that needs to work with records, start with the [REST APIs](/apis/).
