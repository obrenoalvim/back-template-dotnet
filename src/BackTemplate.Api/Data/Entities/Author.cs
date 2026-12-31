using System.Text.Json.Serialization;

namespace BackTemplate.Api.Data.Entities;

public class Author
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    [JsonIgnore]
    public List<Book> Books { get; set; } = [];
}
