---
title: "Workflow rules"
weight: 1
typora-root-url: ..\..\..\..\..\static
---

**Workflow rules** control how work moves through a process and how the form responds to the person using it. In a simple sequence the first form is current when the process starts. Submitting it normally makes the next stage active.

Treat navigation, ownership and record access as separate decisions. Showing a form, making it current and assigning a person to it have different effects.

**Example — route a purchase for approval**

A purchase request needs approval. **Assign form** decides who owns the approval. **Go to form** can send the request back for changes. **Process security** controls who can open the record. Choose the rule that matches the decision you need to make.

## Getting started with Workflow rules

With **Administrator** or **Design business process** access, open a test process in **Administration** > **Designer**. Select the field or button that should start the action, then choose **Add a rule** > **Workflow**. Check [where to apply rules](/platform/rules/#where-to-apply-rules) when the action should happen on load or submission.

![Workflow menu showing Hide or disable, Make required, Go to form, Assign form, Process security, Start a process and Schedule a rule](/images/rule-guide-workflow.jpg)

*The seven Workflow rules in Designer.*

The examples use a **Purchase request** form followed by **Purchase approval**. The requester chooses a **Supplier** and enters an **Estimated cost (EUR)**. The approver can accept the request or ask for changes.

### Hide or disable

Use [Hide or disable](/platform/rules/workflow/hide-or-disable/) to show, hide, enable or disable a field, panel or form. On **Supplier**, show **Supplier details** when the selection is **Not blank** and hide the panel otherwise. Keep the list outside that panel. To restrict access to the record, check [Process security](#process-security).

### Make required

Use [Make required](/platform/rules/workflow/make-required/) when the requirement changes. On **Estimated cost (EUR)**, make **Supplier** **Required** when the cost is **Greater or equal** to `1000`. Under **Add otherwise action**, set **Supplier** to **Not Required**. Lower the cost again and check that the requirement clears.

### Go to form

Use [Go to form](/platform/rules/workflow/go-to-form/) to take the user to another form in the same record.

- For a **View request** button, select **Purchase request** and set **Set as current form** to **No**. The approval stays current. Leave the record open so the approver can read the request.
- To return a request when **Decision** **Equals** **Changes requested**, choose **Yes**. Put **Go to form** after **Submit form** and before **Save form** on the approval button. Check that the requester can reopen and edit **Purchase request**.

### Assign form

Use [Assign form](/platform/rules/workflow/assign-form/) to choose the next owner. Prepare two test groups, **Procurement approver** and **Finance approver**. On the **Submit** button of **Purchase request**, add two assignments before **Submit form**.

| Estimated cost (EUR) | Owner of Purchase approval |
| --- | --- |
| **Less than** `1000` | Procurement approver |
| **Greater or equal** `1000` | Finance approver |

In each rule, choose **Purchase approval** under **Select form**. Set **Assign to** to **Any user**, switch **Users** to **Groups** and choose only the matching group. Under **Existing user(s)** choose **Override** to replace the previous owners. **Append** keeps the existing owners and adds the selection.

![Purchase approval assigned to the Finance approver group using Any user and Override](/images/rule-guide-finance.jpg)

*The Finance rule includes exactly €1,000. Check that only Finance approver is selected in this rule.*

<picture>
  <source media="(prefers-reduced-motion: no-preference)" srcset="/images/rule-guide-route.gif">
  <img src="/images/rule-guide-route-still.png" alt="At €999.99 Procurement owns the approval. On resubmission at €1,000 Finance takes over. At €980 Procurement takes over again." style="max-width:100%;height:auto">
</picture>

*Illustrated example. Each time the requester resubmits after a change, Override replaces the previous group.* [Replay the GIF](/images/rule-guide-route.gif) · [View the still](/images/rule-guide-route-still.png)

Save the design. In a test workspace, use a supplier and positive totals so validation can pass. Check **Assign to** in the process list for €999.99 and €1,000. Return the €1,000 request for changes, revise it to €980 and resubmit. Only **Procurement approver** should own the approval. If both groups remain, check **Override** and the selected groups on both rules.

### Process security

Use [Process security](/platform/rules/workflow/process-security/) to change access to this instance. If an approver owns the form but cannot open the record, check the security users for the instance. Test with an approver account and an account outside the intended group. Check access to the record separately from the ability to edit the current form.

### Start a (sub) process

Use [Start a process](/platform/rules/workflow/start-a-process/) to work with the same process design or another one. To read an existing supplier's payment terms, set **Lookup existing process?** to **Yes**, identify the supplier by **Process ID** and map the result back. Choose **No** to create a new supplier. Use a deliberate action for creation so changing a selection does not create duplicates.

### Schedule a rule

Use [Schedule a rule](/platform/rules/workflow/schedule-a-rule/) for a one-time, recurring or immediate action. For an approval reminder, choose the email rule as the target and set a stop condition for completed requests. Selecting the whole button can run other actions on it, including the scheduling rule itself. Check the target before testing and use a test mailbox.

### What's next  ![Idea icon](/images/18.png)

Use [Form actions](/platform/rules/form-actions/) to complete and save a stage. See [Multiple rules](/platform/rules/general/multiple-rules/) to check how validation, assignment and saving fit together.
