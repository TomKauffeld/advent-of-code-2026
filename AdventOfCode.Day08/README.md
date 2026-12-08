# [Advent of Code 2026](../README.md) - [Day 08: Word Pass](https://adventofcode.com/2026/day/8)

## Part 1

The first step was to parse the seed, start position and password length.  
The seed is then extended one step at a time.

For every step, copy the required amount of characters from the already generated sequence in reverse order.  
Continue until the buffer contains the complete requested range.  
The requested section of the resulting sequence is the password, and we have our answer.

## Part 2

This time the position is much too large to generate the complete sequence.  
The important observation is that the sequence is built from increasingly long reversed sections.
This means a position in a later section can be traced back to the position it came from in an earlier section.

The lengths of the sections follow the triangular numbers, so the section containing any position can be found directly.
After reversing the offset within that section, the same reasoning can be applied again to the earlier position.

Repeating this eventually leads back to the original seed, where the character is known.  
This makes it possible to find the password without ever constructing the huge sequence or storing all the characters before it.  
Doing this for every character in the password gives the password, and we have our answer.