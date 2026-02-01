using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace HotReloadStressTest.ViewModels;

public partial class ComplexLayoutViewModel : ObservableObject
{
    [ObservableProperty]
    private string _layoutMode = "Grid";
    
    [ObservableProperty]
    private int _columnCount = 2;
    
    public ObservableCollection<LayoutItem> Items { get; } = new()
    {
        new LayoutItem { Icon = "📱", Title = "Item 1", Description = "First item", IsCompleted = true },
        new LayoutItem { Icon = "🎨", Title = "Item 2", Description = "Second item", IsCompleted = false },
        new LayoutItem { Icon = "⚡", Title = "Item 3", Description = "Third item", IsCompleted = true },
        new LayoutItem { Icon = "🔧", Title = "Item 4", Description = "Fourth item", IsCompleted = false },
    };
    
    [RelayCommand]
    private void ToggleLayout()
    {
        ColumnCount = ColumnCount == 2 ? 1 : 2;
        LayoutMode = ColumnCount == 2 ? "Grid" : "List";
    }
    
    [RelayCommand]
    private void AddItem()
    {
        var icons = new[] { "🌟", "🚀", "💡", "🎯", "🔥" };
        Items.Add(new LayoutItem 
        { 
            Icon = icons[Items.Count % icons.Length],
            Title = $"Item {Items.Count + 1}", 
            Description = $"Dynamic item #{Items.Count + 1}",
            IsCompleted = Items.Count % 2 == 0
        });
    }
}

public class LayoutItem
{
    public string Icon { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public bool IsCompleted { get; set; }
}
