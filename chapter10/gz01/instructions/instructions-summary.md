<!--manual-->

### Summary

Design a `Die` class that can hold an integer data field for a value (from 1 to 6). Include an auto-implemented property that holds the value of the die and a constructor that requires a value for the die. Create a `LoadedDie` class that descends from `Die` and that can be used to give a player a slight advantage. A `LoadedDie` never rolls a 1 or a 2; if a client attempts to assign 1 or 2 to a loaded die’s value, the value is forced to 3. Create a program named **TestLoadedDice** that generates random values to simulate rolling two `Die` objects against each other 1,000 times and counts the number of times the first `Die` has a higher value than the other `Die`. Then, simulate rolling a `Die` object against a `LoadedDie` object 1,000 times and count the number of times the unloaded `Die` wins. Display the results.
