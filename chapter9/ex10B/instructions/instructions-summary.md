### Summary

The current method for computing the fee for combined jobs is not fair. For example, consider the following:

- The fee for painting a house is $100 per hour. If a job takes 10 hours, the total earned is $1000.

- The fee for dog walking is $10 per hour. If a job takes 1 hour, the total earned is $10.

- If the two jobs are combined so they take a total of 11 hours, the total earned is only the average rate of $55 per hour, or $605.

Devise an improved, weighted method for calculating the fees for combined `Job`s and include it in the overloaded `operator` `+` `()` method. Modify the **DemoJobs** program from _Programming Exercise 10A_ and rename the program **DemoJobs2** and modify it to demonstrates all the methods in the class work correctly.

> In order to prepend the _$_ to currency values, the program will need to use the `CultureInfo.GetCultureInfo` method. In order to do this, include the statement `using System.Globalization;` at the top of your program and format the output statements as follows: `WriteLine("This is an example:  {0}", value.ToString("C", CultureInfo.GetCultureInfo("en-US")));`

<!--
{
    "CopyExercise": {
        "name": "DemoJobs.cs",
        "copyTarget": "/chapter9/ex10A/student/DemoJobs.cs",
        "pasteTarget": "/DemoJobs2.cs"
    }
}
-->
