<!--manual-->

### Summary

In the card game War, a deck of playing cards is divided between two players. Each player exposes a card; the player whose card has the higher value wins possession of both exposed cards. Create a console-based, computerized game of War named **WarCardGame** in which a standard 52-card deck is randomly divided between two players, one of which is the computer. Reveal one card for the computer and one card for the player at a time. Award two points to the player whose card has the higher value. (For this game, the King is the highest card, followed by the Queen and Jack, then the number 10 down to 2, and finally the Ace.) If the computer and player expose cards with equal values in the same turn, award one point to each. At the end of the game, all 52 cards should have been played only once, and the sum of the player’s and computer’s score will be 52.

Use an array of 52 integers to store unique values for each card. Write a method named **`FillDeck()`** that places 52 unique values into this array. Write another method named **`SelectCard()`** that you call twice on each deal to select a unique card for each player, with no repetition of cards in 26 deals. (To pause the play between each dealt hand, use a call to **`ReadLine()`**.)

<img src="../assets/figure_8_37_cli.png" width="95%" alt="A screenshot showing the results of three card deals between a computer and a player. Deal #1: Computer has 9 of hearts, Player has 7 of spades, with scores Computer 2, Player 0. Deal #2: Computer has 4 of spades, Player has 8 of clubs, with scores Computer 2, Player 2. Deal #3: Computer has 6 of spades, Player has Queen of spades, with scores Computer 2, Player 4.">

> The start of execution of console-based program displays the following text. Line 1: Deal, hash, 1. Line, 2, indented once: Computer has 9 of hearts. Line 3, indented once: Player has 7 of spades. Line 4: Computer score is 2. Line 5: Player score is 0. Line 6: Deal, hash, 2. Line 7, indented once: Computer has 4 of spade. Line 8, indented once: Player has 8 of clubs. Line 9: Computer score is 2. Line 10: Player score is 2. Line 11: Deal, hash, 3. Line 12, indented once: Computer has 6 of spades. Line 13, indented once: Player has queen of spades. Line 14: Computer score is 2. Line 15: Player score is 4.

An example of the expected output where the computer wins is shown below:

```
FINAL SCORE
   Computer score is 35
   and player score is 17
   Computer wins
```

An example of the expected output where the player wins is shown below:

```
FINAL SCORE
   Computer score is 17
   and player score is 35
   Player wins
```

An example of the expected output where the game is a tie is shown below:

```
FINAL SCORE
   Computer score is 26
   and player score is 26
   It's a tie
```
