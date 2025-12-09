using System;

public class Program
{
    public static void Main()
    {
        Console.Write("ใส่คะแนนที่ได้ : ");

        if (!int.TryParse(Console.ReadLine(), out int score))
        {
            Console.WriteLine("กรุณากรอกตัวเลขเท่านั้น");
            return;
        }

        if (score < 0 || score > 100)
        {
            Console.WriteLine("คะแนนไม่ถูกต้อง");
            return;
        }

        var checker = new GradeChecker();
        Console.WriteLine(checker.GetGrade(score));
    }
}

public class GradeChecker
{
    public string GetGrade(int score)
    {
        switch (score)
        {
            case int s when (s >= 80 && s <= 100):
                return "เกรด A";
            case int s when (s >= 70 && s <= 79):
                return "เกรด B";
            case int s when (s >= 60 && s <= 69):
                return "เกรด C";
            case int s when (s >= 50 && s <= 59):
                return "เกรด D";
            default:
                return "เกรด F";
        }
    }
}