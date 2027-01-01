---
title: "Create a portal"
weight: 1
typora-root-url: ..\..\..\..\static
---

Use **Portals** to create and manage a separate place for a partner organisation to work with your Kianda application. A new portal has a title and an address. Its management screen brings together the people, pages, processes and properties for that organisation.

The current entry is **Administration > Portals**. If an older procedure starts at **Invite partners**, use the portal list below for the current setup.

## How to get started

Ask a workspace administrator to confirm that you have portal management access. In [Users and Groups](/platform/users-groups/), the relevant role labels are **Manage portals** for a user and **Manage partners** for a group.

1. Open the **Administration** cog and select **Portals**.
2. Check **Total licenses**, **Portals in use** and **Remaining licenses**. These counters refer to portals. User capacity within a portal is a separate check.
3. Use **Search portals** to look for an existing organisation. Select its title to manage it. Use **New portal** only when you need another portal.

![New portal and Portal attributes on the Portals screen.](/images/portals-start.jpg)

*New portal starts setup for one organisation. Portal attributes manages the properties available across portals.*

## Choose a starting point

The **Create portal** dialog asks for **Portal title**, **Portal URL** and an optional **Description**. Entering a title suggests a URL path. Check the full address shown under the field before continuing. Choose a stable, recognisable path.

Leave **Clone from another portal** clear to start empty. To use an existing portal as a starting point, select the checkbox and choose **Source portal**. Review the resulting properties, pages, process filters and users before giving anyone access. Check every organisation-specific value.

![Clone from another portal selected, revealing Source portal.](/images/portals-clone.jpg)

*Choose a source only if you intend to reuse a portal setup.*

## Worked example — create an empty portal

Use a test workspace with an available portal licence and approval to create a portal. If you only want to explore the form, stop before step 4.

1. Select **New portal**. Enter **Alder Engineering** in **Portal title**.
2. Check the suggested **Portal URL** path, `alder-engineering`. If a portal already uses that path, check whether you should manage the existing portal.
3. Enter **Worker profiles and training certificates** in **Description**. Leave cloning off.

   ![Alder Engineering entered as the title with alder-engineering suggested as the URL path.](/images/portals-clean-title.jpg)

4. **Select Next only when ready to create the portal.** This creates the portal and uses a portal licence. The next screen is **Manage portal**. Closing that screen leaves the portal in place.
5. Check the **Users**, **Pages** and **Processes** tabs. An empty portal starts without users, imported pages or imported processes. Check the title, path and description under **Properties**.

**Expected result.** Close the management screen and find the new title in the list. If the licence counters appear unchanged, reopen **Portals** and check them again before retrying. Use **Copy URL** on the correct row when you need its address.

<a id="shared-processes"></a>
<a id="to-share-a-process"></a>
<a id="to-view-details-of-an-existing-shared--process"></a>

## Give the portal a starting page and a task

Open the portal by title. Under **Pages**, use [Import page](/platform/portals/sharing-pages/) and designate a home page. Under **Processes**, [choose a process](/platform/portals/shared-process/), configure record matching and review the allowed actions. Reopen each tab to check what the portal contains.

Use **Preview** on the portal row to check navigation. Use a separate session signed in with a test subaccount to check which records a person can read or change. Verify [record access](/platform/portals/data-access/) before making access available.

<a id="partners"></a>
<a id="to-invite-partners"></a>
<a id="to-view-details-of-existing-partners"></a>

## Check the organisation and its users

Select the portal title and open **Users**. Check the list before choosing [Add user](/platform/portals/partner-profile/). Each subcontractor has one portal account. A new contact at the same organisation needs a personal subaccount under it. Check the existing users and the remaining places in the live portal before adding someone.

<a id="partner-properties"></a>

## Maintain portal details

Open **Properties** to check the selected organisation's title, URL, description and [attribute values](/platform/portals/portal-attributes/). Review references to the title, path and attributes in process filters before changing them. Choose **Save Changes**, reopen **Properties** and verify the saved values.

## Reuse a standard setup

If several subcontractors need the same starting page and processes, prepare a source portal with those settings. Make its conditions refer to each destination's own subcontractor code. Check each copy before granting access. See [Automate subcontractor onboarding](/platform/portals/automate-onboarding/) to create a portal after approval.

### What's next  ![Idea icon](/images/18.png)

Return to the [Portals overview](/platform/portals/) or [check the portal's data access](/platform/portals/data-access/).
