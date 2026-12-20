### Summary

In _Chapter 9_ you created a `Mural` class for Magnificent Murals. The class holds a customer’s name, a mural code, and a description. Now, add a field named `Price` to the `Mural` class that holds a price.

Extend the `Mural` class in your code to create subclasses named `InteriorMural` and `ExteriorMural`, and place statements that determine a mural’s price within these classes. (A mural’s price depends on the month, as described in the case problem in _Chapter 9_ of your book.)

The constructor for the subclasses should have one parameter for the month the mural is scheduled.

Also create `ToString()` methods for these subclasses that return a string containing all the pertinent data for a mural. The string should be returned in the following format (shown for one exterior and one interior mural):

```
Exterior, Seascape mural for Customer: Steve  Price $699.00
Interior, Landscape mural for Customer: Joe  Price $500.00
```

Modify the **MagnificentRevenue** program so that it performs the following tasks:

- The program prompts the user for the month, the number of interior murals scheduled, and the number of exterior murals scheduled. In each case, the program continues to prompt the user until valid entries are made.

- The program prompts the user for customer names and mural codes for interior and exterior murals. Along with the prompt for a mural code, display a list of valid categories.

- After data entry is complete, display the total revenue of interior murals, exterior murals, and all murals.

- After data entry is complete, the program displays the valid mural categories and then continually prompts the user for codes and uses the `ToString()` method to display all the details for the murals in each category. Appropriate messages are displayed if the entered code is not a character or a valid code.

> In order to prepend the _$_ to currency values, the program will need to use the `CultureInfo.GetCultureInfo` method. In order to do this, include the statement `using System.Globalization;` at the top of your program and format the output statements as follows: `WriteLine("This is an example:  {0}", value.ToString("C", CultureInfo.GetCultureInfo("en-US")));`

<!--
{
    "CopyExercise": {
        "name": "MagnificentRevenue.cs",
        "copyTarget": "/chapter9/cs02/student/MagnificentRevenue.cs",
        "pasteTarget": "/MagnificentRevenue.cs"
    }
}
-->
