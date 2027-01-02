---
title: "Quick start"
weight: 1
typora-root-url: ..\..\static
description: "Build a purchase request with three fields, one rule and a dashboard."
---

<a id="welcome-to-the-kianda-quick-start-guide"></a>

A colleague wants conference microphones. Should a missing supplier block the order? Try €1,000, then reduce the cost by one cent.

[Start building in Designer](/quick-start/form-controls-layout/) or try the simulation without an account.

**Already have a SQL database?** [Build a materials app](/build-with-sql/) that reads and writes SQL rows directly. Try the create and update exercise without connecting a server.

## Try it here

{{< quick-start-purchase >}}

The €1,000 threshold is an example of a purchasing policy you set. Your version will use a **form** to collect answers, a **rule** to check them and a **page** to find each saved request by its ID.

<a id="how-to-use-this-guide"></a>
<a id="quick-start-guide-sections"></a>

## Build it in four steps

Keep the same design open as you go. If you stop, save in Designer and reopen that design when you return.

1. <span id="forms-and-controls"></span>[Build a form](/quick-start/form-controls-layout/). Enter the item and cost, then switch to Mobile preview. The two fields should stack.
2. <span id="connect-to-data-sources"></span>[Add supplier choices](/quick-start/connect-your-data/). Give the buyer two options. Start with a short list you control. You can connect a directory later.
3. <span id="build-process-logic-with-rules"></span>[Check the request](/quick-start/plan-your-process/). Make Submit explain what is missing and keep the form open.
4. <span id="publish-your-process-with-pages"></span>[Publish and find your request](/quick-start/publish-your-process/). Start a request from a dashboard, correct it and reopen the same record.

## Prerequisites

Use a **practice workspace** with fictional data and an account with **Administrator** or **Design business process** access. No code, external systems or second user are needed. Before testing the Submit button, check that you can restrict the process to your test account. For step 4 you also need permission to publish the design and create and edit a dashboard page.

Need a workspace? [Open developer registration](https://portal.kianda.com/public/signup) or ask your administrator for a practice area.

**Working without those permissions?** Try the simulation above. If you can design but cannot publish, you can still build and preview the first three steps in an isolated test design. A successful submission from preview can create a real record.

<a id="additional-resources"></a>
<a id="conclusion"></a>

## Where will you take it next?

- **Route the request to a reviewer.** Add a second [form](/platform/designer/forms/) with its own [owner](/platform/designer/forms/owners/). Check when the reviewer can act.
- **Replace typed prices with purchase lines.** Use a [Table](/platform/controls/input/table/) and [Aggregate table](/platform/rules/tables/aggregate-table/) to calculate the amount the rule checks.
- **Use a shared supplier directory.** [Display the supplier name and store its ID](/platform/controls/input/list/#show-a-supplier-name-and-use-its-id). Then [look up the payment terms](/platform/rules/data/find-items/).

[Build your first form →](/quick-start/form-controls-layout/)

Browse the [platform guides](/platform/), [how-to videos](/how-to/) or [low-code development guides](/low-code/).
