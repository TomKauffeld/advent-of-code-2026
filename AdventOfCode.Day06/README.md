# [Advent of Code 2026](../README.md) - [Day 06: Obscured Airfield](https://adventofcode.com/2026/day/6)

## Part 1

By using a graph, we can find the corners by checking the nodes that only have 2 connections, and the possible center nodes, which have four connections.

Using the shortest path from one corner to each of the other corners, we can  find the length of a side of the square: it is the distance that occurs twice.  
We can find the center node by checking each possible center nodes and calculating its distance to each corner. The one that has the same distance to each corner as the size of the square is the node in the middle of the square, and its value is the answer.

## Part 2

AHHHH, at first for Part 1 I wanted to create a field so all the nodes had coordinates, but it would have taken too much effort, so I didn't...


By creating a field as a grid from the graph, every node gets a coordinate. The nodes with two connections are the corners, and the nodes with three connections are on the edges. The shortest paths between the corners give the side length. Starting from one corner, the edge nodes are followed to fill in the top and left sides, then the rest of the grid is filled in by finding the common neighbor of the node above and the node to the left.

This gives every node a coordinate, but the grid may have a different orientation and origin from the airfield's coordinates. The input gives the positions of nodes `1`, `2`, and `3`, so their relative positions in the grid are compared with their known positions. This identifies the grid's rotation or reflection. Using one of those reference nodes, the offset between the two coordinate systems can then be calculated.

Finally, the requested node (`2026`) is found in the grid, and the same orientation and offset are applied to get its position on the airfield and the answer to the puzzle.