namespace Sudoku
{
    public class Square
    {
        //the current value in the square
        public int value {  get; set; }

        //all the legal values that could go in the square
        public int[] AllowedValues {  get; set; }
    }
}
