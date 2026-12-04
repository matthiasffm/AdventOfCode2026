// You'll need to repair the shipping container barcodes before you can track down the parabolas. You go to make a list of all of the existing
// barcodes, but one of the Elves seems to have anticipated this situation and has already put together the list for you. Each line of text in
// the list represents a single barcode. Barcodes consist of an ordered list of any of six colors: red (r), orange (o), yellow (y), green (g),
// blue (b), and violet (v). However, none of the barcodes are in good condition, and parts of the barcodes can't be read at all; whenever a
// color can't be determined, a question mark (?) is given instead.
// Because of the damage, all of the barcodes need to be reprinted. The barcode printer charges money per instruction and not based on the length
// of the barcode being printed. Each instruction consists of a single color, and once you push "print", it will repeat that list of instructions
// until it has produced a barcode of the desired length.
// So, to produce the barcode 'rgbrgbrgbr', you could provide the printer with the instructions 'rgbrgbrgbr', but that would be more expensive
// than necessary. Instead, you'll need to give it the shortest sequence of instructions possible. If you provide the printer with merely 'rgb',
// then it will repeat that sequence until the correct length is reached, producing exactly the desired output of 'rgbrgbrgbr'. So, the fewest
// instructions you could give the barcode printer to produce rgbrgbrgbr is 3.
// Another barcode '?rv' contains an illegible color. These colors probably weren't important anyway, so you can have the barcode printer produce
// any color you like in those positions. So, while instructions like 'orv' would cause the barcode to produce output matching the two known colors
// in the correct positions, you can be more efficient; the instructions 'vr' would cost only 2 and produce the barcode 'vrv', matching all of the
// known colors in the barcode you're trying to replace.
//
// Puzzle == Figure out the fewest number of instructions required to reprint each barcode in the list. What is the total sum of required instructions?
export function puzzle1(barcodes: string[]) : number {
    return barcodes.reduce((sum, barcode) => sum + minPattern(barcode), 0);
}

// You give the Elves the barcode printer instructions, but there seems to have been a miscommunication. That document they gave you wasn't a
// list of barcodes - it was one barcode. They aren't sure how all the random newlines got in there.
//
// Puzzle == What is the fewest number of instructions required to reprint the single giant barcode?
export function puzzle2(barcodes: string[]) : number {
    return minPattern(barcodes.join(""));
}

// test all pattern lengths for success starting with the smallest
function minPattern(barcode: string) : number {
    for(let patternLength = 1; patternLength < barcode.length; patternLength++)
    {
        if(hasPatternOfLength(barcode, patternLength)) {
            return patternLength;
        }
    }

    return barcode.length;
}

// a pattern is a success if all real color values (!=?) in the pattern match to a single pattern position. So basically an exercise in modulo.
function hasPatternOfLength(barcode: string, patternLength: number) : boolean {
    var scratchpad = new Array(patternLength).fill('');

    for(let i = 0; i < barcode.length; i++) {
        if(barcode[i] == '?') {
            continue;
        }

        const idx = i % patternLength;

        if(scratchpad[idx] != '' && scratchpad[idx] != barcode[i])
        {
            return false;
        }
        else
        {
            scratchpad[idx] = barcode[i];
        }
    }

    return true;
}
