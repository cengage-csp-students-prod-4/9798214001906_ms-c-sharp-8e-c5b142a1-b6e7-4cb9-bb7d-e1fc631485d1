<!--manual-->

### Summary

Recall that you can generate a random number whose value is at least `MIN` and less than `MAX` using the following statements:

'''cs
Random ranNumber = new Random();
int randomNumber;
randomNumber = ranNumber.Next(MIN, MAX);
'''

Create a program called **GuessingGame2** that generates a random number, allows a user to guess it, and displays a message indicating whether the guess is too low, too high, or correct. The user can continue to enter values until the correct guess is made. After the user guesses correctly, display the number of guesses made.
