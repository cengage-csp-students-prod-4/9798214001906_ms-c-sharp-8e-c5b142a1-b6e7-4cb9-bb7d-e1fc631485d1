<!--manual-->

Recall how to display a random number. For example, you can use the following statement to assign a random number to a variable, making the number at least the constant integer MIN and less than the constant integer MAX:

```cs
int ranNum = new Random().Next(MIN, MAX);
```

Write a program named **RandomGuessMatchGUI** that selects a random number that is at least 1 and less than 6 and then asks the user to enter a guess for the number in a `TextBox`. Display a message that indicates the difference between the random number and the user’s guess. Display another message that shows the random number and the Boolean value `true` or `false` depending on whether the user’s guess equals the random number.
