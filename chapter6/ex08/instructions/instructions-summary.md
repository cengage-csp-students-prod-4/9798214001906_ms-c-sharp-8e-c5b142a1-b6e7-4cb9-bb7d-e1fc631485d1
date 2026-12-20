### Summary

In Chapter 5, you wrote a `HomeSales` application for three salespeople: Danielle, Edward, and Francis.

Now, using the code you wrote in _Chapter 5, Programming Exercise 5_, write an application named **HomeSalesWithArrays** that prompts the user for a salesperson’s initial (D, E, or F). Issue an error message for any invalid initials entered; the valid initials are stored in an array. Either uppercase or lowercase initials are valid. While the user does not type _Z_, continue by prompting for the amount of a sale. In an array, keep a running total of the amounts sold by each salesperson.

After the user types _Z_ or _z_ for an initial, display each salesperson’s initial and total. Display a grand total for all sales. If two or more salespeople’s totals are tied, display an appropriate message; otherwise, display the initial of the salesperson with the highest total.

> In order to prepend the _$_ to currency values, the program will need to use the `CultureInfo.GetCultureInfo` method. In order to do this, include the statement `using System.Globalization;` at the top of your program and format the output statements as follows: `WriteLine("This is an example:  {0}", value.ToString("C", CultureInfo.GetCultureInfo("en-US")));`

<!--
{
    "CopyExercise": {
        "name": "HomeSales.cs",
        "copyTarget": "/chapter5/ex05/student/HomeSales.cs",
        "pasteTarget": "/HomeSalesWithArrays.cs"
    }
}
-->
