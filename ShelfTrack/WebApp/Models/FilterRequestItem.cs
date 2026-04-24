namespace WebApp.Models;

public class FilterRequestItem
{
    public string Filter { get; set; } = default!;
    public List<Guid> CategoryIds { get; set; } = new();
    public List<Guid> SpaceIds { get; set; } = new();
}

public class FilterRequestCategory
{
    public Guid? CategoryId { get; set; }
}

public class FilterRequestSpace
{
    public Guid? SpaceId { get; set; }
}