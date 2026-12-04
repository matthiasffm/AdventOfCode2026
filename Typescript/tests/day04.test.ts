import { readFileSync } from 'fs';
import { join } from 'path';

import { puzzle1, puzzle2 } from '../src/day04';

describe('solving day 4 (finding squares in the forest)', () => {
    test('puzzle1 should return the minimum number of instructions for all barcodes', () => {
        expect(puzzle1(["rgbrgbrgbr",
                        "?rv",
                        "o??v???y",
                        "??bg?v??",
                        "??b?????",
                        "???"])).toBe(3 + 2 + 5 + 4 + 1 + 1);
    });

    test('puzzle2 should return the minimum number of instructions for the single giant barcode', () => {
        expect(puzzle2(["rro??",
                        "?g",
                        "?g???",
                        "??r?????",
                        "??g?",
                        "??",
                        "yy?v?o",
                        "???v",
                        "b?g??",
                        "?y??v?or",
                        "????r?o",
                        "??",
                        "?????",
                        "?r??v?r"])).toBe(16);
    });

    const data = readFileSync(join(__dirname, '../../.input/day04.data'), 'utf-8').split('\n');

    test('puzzle1 should return the minimum number of instructions for all barcodes in the real AoC data set', () => {
        expect(puzzle1(data)).toBe(8078);
    });

    test('puzzle2 should return the minimum number of instructions for the single giant barcode in the AoC dataset', () => {
        expect(puzzle2(data)).toBe(1857);
    });
});
