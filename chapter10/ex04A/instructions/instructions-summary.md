### Summary

Create a `CookieOrder` class that includes the following auto-implemented properties:

- `OrderNum` - The order number
- `Name` - The recipient’s name
- `CookieType` - The cookie type (for example, _chocolate chip_)
- and fields for number of dozens ordered and price.

When the field value for number of dozens ordered is set, the price field is set as $15 per dozen for the first two dozen and $13 per dozen for each dozen over two.

Create an application for Nina’s Cookie Emporium named **CookieDemo** that declares and demonstrates objects of the `CookieOrder` class and its descendants.

The class should also include fields for number of dozens ordered and price (named `Dozens` and `Price`). When the field value for number of dozens ordered is set, the price field is set as $15 per dozen for the first two dozen and $13 per dozen for each dozen over two.

An example of the program is shown below:

```
Order #101      Arthur
   type: chocolate chip
   1 dozen --- $15
Order #102      Brown
   type: peanut butter
   2 dozen --- $30
Order #103      Cooper
   type: sugar
   3 dozen --- $43
```
