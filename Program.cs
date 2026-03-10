using System;
using System.ComponentModel.DataAnnotations;

namespace Sudoku;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, Sudoku!");
        int[,] puzzle = new int[9, 9]
        {
            { 0,0,2,7,0,1,0,0,6 },
            { 0,0,0,6,9,0,0,1,0 },
            { 0,9,6,0,8,0,0,5,3 },

            { 9,8,4,0,0,0,0,0,0 },
            { 2,0,0,0,0,0,6,4,0 },
            { 6,0,3,0,0,5,8,0,0 },
            
            { 0,7,8,0,1,4,9,0,0 },
            { 4,2,0,3,6,7,0,0,5 },
            { 5,0,1,0,0,9,3,0,4 },
        };

        Square[,] squares = CreatePuzzle(puzzle);
        PrintPuzzle(puzzle);
        int unsolved = GetUnsolvedSquares(puzzle);
        int lastUnsolved = 0;
        while (unsolved>0 && unsolved!=lastUnsolved)
        {
            SolvePuzzle(puzzle, squares);
            SetValues(squares, puzzle);
            lastUnsolved=unsolved;
            unsolved=GetUnsolvedSquares(puzzle);
        }
        if (unsolved == 0)
            Console.WriteLine("success");
        else
            Console.WriteLine("could not solve");
        
        PrintPuzzle(puzzle);
        
        Console.ReadKey();

    }

    private static Square[,] CreatePuzzle(int[,]puzzle)
    {
        Square[,] squares = new Square[9, 9];
        for (int i = 0;i<puzzle.GetLength(0);i++)
            for (int j = 0;j<puzzle.GetLength(1);j++)
            {
                Square square = new Square();
                square.value = puzzle[i, j];
                squares[i, j] = square;
            }

        //set possible values
        SetValues(squares, puzzle);
        return squares;
    }

    private static void SetValues(Square[,] squares, int[,] puzzle)
    {
        for (int i = 0; i < puzzle.GetLength(0); i++)
        {
            int[] rowAllowed = GetRowValues(puzzle, i);
            for (int j = 0; j < puzzle.GetLength(1); j++)
            {
                if (squares[i, j].value == 0)
                {

                    int[] colAllowed = GetColumnValues(puzzle, j);
                    int[] boxAllowed = GetBoxValues(puzzle, i, j);
                    squares[i, j].AllowedValues = rowAllowed
                        .Intersect(colAllowed)
                        .Intersect(boxAllowed)
                        .ToArray();
                }
            }
        }
    }
    private static int[] GetRowValues(int[,] puzzle,  int row)
    {
        int[] AllValues = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        List<int> valuesInRow = new List<int>();
        for (int i = 0; i < 9; i++)
        {
            if (puzzle[row, i] > 0)
                valuesInRow.Add(puzzle[ row,i]);
        }
        return AllValues.Except(valuesInRow).ToArray();
    }

    private static int[] GetColumnValues(int[,] puzzle, int column)
    {
        int[] AllValues = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        List<int> valuesInColumn = new List<int>();
        for (int i = 0; i < 9; i++)
        {
            if (puzzle[i, column] > 0)
                valuesInColumn.Add(puzzle[i, column]);
        }
        return AllValues.Except(valuesInColumn).ToArray();
    }

    private static int[] GetBoxValues(int[,] puzzle, int row, int column)
    {
        // 0,0 0,1 0,2 1,0, 1,1, 1,2 2,0, 2,1 ,2,2 //box 1
        // 0,3 0,4 0,5 1,3, 1,4, 1,5 2,3, 2,4 ,2,5 //box 2
        //box 1 box 2 box 3
        //box 4 box 5 box 6
        //box 7 box 8 box 9

        //if row<3 && column<3 => box1 0,0
        //if row<3 && column<6 => box2 0,3
        //if row<3 && column<9 => box3 0,6 
        //if row<6 && column<3 => box4 3,0
        //if row<6 && column<6 => box5 3,3
        //if row<6 && column<9 => box6 3,6
        //if row<9 && column<3 => box7 6,0
        //if row<9 && column<6 => box8 6,3
        //if row<9 && column<9 => box9 6,6
        int[] AllValues = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        List<int> valuesInBox = new List<int>();

        int startRow = 0;
        int startCol = 0;
        if (row<3)
            startRow = 0;
        else if (row<6)
            startRow = 3;
        else
            startRow = 6;

        if (column < 3)
            startCol = 0;
        else if (column < 6)
            startCol = 3;
        else
            startCol = 6;

        for (int i = startRow;  i< startRow+3; i++)
            for (int j = startCol; j<startCol+3; j++)
                if (puzzle[i, j] > 0)
                {
                    valuesInBox.Add(puzzle[i, j]);
                }
        return AllValues.Except(valuesInBox).ToArray();
    }


    private static void PrintPuzzle(int[,] puzzle)
    {
        Console.WriteLine("-------------------");
        for (int i = 0; i < puzzle.GetLength(0); i++)
        {
            for (int j = 0; j < puzzle.GetLength(1); j++)
            {
                if (j == 0)
                    Console.Write("| ");
                                        
                Console.Write(puzzle[i, j]);
                if (j<8 && (j+1) % 3 == 0)
                    Console.Write(" | ");
                if (j == 8)
                    Console.WriteLine(" |");



            }
            if ((i+1) % 3 == 0)
                Console.WriteLine("-------------------");
        }
      //  Console.WriteLine("---------------------");
    }

    private static void SolvePuzzle(int[,] puzzle, Square[,] squares)
    {
        for (int i = 0; i < puzzle.GetLength(0); i++)
        {
            for (int j = 0; j < puzzle.GetLength(1); j++)
            {
                if (puzzle[i, j] == 0 && squares[i, j].AllowedValues.Length == 1)
                {
                    puzzle[i, j] = squares[i, j].AllowedValues[0];
                }
            }
        }
    }

    private static int GetUnsolvedSquares(int[,] puzzle)
    {
        int unsolved = 0;
        for (int i = 0; i < puzzle.GetLength(0); i++)
        {
            for (int j = 0; j < puzzle.GetLength(1); j++)
            {
                if (puzzle[i,j]==0)
                    unsolved++;
            }
        }
        return unsolved;
    }
}
