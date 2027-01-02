---
title: "Amend a request and remove the practice copy"
linkTitle: "3. Amend and delete"
weight: 3
typora-root-url: ..\..\..\..\static
description: "Pass a calculated path to PUT and DELETE, protect the target with a matching read and verify the outcome with a second GET."
---

An update needs two things. The **address** tells the lab which request to change. The **body** tells it what the request should contain afterwards. In this example you will change the priority to **High** and prove the same lab request still belongs to the same material.

Use the [laboratory methods](/platform/connectors/rest/laboratory-tests/) and the [form with Request path](/platform/connectors/rest/laboratory-request/). Configure both actions before you run the form. Keep this exercise in an isolated design with fictional data. Sending a request from **Run** can change the external service immediately.

## Amend test with PUT

1. Select **Amend test > Add a rule > Data > Update item**. Choose **PLM Laboratory REST > Amend test**. Check that the saved method uses **PUT**.
2. In **Input mapping**, pair **Request path** with **urlPath**. Add the [same six body mappings as Request test](/platform/connectors/rest/laboratory-request/#request-test-with-post). This service uses PUT for replacement. Sending only the priority risks losing other properties.
3. Under **On success mapping**, choose **Service reply** on the left and **responseBody > updatedAt** on the right. Under **On error mapping**, put **Error message** in **Service reply** for this exercise. Select **OK**.

[![Seven input mappings for Amend test. Request path goes to urlPath above name, materialCode, revision, testType, status and priority.](/images/rest-lab-replace.jpg)](/images/rest-lab-replace.jpg)

*Check the first row separately. It supplies the address. The six remaining rows supply the complete body.*

[![On success mapping puts updatedAt in Service reply.](/images/rest-lab-ack.jpg)](/images/rest-lab-ack.jpg)

*The reply now holds a timestamp. Read the object again to check the saved value.*

## Remove only the practice request

For a normal list or table, use [Delete item](/platform/rules/data/delete-item/) with a unique filter. This REST service requires a **path** such as `/objects/LAB-17`. In the rule editor used for this example, **Delete item** did not expose the input for that path. The following configuration was tested with this connector.

1. Select **Delete practice test > Add a rule > Data > Update item**. Give the rule a clear title such as **Delete the verified practice request**.
2. Under **Select data source**, choose **PLM Laboratory REST > Delete practice test**. Check **DELETE** on the method itself. **Update item** supplies the input mapping here. The selected REST method sends the HTTP request.
3. Map **Request path** to **urlPath**. This method has no request body. Under **On success mapping**, set **Service reply** from **responseBody > message**. Under **On error mapping**, put **Error message** in **Service reply**.
4. Use **Edit conditions** to require **Lab request ID Equals Service reply** **And** **Lab request ID Not blank**. Select the two fields from the form. Confirm the group and the rule with **OK**.

[![Update item with Delete practice test selected. The input mapping passes Request path to urlPath.](/images/rest-lab-path-rule.jpg)](/images/rest-lab-path-rule.jpg)

*Verify the method name and the path together. An update rule pointing to Amend test would send PUT.*

[![Two conditions joined by And require the requested ID to equal the service reply and to contain a value.](/images/rest-lab-guard.jpg)](/images/rest-lab-guard.jpg)

*Two blank fields can be equal. The second condition rules out that case.*

**Recommended checks for both actions.** Apply the same two conditions to **Amend test**. Clear **Service reply** before every read and whenever the target changes. Keep the matched ID until the write rule has checked it. If you add a confirmation field, require an explicit choice and reset it on every new lookup. Keep all writes off the form's load event.

Matching IDs prevent some mistakes. They cannot establish ownership on a public service. Always use the ID returned to this form by **Request test**. Keep the practice deletion out of a production workflow. A real lab may require a cancellation reason and a retained history.

## Run one complete check

Save the design and select **Run**. Use one visit for the entire check. Each read replaces the material code and priority on screen.

| Action | What to check |
| --- | --- |
| 1. [Request a test](/platform/connectors/rest/laboratory-request/#prove-the-read) at **Normal** priority | A new **Lab request ID** appears. Keep it throughout. |
| 2. Change the local priority to **High**, then select **Read test** | **Normal** returns. Check `MAT-00124` and matching IDs. |
| 3. Change **Priority** to **High** again. Select **Amend test** once | **Service reply** changes to the update time. The lab ID stays the same. The delete condition should now be false. |
| 4. Set the local priority to **Normal**. Select **Read test** | **High** returns. The new read puts the matching ID back in **Service reply**. |
| 5. Confirm this is your disposable request. Select **Delete practice test** once | A deletion message replaces the returned ID. |
| 6. Keep the ID and select **Read test** again | In the tested run, **On error mapping** showed `NotFound Not Found`. Check the original path and the preceding acknowledgement before treating this as evidence of removal. |

## If the result differs

- **An action does nothing.** Inspect the two conditions. A timestamp, a previous error or an empty reply cannot identify the record. Select **Read test** again and check the returned fields.
- **The wrong properties change.** Inspect the six PUT inputs. In a shared app, fetch the complete current record and check for a newer version before replacing it. The two-field practice read proves only those two values.
- **The service is unavailable or the result is uncertain.** Stop writing. Check the connection, provider limits and original ID. A timeout alone cannot tell you whether a write happened. When the service recovers, read the same object before deciding how to continue.

[Next, link the test to a revision in the materials app](/platform/connectors/rest/laboratory-revision/).
