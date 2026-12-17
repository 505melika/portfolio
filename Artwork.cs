namespace Portfolio.Models;

public class Artwork
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Category { get; set; } = "";
    public string Medium { get; set; } = "";
    public string Alt { get; set; } = "";
    public int Width { get; set; } = 1;
    public int Height { get; set; } = 1;
    public bool Featured { get; set; }

    public string Full => $"images/full/{Id}.jpg";
    public string Thumb => $"images/thumbs/{Id}.jpg";
}
