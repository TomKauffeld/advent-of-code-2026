# [Advent of Code 2026](https://adventofcode.com/2026)

My Solutions to the advent of code 2026.

## Previous Years

- [2025](https://github.com/TomKauffeld/advent-of-code-2025) In C#
- [2024](https://github.com/TomKauffeld/advent-of-code-2024) In C#
- [2023](https://github.com/TomKauffeld/advent-of-code-2023) In PHP

## Q/A

* **Why C# ?**  
  Why not ? The idea was to use a language I'm confortable with that allows for fast scripting without having the language/framework holding me back.
* **The code doesn't look optimized and/or maintainable.**  
   True, however that wasn't the goal: These scripts are made to solve one and only one issue as fast as possible. And so the time spent on making clean code is used instead on solving the puzzle.
* **Can I copy your solutions?**  
  I would say **NO**: the challenge is to try the puzzles for yourself. However, the code is available, and I can't stop you.
* **Where can I try the puzzles?**  
  You can go to the [website](https://adventofcode.com/2026).
* **How do you handle the data?**  
  As it isn't allowed to upload the input files, they are in another private repo using git submodules to have them available, [see below](#the-missing-data-directory).
* **Are you solving all the puzzles?**  
  Looking back on previous years, probably not. Most of the time at the end when the puzzles become more difficult, it takes too much time I'd rather spend with my Family instead.
* **Did/will you use AI?**  
  The big question of current year, with the answer: **NO**, the idea is to solve the puzzles for ourselves inorder to learn new algorithms, to train our brains, etc... So using AI would defeat the purpose.

## Solutions

- [Day 1](AdventOfCode.Day01/README.md): solved
- [Day 2](AdventOfCode.Day02/README.md): solved
- [Day 3](AdventOfCode.Day03/README.md): solved
- [Day 4](AdventOfCode.Day04/README.md): solved
- [Day 5](AdventOfCode.Day05/README.md): solved
- [Day 6](AdventOfCode.Day06/README.md): solved
- [Day 7](AdventOfCode.Day07/README.md): solved
- [Day 8](AdventOfCode.Day08/README.md): solved
- [Day 9](AdventOfCode.Day09/README.md): solved
- [Day 10](AdventOfCode.Day10/README.md): solved part 1
- [Day 11](AdventOfCode.Day11/README.md): TBA
- [Day 12](AdventOfCode.Day12/README.md): TBA

## The missing Data Directory

[As requested by Eric Wastl](https://adventofcode.com/2026/about#faq_copying) there is no Data inside this repo, instead using git submodules, it gets loaded into `AdventOfCode.Data` from a private repo.

The structure inside the `AdventOfCode.Data`:

- day01
  - input.txt
  - test.txt
- day02
  - input.txt
  - test1.txt
  - test2.txt
- day03
  - input.txt
- ...