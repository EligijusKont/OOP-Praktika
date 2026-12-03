using SportClub.Core.Exceptions;

namespace SportClub.WinForms.Helpers;

internal static class GridExtensions
{
    public static void Show<T>(this DataGridView grid, IEnumerable<T> items,
        params (string Header, Func<T, object?> Value)[] columns)
    {
        grid.Rows.Clear();
        grid.Columns.Clear();
        foreach (var (header, _) in columns)
            grid.Columns.Add(header, header);

        foreach (var item in items)
        {
            var index = grid.Rows.Add(columns.Select(c => c.Value(item)).ToArray());
            grid.Rows[index].Tag = item;
        }
    }

    public static T? Selected<T>(this DataGridView grid) where T : class => grid.CurrentRow?.Tag as T;

    public static T RequireSelected<T>(this DataGridView grid, string what) where T : class =>
        grid.Selected<T>() ?? throw new ValidationException($"Pasirinkite {what} sąraše.");
}
