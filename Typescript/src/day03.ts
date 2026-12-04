// The local afforestation protocols call for trees in artificial forests to be somewhat evenly spaced, causing them to sometimes appear in predictable arrangements. Even
// if the forest has been left unattended for a while, these predictable arrangements can sometimes still be detected. The Elves hand you a map of all of the trees in the
// area. Your job is to count the number of times that four trees occur exactly at the four corners of a grid-aligned square.
//
// Puzzle == Analyze your map of all the trees in the area. How many squares does the map contain?
export function puzzle1(map: string[]) : number {
    const trees = createTreeMap(map);

    let count = 0;

    // just test every pair of trees in a horizontal line if the other two trees forming the square exist
    for(const t1 of trees) {
        for(const t2 of trees) {
            if(col(t1) < col(t2) && row(t1) === row(t2)) {
                const dist = col(t2) - col(t1);

                if(trees.has(tree(col(t1), row(t1) + dist)) && trees.has(tree(col(t1) + dist, row(t1) + dist))) {
                    count++;
                }
            }
        }
    }

    return count;
}

// One of the Elves points out that the local afforestation protocols don't actually require that the trees be planted in a grid-aligned way. The resulting squares might
// be rotated! 
//
// Puzzle == Analyze your map again. Allowing for rotated squares, how many squares does the map contain?
export function puzzle2(map: string[]) : number {
    const trees = createTreeMap(map);

    let count = 0;

    // just pair every tree with all trees to the right and bottom and test if the other two trees forming the rotated square exist
    for(const t1 of trees) {
        for(const t2 of trees) {
            if(col(t1) < col(t2) && row(t1) <= row(t2)) {
                const dx = col(t2) - col(t1);
                const dy = row(t2) - row(t1);

                if(trees.has(tree(col(t1) + dx - dy, row(t1) + dy + dx)) && trees.has(tree(col(t1) - dy, row(t1) + dx))) {
                    count++;
                }
            }
        }
    }

    return count;
}

// put all tree positions in a map for fast and easy access
// map is reference based for objects but if a tree is encoded as a single number has() works
function createTreeMap(map: string[]) : Set<number> {
    const trees = new Set<number>();

    for(let row = 0; row < map.length; row++) {
        for(let col = 0; col < map[row].length; col++) {
            if(map[row][col] === '#') {
                trees.add(tree(col, row));
            }
        }
    }

    return trees;
}
function tree(col: number, row: number) : number {
    return col + 1024 * row;
}

function col(tree: number) : number {
    return tree % 1024;
}

function row(tree: number) : number {
    return Math.trunc(tree / 1024);
}
