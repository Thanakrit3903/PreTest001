namespace Test01Backend.Models;

public class users
{
    public int id { get; set; }
    public string fullname { get; set; } = string.Empty;
    public DateTime birthdate { get; set; }
    public int age { get; set; }
    public string? address { get; set; }
}