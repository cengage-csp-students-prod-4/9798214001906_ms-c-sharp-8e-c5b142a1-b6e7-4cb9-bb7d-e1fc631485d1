<!--manual-->

### Summary

You can create a random number that is at least `MIN` but less than `MAX` using the following statements:

```cs
Random ranNumberGenerator = new Random();
int randomNumber;
randomNumber = ranNumberGenerator.Next(MIN, MAX);
```

As an alternative, you can shorten the statements to the following:

```cs
int randomNumber = new Random().Next(MIN, MAX);
```

Write a program named **GuessingGame** that generates a random number between 1 and 10. (In other words, in the preceding example code, `MIN` is 1 and `MAX` is 11.) Ask a user to guess the random number, then display the random number and a message indicating whether the user’s guess was too high, too low, or correct.

> Hint: Use if else statements to determine the outcome of the guess.
