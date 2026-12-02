// There are sixtypes of things that the Elves need to find and load on the train before it can depart. All of the crates, tanks, boxes, and bins are
// labeled with the ID number of the type of thing they contain; the Elves have even found a list of each container's ID number for you to reference.
// The Elves are specifically searching for 3 item types: the contraptions, gizmos, and apparatuses. They have had no luck searching through the hundreds
// of crates, but one of the Elves seems to recall that they used to have a lot of apparatuses and gizmos and contraptions. Maybe there's a faster way to
// find what they're looking for than searching through all boxes: identify the three most common IDs in the list.
//
// Puzzle ==  What do you get if you multiply together the three IDs which appear most often?
export function puzzle1(ids: Array<number>) : number {
    const groupedByCount = ids.reduce((groups, elem) => {
        groups.set(elem, 1+ (groups.get(elem) ?? 0));
        return groups;
    }, new Map<number, number>);

    return Array.from(groupedByCount)
                .sort((a, b) => b[1] - a[1])
                .slice(0, 3)
                .reduce((prod, id) => prod * id[0], 1);
}

// You go to help the Elves looking for the remaining three types of things they need: thingamabobs, thingamajigs, and screws. One of the Elves vaguely
// recalls her grandfather complaining about how he had to walk all the way across the shed every time he needed a thingamajig, thingamabob, or a screw,
// since there were always so few containers of each. So this time, you'll need to identify the three least common IDs in the list.
//
// Puzzle == What do you get if you multiply together the three IDs which appear least often?
export function puzzle2(ids: Array<number>) : number {
    const groupedByCount = ids.reduce((groups, elem) => {
        groups.set(elem, 1+ (groups.get(elem) ?? 0));
        return groups;
    }, new Map<number, number>);

    return Array.from(groupedByCount)
                .sort((a, b) => a[1] - b[1])
                .slice(0, 3)
                .reduce((prod, id) => prod * id[0], 1);
}
