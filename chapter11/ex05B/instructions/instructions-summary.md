### Summary

Create a `Book` class that contains fields for title, author, price, and number of pages. Include properties for each field. Throw a `BookException` if a client program tries to construct a `Book` object for which the price is more than 10 cents per page. Create a program that creates at least four `Book` objects—some in which the ratio is acceptable and others in which it is not. Catch any thrown exceptions and display the `BookException` `Message`.

<!--
{
    "CopyExercise": {
        "name": "BookExceptionDemo.cs",
        "copyTarget": "/chapter11/ex05A/student/BookExceptionDemo.cs",
        "pasteTarget": "/BookExceptionDemo.cs"
    }
}
-->

> In order to prepend the _$_ to currency values, the program will need to use the `CultureInfo.GetCultureInfo` method. In order to do this, include the statement `using System.Globalization;` at the top of your program and format the output statements as follows: `WriteLine("This is an example:  {0}", value.ToString("C", CultureInfo.GetCultureInfo("en-US")));`
