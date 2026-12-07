# [Advent of Code 2026](../README.md) - [Day 07: Lava Flows](https://adventofcode.com/2026/day/7)

## Part 1

The input can give a location more than one restraint, so it is first collected as a list of restraints for each location. `Reduce` then selects a usable restraint for each location, keeping exact coordinates directly and choosing offset or between restraints when their referenced locations are present.

Starting from `SHOVEL`, the position is calculated recursively. An offset restraint adds its horizontal and vertical offsets to the referenced location's coordinates, a between restraint puts the location at the midpoint of the two referenced positions. Each calculated position is cached as an exact restraint so it can be reused while resolving the remaining dependencies. The final coordinates of `SHOVEL` are the answer.

## Part 2

An initial attempt reused the recursive approach from Part 1, but it could not resolve the target's position. A second approach repeatedly solved restraints when only one possibility was available, but the target still could not be determined.

Instead, each restraint can be expressed as a linear equation for the X coordinate and another for the Y coordinate.

* An exact position fixes a coordinate.
* An offset relates one place to another.
* A between restraint says that a place is the midpoint of two others.

Starting from the target `X`, only restraints connected to it are collected. Removing unrelated restraints leaves the system needed to determine the target.

The resulting systems are solved using [row reduction](https://en.wikipedia.org/wiki/System_of_linear_equations#Row_reduction).  
Solving once for each coordinate gives the target's final position.
