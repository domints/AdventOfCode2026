using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdventOfCode2026.Puzzles
{
    [PuzzleDay(2)]
    public class Day2 : IPuzzle
    {
        private Dictionary<char, int> pathMap = new Dictionary<char, int>
        {
            ['r'] = 0,
            ['o'] = 1,
            ['y'] = 2,
            ['g'] = 3,
            ['b'] = 4,
            ['v'] = 5
        };

        public long SolvePartOne(IEnumerable<string> input)
        {
            var instructions = input.First().Trim();
            var currentPos = 0;
            var distance = 0L;

            foreach(var ch in instructions)
            {
                var waypoint = pathMap[ch];
                if (waypoint > currentPos)
                {
                    distance += waypoint - currentPos;
                    
                }
                else
                {
                    distance += 6 - (currentPos - waypoint);
                }

                currentPos = waypoint;
            }

            return distance;
        }

        public long? SolvePartTwo(IEnumerable<string> input)
        {
            var instructions = input.First().Trim().Select(ch => pathMap[ch]).OrderByDescending(v => v == 0 ? 6 : v);
            var currentPos = 0;
            var distance = 0L;

            foreach(var waypoint in instructions)
            {
                if (waypoint > currentPos)
                {
                    distance += waypoint - currentPos;
                    
                }
                else
                {
                    distance += 6 - (currentPos - waypoint);
                }

                currentPos = waypoint;
            }

            return distance;
        }
    }
}