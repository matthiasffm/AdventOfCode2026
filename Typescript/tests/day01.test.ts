import { readFileSync } from 'fs';
import { join } from 'path';

import { puzzle1, puzzle2 } from '../src/day01';

describe('solving day01 (find container cargo)', () => {
    test('puzzle1 should return the correct product for contraptions, gizmos and apparatuses', () => {
        expect(puzzle1([57, 57, 55, 57, 76, 78, 57, 45, 43, 78, 43, 76, 43, 78, 57, 45, 57, 76, 43, 43, 76]))
                .toBe(76 * 57 * 43);
    });

    test('puzzle2 should return the correct product for thingamabobs, thingamajigs and screws', () => {
        expect(puzzle2([57, 57, 55, 57, 76, 78, 57, 45, 43, 78, 43, 76, 43, 78, 57, 45, 57, 76, 43, 43, 76]))
                .toBe(45 * 78 * 55);
    });

    const data = readFileSync(join(__dirname, '../../.input/day01.data'), 'utf-8').split('\n').map(line => parseInt(line));

    test('puzzle1 should return the correct product for the real AoC containers', () => {
        expect(puzzle1(data)).toBe(236505828);
    });

    test('puzzle2 should return the correct product for the real AoC containers', () => {
        expect(puzzle2(data)).toBe(275757876);
    });
});
