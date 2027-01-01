---
title: "Shared processes"
linkTitle: "Shared processes"
weight: 1
typora-root-url: ..\..\..\..\static
---

## Introduction

A **shared process** makes a business process available through a portal. You choose which existing records qualify for the portal user and which actions they can take. A shared page gives the user a way to reach that work.

Plan these decisions separately. A subcontractor might need to see all its current certificates, submit new certificates and have no reason to delete one.

## When to use

Use **Processes** when a partner needs to work with records. For an instructions page with no process data, start with [Sharing pages](/platform/portals/sharing-pages/). For people working inside your workspace, check [process-level security](/security/process-level-security/).

## How to get started

You need portal management access, a [portal](/platform/portals/b2b-portals/) and an existing process. Identify the record field that reliably associates each record with the correct organisation. Check that the corresponding portal value exists, is unique for that purpose and is controlled by an authorised administrator.

1. Open **Administration > Portals** and select the organisation. Open **Processes**. Check **Processes remaining** and whether the process is already listed.
2. Choose **Import process**. In **Import portal process**, choose **Select a process to import**. Check **Process title** and **Process ID**.
3. Under **Show process records**, choose the scope below. Open **Process filter conditions** and configure the organisation match. [Secure Data Access](/platform/portals/data-access/) explains how to check both sides.
4. Review the three action choices individually. If the record match or action scope is uncertain, select **Close** and resolve it before importing.
5. For an authorised setup, select **Import process** in the dialog. Check the **Process title**, **Allow create** and **Visibility mode** columns on the portal. Test record access with the intended user before release.

## Choose a visibility mode

The condition identifies eligible records. Three of the choices add a requirement for the individual portal user.

| Show process records | Additional requirement for a matching record |
| --- | --- |
| **Matching conditions** | The configured match is the selection criterion in this control. Check other applicable security settings separately. |
| **Matching conditions and assigned to portal user** | The record must also be assigned to that user. |
| **Matching conditions and created by portal user** | The user must also have created the record. |
| **Matching conditions and modified by portal user** | The user must also meet the modification criterion. Test what happens when another person edits the record. |

![Four Show process records choices with Matching conditions selected and the Process filter conditions button underneath.](/images/portals-visibility.jpg)

*The last three choices narrow the match by the user's involvement. A colleague in the same portal may see a different list.*

## Choose the actions

- **Allow Create Records?** controls whether users can start new records. Check how a new record acquires the correct organisation value.
- **Allow Update Records?** controls whether users can change records. Check which fields and workflow stages should be editable.
- **Allow Delete Records?** controls removal. Leave this off unless removal is an explicit requirement.

![Import example showing Yes for Create and Update and No for Delete.](/images/portals-record-actions.jpg)

*Initial settings observed in one import dialog. Check all three before importing. A read-only design calls for No on each.*

## Worked example — assigned certificate reviews

A subcontractor has two coordinators. Both work for the same organisation, but each should see only their own assigned reviews.

1. Prepare two fictional certificates for the organisation and assign one to each coordinator. Add a third certificate belonging only to a different organisation.
2. In the test portal, select the certificate process and set the organisation match. Choose **Matching conditions and assigned to portal user**.
3. For a read-only review, set all three record actions to **No**. Check the configuration before importing.
4. [Share the review page](/platform/portals/sharing-pages/) and check with each test account separately.

**Expected result.** Each coordinator should see only their assigned certificate. Neither should be able to open the other organisation's certificate. If both same-organisation certificates appear, check the visibility mode and assignments. If an unrelated certificate appears, stop and review the organisation filter immediately.

### Shared dashboards

Open **Pages** for the same portal. Confirm the page uses the intended process and that its links and filters support the task. An empty list can reflect a correct access restriction. Compare a known matching record with the current assignment before widening access.

### What's next  ![Idea icon](/images/18.png)

[Secure Data Access](/platform/portals/data-access/) · [Portal users](/platform/portals/partner-profile/) · [Portals overview](/platform/portals/)
