---
title: "Portal properties and attributes"
weight: 2
typora-root-url: ..\..\..\..\static
---

A **portal property** describes one portal. The title helps administrators recognise it, the URL path identifies its address and the description explains its purpose. A **custom attribute** adds a named property that can hold a different value for each portal.

Use **Portal attributes** on the portal list to define the property once. Use **Properties** inside an individual portal to set its value. This distinction matters when two organisations use the same process.

## When to add an attribute

Use a custom attribute for information that varies by portal, such as a service region. A title names the portal and a path forms its address. If two subcontractors work in the same province, matching the province could return both companies' records.

For private data, use a unique identifier from [subcontractor onboarding](/platform/portals/automate-onboarding/). In that design, **Update user property** writes the subcontractor code to the **portal account**. All its subaccounts inherit the identifier. Defining a field in **Portal attributes** alone leaves the value empty. Confirm that the value available to your process filter matches the saved account identifier.

## Define the property

You need portal management access. Before changing a shared definition, check which portals and filters use it.

1. Open **Administration > Portals** and choose **Portal attributes**.
2. In **Portal custom attributes**, check the **Property** column for an existing definition. Reuse it if it represents the same information.
3. If a new definition is needed, select **Add attribute**. Enter a **Property name** in **Create property** and select **OK**. Close the list when finished.

![Province listed as a property above the Add attribute button.](/images/portals-attribute.jpg)

*The name in this list defines what administrators can record.*

## Set a value for one portal

1. Select the portal title and open **Properties**. Check **Portal title** and **Portal URL** to confirm the organisation.
2. Expand **Portal attributes** and enter the value in the named field.
3. Select **Save Changes**. Reopen the same portal and check the value before using it in a condition.

![A blank Province field under Portal attributes in the Properties tab.](/images/portals-attribute-value.jpg)

*The field can exist while its value is still empty.*

## Worked example — record a service area

1. Define **Province** once, or reuse the existing property.
2. Open **Alder Engineering** and set **Province** to **Leinster**.
3. Open a second test portal and check its own value separately.

**Expected result.** The same field is available on both portals. Each organisation's value should reflect its own service area. If the second organisation also operates in Leinster, a province match alone would be too broad for private worker records.

## Use attributes in a process filter

In **Processes**, open the process configuration and choose **Process filter conditions**. Compare the relevant record field with the corresponding portal value. For example, a regional directory can compare a record's **Service area** with **Province** when regional sharing is intended.

If the field is missing, check the shared definition. If it is blank, check the selected portal's saved value. If a change could broaden access, review the affected filters and run the [two-organisation checks](/platform/portals/data-access/) before using live records.

## Related guides

[Build a first portal](/platform/portals/b2b-portals/) · [Shared processes](/platform/portals/shared-process/) · [Portal users](/platform/portals/partner-profile/)
