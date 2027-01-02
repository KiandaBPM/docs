---
title: "Data rules"
weight: 3
typora-root-url: ..\..\..\..\..\static
---

**Data rules** move values between fields and records. Start by identifying where the information belongs. A value on the current form, a linked child record and an item in a connected data source can each require a different rule.

For connected data, choose the operation deliberately. **Create item** adds a record, **Find items** reads matches, **Update item** changes an existing record and **Delete item** removes one. Reading a value into the form leaves the source unchanged.

**Calling a remote function?** Use the same Data rules. When you select a function, Kianda recognises its parameters and lets you map form values to them. For example, [Find items with FindUsers](/platform/connectors/active-directory/find-users/) sends a logon name to Active Directory. [Create item with CreateUser](/platform/connectors/active-directory/create-user/) sends the inputs for a new account.

**Try all four operations.** [Build a SQL materials app](/build-with-sql/) with a practice database. Capture the key returned by Create item, use it for the next update and practise deletion on a separate test row.

**Working with a REST API?** [Order a lab test and change its priority](/platform/connectors/rest/laboratory-tests/). Check the HTTP method as well as the rule. In this example, both PUT and DELETE use **Update item** to pass the [path of the verified request](/platform/connectors/rest/laboratory-amend/#remove-only-the-practice-request).

**Using a SOAP operation?** [Check a country code with Find items](/platform/connectors/soap/country-lookup/). Use **Input mapping** to send the code and **Results mapping** to read the name. Clear the last answer before a retry.

**Example — read or change supplier details**

A buyer selects a supplier and sees its payment terms. Use **Find items** to read the terms into the purchase request. If the buyer needs to change the supplier's terms in the directory, that is a separate **Update item** action.

![Find items copies terms from the directory into the request. Update item can write terms from the request back to the directory.](/images/rule-guide-direction.svg)

*The arrow points to the destination of the mapped value.*

## Getting started with Data rules

Open a test process in **Administration** > **Designer** with **Administrator** or **Design business process** access. Select the field, button, form or process that should trigger the action. Choose **Add a rule** > **Data**.

| What do you want to do? | Choose |
| --- | --- |
| Clear a field, copy a value or calculate one with an [expression](/platform/rules/general/expression-builder/) | [Set form field](/platform/rules/data/set-form-field/) |
| Update a field on a linked child record | [Set subform field](/platform/rules/data/set-subform-field/) |
| Read one record into fields or many records into a table | [Find items](/platform/rules/data/find-items/) |
| Add a record to a connected source | [Create item](/platform/rules/data/create-item/) |
| Change mapped values on an existing record | [Update item](/platform/rules/data/update-item/) |
| Remove an item from a connected source | [Delete item](/platform/rules/data/delete-item/) |

![Data menu with Set form field and Set subform field above Find items, Create item, Update item and Delete item](/images/rule-guide-data.jpg)

*The first two actions have similar names. Check which field you want to set.*

### Load details for one supplier

Use a **Supplier** list that displays the supplier name and stores the directory record's **Process ID**. The account running the lookup needs read access to **Supplier Directory**. Add three text boxes to the request for **Supplier code**, **Payment terms** and **Contact email**. Save the design before adding rules.

1. Select **Supplier** and add **Data** > **Set form field**. Name it `Reset supplier details before lookup`. Under **Field value mapping**, select each text box on the left and leave its **Value or expression** empty. Leave the rule unconditional so it also runs when someone clears the list.
2. On the same field, add **Data** > **Find items**. Name it `Load selected supplier`. Under **Edit conditions**, choose **Supplier** > **Not blank**.
3. Choose **Supplier Directory** under **Select data source**. In **Data source filter**, match the directory's **Process ID** to the request's **Supplier** using **Equals**. Set **Map results to table** to **No**. This example uses **Max rows** of `1`.
4. Under **Results mapping**, select each receiving **Form field** on the left and its matching **Data source field or text** on the right. Click **OK**. In **Rules** on **Supplier**, put the reset before the lookup, then save the design.

![Set form field maps Supplier code, Payment terms and Contact email to empty values](/images/rule-guide-reset.jpg)

*The reset runs on every selection change. It leaves the Supplier list itself alone.*

![Supplier Directory selected with Process ID Equals Supplier and Map results to table set to No](/images/rule-guide-filter.jpg)

*The condition decides whether to search. The filter identifies the directory record.*

![Results mapping copies Supplier code, Payment terms and Contact email from the directory on the right to the request on the left](/images/rule-guide-mapping.jpg)

*Read each mapping from right to left. The two sides can have the same field names.*

### Check a change and a missing result

Select a test supplier with **30 days** payment terms. Switch to one with **14 days**, then clear the selection. Check that the terms change to **14 days** and then clear along with the code and email.

**Find items** can return no matching record without clearing a previous value. If old details remain, check that the reset runs first and has no condition. If all three fields stay blank for a known supplier, check the stored ID, read access and the direction of each mapping. A blank result alone cannot tell you why the lookup failed.

For several matches, try a list of cities in SharePoint. Filter by the selected **Country**, set **Map results to table** to **Yes** and map the city name to a table column. Selecting **Portugal** should return the matching cities. Set the row limit to accommodate the results.

### Set subform field

A subcontractor's certificate has its own record. The [Sub-Form control](/platform/controls/layout/subform/) displays it in a pre-qualification questionnaire. When an approver accepts the evidence, use [Set subform field](/platform/rules/data/set-subform-field/) to mark the certificate as verified. Use [Set form field](/platform/rules/data/set-form-field/) for a value on the questionnaire itself.

### Before writing to a data source

Check which operations the connection and account allow. For an update or deletion, first check the filter with **Find items** on test records. Match a unique ID and check the returned record before using that filter to write. A supplier name can match more than one record.

For **Create item**, use **On success mapping** to keep an ID if the source returns one. Use **On error mapping** to capture an error. If a create fails, check whether a record exists before trying again.

### What's next  ![Idea icon](/images/18.png)

See [Mappings](/platform/rules/general/mappings/) for field pairs and [Multiple rules](/platform/rules/general/multiple-rules/) for a worked example with a missing supplier code.
