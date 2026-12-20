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

Create a lottery game application named **Lottery**. Generate three random numbers, each between 1 and 4. Allow the user to guess three numbers. Compare each of the user’s guesses to the three random numbers, and display a message that includes the user’s guess, the randomly determined three-digit number, and the amount of money the user has won. Awards for each type of match are shown in

<img src='../assets/figure-4-28.png' width='95%' alt='Lottery winnings' />

Make certain that your application accommodates repeating digits. For example, if a user guesses 1, 2, and 3, and the randomly generated digits are 1, 1, and 1, do not give the user credit for three correct guesses—just one. (Hint: use if else statements to determine the outcome of the the lottery game).

An example of the program is shown below:

```
Enter a digit from 1 to 4 >> 1
Enter a second digit from 1 to 4 >> 1
And finally a third digit from 1 to 4 >> 1
The winning combination was 134
You won $10
```
