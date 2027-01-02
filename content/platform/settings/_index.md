---
title: "Settings"
typora-root-url: ..\..\..\..\static
description: "Find the workspace settings for branding, mobile, regional formats, sign-in and general preferences. Check a welcome page without changing access."
---

Use **Settings** for changes that affect the workspace, such as the logo people see after sign-in, the welcome page or the default time zone. For one person's preferences, start with [their profile](/platform/general/quickaction/#user-profile). To change a single dashboard, open [the page editor](/platform/pages/).

## Accessing the Settings page

As a workspace administrator, select the **Administration** cog in the top-right toolbar and choose **Settings**. The page is headed **Subscription**. Choose one of the six cards below. **Storage Files** has its own entry on the Administration menu.

[![Style Settings for logos, themes and CSS beside Login Branding for the login page.](/images/access-branding.jpg)](/images/access-branding.jpg)

*Select the image to enlarge it. The logo inside the workspace and the logo on the sign-in page have separate settings.*

| Task | Card to open |
| --- | --- |
| Change the workspace logo, theme or welcome dashboard | [Style Settings](#create-your-own-style) |
| Change the screen people see before signing in | [Login Branding](#login-page-settings) |
| Set the app name and home screen icon | [Mobile App](#mobile-settings) |
| Check date and number formats or the default time zone | [Regional Settings](#regional-settings) |
| Change how people authenticate | [Single Sign-On](#single-sign-on-sso) |
| Check company details, email, platform preferences or special dates | [General Settings](#general-settings) |

For a read-only check, use **Back** without saving. Before an approved change, record the current value and decide how to check the result. Select **Save changes** when ready. Reopen the card to verify the value.

<a id="create-your-own-style"></a>

## Style Settings

Open **Style Settings** to reach **Appearance**.

- **Logos** — choose **Browse** or supply an image URL. The suggested size for **Main logo** is 200 × 65 pixels. **Compact logo** uses 45 × 45 pixels when the menu is collapsed. Check both states.
- **Layout** — **Boxed layout** constrains the content width. **Right-to-left layout** changes the direction. Leave mobile zoom available so people can enlarge text. Check **Disable mobile zoom** if a user cannot zoom.
- **Welcome page** — select **Change page** to choose a dashboard. Check [who can open that page](/platform/pages/#who-can-use-the-page) before making it the starting point.
- **Theme** — start with a built-in theme. Check text contrast, selected controls and error messages on a real form.
- **Custom CSS** — use **Stylesheet URL**, **Browse** or **Edit** for a workspace stylesheet. Keep a copy of the previous version and test a change on several dashboards and forms. For one section of a form, consider a [panel](/platform/controls/layout/panel/) first.

<a id="login-page-settings"></a>

## Login Branding

Use **Login logo**, **Background colour** and **Text colour** to make the Kianda login page recognisable. **Left tagline** allows up to 25 characters and **Right tagline** up to 20. Use short wording that is safe to show before sign-in.

If people go straight to an identity provider, check which sign-in page they actually see. The provider controls its own screen.

<a id="mobile-settings"></a>

## Mobile App

Set **App name** (up to 45 characters) and **Home screen name** (up to 12). For example, use *Practice purchases* and *Purchases*. Supply a square **App icon** of 512 × 512 pixels. **Launch background colour** sets the launch background and **Theme colour** sets the app theme colour. Check the label, icon and launch screen on a device your team uses.

## Regional Settings

Inspect **Regional format** for dates and numbers, and **Time zone** for the workspace default. Compare **Current time & format** with a known local time. If a buyer reads `04/05` differently from the approver, compare the same date with a day above 12, such as 23 April. This makes the day and month unambiguous.

If a reminder runs at the wrong hour, check its [scheduled task](/platform/automation/scheduled-tasks/) and recorded run time before changing a workspace default.

## Storage Files

Return to **Administration** > **Storage Files**. On **Storage**, check whether you are in **Public Files** or **Private Files** before choosing **Upload File**. Treat public files as suitable for anyone to see. Put restricted material only in an approved location and verify the intended audience. Check where a logo or stylesheet is used before replacing it.

## Single Sign-On (SSO)

Open **Single Sign-On** to review **Sign-in options**. Provider choice and automatic redirection affect access to the workspace. Follow the [SSO guide](/security/sso/) to plan a pilot and recovery route before saving a change. For Microsoft 365, [select the connection and test sign-in](/platform/connectors/office-365/sign-in-pilot/) with an ordinary user. To change only the login logo, use **Login Branding**.

## General Settings

- **Company details** — check business name, contact and address details. Use the subscription ID, plan and renewal information to identify the right subscription privately.
- **Platform preferences** — check **Use a custom email connector** for SMTP delivery. A delivery change can affect several processes. Confirm the sender, test recipient and expected message before any authorised test.
- The other preferences include **Load widgets and processes from cache first**, **Automatic system updates**, **Use the updated form interface**, **Enable chat** and **Compress form data** (gzip). Record the original state before testing one change at a time in a practice workspace.
- **Change global administrator** lets you name a successor for the workspace. Check their access before the handover.
- **Special dates** — review existing entries before using **Add special date**. Check how a process uses those dates before relying on them for a deadline.

## Worked example — check the buyer's first screen

Suppose the team wants buyers to land on **Practice purchases** and see the company logo even with the menu collapsed. You can check the plan without saving anything.

1. Open **Style Settings**. Check the **Compact logo** and the **Welcome page**. Use **Back**.
2. Open **Practice purchases** and check its page audience. Check the purchase list's audience and filters separately.
3. Compare the intended experience with a buyer's view. Check the page title, the collapsed menu and a known purchase ID.

**Expected result.** The buyer can open the dashboard, recognise the small logo and find the permitted purchase.

<details><summary>The dashboard opens but the buyer cannot find one purchase. Should you change the welcome page?</summary>
<p>The welcome page already took the buyer to the correct dashboard. If the list is missing, check widget visibility. If the list appears, compare its filters with <a href="/security/process-level-security/">access to that record</a>.</p>
</details>

## Best practices

Keep a record of what changed, who it affects and how to restore the previous value. Check the result with an ordinary user as well as an administrator. For sign-in changes, agree a recovery procedure with the identity team in advance.

[Manage users and groups](/platform/users-groups/) · [Plan sign-in](/security/sso/) · [Find another administration tool](/platform/administration/)
