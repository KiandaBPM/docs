---
title: "Automate subcontractor onboarding"
linkTitle: "Automate onboarding"
weight: 7
typora-root-url: ..\..\..\..\static
---

When a subcontractor passes its final approval, you can give its team a portal where they maintain worker profiles and upload certificates. A **template portal** supplies the starting page and shared processes. A unique **subcontractor code** determines which organisation's records those processes return.

This guide follows one approved subcontractor from **Create Portal** to its first certificate. Use it to plan your process and check your rule mappings. For a single organisation you can also [create a portal manually](/platform/portals/b2b-portals/).

> **Rule availability.** This example uses a custom **Portal Rule**. A native **Portal Rule** is planned for the next release. Check the inputs and outputs of the version installed in your workspace before building the automation.

## Prepare a reusable template

1. Set up a [source portal](/platform/portals/b2b-portals/#choose-a-starting-point) with a [home page](/platform/portals/sharing-pages/) that leads to **Worker profiles** and **Certificates**. You can use a custom page as the home page.
2. [Share each process](/platform/portals/shared-process/). In each one, compare the code on the record with the code of the **current portal**. Keep individual companies' codes out of the template. The same condition must work for every subcontractor.
3. Permit the actions each team needs. For example, allow people to create certificates and update worker profiles. Leave deletion off if only your internal team can remove records.
4. Confirm that the destination will have a unique URL and that a portal licence is available. Check who can create portals and who can update another account's properties. Use test identities and fictional documents for practice.

## Inspect the Create Portal example

Open **Create Portal** in Designer if the sample is installed. Select the **Create Portal** button and open **Portal Rule** in its rules. You can trace the mappings without running the button. Running it can create a portal and user accounts.

| Sample setting | What to check |
| --- | --- |
| **New Portal title** and **New Portal path** | The form suggests a path from **Portal Title**. Check **Portal Path** separately. This is the address of the portal. |
| **Template Portal** | The example uses `subcontractor`. Confirm that the intended source portal exists in your workspace. Check the home page, pages and shared processes that the rule will copy. |
| **Primary User** and **Add secondary user** | These details describe people. Check the first name, last name, display name, email and password mappings for each requested user. Missing information can leave the second person without a subaccount. Keep passwords out of shared records, screenshots and logs. |
| **Status** and **Error Message** | Check for success or failure on this attempt. Verify the actual user list as well. |

The sample demonstrates the creation step. Its button validates the form and runs the custom rule. The full onboarding design below adds approval, a code input, a returned **partner account** and a separate property update. If your rule exposes only status and error outputs, stop at the creation example. A status message cannot identify the account to update.

## Worked example — onboard Kianda after approval

Suppose Kianda has been approved as a subcontractor. Alex and Sam will manage its certificates. They need separate sign-ins and the same organisation identifier.

![One approved code, KIA-001, goes into Portal Rule. The rule returns the Kianda portal account. Update user property stores the code on that account. Alex and Sam inherit it through separate subaccounts.](/images/portals-onboarding.svg)

*Illustration of the account and value used by the two rules. The portal account represents Kianda. Alex and Sam each sign in as themselves.*

### Calculate the code and create the portal

1. Put creation on the **approved** path after the final required decision. A request still under review, returned for changes or rejected must leave the portal list unchanged.
2. Check the approved subcontractor record for an existing code and portal. For a new organisation, calculate a unique, readable code and save it once. In this example Kianda receives `KIA-001`. Check uniqueness against the subcontractor register. Two companies can have the same initials.
3. Pass the saved code to **Portal Rule** together with the approved title, URL path, template and contact details. Capture the returned **partner account** in an account field. Keep the result separate from the primary contact and the person who approved the request.
4. Require a successful result from **this attempt** and a returned account for the intended organisation before the next rule runs. Clear temporary results from previous attempts first. Preserve the approved code and any verified link to an existing portal.

### Update the portal account

Add **Users > Update user property** after **Portal Rule**. The update needs [permission to change another account](/platform/rules/users/update-user-property/#before-getting-started). An end user can only change their own profile. If the rule returns the partner into a single [User picker](/platform/controls/input/user-picker/) called **Created portal account**, use these mappings.

| Setting | Value for this example |
| --- | --- |
| **User profile source** | **User picker field** |
| **Pick a user field** | **Created portal account**, containing the returned Kianda organisation account |
| **Field or text** | The saved subcontractor code field containing `KIA-001` |
| **User property to update** | The property your workspace uses for the subcontractor code |

Use **+** for each additional identifier and map its approved value separately. Choosing **Current user** would update the operator. Selecting Alex would target one person. Verify the saved code on the **portal account** before making access available.

The two [subaccounts](/platform/portals/partner-profile/) inherit `KIA-001`. They use two of the three places. If a third person joins, add a subaccount to the same portal and keep the original code.

### Check the first upload

1. Verify the destination home page, both processes and the expected people in **Users**. Sign in as Alex using a test subaccount.
2. Add a test worker and upload a fictional certificate. The processes should populate `processSubcontractorCode` on both records from the trusted portal identifier. Check the saved records as an administrator.
3. With **Matching conditions**, Sam should also see the certificate if other permissions allow it. With **Matching conditions and created by portal user**, only Alex should see that upload.
4. Check the same records with a test subaccount for Alder Engineering (`ALD-001`). Neither record should open. [Test the server-side conditions](/platform/portals/data-access/#worked-example--check-the-organisation-boundary) before sharing access.

**Expected result.** One approved organisation has one portal account, two personal sign-ins and a consistent code across both record types. A different organisation can use the same template while seeing only its own records.

## Check the result before retrying

| What happened | What to do |
| --- | --- |
| The path is already in use | Search **Administration > Portals** for the organisation. Check the existing account and approved code before deciding whether creation is still needed. |
| Creation stopped while copying the template | Check for a partially created portal first. The custom rule can create the destination before it reads the template. Verify the source, home page and processes before recovery. |
| The result is missing or no account was returned | Skip the property update and any access notification. Check the rule version, result fields and conditions. Never substitute the approver or a previous result. |
| The rule succeeded but one person cannot sign in | Check **Users**, the person's complete mappings and the address. Check remaining user places in the live portal. Preview can show zero. |
| The subcontractor is approved again | Look up the existing code and portal. Review the current people and access instead of creating duplicates. |

Review [rule order and conditions](/platform/rules/general/multiple-rules/) and [secure portal data access](/platform/portals/data-access/) before enabling the approval action.
