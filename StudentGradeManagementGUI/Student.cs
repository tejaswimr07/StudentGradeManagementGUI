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
}