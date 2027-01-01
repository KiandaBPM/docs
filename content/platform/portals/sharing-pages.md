---
title: "Share a page"
weight: 3
typora-root-url: ..\..\..\..\static
---

A **portal page** gives external users a starting point for their work. It can contain instructions, lists and links to processes. You can share an existing Kianda page, including a custom page. Design the page for the people who will use it and review each link and data source.

A page controls navigation and presentation. Configure the [processes](/platform/portals/shared-process/) behind it separately. A list can be visible on a page while the current user has no matching records.

## Before you import

You need portal management access, an existing [portal](/platform/portals/b2b-portals/) and a suitable [page](/platform/pages/). Check that its headings, widgets, files and links are appropriate for the external audience. Keep internal-only information off the page. Check **Pages remaining** in the portal's **Pages** tab.

## Import a page

1. Open **Administration > Portals** and select the organisation by title.
2. Open **Pages** and select **Import page**. In **Import portal page**, use **Select a page** to choose an existing page.
3. Review the settings below. Select **Import page** in the dialog when the choices are correct.
4. Check the page list for the expected title, folder and ID. Look for the **Home page** marker on the intended starting page.

| Setting | What to check |
| --- | --- |
| **Page title** | Use words the portal user will recognise. A title such as **Worker records** tells the user what to expect. |
| **Page ID** | Check the read-only identifier to distinguish pages with similar titles. |
| **Page icon** | Choose a recognisable icon and keep the title meaningful without it. |
| **Make home page** | Choose **Yes** for the intended landing page. Use **No** for an additional page. Check this choice during import. |
| **Folder** | For an additional page, choose a short folder name to group related work. The folder field can disappear when you choose a home page. |

![Make home page set to No in the import dialog.](/images/portals-home.jpg)

*Import example. The additional page is not selected as the home page.*

## Worked example — give a contractor a starting page

1. Choose a test portal and a page prepared for worker records. Check that its links lead to the intended worker and certificate processes.
2. Set **Page title** to **Worker records**. Choose **Yes** for **Make home page** and complete the import.
3. To review a page already in the list, select its title. **Edit portal page** shows the title, ID, icon and home-page setting. Choose **Save changes** only if you intend to change the page settings.
4. Return to the portal list and choose **Preview** on the correct row. Check the landing page and navigation without starting a record.

![Make home page set to Yes in the settings of a saved page.](/images/portals-home-saved.jpg)

*Saved example. Check the home-page marker in the Pages list as well.*

**Expected result.** The intended page opens first. A user with the appropriate record access should be able to follow the links to their work. Sign in with an authorised test subaccount. Check that the **Worker records** list, certificate count and links all reflect the same subcontractor. A custom page can use several processes. Check [each process filter](/platform/portals/data-access/#match-records-to-the-portal) individually.

## Troubleshooting

- **No starting page or Preview shows “Portal not found”.** Verify the portal and its URL. Check that a page has been imported and that the correct row carries the home-page marker.
- **The page opens with an empty list.** Check the list's source, the imported process, matching conditions and the user's role in the record. Test with one known eligible record.
- **A custom page shows unexpected information.** Pause access to the affected workflow through your administrator. Review the page's data requests and the server-side access configuration. Hiding a widget alone cannot secure its data.

## Related guides

[Build a page](/platform/pages/) · [Shared processes](/platform/portals/shared-process/) · [Secure Data Access](/platform/portals/data-access/)
