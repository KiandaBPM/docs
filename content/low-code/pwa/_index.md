---
title: "Kianda as a Progressive Web Application (PWA)"
linkTitle: "PWA"
description: "Install Kianda, prepare a device for offline work and check that an inspection, its final values and its photos reached the right record."
weight: 7
typora-root-url: ..\..\..\static
---

## What is a PWA?

A **Progressive Web Application (PWA)** is a website you can install and open from an app icon. Kianda uses your usual workspace, sign-in and permissions. You can also keep using Kianda in a browser.

Imagine walking into a warehouse with poor reception. You need to record which exit you checked, add a photo and let a colleague see the result. Three things matter at different times. **Install** the app for easy access, **prepare** the forms and data while connected, then **verify** the saved record and its files when you return online.

- [Install on Android, iPhone, iPad or desktop](#how-to-install-the-kianda-pwa)
- [Try an offline inspection](#try-an-offline-inspection) or [check a missing submission](#if-a-submission-is-missing)
- [Prepare a shared lookup as a designer](#prepare-a-shared-lookup)

## Why Choose a PWA for Enterprise Applications?

A team can use the same process on a phone in the warehouse and a computer in the office. Administrators distribute the workspace address and manage the application centrally. Each person still needs access to the page, the process and the data it uses.

### What can I do without a connection?

A form can use data already stored on that device. For example, a supplier list can show the last set of names prepared for offline use. A live stock check against another system needs a connection. If a decision depends on today's stock, check it online before making the decision.

Kianda uses an **Outbox** for changes waiting to be sent. Think of a submitted inspection as pending until you can open the saved record online. Your local copy of a supplier list and the Outbox serve different purposes. One provides information to read, the other holds work to send.

## How to Install the Kianda PWA

### General Requirements

Use a supported, up-to-date browser on the device you will take with you. Open the HTTPS address your administrator supplied, for example `https://your-workspace.kianda.com`. Sign in while connected and check that you can open the right workspace and page. Browser menus vary by version and device policy.

### Android Installation

1. Open the workspace in **Chrome**. If Chrome offers to install the app, check the workspace name and tap **Install**.
2. If there is no prompt, open **More** ![Chrome’s three-dot menu](/images/android-nav.png) and choose **Install and create shortcut > Install**. Some versions show **Add to Home screen** first.
3. Launch Kianda from the new icon and sign in if prompted. Check you can reach the expected form.

See [Chrome’s installation instructions for Android](https://support.google.com/chrome/answer/9658361?hl=en&co=GENIE.Platform%3DAndroid) if you only see a shortcut.

### iOS Installation

1. In **Safari** on your iPhone or iPad, open the workspace. Tap **Share** ![The Share icon, an arrow leaving a square](/images/ios-action.png). If necessary, open **More** to find it.
2. Select **Add to Home Screen**. If it is missing, scroll to **Edit Actions** and add it.
3. Check the name, turn on **Open as Web App** if offered and tap **Add**. Launch the icon and sign in.

See Apple's instructions for [iPhone](https://support.apple.com/guide/iphone/iphea86e5236/ios) or [iPad](https://support.apple.com/guide/ipad/ipad8f1f7a29/ipados).

### Desktop installation

Open the workspace and use the option for your browser. Confirm the name, open the app and check which account is signed in.

- **[Chrome](https://support.google.com/chrome/answer/9658361?hl=en&co=GENIE.Platform%3DDesktop)** — open **More > Cast, save and share > Install page as app**.
- **[Microsoft Edge](https://support.microsoft.com/en-us/edge/install-manage-or-uninstall-apps-in-microsoft-edge)** — open **Settings and more > More tools > Apps** and choose the option to install the site as an app.
- **[Safari on Mac](https://support.apple.com/en-ie/104996)** — choose **File > Add to Dock** or use **Share > Add to Dock**.

## Try an offline inspection

Use a training process where you can create a record and find it again. A designer can set up **Offline Site Check** with an **Inspection note** text box, an optional [File field](/platform/controls/input/file-upload/) called **Site photo** and a [List widget](/platform/pages/list/) showing that process. Make sure a test submission cannot start a real approval or send a notification.

### Before leaving coverage

1. Open the installed app or the browser you plan to use. Check your account and open the dashboard. Finish any work in progress.
2. On the [workspace toolbar](/platform/general/quickaction/#online-session-refresh), select **Online session** (circular arrows). Wait for **Ready for offline use**.
3. In your profile, under **Preferences**, turn on **Work offline**. Look for the aeroplane icon. Its label is **Session is offline**.
4. Open a **new** form from the dashboard. Check a value you know, such as a supplier name and its payment terms. If an essential choice is missing, resolve it while you still have coverage.

![Preferences with Work offline switched on.](/images/pwa-switch.jpg)

![The aeroplane at the right of the dashboard controls indicates an offline session.](/images/pwa-plane.jpg)

**Work offline** lets you rehearse with a connection still available. Before deploying to a site, also test opening the app, using the form and reconnecting on the intended device with Wi-Fi and mobile data switched off for the offline part.

### Submit one inspection

1. First try a note without a photo on the practice form. Enter `Bay 4 – Walkway clear` or another distinctive note you can recognise later.
2. Leave the field. Check the last value you entered and let any lookups or calculations finish. Submitting too quickly can miss the latest change.
3. Select **Submit** once and wait for the form to finish. Keep the same device, account and app available for synchronisation.

![The practice form has the note Bay 4 – Walkway clear with both optional File fields empty.](/images/pwa-note.jpg)

### Reconnect and verify

1. Restore the connection. If you enabled **Work offline**, switch it off under **Preferences**. Check that the session is online and allow time for pending changes to transfer.
2. Open the inspection dashboard. In the **List** header, select **Refresh results**. This updates the rows you see. The workspace refresh you used before leaving prepares the device for offline work.
3. Find the inspection by its reference, time or another column you recognise. Open it. Check the final note, the expected status and any files. If a colleague needs to act, check that the record reached the correct stage.

![The List header has Refresh results on the right, beside the plus for a new process.](/images/pwa-refresh.jpg)

**Expected result** — one record with the note you entered. In the practice run the List showed no records offline and still looked empty just after reconnecting. **Refresh results** showed the saved inspection. Opening it confirmed the last value.

![The inspection reopened online with the original note Bay 4 – Walkway clear.](/images/pwa-received.jpg)

## Check a photo separately

Repeat the exercise with a different note and a harmless test picture. A successful text submission tells you the note arrived. Check the picture independently.

1. **Check the destination online.** In Designer, open the File field and check **Save location > Destination**. Test the actual storage your team uses, such as **Kianda > Files** or a [SharePoint library](/platform/connectors/sharepoint/). Save a test record online, reopen it and open the file.
2. **Try the same file offline.** Prepare the device again. Start a fresh inspection and select **Browse**. To test taking a new photo, use a phone and a field configured for [media capture and images](/platform/controls/input/file-upload/#choose-file-types-and-upload-methods). Check that the device permits camera access.
3. **Look beside the filename.** Wait for the activity indicator to finish. If there is a warning triangle or an error, keep the original picture securely and stop. A filename can remain visible after an upload fails.
4. **Verify the picture online.** If the field reported no error, submit once. Reconnect, refresh the List, reopen the record and open the picture. Check that it is the right image and readable. Repeat for each destination your team uses.

![Site photo shows training-card.jpg with a warning triangle beside the remove button after a failed upload.](/images/pwa-warning.jpg)

**If you see `QuotaExceededError` while adding a file offline**, the browser could not store the file locally in IndexedDB. Keep the form open and retain the original file securely. Check available device space and ask your administrator to review the browser’s [site storage limits](https://developer.mozilla.org/en-US/docs/Web/API/Storage_API/Storage_quotas_and_eviction_criteria) and policies. Avoid clearing site data or signing out while work is pending.

Check the original record after reconnecting. To investigate a possible browser restriction, repeat the exercise with the same test file on another approved device using a separate training record. A local storage warning alone cannot tell you whether the destination will accept the file online.

## If a submission is missing

**Keep the original session available.** While a change may still be in the Outbox, avoid signing out, clearing browser data, removing the app or starting a replacement record.

| What you see | What to check next |
| --- | --- |
| The aeroplane is still visible | Check connectivity and switch off **Work offline**. Keep the app open while it reconnects. |
| A change is pending or an error appears | Note the message, process, time and reference. Check for an existing online record before retrying. If the original still cannot be sent, ask your administrator to investigate it. |
| The List is empty | Select **Refresh results**. Check the process, search text, filters and account. A List may exclude completed records. Ask someone with the right access to check before you submit again. |
| The record is there but the last value is wrong | Compare the value with your note. Check which rules ran when you left the field. Follow the process for correcting the existing record. |
| The picture is missing or will not open | Keep the original file. Check for an upload warning, the configured folder and access to the destination. If permitted, attach the file to the existing record online, then reopen it to check. |

### What would you do next?

{{< pwa-check >}}

## Prepare a shared lookup

**For process designers.** A cache is a local copy of data prepared while connected. Use a central process to prepare shared reference data, such as a supplier directory. Keep the selection small and include only fields each user needs and is allowed to see.

1. Create a process such as `offline-cache`. Add a process-level **onload** [Find items](/platform/rules/data/find-items/) rule. Select **Kianda > Processes > Supplier Directory**. Start with two permitted test records.
2. For this example, choose **Default**, turn on **Map results to table**, select a preview table and use **Override**. Map the process ID, supplier name, supplier code and payment terms to separate columns. Leave server paging off and set **Max rows** to `100` for this small example.
3. Set **Enable offline cache** to **Yes** on the central rule. Leave **Offline first?** at **No** for this comparison. Check the rows online and publish the tested process to your training workspace.
4. On the purchase form, use a [List field](/platform/controls/input/list/) for the supplier and a lookup to fill the code and terms. Leave caching **off** on the rules that read the shared data. Clear previous results before a new lookup so an unmatched supplier cannot inherit another supplier's details.
5. Refresh the online session. Kianda refreshes the process definition and runs its local cache rules. Check one supplier online. Switch to **Work offline**, open a fresh purchase and choose a different supplier.

![The Supplier list in a fresh offline form offers Alder Office Demo and Birch AV Demo.](/images/pwa-suppliers.jpg)

**Check the lookup as well as the list.** If Alder showed `SUP-001` and `30 days` online, choosing Birch offline should replace both values with `SUP-002` and `14 days`.

![Birch AV Demo is selected and Supplier details shows SUP-002 and 14 days.](/images/pwa-terms.jpg)

If the list is empty, check the same account online, then the central query, its row limit, field mappings and the most recent refresh. If the names appear but the details do not change, check the selected key and the consuming rule. Review [data access](/platform/connectors/connection-security/) before changing permissions.

## Key Benefits of Using Kianda as a PWA

### Offline Use

An inspector can work with prepared data away from coverage. Choose the [widgets available offline](/platform/pages/#offline-availability) and test the form each one opens.

### Improved Performance

Reusing a local copy reduces repeated requests for reference data. Refresh before a shift if names, locations or other choices have changed.

### Easy Installation and Maintenance

Teams can open a shared workspace address without an app store rollout. After a process update, reconnect and check the new version on a field device.

### Brand Consistency and Engagement

An administrator can set the [home screen name, icon and launch colours](/platform/settings/#mobile-settings). Where supported, users can manage **Push notifications** under [Preferences](/platform/general/quickaction/#user-profile).

### Cross-Platform and Responsive

People can use the same process on different screen sizes. Check the smallest supported screen with the keyboard open, especially the last input, file controls and **Submit**.

## Tips and Best Practices

- **Before a shift**, check a familiar lookup from a fresh form under the account you will use.
- **Before relying on a photo**, test the phone, camera, file size and destination together. Agree how to keep evidence securely if the upload fails.
- **At handover**, open the online record and check its values and attachments. Resolve any pending work before signing out or handing over the device.
