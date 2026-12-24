public class Student
{
    public int StudentID { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public decimal Marks1 { get; set; }
    public decimal Marks2 { get; set; }
    public decimal Marks3 { get; set; }
    public decimal Total { get; set; }
    public decimal Average { get; set; }
    public decimal Percentage { get; set; }
    public string Grade { get; set; } = string.Empty;
    public void CalculateResults()
    {
        Total = Marks1 + Marks2 + Marks3;
        Average = Total / 3;
        Percentage = Total / 3; // each subject is out of 100

        if (Percentage >= 90) Grade = "A+";
        else if (Percentage >= 80) Grade = "A";
        else if (Percentage >= 70) Grade = "B";
        else if (Percentage >= 60) Grade = "C";
        else if (Percentage >= 50) Grade = "D";
        else Grade = "F";
    }
}