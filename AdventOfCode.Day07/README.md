# [Advent of Code 2026](../README.md) - [Day 07: Lava Flows](https://adventofcode.com/2026/day/7)

## Part 1

The input can give a location more than one restraint, so it is first collected as a list of restraints for each location. `Reduce` then selects a usable restraint for each location, keeping exact coordinates directly and choosing offset or between restraints when their referenced locations are present.

Starting from `SHOVEL`, the position is calculated recursively. An offset restraint adds its horizontal and vertical offsets to the referenced location's coordinates, a between restraint puts the location at the midpoint of the two referenced positions. Each calculated position is cached as an exact restraint so it can be reused while resolving the remaining dependencies. The final coordinates of `SHOVEL` are the answer.

## Part 2
