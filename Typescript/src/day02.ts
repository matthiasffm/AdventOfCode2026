// You learn that the robot's job is to follow a long series of colorful waypoints, automatically watering, fertilizing, and weeding as it travels. The Elves are trying to figure out how far the
// robot's current program will take it. The waypoints appear in a repeating pattern of six colors: red (r), orange (o), yellow (y), green (g), blue (b), and violet (v). The robot starts at a red
// waypoint.
// The robot has a program which tells it which color of waypoint to go to next. The robot always goes to the very next waypoint of the indicated color. So, if the robot were at a red waypoint, an
// instruction of o would cause it to travel a distance of 1 (to the waypoint directly in front of it), while an instruction of r would cause it to travel a distance of 6 before it found the next
// red waypoint.
//
// Puzzle == Starting at a red waypoint, what distance would the program cause the robot to travel?
export function puzzle1(pgm: string) : number {
    return pgm.split('').reduce((dist, stmt) => dist + distance(dist, stmt), 0);
}

// Unfortunately, you've confirmed the Elves' suspicions: this program simply won't take the robot far enough. The Elves would just give the robot a longer program, but some of the keys on their keyboard
// are broken, so they can't type the letters they need. The only thing they can do is rearrange the colors in the existing program. However, they do know a trick for making the robot travel long distances.
// Whenever the robot is about to move, it should always get the instruction that would cause it to move the furthest. So, if the robot is at an orange waypoint, it would be best if the robot's next
// instruction were o (for distance 6); if there aren't any o instructions left, the next-best instruction would be r (for distance 5), and so on.
// So, your job is to rearrange the colors in the robot's program so that each color causes the robot to move as far as possible.
//
// Puzzle == Use the Elves' trick to rearrange the instructions in the program. Starting at a red waypoint, what distance would the rearranged program cause the robot to travel?
export function puzzle2(pgm: string) : number {
    return rearrange(pgm).split('').reduce((dist, stmt) => dist + distance(dist, stmt), 0);
}

function distance(pos: number, stmt: string) : number {
    var d = 0;
    switch(stmt) {
        case 'r': d = 0; break;
        case 'o': d = 1; break;
        case 'y': d = 2; break;
        case 'g': d = 3; break;
        case 'b': d = 4; break;
        default:  d = 5; break;
    };

    return (pos % 6 < d) ? d - (pos % 6) : 6 + d - (pos % 6);
}

function rearrange(pgm: string) : string {
    return pgm.split('').sort((a, b) => rank(a) - rank(b)).join('');
}

function rank(stmt: string) : number {
    switch(stmt) {
        case 'r': return 0;
        case 'v': return 1;
        case 'b': return 2;
        case 'g': return 3;
        case 'y': return 4;
        default:  return 5;;
    };
}
