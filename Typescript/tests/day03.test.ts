import { readFileSync } from 'fs';
import { join } from 'path';

import { puzzle1, puzzle2 } from '../src/day03';

describe('solving day 3 (finding squares in the forest)', () => {
    test('puzzle1 should return the correct number of squares', () => {
        expect(puzzle1(["#...#", ".....", ".....", ".....", "#...#"])).toBe(1);
        expect(puzzle1([".#..#", ".....", ".....", ".#..#", "....."])).toBe(1);
        expect(puzzle1([".....", ".....", ".##..", ".##..", "....."])).toBe(1);
        expect(puzzle1(["#.###", ".##.#", "##.##", ".#.#.", ".##.#"])).toBe(1);
        expect(puzzle1(["#..#", ".##.", ".##.", "#..#"])).toBe(2);
        expect(puzzle1(["#...#", ".....", "..#.#", ".....", "#.#.#"])).toBe(2);
        expect(puzzle1(["#...#..", ".......", "..#...#", ".......", "#...#..", ".......", "..#...#"])).toBe(2);
        expect(puzzle1([".##..", ".##.#", ".....", "#.##.", "..##."])).toBe(2);
        expect(puzzle1(["#.#.#", ".....", "#.#.#", ".....", "#.#.#"])).toBe(5);
        expect(puzzle1(["#####", "#####", "#####", "#####", "#####"])).toBe(30);
    });

    test('puzzle2 should return the correct number of rotated squares', () => {
        expect(puzzle2(["#...#", ".....", ".....", ".....", "#...#"])).toBe(1);
        expect(puzzle2([".#...", "....#", ".....", "#....", "...#."])).toBe(1);
        expect(puzzle2(["..#..", ".....", "#...#", ".....", "..#.."])).toBe(1);
        expect(puzzle2(["....#..", ".......", "#......", ".......", "......#", ".......", "..#...."])).toBe(1);
        expect(puzzle2(["#..#..#", ".......", ".......", "#..#..#", ".......", ".......", "#..#..#"])).toBe(6);
        expect(puzzle2(["..#....", "....#..", ".#....#", "...#...", "#....#.", "..#....", "....#.."])).toBe(6);
        expect(puzzle2(["#.###", ".##.#", "##.##", ".#.#.", ".##.#"])).toBe(5);
        expect(puzzle2(["#######", "#######", "#######", "#######", "#######", "#######", "#######"])).toBe(196);
    });

    const data = readFileSync(join(__dirname, '../../.input/day03.data'), 'utf-8').split('\n');

    test('puzzle1 should return the correct number of squares for the real AoC forest', () => {
        expect(puzzle1(data)).toBe(377);
    });

    test('puzzle2 should return the correct number of rotated squares for the real AoC forest', () => {
        expect(puzzle2(data)).toBe(1773);
    });
});
