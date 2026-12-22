namespace Api;

public class Assignment
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
}

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class Submission
{
    public int Id { get; set; }
    public int AssignmentId { get; set; }
    public int StudentId { get; set; }
    public string Content { get; set; } = "";
    public DateTime SubmittedAt { get; set; }
        = DateTime.UtcNow;
    public string Status { get; set; } = "Submitted";
    public double? Score { get; set; }
    public string? Comment { get; set; }
}