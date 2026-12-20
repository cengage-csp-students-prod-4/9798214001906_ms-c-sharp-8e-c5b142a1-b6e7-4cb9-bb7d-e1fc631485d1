<!--manual-->
### Summary
Computer games have been around for almost the entire history of computers. The first games written were simple versions of paper and pencil games like Tic-Tac-Toe, followed by text-based games like “Oregon Trail” and menu-driven games like “Where in the World Is Carmen Sandiego?” Today, commercial computer games are much more complex; they require many programmers, graphic artists, and testers to develop them, and large management and marketing staffs are needed to promote them. A game might cost many millions of dollars to develop and market, but a successful game might earn hundreds of millions of dollars. Obviously, with the brief introduction to programming you have had in this chapter, you cannot create a very sophisticated game. However, you can get started.

For games to hold your interest, they almost always include some random, unpredictable behavior. For example, a game in which you shoot asteroids loses some of its fun if the asteroids follow the same, predictable path each time you play the game. Therefore, generating random values is a key component in creating most interesting computer games.

To fully understand the process of generating random numbers and to understand all the parts of the following statement, you must learn more about C# classes and methods. For now, however, you can copy the following statement to display a random number between 1 and 10—that is, equal to or greater than 1 and less than 10:

```cs
WriteLine(new Random().Next(1, 10));
```

A code line reads: Write Line, left parenthesis, new Random, left parenthesis, right parenthesis, dot, Next, left parenthesis, 1, 10, right parenthesis, right parenthesis, semicolon.

Incorporate this statement into a C# program named RandomNum. Execute the program several times and confirm that the output displayed is always a number between 1 and 10.