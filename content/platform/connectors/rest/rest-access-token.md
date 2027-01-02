---
title: "Refresh access for a protected REST service"
linkTitle: "OAuth token refresh"
weight: 5
typora-root-url: ..\..\..\..\..\static
description: "Plan an OAuth refresh operation in Kianda, target one existing process record and test what happens when the provider rotates a token or refuses a refresh."
---

## Introduction

An **access token** lets an application call a protected service for a limited time. Some providers also issue a **refresh token**. An authorised client can present it to the provider's token endpoint to request a new access token. A scheduled Kianda action can start that work before the current access expires.

Use this pattern when a connection must keep working between visits and the provider supports refresh. If a managed connector already renews access, use its renewal mechanism. The [public laboratory exercise](/platform/connectors/rest/laboratory-tests/) needs no credentials. Keep it separate from any protected service.

## How to get started

First establish who can use the integration, which provider account it represents and where credentials will be held. Agree who handles reauthorisation when access is revoked. Ask the provider for its current token endpoint, client authentication method, request encoding, lifetime, scope and refresh token rotation policy.

**Protect the credentials.** Use a protected integration service or approved secret store for client secrets and tokens. A hidden or disabled form control only changes the interface. Do not copy tokens from a developer console, paste credentials into method samples or expose them through process history, logs or error messages.

The worked example below uses an **illustrative private service** that handles credentials on the server. Kianda requests a renewal and receives a status and lifetime. You need to supply this service and its access controls. It is not a built-in endpoint. Practise with a mock that returns only fictional values.

### Create a datasource

An administrator can register a [REST Service](/platform/connectors/rest/#how-to-get-started) or use a restricted existing one. Define separate methods for the renewal and the business operation. Review [connection permissions](/platform/connectors/connection-security/) for both. The renewal service must authorise which connection the caller may refresh.

Check the contract before choosing **Content type**. In the standard [OAuth refresh grant](https://www.rfc-editor.org/rfc/rfc6749.html#section-6), the client sends a POST with an `application/x-www-form-urlencoded` body. Confirm the actual encoding supported by the client. A JSON sample or a setting labelled **Form Data** alone cannot establish compatibility.

| Provider value | How the protected client should handle it |
| --- | --- |
| `grant_type` and `refresh_token` | Send `refresh_token` as the grant type and the current refresh credential as the second value. |
| `client_id` and `client_secret` | Use the provider's required client authentication method. A secret in the request body is not a universal requirement. |
| `scope` and redirect settings | Request only an allowed scope. A redirect URL used during initial authorisation is usually absent from a refresh grant. |
| `access_token`, `token_type` and `expires_in` | Validate the response before replacing working access. Where supplied, `expires_in` is a lifetime in seconds. Use a trustworthy issue or receipt time. Some providers supply `created_at`. |
| Returned `refresh_token` | If a replacement is issued, store the replacement securely and retire the previous value. If omitted on success, preserve the current refresh token in accordance with the provider's policy. |

[![Input mapping with grant_type selected under requestBody alongside a separate urlPath option.](/images/select-data-source-field.jpg)](/images/select-data-source-field.jpg)

*An example of the method picker. The list depends on the saved method definition. In the following design the private service handles the provider fields.*

For the mock, define a **POST** method called **Renew connection** at an agreed path such as `/connections/renew`. The **Request body** below uses a fictional reference. This example service accepts JSON.

```json
{ "connectionRef": "lab-training" }
```

Define the **Response body** with non-sensitive fields.

```json
{ "status": "renewed", "expiresInSeconds": 3600 }
```

### Create a process

In **Administration > Designer**, create a restricted process with a **Connection reference** text box, **Last attempt** text box, **Lifetime in seconds** number field and **Refresh** button. Keep the two outputs read-only. Use one saved instance for the training connection. This process needs to retain its status between runs, unlike the single-visit laboratory form.

#### Form rules

1. On **Refresh**, use [Set form field](/platform/rules/data/set-form-field/) to reset **Last attempt** to `Unconfirmed` and clear the displayed lifetime. Keep working credentials in the protected service until it validates the replacement.
2. Add **Data > Create item**, choose **Renew connection** and map **Connection reference** to **requestBody > connectionRef**. The POST calls the named method.
3. In **On success mapping**, set **Last attempt** from **responseBody > status** and **Lifetime in seconds** from **responseBody > expiresInSeconds**. In **On error mapping**, display a safe message such as `Renewal could not be confirmed`. Check the returned status as well as transport success.
4. Add [Save form](/platform/rules/form-actions/save-form/) for the non-sensitive status. Test the success and failure paths separately. Verify what was actually saved if an earlier rule failed. Check scheduled task history independently.
5. Save the design. Run against the mock with `lab-training`, then reopen the saved record. Check for `renewed` and `3600`. Record that instance's **Process ID** for the schedule. Verify that only the authorised audience can open it.

## Create the scheduled task

A one-hour lifetime gives you less than an hour to finish the next renewal. For a test with a freshly issued 3,600-second token, a 55-minute interval leaves a nominal five-minute margin. Account for the age of the token at the first run, service delays, clock differences and any retries. Use the actual provider lifetime in a live integration.

1. Open **Administration > Scheduled tasks**. Check **All Tasks** for an existing renewal first. Choose **Schedule a task** and name it **Check training renewal**.
2. For the mock, choose **Minutes**, enter `55` in **Every** and use **Expire > After** to limit the test to two runs. For a single check use **One time** instead.
3. Choose the **Process design** and enter the saved instance's **Process ID**. Leaving this blank can start a new record each time.
4. In **Select the field or rule to trigger on schedule**, select **Refresh** so the whole button sequence can run. Check for unintended actions on that button. Choose **OK** only when ready to create the test task.

![The Process ID control explicitly says Leave empty for new.](/images/task-process-id.jpg)

*Use the ID of the saved Kianda status record here. The lab request ID belongs to a different system.*

## Check renewal and recovery

- **Routine renewal.** Verify **Run As**, the next run and the [scheduled task history](/platform/automation/scheduled-tasks/). Check the same record after both runs. For an approved integration, confirm that a harmless protected read succeeds.
- **Rotation.** Let only one worker renew a credential at a time. Test two successive renewals to prove the second used the current refresh token. Follow the [OAuth security guidance on refresh tokens](https://www.rfc-editor.org/rfc/rfc9700.html#section-4.14).
- **Failure.** Test an expired or revoked grant in a controlled environment. Stop repeated retries on a rejected grant and arrange reauthorisation. A previous success or a completed task alone cannot prove access is still valid. Check for failures without printing secrets.

Before leaving a recurring task without an expiry, assign an owner, agree how failures will be reported and verify that retired connections no longer have an active task. A later business process should call the authorised service using its connection reference. Avoid distributing a shared token to other forms.
