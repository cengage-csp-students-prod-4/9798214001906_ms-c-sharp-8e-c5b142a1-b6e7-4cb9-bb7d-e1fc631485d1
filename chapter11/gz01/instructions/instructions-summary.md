<!--manual-->

## Summary

Create a program called **GuessingGameWithExceptionHandling** that generates a random number, allows a user to guess it, and displays a message indicating whether the guess is too low, too high, or correct. The user can continue to enter values until the correct guess is made. After the user guesses correctly, display the number of guesses made. Criticize the player for making a “dumb” guess. For example, if the player guesses that the random number is 4 and is told that the guess is too low, and then the player subsequently makes a guess lower than 4, display a message that the user should have known not to make such a low guess. Handle the `Exception` that is thrown when the user makes a non-numeric guess by displaying an appropriate message and setting the guess to 0 so that it counts as a guess that is too low.
