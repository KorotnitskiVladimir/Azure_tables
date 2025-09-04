namespace Tables.Models.DTOs;

public class BookDTO
{
    public string? Title { get ; set ; } = default!;
    public string? Author { get ; set ; } = default!;
    public int Pages { get ; set ; }
}