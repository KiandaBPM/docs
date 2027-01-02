---
title: "REST APIs"
weight: 8
typora-root-url: ..\..\..\..\static
---

Use Kianda’s REST APIs to work with process records in a workspace. A [process design](/platform/designer/) defines the forms, fields and rules. Each saved or submitted record is a [process instance](/platform/designer/#process-instances).

- [Authentication](/apis/authentication/) explains how to obtain a bearer token. Requests use the permissions of the authenticated user.
- [Instances](/apis/instances/) lets you create, retrieve, update or delete records. Use the instance name for routes containing `{name}`.
- [Summaries](/apis/summaries/) lets you search indexed fields, page through matching records and calculate totals or chart series.

For example, use Summaries to find open inspections, then pass the selected result’s `name` to Instances to retrieve the full record. If a change triggers a [scheduled task](/platform/automation/scheduled-tasks/), the task can still be running when the API request returns.
