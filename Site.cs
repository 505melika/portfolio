namespace Portfolio.Models;

public class Site
{
    public string Name { get; set; } = "Your Name";
    public string Tagline { get; set; } = "";
    public List<string> About { get; set; } = new();
    public List<Fact> Facts { get; set; } = new();
    public string Email { get; set; } = "";
    public string Instagram { get; set; } = "";
    public string ContactNote { get; set; } = "";
}

public class Fact
{
    public string Label { get; set; } = "";
    public string Value { get; set; } = "";
}
