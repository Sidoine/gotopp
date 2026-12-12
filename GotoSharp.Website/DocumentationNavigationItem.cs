namespace GotoSharp.Website;

public sealed class DocumentationNavigationItem
{
    public required string Title { get; set; }
    public required string Route { get; set; }
    public int Order { get; set; }
    public List<DocumentationNavigationItem> Children { get; }=[];
}
