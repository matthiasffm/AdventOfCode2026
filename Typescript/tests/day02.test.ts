import { readFileSync } from 'fs';
import { join } from 'path';

import { puzzle1, puzzle2 } from '../src/day02';

describe('solving day02 (finding paths for robots)', () => {
    test('puzzle1 should return the correct distance', () => {
        expect(puzzle1("obbvb")).toBe(16);
        expect(puzzle1("roygbv")).toBe(11);
        expect(puzzle1("vbgyor")).toBe(30);
        expect(puzzle1("vvvvvv")).toBe(35);
    });

    test('puzzle2 should return the maximized distance for a rearranged input program', () => {
        expect(puzzle2("rybryb")).toBe(32);
        expect(puzzle2("vrvbvg")).toBe(33);
        expect(puzzle2("groovyyoyo")).toBe(55);
        expect(puzzle2("roygbvroygbvroygbv")).toBe(103);
    });

    const data = readFileSync(join(__dirname, '../../.input/day02.data'), 'utf-8');

    test('puzzle1 should return the correct distance for the real AoC containers', () => {
        expect(puzzle1(data)).toBe(3268);
    });

    test('puzzle2 should return the maximized distance for the real rearranged AoC input program', () => {
        expect(puzzle2(data)).toBe(5575);
    });
});
