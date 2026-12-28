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

    public static int Step1(int a)
    {
        if (a > 1)
        {
            return a - 1;
        }
        return a + 1;
    }

    public static int Step2(int a)
    {
        if (a > 2)
        {
            return a - 2;
        }
        return a + 2;
    }

    public static int Step3(int a)
    {
        if (a > 3)
        {
            return a - 3;
        }
        return a + 3;
    }

    public static int Step4(int a)
    {
        if (a > 4)
        {
            return a - 4;
        }
        return a + 4;
    }

    public static int Step5(int a)
    {
        if (a > 5)
        {
            return a - 5;
        }
        return a + 5;
    }

    public static int Step6(int a)
    {
        if (a > 6)
        {
            return a - 6;
        }
        return a + 6;
    }

    public static int Step7(int a)
    {
        if (a > 7)
        {
            return a - 7;
        }
        return a + 7;
    }
}
