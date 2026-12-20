<!--manual-->

### Summary

Recall how to display a random number. For example, you can use the following statement to display a random number that is at least the constant integer `MIN` and is less than the constant integer `MAX`:

```cs
WriteLine(new Random().Next(MIN, MAX));
```

<!--ALT-TEXT Program code. In the code, the words in the variable names are merged. Line 1: Write Line, left parenthesis, new Random, left parenthesis, right parenthesis, dot, Next, left parenthesis, MAX, right parenthesis, right parenthesis, semicolon. -->

After reading this chapter, you now know you also can assign the generated random number to a variable using a statement such as:

```cs
int ranNum = new Random().Next(MIN, MAX);
```

<!--ALT-TEXT Program code. In the code, the words in the variable names are merged. Line 1: i n t, ran N u m, equals, new Random, left parenthesis, right parenthesis, Next, left parenthesis, MIN, MAX, right parenthesis, semicolon. -->

Assigning the number to a variable allows you to use it multiple times—for example, in several arithmetic or comparison statements.

Write a program named **RandomGuessMatch** that selects a random number that is at least 1 and less than 6 and then asks the user to enter a guess for the number. Display a message that indicates the difference between the random number and the user’s guess. Display another message that shows the random number and the Boolean value `true` or `false` depending on whether the user’s guess equals the random number.
