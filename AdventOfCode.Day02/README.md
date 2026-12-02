# [Advent of Code 2026](../README.md) - [Day 02: Fulminating Farmland](https://adventofcode.com/2026/day/2)

## Part 1

The first step was to parse each character in the input as a color.
Starting at red, go through the colors in order and calculate the
distance to the next waypoint of each color.  
Next to goal was to "just" simulate the movements and add the distance to a total.  
Once the simulation done, the total is our answer.

## Part 2

At first, I tried sorting the input, but that didn't work because the best next color depends on the robot's current position.

Instead, by creating a list of color/count pairs (the amount of times the color is inside the instruction list) and then going in a loop:  
At each step, find the available color that is furthest ahead from the current position and use it next. Remove that color's instructions from the available pairs.  
Add the distance from the current color to the color inside the pair to the total.  
Add the count inside the pair times the amount done for a "loop" (minus 1, as the loops are between two points, not the number of points) to the total.  
Keep repeating while there are still pairs available.  
When all pairs are used, the total is our answer.