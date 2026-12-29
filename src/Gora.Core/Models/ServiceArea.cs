namespace Gora.Core.Models;

public sealed record ServiceArea(string Id, string Name)
{
    public static readonly IReadOnlyList<ServiceArea> All =
    [
        new("norzagaray", "Norzagaray"),
        new("marilao", "Marilao, Bulacan"),
        new("north-caloocan", "North Caloocan")
    ];

    public static ServiceArea? Find(string? id) => All.FirstOrDefault(a => a.Id == id);

    public static string NameOf(string? id) => Find(id)?.Name ?? "Unknown area";
}
