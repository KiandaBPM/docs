---
title: "Quick action menu"
weight: 1
typora-root-url: ..\..\..\..\static
description: "Create and edit dashboards, prepare for offline work, check notifications and manage your own account from the workspace toolbar."
---

## Introduction

The **Quick action menu** is the toolbar at the top right of your workspace. On **Home** or a dashboard, the controls you see depend on your permissions and the page. The three dots on a running form open [form quick actions](/platform/designer/forms/quick-actions/) for that record.

![The plus creates a page, the pencil edits the current page and the circular arrows refresh the online session.](/images/workspace-page-controls.jpg)

*From left to right — [create a page](#create-a-new-page), [edit this page](#edit-current-page), [refresh the session](#online-session-refresh). Use the [bell](#user-notifications) for alerts and your [profile](#user-profile) for account options.*

## Create a new page

Use the plus when a team needs a new dashboard. To start a new record, use a named button on a page. To design the form, open [Administration](/platform/administration/) > **Designer**.

**Worked example — a private practice register**

Use a test workspace where you have permission to create pages. If you already built **Practice purchases** in Quick start, [edit that page](#edit-current-page) or inspect the dialog and choose **Close**.

1. Select **Create a new page** (plus). In **Create dashboard page**, enter `Practice purchases` as the **Title**.
2. Check the generated **Name**, `practice-purchases`. It identifies the page in its address and must be unique. You can adjust it here. It becomes read-only after creation.
3. Under **Visible to**, select your test account. You can choose users or groups. **If you leave it empty, the page has no audience restriction.** The page, its widgets and the underlying records have [separate access settings](/platform/pages/#who-can-use-the-page).

[![Create dashboard page with Practice purchases as Title and practice-purchases as Name. The audience has yet to be selected.](/images/workspace-dashboard.jpg)](/images/workspace-dashboard.jpg)

*Select the image to enlarge it. The example shows the dialog before you choose the audience.*

4. Choose an **Icon** for the menu if useful. **Group** places the page under a heading or parent page. **Sort order** positions it among its neighbours. For example, use `1` for requests and `2` for reports. **Enable favourites?** lets readers use **Add to favourites** to save their own shortcut.
5. Select **OK** to enter the editor. Add a [List widget](/platform/pages/list/) and choose the published process it should show. For the exact columns and launch button, follow [Build the purchase register](/quick-start/publish-your-process/#build-the-purchase-register).
6. Confirm the widget with **OK**, then select **Save** in the page toolbar. Look for **Page saved successfully**. Return to **View mode** and reopen the dashboard. The List should still be there, even if it has no rows yet.

## Edit current page

Open the dashboard you want to change, check its title and select **Edit current page** (pencil). The widget menu appears. Choose the control that matches your change.

| To change… | Use |
| --- | --- |
| Who can open the dashboard or where it appears | **Page settings** in the page toolbar |
| Which records or columns a List shows | **Update configuration** on the widget (pencil) |
| The widget's layout, heading or visibility | **Update widget settings** on the widget (cog) |

Select **Save** in the page toolbar to keep your changes. **Stop editing page** discards outstanding edits. The bin in the page toolbar affects the whole dashboard. To remove just one item, see [Edit mode](/platform/pages/#edit-mode).

## Online session refresh

Use **Online session** (circular arrows) while connected to prepare this device for offline work. To see the latest rows in a single List, use that widget's refresh control.

1. Save any work in progress. On the device you will use, select **Online session**. Wait for synchronisation to finish and look for **Ready for offline use**.
2. In your profile, switch on **Work offline**. Open the page and form you need. Check a known record and a lookup you expect to use. A visible widget alone cannot tell you whether its data is available.
3. Switch **Work offline** off to return online. In the relevant List, select **Refresh results** and open the record to check your changes. If the list still looks empty, [check for a pending submission](/low-code/pwa/#if-a-submission-is-missing) before trying again.

[Install Kianda and practise an offline inspection](/low-code/pwa/). Check the last value you entered and open any required attachment after reconnecting.

**For process developers.** Test the [offline setup](/platform/pages/#offline-availability) without a connection on the intended device before relying on it. If a shared supplier lookup is empty, check access online first. If one process prepares shared data for offline use, refreshing the session runs its local cache rules. Enable caching on that central process only. Check that the lookup on the purchase form reads the right fields from the cache.

## User notifications

Select the bell to read notifications. A number beside it indicates new notifications. For example, a [User alert](/platform/rules/communications/user-alert/) can invite you to review a purchase. Select the alert and check the record ID and current form. If you can read the form but cannot act, check the assignment with the process owner. Receiving an alert does not grant edit access.

## User profile

Select your profile at the top right to check your name, account and role. Select it again to close the panel.

![Account actions for Update My Profile and Change Password, preferences for Work offline and Push notifications, and the Sign-Out button.](/images/workspace-account.jpg)

- **Profile picture.** Select the photo to update it. Use **Browse** to choose an image. A square image of 300 × 300 pixels is a good starting size.
- **Update My Profile.** Check your job title, department and phone number. Select **Update Profile** to keep changes or **Close** to leave.
- **Change Password.** For a Kianda password, enter the current password and the new one twice, then confirm. If your organisation manages sign-in through [single sign-on](/security/sso/), follow its password instructions.
- **Work offline** switches this session into or out of [offline mode](#online-session-refresh).
- **Push notifications** controls device notifications where supported. Check the browser or device permission if alerts appear under the bell but you receive no push notification.
- **Sign-Out** ends your session after confirmation. Check for pending offline work first.
- **System version** identifies the version you are running. Select the version number to view its release notes.

<a id="whats-next--idea-iconimages18png"></a>

### What's next

[Plan a dashboard](/platform/pages/) · [Build a process](/platform/designer/) · [Investigate a problem](/platform/general/support/)
