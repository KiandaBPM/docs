---
title: "Data residency"
weight: 5
typora-root-url: ..\..\..\static
description: "Trace a process record, its attachments and its copies. Check which locations and retention arrangements apply to your deployment."
---

## Introduction

**Data residency** describes where an organisation's data is stored. The country where someone submits a form can differ from the country where the record is stored. The same form can also send a document to a separate system with its own storage location.

Start with the workspace, then follow each item beyond it. Record the locations of the original, any copies and backups. Check where processing and support access occur separately. A list of storage locations is only part of a data protection review.

## Where is my workspace hosted?

The standard EU cloud arrangement described here uses **Microsoft Azure North Europe (Ireland)**, with geographic replication to **West Europe (the Netherlands)**. In this arrangement, the platform's backup and test data are also stored in the EU. See [Microsoft's Azure region list](https://learn.microsoft.com/en-us/azure/reliability/regions-list) to look up region names and locations.

Check the deployment and service terms for your workspace before using this information in a customer response. A private cloud or on-premises deployment can have different locations, recovery arrangements and backup policies. Ask the deployment owner to confirm the actual configuration.

A [data source](/platform/connectors/) points to another system. For example, a connected SharePoint tenant can store a certificate while the Kianda record holds its name and other details. Confirm the tenant's location and retention policy with its administrator. The workspace region alone cannot tell you where that document is held.

## Worked example — trace a subcontractor certificate

A subcontractor signs in to a [portal](/platform/portals/), uploads a certificate and receives a renewal reminder. The designer has configured a [File field](/platform/controls/input/file-upload/) to store the PDF in a [SharePoint library](/platform/connectors/sharepoint/). The record includes a certificate number and expiry date.

1. Trace one fictional upload. Check the saved record and the File field's destination. Identify which values Kianda retains, including any file references or names.
2. Ask the SharePoint administrator where the library, versions and recovery copies reside. Confirm the actual destination of the test PDF.
3. Inspect the reminder rule and template. A link, a file attachment and a date in the message body each disclose different information. Include the mail service and relevant copies in the review.
4. Check for exports, downloaded reports, offline records or test copies. Include any servers used by a [data gateway](/platform/connectors/data-gateway/) and identify what, if anything, they store.
5. Record an owner, evidence and retention arrangements for each location. Mark anything you cannot verify as **unconfirmed**.

![A certificate upload can leave record details in Kianda, the document in SharePoint and reminder content in a mail system. Check each system and its copies.](/images/sources-residency.svg)

*Illustration of this example. The chosen file destination and the reminder settings determine what each system receives.*

**Expected result.** The review identifies where the record, PDF and reminder content go. If only the workspace region is known, the locations of the PDF and message are still open questions.

## Kianda Security and GDPR

Review the applicable service agreement and data processing terms with your organisation's privacy lead. For a deployment subject to the [General Data Protection Regulation](https://commission.europa.eu/law/law-topic/data-protection/legal-framework-eu-data-protection_en), consider the purpose, personal data involved, access, retention and any transfers as well as storage. Use the actual process design when preparing a data protection impact assessment (DPIA).

| Check | Evidence to collect |
| --- | --- |
| Production and test | Region, owner and test data controls |
| Backups and replicas | Locations, retention and restore procedure |
| Logs | Personal data such as IP addresses, access and retention |
| External systems | Destination, provider and data sent |
| End of service | Export request deadline, delivery terms and deletion process |

- **Responsibilities.** Identify the controller and processors for this use. Confirm who manages the customer data, responds to access requests and handles notifications. Keep the agreed contacts and response deadlines with the review.
- **Test data and logs.** Use fictional records in training. Keep test data separate from live data. Check masking or classification, who looks after each environment and how long each type of log is kept.
- **Return and deletion.** Check the signed terms for any written request, notice period, fees, backup delivery and disposal requirements before ending the service. Arrange the export with the service owner in time and account for copies in connected systems.

<a id="iso270012013-certification"></a>

### Information security certification

Kianda's [information security page](https://www.kianda.com/platform/information-security/) describes its ISO 27001:2022 certified information security management system and encryption in transit and at rest. Use the current certificate to check scope. For a particular workspace, use the deployment record and service terms to confirm locations.

## When a location is uncertain

Ask the workspace administrator or [Support](/platform/general/support/) for the missing deployment details. Include the environment, type of data, destination and question. For example, “Which regions hold the production record and its recovery copies?” Keep personal records, uploaded documents and credentials out of the request.

Repeat the review when a form gains an attachment, a new connector, an export or a different notification. Review [who can access the records](/security/process-level-security/) alongside where the data is held.
