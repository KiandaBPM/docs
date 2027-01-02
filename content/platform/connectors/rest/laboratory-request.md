---
title: "Create a test request and read it back"
linkTitle: "2. Create and read"
weight: 2
typora-root-url: ..\..\..\..\static
description: "Map a nested JSON request with Create item, calculate urlPath from the returned ID and use Find items to prove which record the service stored."
---

A value on a form can come from typing or from a lookup. To prove that a service stored the value, change the local copy and read the record back. A successful read should restore the saved value and return the ID you asked for.

Use the [four laboratory methods](/platform/connectors/rest/laboratory-tests/#set-up-the-connection) and a practice process you can edit. The POST call creates a real object on a public test service. Use fictional data and keep the form open until you [remove your practice object](/platform/connectors/rest/laboratory-amend/#remove-only-the-practice-request).

## Build a test form

1. In **Administration > Designer**, choose **Add new process**. Name it **PLM Laboratory** and call its first form **Laboratory testing**.
2. Add the controls below under **Controls > Input**. Use [Text box](/platform/controls/input/textbox/) except for **Revision**, which uses [Number](/platform/controls/input/number/). Keep the last three fields visible and clear **Enabled** on each. Let rules and the expression supply their values.
3. Add four [Buttons](/platform/controls/actions/button/) under **Controls > Actions**. Name them **Request test**, **Read test**, **Amend test** and **Delete practice test**. For footer buttons set **Show in form body** to **No**. Keep **Close** separate. Hide or remove the default Save and Submit buttons in this practice design.
4. Save the **design**. The four buttons need no **Save form** or **Submit form** rule. The service stores the request. The practice form holds its ID only for this visit.

| Field | Practice value or purpose |
| --- | --- |
| Request name | `Material laboratory test` |
| Material code | `MAT-00124` |
| Revision | `2` |
| Test type | `Tensile strength` |
| Status | `Requested` |
| Priority | `Normal` |
| Lab request ID | Initially blank. Set **Name (Unique)** to `labRequestID` for the expression below. Keep this value as text. |
| Service reply | Initially blank. Shows the latest read ID, update time, deletion message or error. |
| Request path | A calculated text box for calls to an existing request. |

### Calculate the path

Edit **Request path** with the pencil. Open **Expression** using the ellipsis. Use the [Expression builder](/platform/rules/general/expression-builder/) to insert the **Lab request ID** field after the plus sign. Check the unique name and preserve the quotes around the path prefix.

```text
'/objects/' + [labRequestID]
```

[![Expression on Request path with the quoted /objects/ prefix followed by a plus sign and the labRequestID field.](/images/rest-lab-expression.jpg)](/images/rest-lab-expression.jpg)

When the returned ID is `LAB-17` in the simulation, the result is `/objects/LAB-17`. In Kianda use the actual value returned to your form. **Before creation, the prefix alone is incomplete.** Check the ID in the rule condition, since the path can already contain text.

In the tested lookup, entering the expression directly in **Input mapping** failed to resolve the address. Calculating it in the text box and selecting that field for `urlPath` worked. Supply the entire relative path, including `/objects/`, exactly once.

## Request test with POST

Select **Request test > Add a rule > Data > Create item**. Choose **Select data source > PLM Laboratory REST > Request test**. In **Input mapping**, select a form field on the left and expand **requestBody** on the right. Use **Add mapping** for each further pair.

| Form field or text | Data source field |
| --- | --- |
| Request name | `requestBody > name` |
| Material code | `requestBody > data > materialCode` |
| Revision | `requestBody > data > revision` |
| Test type | `requestBody > data > testType` |
| Status | `requestBody > data > status` |
| Priority | `requestBody > data > priority` |

1. Keep the method's `/objects` path. Leave `urlPath` unmapped on this create.
2. Under **On success mapping**, choose **Lab request ID** on the left and **responseBody > id** on the right. An identifier can contain letters and leading zeroes.
3. Under **On error mapping**, choose **Service reply** and **Error message** for this isolated test. Confirm with **OK**. In a shared app, show people a safe message and keep technical details restricted.

[![On success mapping pairs the Lab request ID form field on the left with id on the right.](/images/rest-lab-created.jpg)](/images/rest-lab-created.jpg)

**Recommended checks.** Set the six inputs to **Required** and enable **Perform validation** on **Request test** and **Amend test**. Under **Edit conditions** on the create rule, require **Lab request ID Is blank**. This prevents a second create after a successful response. If the first response is lost, the service may already have created a request. Check the service before retrying.

## Read test with GET

1. On **Read test**, use **Add a rule > Data > Find items**. Choose **PLM Laboratory REST > Read test**. Require **Lab request ID Not blank** in [Edit conditions](/platform/rules/general/conditions/). Set **Map results to table** to **No**. Use an online read.
2. In **Input mapping**, choose **Request path** on the left and **urlPath** on the right. Select the top-level field alongside **requestBody**. The path identifies the single object.
3. In **Results mapping**, select the following destinations and response properties. Use **On error mapping** to put **Error message** into **Service reply**. Select **OK**.

| Form field | Data source field or text |
| --- | --- |
| Service reply | `responseBody > id` |
| Material code | `responseBody > data > materialCode` |
| Priority | `responseBody > data > priority` |

[![Results mapping sends id to Service reply, materialCode to Material code and priority to Priority.](/images/rest-lab-results.jpg)](/images/rest-lab-results.jpg)

The requested ID stays in **Lab request ID**. Only a fresh match in **Service reply** confirms which record came back. This short example refreshes two business fields. **Revision**, **Status**, **Test type** and **Request name** remain as entered. Add result mappings for those fields if you need to reload the entire request.

**Prevent stale results.** Add a [Set form field](/platform/rules/data/set-form-field/) rule before **Find items** to clear **Service reply**, **Material code** and **Priority**. Leave the values on the right empty. Keep the ID intact and **Perform validation** off for **Read test** so it can restore a missing value. A service can return an empty result without triggering an [error mapping](/platform/rules/general/mappings/).

## Prove the read

Configure [Amend test and Delete practice test](/platform/connectors/rest/laboratory-amend/) before running the live exercise. Then save the design and select **Run**.

1. Enter the six practice values. Select **Request test** once. Check for a new ID and a path ending with that ID. Keep the ID available until cleanup. If it is blank, stop.
2. Change **Material code** to `LOCAL` and **Priority** to `High` on the form. Leave **Amend test** alone.
3. Select **Read test**. Expect `MAT-00124` and `Normal` to return. Compare **Service reply** with **Lab request ID**. Both must show the same non-empty ID.

If the service returns a list, check the last part of the path. If a value stays blank, check the **responseBody > data** branch. Do not send an update until the returned ID, material and priority agree with the request you created.

[Next, change the priority at the service and verify it independently](/platform/connectors/rest/laboratory-amend/).
