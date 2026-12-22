using BlazorStrap.Shared.Components.DataGrid;
using Microsoft.AspNetCore.Components;

namespace BlazorStrap.V4.DataGrid;
[CascadingTypeParameter(nameof(TGridItem))]
/// <summary>
/// WARNING: This component is not ready for production use. Known limitations exist.
/// The namespace BlazorStrap.V4.Internal.Do.Not.Use indicates experimental/incomplete status.
/// See documentation for current status and planned improvements.
/// </summary>
public partial class BSDataGrid<TGridItem> : BSDataGridBase<TGridItem>
{
    protected override string? LayoutClass { get; } 
    protected override string? ClassBuilder { get; }
    protected override string? WrapperClassBuilder { get; }
}