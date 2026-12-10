# [Advent of Code 2026](../README.md) - [Day 10: Icy Expanse](https://adventofcode.com/2026/day/10)
## Part 1

Each input contains several fields separated by columns that are completely filled with `#`.
These separator columns are used to split the input into the individual fields that need to be solved.

For each field, every non-`#` position becomes a node in a graph.
Edges connect neighboring walkable positions, allowing the shortest path from `@` to `S` to be found with the shared graph pathfinding helper.

The path lengths are added together for each original input field.
The final answer is the product of those per-field sums.

## Part 2

