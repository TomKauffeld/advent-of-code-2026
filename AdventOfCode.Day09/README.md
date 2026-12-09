# [Advent of Code 2026](../README.md) - [Day 09: Peaceful Parlor](https://adventofcode.com/2026/day/9)

## Part 1

The damaged positions can be solved by looking at the surrounding connections.
A trace cannot connect outside the board or into an obstruction, while an existing connection requires the neighboring trace to connect back.
These constraints rule out most of the possible shapes.

After placing every shape that is forced, the new connections provide more information for neighboring positions.
Repeating this process repairs everything that can be deduced without guessing.

By calculating the cost of every resolved trace and adding those costs to a total, we have our answer.

## Part 2

The remaining ambiguity is resolved by using the requirement that all traces must form one connected, closed circuit.

The local deduction is performed again first.
When no further progress is possible, an unresolved position is assigned one of its possible shapes.
The deduction process then continues from that choice.
If it creates a contradiction, that possibility is discarded and another one is tried.

Each complete candidate is checked to ensure that it forms a single loop covering every trace position.
The printing time is calculated for every valid repair using the same formula as in Part 1, and the best valid result is the answer.
