---
title: "Check a supplier’s country with SOAP"
linkTitle: "Check a country code"
weight: 1
typora-root-url: ..\..\..\..\static
description: "Build a read-only SOAP lookup with Find items. Map a country code to a name and clear old results when a lookup fails or a user tries again."
---

A supplier sheet for a new packaging film lists `JP` as the country code. A buyer reviewing the film wants to see the country name on the form. If the buyer changes the code and the lookup fails, the previous country must disappear.

You’ll build a **Check country** button that sends just the two-letter code to a SOAP operation. The service returns several details. You need only **Name**. This exercise runs independently of the [materials app](/build-with-sql/) and leaves the supplier record unchanged.

## Try it here

Check `JP`, then `ZZ`, then `US`. Switch off **Clear old results** and repeat the sequence. Watch what happens to the name after the failed request and to the error after the successful one.

{{< soap-country >}}

The simulation uses three local examples and sends nothing. The steps below make real requests from Kianda to a public sample service. That service covers a limited set of countries. A failed lookup cannot establish that a supplier’s code is invalid.

## Build the form

You need a practice workspace, permission to edit a process and access to the [PLM Country Lookup example connection](/platform/connectors/soap/#example-connection). If someone else registered it, check the connection name and service with them. Use only example codes. You can practise without a SQL database or an account with the SOAP provider.

1. In **Administration > Designer**, select **Add new process**, enter `PLM Country Check` and save it. Use the first form.
2. Select **Controls > Input > Text box** three times. Edit each [Text box](/platform/controls/input/textbox/) using the settings below. Keep all three visible. For the two outputs, clear **Enabled** in **Field properties** so that only the rules supply the values.
3. Choose **Controls > Actions > Button**. Set **Title** to `Check country` and **Name** to `checkCountry`. Leave **Show in form body** at **No** to place the [button](/platform/controls/actions/button/) beside the other actions.

| Title | Name | Further settings |
| --- | --- | --- |
| Country code | `countryCode` | Keep **Enabled** selected. Set **Max length** to `2` and **Placeholder** to `Try JP`. |
| Country name | `countryName` | Clear **Enabled**. This field holds the latest successful answer. |
| Lookup message | `lookupMessage` | Clear **Enabled**. Use this field for a failed request. |

## Clear the old answer

There are two ways an old answer can mislead the buyer. Editing the code makes the previous answer out of date. Retrying the same code can also fail, even though no field has changed. Use the same two blank assignments in both places.

1. Select **Country code** and choose **Add a rule > Data > Set form field**. Name it `Clear the previous lookup`.
2. Under **Field value mapping**, select **Add mapping** so you have two rows. On the left select **Country name** and **Lookup message**, one per row. Leave both **Value or expression** cells empty. Keep the rule unconditional and select **OK**.

[![Set form field on Country code with Country name and Lookup message on the left and empty values on the right.](/images/soap-reset.jpg)](/images/soap-reset.jpg)

3. Select **Check country**. Add another [Set form field](/platform/rules/data/set-form-field/) rule with those same two rows. Name it `Clear old results`. This will be the first button rule.

Keep **Country code** out of the list of fields to clear. The next rule needs it as input. If Kianda reports an incomplete mapping, check for extra rows. Select each destination from the field tree and let the picker close before moving to the next row.

## Choose the operation

1. With **Check country** selected, choose **Add a rule > Data > Find items**. Name the rule `Look up the country`.
2. Choose **Select data source > PLM Country Lookup**. Expand **Operations** in the data source tree. Select **GetCountryInfo**, check the selected item and choose **OK**. **ListCountries** returns the sample list and takes no country code.
3. Leave **Map results to table** at **No**. You want one country name in one field.

![PLM Country Lookup with Operations expanded and GetCountryInfo selected above ListCountries.](/images/soap-choose.jpg)

## Map the request and response

The form field is always on the left. The arrow shows which way the value moves. Under **Input mapping**, select the actual **Country code** field so the buyer can change it. Typing `JP` as fixed text would send the same code every time.

| Panel | Left side in Kianda | Right side in Kianda | What moves |
| --- | --- | --- | --- |
| **Input mapping** | Country code | `countryCode` | The code goes to the service. |
| **Results mapping** | Country name | `GetCountryInfoResult` > `Name` | The name comes back to the form. |
| **On error mapping** | Lookup message | **Error message** | A reported failure goes to its own field. |

For the result, expand **GetCountryInfoResult** with the **+** and select **Name**. The parent contains several fields. **Code** would give the buyer the two letters they already entered.

![Expanded GetCountryInfoResult with Name selected below Code. The request parameter countryCode sits above the response.](/images/soap-name.jpg)

Expand **On error mapping** and select **Add mapping** to create its first row. Use **Error message** here to diagnose the practice call. For a buyer-facing form, map short text such as `Country unavailable. Check the code or try again later.` Keep technical details for support.

[![Completed input, result and error rows. Country code supplies countryCode, Name fills Country name and Error message fills Lookup message.](/images/soap-mappings.jpg)](/images/soap-mappings.jpg)

Select **OK**. With **Check country** selected, open **Rules** on the right. If needed, drag **Clear old results** above **Look up the country**. Reversing the order can erase a successful answer.

![The button runs Clear old results first and Look up the country second. Both rules are enabled.](/images/soap-order.jpg)

## Test without submitting

Save the design and select **Run**. Use **Check country** for each request. Keep the same preview open so that you can spot a value left behind by a previous call. Leave the input after editing it and let the field rules finish.

| Action | Country name | Lookup message |
| --- | --- | --- |
| Enter `JP` and check it | Japan | Empty |
| Check `JP` again without editing | Clears during the request, then shows Japan again | Empty |
| Change `JP` to `ZZ` and leave the field | Empty before the next request | Empty |
| Check `ZZ` | Empty | The sample service produced an error in this test. The wording can vary. |
| Change the code to `US` and leave the field | Empty | The previous error clears. |
| Check `US` | United States | Empty |

[![The same preview after recovery. Country code is US, Country name is United States and Lookup message is empty.](/images/soap-us.jpg)](/images/soap-us.jpg)

If **Japan** stays visible for `ZZ`, check the two reset rules. If the code changes but the service always returns Japan, inspect **Input mapping** for fixed text. If both outputs stay blank, check the [connection and operation](/platform/connectors/soap/#troubleshooting) and the response field. Pause the review until the buyer has confirmed the country.

## Apply it to a supplier review

Keep the supplier ID as the key for [supplier records](/build-with-sql/revisions/). If a supplier system provides a country code, copy it into the input and repeat the lookup when the supplier changes. The example uses its own text box so you can try it without changing the pilot database. Country names are for display. Several suppliers can share one country.
