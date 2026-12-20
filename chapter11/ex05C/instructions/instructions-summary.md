### Summary

Using the `Book` class, write an application named **BookExceptionDemo2** that creates an array of five `Book`s. Prompt the user for values for each `Book`. To handle any exceptions that are thrown because of improper or invalid data entered by the user, set the `Book`’s price to the maximum of 10 cents per page. At the end of the program, display all the entered and possibly corrected records.

<!--
{
    "CopyExercise": {
        "name": "BookExceptionDemo .cs",
        "copyTarget": "/chapter11/ex05A/student/BookExceptionDemo.cs",
        "pasteTarget": "/BookExceptionDemo.cs"
    }
}
-->

> In order to prepend the _$_ to currency values, the program will need to use the `CultureInfo.GetCultureInfo` method. In order to do this, include the statement `using System.Globalization;` at the top of your program and format the output statements as follows: `WriteLine("This is an example:  {0}", value.ToString("C", CultureInfo.GetCultureInfo("en-US")));`
