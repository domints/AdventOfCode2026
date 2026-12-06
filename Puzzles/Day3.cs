using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdventOfCode2026.Puzzles
{
    [PuzzleDay(3)]
    public class Day3 : IPuzzle
    {
        public long SolvePartOne(IEnumerable<string> input)
        {
            var map = GenerateMap(input);

            var squares = 0L;

            for (int x = 0; x < map.GetLength(0) - 1; x++)
            {
                for (int y = 0; y < map.GetLength(1) - 1; y++)
                {
                    if (map[x, y])
                        squares += FindStraightSquares(map, x, y);
                }
            }

            return squares;
        }

        private long FindStraightSquares(bool[,] map, int x, int y)
        {
            var squares = 0L;
            for (int ix = x + 1; ix < map.GetLength(0); ix++)
            {
                var dist = ix - x;
                if (map[ix, y] && map.GetLength(1) > y + dist && map[x, y + dist] && map[ix, y + dist])
                    squares++;
            }

            return squares;
        }

        public long? SolvePartTwo(IEnumerable<string> input)
        {
            var map = GenerateMap(input);

            var squares = 0L;

            for (int x = 0; x < map.GetLength(0) - 1; x++)
            {
                for (int y = 0; y < map.GetLength(1) - 1; y++)
                {
                    if (map[x, y])
                        squares += FindAllSquares(map, x, y);
                }
            }

            return squares;
        }

        private long FindAllSquares(bool[,] map, int x, int y)
        {
            var squares = 0L;

            // find all squares, including heckin crooked ones

            return squares;
        }

        private bool[,] GenerateMap(IEnumerable<string> input)
        {
            var list = input.Where(l => !string.IsNullOrWhiteSpace(l)).Select(l => l.Trim()).ToList();
            var rows = list.Count;
            var cols = list[0].Length;

            var map = new bool[cols, rows];
            for (int x = 0; x < cols; x++)
                for (int y = 0; y < rows; y++)
                {
                    if (list[y][x] == '#')
                        map[x, y] = true;
                }

            return map;
        }
    }
}