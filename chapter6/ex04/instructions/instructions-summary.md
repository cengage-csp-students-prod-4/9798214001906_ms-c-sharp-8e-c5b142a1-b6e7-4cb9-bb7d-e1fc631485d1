### Summary

Write a program named **CheckZips** that is used by a package delivery service to check delivery areas.

The program contains an array that holds the 10 zip codes of areas to which the company makes deliveries.

> Note: this array is provided for you and does not need to be changed.

```cs
string[] zips = {"12789", "54012", "54481", "54982", "60007", "60103", "60187", "60188", "71244", "90210"};
```

Prompt a user to enter a zip code, and display a message indicating whether the zip code is in the company’s delivery area.

For example if the user enters a zip code in the array, such as _60007_, the output should be _Delivery to 60007 ok_.

If the user enters a zip code not in the array, such as _60008_, the output should be _Sorry - no delivery to 60008_.
