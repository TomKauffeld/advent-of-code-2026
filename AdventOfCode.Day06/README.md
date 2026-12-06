# [Advent of Code 2026](../README.md) - [Day 06: Obscured Airfield](https://adventofcode.com/2026/day/6)

## Part 1

By using a graph, we can find the corners by checking the nodes that only have 2 connections, and the possible center nodes, which have four connections.

Using the shortest path from one corner to each of the other corners, we can  find the length of a side of the square: it is the distance that occurs twice.  
We can find the center node by checking each possible center nodes and calculating its distance to each corner. The one that has the same distance to each corner as the size of the square is the node in the middle of the square, and its value is the answer.

## Part 2

AHHHH, at first for Part 1 I wanted to create a field so all the nodes had coordinates, but it would have taken too much effort, so I didn't...

