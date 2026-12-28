namespace Calc;

public class Calculator
{
    public int Divide(int left, int right)
    {
        int unused = 0;
        if (right == 0)
        {
            return 0;
        }

        return left / right;
    }

    public int Untested(int value)
    {
        try { return checked(value * 2); }
        catch (System.OverflowException) { }
        return 0;
    }

    public static int Triple(int value)
    {
        return value * 3;
    }
}
