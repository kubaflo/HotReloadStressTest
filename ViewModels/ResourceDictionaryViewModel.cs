using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace HotReloadStressTest.ViewModels;

public partial class ResourceDictionaryViewModel : ObservableObject
{
    public ObservableCollection<string> Items { get; } = new()
    {
        "Item Alpha",
        "Item Beta",
        "Item Gamma",
        "Item Delta"
    };
}
