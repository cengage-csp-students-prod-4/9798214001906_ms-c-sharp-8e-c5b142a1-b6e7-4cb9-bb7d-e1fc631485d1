### Summary

In previous chapters, you created programs for Magnificent Murals. Now, add a `Mural` class to your code with the following characteristics:

- The `Mural` class contains public static arrays that hold mural codes and
  descriptions. Recall that the mural categories are _Landscape_, _Seascape_, _Abstract_, _Children’s_, and _Other_. Name these arrays `muralCodes` and `muralTypes` respectively.
- The class contains an auto-implemented property that holds a mural customer’s
  name.
- The class contains fields for a mural code (`code`) and description (`muralType`). The `set` accessor for the code assigns a code only if it is valid. Otherwise, it assigns **I** for **Invalid**. The mural description is a read-only property that is assigned a value when the code is set.

Modify the **MagnificentRevenue** program so that it uses the Mural class and performs the following tasks:

- The program prompts the user for the month, the number of interior murals scheduled, and the number of exterior murals scheduled. In each case, the program continues to prompt the user until valid entries are made.
- The expected revenue is calculated and displayed. Recall that exterior murals cannot be painted in December through February. Also recall that exterior murals are $750 in all months except April, May, September, and October, when they are $699. Interior murals are $500 except during July and August, when they are $450.
- The program prompts the user for names and mural codes for interior and exterior murals. Along with the prompt for a mural code, display a list of the valid categories.

After data entry is complete, the program displays the valid mural categories and then continually prompts the user for codes and displays the names of all customers ordering murals in the category. Appropriate messages are displayed if the entered code is not a character or a valid code.

> In order to prepend the _$_ to currency values, the program will need to use the `CultureInfo.GetCultureInfo` method. In order to do this, include the statement `using System.Globalization;` at the top of your program and format the output statements as follows: `WriteLine("This is an example:  {0}", value.ToString("C", CultureInfo.GetCultureInfo("en-US")));`

<!--
{
    "CopyExercise": {
        "name": "MagnificentRevenue.cs",
        "copyTarget": "/chapter8/cs02/student/MagnificentRevenue.cs",
        "pasteTarget": "/"
    }
}
-->
