using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdventOfCode2026.Puzzles
{
    [PuzzleDay(1)]
    public class Day1 : IPuzzle
    {
        public long SolvePartOne(IEnumerable<string> input)
        {
            var dict = new Dictionary<string, int>();
            foreach (var line in input.Where(l => !string.IsNullOrWhiteSpace(l)))
            {
                if(dict.ContainsKey(line))
                {
                    dict[line]++;
                }
                else
                {
                    dict.Add(line, 1);
                }
            }

            return dict.OrderByDescending(kv => kv.Value).Take(3).Aggregate(1L, (curr, kv) => curr * int.Parse(kv.Key));
        }

        public long? SolvePartTwo(IEnumerable<string> input)
        {
            var dict = new Dictionary<string, int>();
            foreach (var line in input.Where(l => !string.IsNullOrWhiteSpace(l)))
            {
                if(dict.ContainsKey(line))
                {
                    dict[line]++;
                }
                else
                {
                    dict.Add(line, 1);
                }
            }

            return dict.OrderBy(kv => kv.Value).Take(3).Aggregate(1L, (curr, kv) => curr * int.Parse(kv.Key));
        }
    }
}