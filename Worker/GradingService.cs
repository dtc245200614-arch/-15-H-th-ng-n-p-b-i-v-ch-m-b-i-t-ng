namespace Worker;

public class GradingService
{
    public (double Score, string Comment) Grade(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return (0, "Bai nop khong co noi dung.");

        if (content.Length < 20)
            return (5, "Noi dung bai lam con ngan.");

        if (content.Length < 100)
            return (8, "Bai lam kha tot.");

        return (10, "Bai lam tot.");
    }
}
