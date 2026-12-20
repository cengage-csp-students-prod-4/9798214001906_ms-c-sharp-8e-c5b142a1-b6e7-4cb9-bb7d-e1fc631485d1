### Summary

In previous chapters, you have created programs for the Greenville Idol competition. Now add a `Contestant` class with the following characteristics:

- The `Contestant` class contains public static arrays that hold talent codes and descriptions. Recall that the talent categories are _Singing_, _Dancing_, _Musical instrument_, and _Other_. Name these fields `talentCodes` and `talentStrings` respectively.
- The class contains an auto-implemented property `Name` that holds a contestant’s name.
- The class contains fields for a talent code (`talentCode`) and description (`talent`). The `set` accessor for the code assigns a code only if it is valid. Otherwise, it assigns **I** for **Invalid**. The talent description is a read-only property that is assigned a value when the code is set.

Modify the **GreenvilleRevenue** program so that it uses the `Contestant` class and performs the following tasks:

- The program prompts the user for the number of contestants in this year’s competition; the number must be between 0 and 30. The program continues to prompt the user until a valid value is entered.
- The expected revenue is calculated and displayed. The revenue is $25 per contestant.
- The program prompts the user for names and talent codes for each contestant entered. Along with the prompt for a talent code, display a list of the valid categories.
- After data entry is complete, the program displays the valid talent categories and then continually prompts the user for talent codes and displays the names of all contestants in the category. Appropriate messages are displayed if the entered code is not a character or a valid code.

> In order to prepend the _$_ to currency values, the program will need to use the `CultureInfo.GetCultureInfo` method. In order to do this, include the statement `using System.Globalization;` at the top of your program and format the output statements as follows: `WriteLine("This is an example: {0}", value.ToString("C", CultureInfo.GetCultureInfo("en-US")));

<!--
{
    "CopyExercise": {
        "name": "GreenvilleRevenue.cs",
        "copyTarget": "/chapter8/cs01/student/GreenvilleRevenue.cs",
        "pasteTarget": "/GreenvilleRevenue.cs"
    }
}
-->
