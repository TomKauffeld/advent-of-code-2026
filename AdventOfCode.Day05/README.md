# [Advent of Code 2026](../README.md) - [Day 05: Rhythmic Factory](https://adventofcode.com/2026/day/5)

## Part 1

Bruteforce again:  
The algorithm first extracts the instructions from the input. Starting with a display of `0`, it then tries every sequence of one, two or three instructions, including sequences that use the same instruction more than once.

The initial `0` and the result of each sequence are added to a list.  
Once all sequences have been tried, the duplicate results are removed and the remaining numbers are summed to get the answer.

## Part 2

For this part, I sadly doubted that full bruteforce would still work.  
The first attempt used recursion, but it would follow long chains before trying shorter ones, making the search too slow (if it would ever finish, I'm not sure).

Instead, by using a loop with a priority queue, the shortest instruction chains are tried first. Starting from `0`, the algorithm applies each instruction and discards results of `10 000` or more (as they would have more than 4 digits and so the instruction should have been ignored).  
Each new result is stored in a table with the number of instructions needed to reach it, and all instructions are queued again from that result. If a result is already in the table, it is skipped: the same display would lead to the same results, and it has already been reached with a chain at least as
short.

This was fast enough to find the reachable results. Once the queue is empty, the numbers in the table are summed to get the answer.

In the end, our savior ~~*smart*~~ **Bruteforce** worked again :)