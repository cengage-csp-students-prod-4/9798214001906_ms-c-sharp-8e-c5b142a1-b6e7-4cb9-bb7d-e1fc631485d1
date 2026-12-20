### Summary

In Chapter 7, you modified the **MagnificentRevenue** program to include a number of methods.

Now modify your code so every data entry statement to use a `TryParse()` method to ensure that each piece of data is the correct type.

Any invalid user entries should generate an appropriate message that includes the phrase _Wrong format_, and the user should be required to reenter the data.

> In order to prepend the _$_ to currency values, the program will need to use the `CultureInfo.GetCultureInfo` method. In order to do this, include the statement `using System.Globalization;` at the top of your program and format the output statements as follows: `WriteLine("This is an example:  {0}", value.ToString("C", CultureInfo.GetCultureInfo("en-US")));`

<!--
{
    "CopyExercise": {
        "name": "MagnificentRevenue.cs",
        "copyTarget": "/chapter7/cs02/student/MagnificentRevenue.cs",
        "pasteTarget": "/MagnificentRevenue.cs"
    }
}
-->
