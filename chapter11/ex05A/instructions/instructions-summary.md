### Summary

Write the program **BookExceptionDemo** for the Peterman Publishing Company. Create a `BookException` class that is instantiated when a `Book`’s price exceeds 10 cents per page and whose constructor requires three arguments for title, price, and number of pages. Create an error message that is passed to the `Exception` class constructor for the `Message` property when a `Book` does not meet the price-to-pages ratio. For example, an error message might be:

```
For Goodnight Moon, ratio is invalid.
...Price is $12.99 for 25 pages.
```

> You will create the `Book` class in the next exercise

> In order to prepend the _$_ to currency values, the program will need to use the `CultureInfo.GetCultureInfo` method. In order to do this, include the statement `using System.Globalization;` at the top of your program and format the output statements as follows: `WriteLine("This is an example:  {0}", value.ToString("C", CultureInfo.GetCultureInfo("en-US")));`
