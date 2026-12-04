# [Advent of Code 2026](../README.md) - [Day 04: Perilous Pier](https://adventofcode.com/2026/day/4)

## Part 1

Bruteforce again wins the day:  
For each barcode, the algorithm recursively tries every possible color for each
`?`, generating the possible combinations. For each combination, it checks the
period lengths to find the shortest repeating pattern (the final repetition can
be incomplete).

To reduce the execution time, it keeps track of the shortest period found so far
and only checks shorter periods for the next combinations. Also, if all but at
most one character are still `?`, they can all be made the same color, so the
minimum period is already 1 and there is no need to generate those combinations.  
Adding the shortest period for each barcode gives the answer.

## Part 2

This time, the lines are joined into one long sequence. The same bruteforce
approach as Part 1 was tried first, but generating the combinations took too
long, so an optimization was needed.

Instead, the algorithm tests period lengths from shortest to longest, using the
first part of the sequence as the pattern. When a `?` in the pattern lines up
with a known color later on, it fills it in; any other mismatch rules out that
period. The first period that fits the whole sequence is the answer.