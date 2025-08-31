public class Utils
{
    public static string LeadingZero(int n)
    {
        return FormatInt(n, '0');
    }

    public static string FormatInt(int n, char c, int pad = 2)
    {
        return FormatString(n.ToString(), c, pad);
    }

    public static string FormatString(string s, char c, int pad = 2)
    {
        return s.PadLeft(pad, c);
    }
}