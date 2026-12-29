namespace Akribis.Models;

public class News
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Body { get; set; } = "";
    public DateTime PublishedAt { get; set; }
    public string? ImageUrl { get; set; }
}