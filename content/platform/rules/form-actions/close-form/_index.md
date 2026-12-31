---
title: "Close form"
weight: 5
typora-root-url: ..\..\..\..\..\static
---



**Close form** ends the current view of a record and controls where the user goes next. Closing alone does not save the answers or complete the current stage. The default **Close**, **Save** and **Submit** buttons include a close action. Inspect the other rules on the selected button to see what happens before the form closes.



## When to use

For a **Save and exit** action, use **Save form** followed by **Close form**. For a completed stage, use **Submit form**, **Save form** and **Close form** in that order. If users need to save and keep working, give them a separate button with **Save form** alone.

You can add this rule:

- [x] to a field
- [x] to a form 
- [x] to a process (the rule will run on load)



## How to get started

Check for an existing **Close form** rule before adding another one. Open its settings to review the destination or follow these steps to add the rule.

1. Click on an existing process by going to **Administration** > **Designer** and decide which form, or field you will apply the rule to, by clicking on that item so that it is in **edit mode** so you can see the Edit/pen button, **Pen** button ![Pen button](/images/penicon.png).

2. Click on **Add a rule** > **Form actions** > **Close form**. 

3. In the **Edit rule - Close form** dialog box, give the rule a **Title**. 

4. In the **On form close navigate to** option, you can select from four different actions.

   - **Auto** - This option will redirect the user to the last location they were before opening the form.
   
   - **Return to a dashboard** - This option will redirect the user to a dashboard of choice. To navigate to a specific dashboard, in the **Please choose a dashboard** option select the desired dashboard. 
   
     ![Return to dashboard option](/images/rule-close-return-dashboard.jpg)
   
     To pass a value to a dashboard filter, see **QueryString parameters** in the [Link widget](/platform/pages/link/) guide and **Enable query string** in the [Filter widget](/platform/pages/filter/) guide.
   
   - **Return to URL** - This option will redirect the user to any URL specified in the **Please choose a field or type the URL** text box.
   
   - **Go to process** - This option will redirect you to a process specified in the **Please indicate the process or instance ID** text box. See heading below for more information.
   
### How the 'Go to process' option works

   With this option selected, you can now enter an ID of a process you want the user to be navigated to. There is also a **Is new instance?** radio list available with a **Yes** or **No** options. If you choose: 

   - **Yes** - In the  **Please indicate the process or instance ID** text box, you **MUST** specify a process ID which is the **ID (Unique)** of a process.
   
     ![Edit process - ID field](/images/edit-process-id.jpg)
   
   - **No** - In the **Please indicate the process or instance ID** text box, you **MUST** specify an instance ID of a process. The instance ID is a unique identifier for a process instance. For example an **Incident** process may have more than one instances and each of those instances contains a unique ID as shown in the image below.
   
     ![Edit process - ID field](/images/rule-close-instance-id.jpg)

   To see how a query string can supply a value when the destination form opens, see the **QueryString parameters** example in the [Link widget](/platform/pages/link/) guide.

   

### Editing, deleting or duplicating rules

When you have clicked on an existing rule, and the rule is visible in the right-hand pane under **Rules**, there are a number of options available to you.

1. To **disable** a rule click the slider across beside the rule name. 

![Disable a rule](/images/disable-rule.jpg)

2. To **copy** a rule, click on the **Duplicate** button ![Duplicate button](/images/duplicate-button.jpg)beside the rule name. 

3. To **delete** a rule, click on the **Bin/Trash** button ![Bin/Trash button](/images/bin.png).

4. To **view** a rule, click on the **rule name** to open the **Edit rule** dialog box.

### User tip ![Target icon](/images/05.png)

If the user needs to stay on the destination form, leave the record open. To return a task for revision and then exit, use [Go to form](/platform/rules/workflow/go-to-form/) with **Set as current form** set to **Yes**, save the change and close the record. The requester can then reopen the same record.

Note, it is not necessary to add a condition to the rule.  In this case the rule will be triggered automatically:  

- if the rule is applied to a *field*, then the rule will be triggered when the user enters a value in that field.  
- if the rule is applied to a *button*, then the rule will be triggered when the user clicks the button.
- if the rule is applied to a *form*, then the rule will be triggered when the form is submitted.
- if the rule is applied to a *process*, then the rule will be triggered on load, that is when the process is initiated.

### What's next ![Idea icon](/images/18.png) 

To find our more about other form action rules go to [Form Action rules](/platform/rules/form-actions/).

To find out more about other rules go to [Rules](/platform/rules/).
