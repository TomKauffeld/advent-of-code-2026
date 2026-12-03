# [Advent of Code 2026](../README.md) - [Day 03: Foggy Forest](https://adventofcode.com/2026/day/3)

## Part 1

I like bruteforce, so the way this was solvable was to enumerate all possible positions of a square inside the input (~ a million), and then to check if it is indeed a square or not. If it is, we add it to a counter.  
At the end of the loops, we have our answer inside the counter.

## Part 2

This one made me afraid bruteforce wouldn't work anymore, and a smarter solution would be needed.  
But by adding an extra loop (an offset that goes from 0 to the length of the square) we can again generate all possible positions of a square (~30 million), and then to check if it is indeed a square or not. If it is, we add it to a counter.  
At the end of the loops, we have our answer inside the counter.
