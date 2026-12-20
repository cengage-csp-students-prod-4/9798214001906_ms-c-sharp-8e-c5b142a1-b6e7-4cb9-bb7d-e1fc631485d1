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

In the game Rock Paper Scissors, two players simultaneously choose one of three options: rock, paper, or scissors. If both players choose the same option, then the result is a tie. However, if they choose differently, the winner is determined as follows:

- Rock beats scissors, because a rock can break a pair of scissors.

- Scissors beats paper, because scissors can cut paper.

- Paper beats rock, because a piece of paper can cover a rock.

Create a game in which the computer randomly chooses rock, paper, or scissors. Let the user enter a character, _r_, _p_, or _s_, each representing one of the three choices. Then, determine the winner. Save the application as **RockPaperScissors**. (Hint: use the built in random number generator to choose 1 of 3 options for opponent, and then use if else statements to determine the outcome of the game).

An example of the rock, paper, scissors game is shown below:

```
Enter r, p, or s for rock, paper, or scissors >> r
Computer picked rock
It's a tie
```
