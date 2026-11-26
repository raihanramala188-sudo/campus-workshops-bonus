namespace WorkshopsSite.Models
{
    public record CatalogViewModel(
        IReadOnlyList<Workshop> Workshops,
        IReadOnlyList<string> Categories,
        string? SelectedCategory,
        int TotalCount);
}
