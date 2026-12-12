namespace Calculator;

public static class Operations
{
    public static double Add(double left, double right) => left + right;

    public static double Subtract(double left, double right) => left - right;

    public static double Multiply(double left, double right) => left * right;

    public static bool TryDivide(double left, double right, out double result)
    {
        if (right == 0)
        {
            result = 0;
            return false;
        }

        result = left / right;
        return true;
    }

    public static bool TrySquareRoot(double value, out double result)
    {
        if (value < 0)
        {
            result = 0;
            return false;
        }

        result = Math.Sqrt(value);
        return true;
    }
}
