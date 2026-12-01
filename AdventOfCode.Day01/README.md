# [Advent of Code 2026](../README.md) - [Day 01: Dusty Shed](https://adventofcode.com/2026/day/1)
## Part 1

As it's the first day, it was easier than expected.  
The main algo loads all the numbers into a list.
Then creates a dictionary where the key is the "id" (input number) and the value is the amount of times seen inside the input.  
At the end we can order the key/value pairs by descending order (using their value for sorting) and take the first 3 keys.  
Multiply the 3 keys together, and we have our result.

## Part 2

Part 2 was the same as Part 1, but instead of sorting using a descending order, we use an ascending order.  
Take and multiply the first 3 keys together, and we have our result.
