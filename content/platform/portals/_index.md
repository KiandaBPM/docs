---
title: "Portals"
linkTitle: "Portals"
weight: 7
typora-root-url: ..\..\..\..\static
---

A **portal** gives an external organisation a place to work with selected Kianda pages, processes and records. For example, a subcontractor can add workers and upload training certificates while your team reviews them in the workspace.

Kianda creates **one portal account** for the organisation. Up to **three people** can sign in with their own **subaccounts**. Each inherits the organisation's identifiers. You can show a person all records that match the organisation or narrow the list to the work that person created, modified or was assigned.

Open **Administration > Portals**. Older links may say **B2B Portals**. The [subscription owner portal](/portal/) is for managing workspace environments and transferring assets between them.

## Choose a starting point

- **Setting up your first portal?** [Create a portal](/platform/portals/b2b-portals/) and give it a [home page](/platform/portals/sharing-pages/).
- **Sharing worker profiles or certificates?** [Choose record permissions](/platform/portals/shared-process/) and [test with two organisations](/platform/portals/data-access/#worked-example--check-the-organisation-boundary).
- **Onboarding several subcontractors?** [Follow an approved request from template to first upload](/platform/portals/automate-onboarding/).

## What makes up a portal?

| Part | What you decide |
| --- | --- |
| **Properties** | How to identify the organisation, which address to use and which attributes describe it. |
| **Pages** | Where people land and what they can navigate to. You can share custom pages too. |
| **Processes** | Which records qualify for access, and whether users can create, update or delete records. |
| **Users** | Which people sign in with their own subaccounts. |

![Illustration showing how the portal, a page, a process and the matching records fit together.](/images/portals-relationships.svg)

*Illustration. Opening a page and gaining access to the records it displays are separate checks.*

## When to use a portal

Choose a portal for ongoing work with an external organisation. For colleagues who already work inside your workspace, start with [Users and Groups](/platform/users-groups/) and [Pages](/platform/pages/). If a visitor only needs to complete one form, compare the [anonymous form link](/platform/rules/communications/anonymous-form-link/) and its access requirements.

## Plan access before adding users

Start with the task. Identify the page the person needs, the processes behind it, the rule that identifies their organisation's records and the actions they should be able to take. Include one record they must never see in your test plan.

### Worked example — a subcontractor's certificates

1. Give **Alder Engineering** the code `ALD-001` during onboarding. Both of its coordinators inherit that code from the portal account.
2. Share a **Worker records** home page. Let both coordinators see matching worker profiles and upload certificates. For certificate reviews, require a matching organisation **and** assignment to the signed-in person.
3. Give the first coordinator a review. The second coordinator should still see the worker but should have no access to that review. Neither should see a worker or certificate for a different subcontractor.

Check the result in each person's session. [Secure portal data access](/platform/portals/data-access/) shows how to verify the organisation and assignment checks separately.

### What's next  ![Idea icon](/images/18.png)

[Build a first portal](/platform/portals/b2b-portals/), [define attributes](/platform/portals/portal-attributes/), [share a page](/platform/portals/sharing-pages/), [configure a process](/platform/portals/shared-process/) and [manage portal users](/platform/portals/partner-profile/).
