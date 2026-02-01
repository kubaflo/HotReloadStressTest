using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace HotReloadStressTest.ViewModels;

public partial class BindingContextViewModel : ObservableObject
{
    [ObservableProperty]
    private string _userName = "";
    
    [ObservableProperty]
    private string _email = "";
    
    [ObservableProperty]
    private int _age = 25;
    
    [ObservableProperty]
    private bool _isSubscribed;
    
    [ObservableProperty]
    private string _notes = "";
    
    [ObservableProperty]
    private int _changeCount;
    
    partial void OnUserNameChanged(string value) => ChangeCount++;
    partial void OnEmailChanged(string value) => ChangeCount++;
    partial void OnAgeChanged(int value) => ChangeCount++;
    partial void OnIsSubscribedChanged(bool value) => ChangeCount++;
    partial void OnNotesChanged(string value) => ChangeCount++;
    
    [RelayCommand]
    private void ResetData()
    {
        UserName = "";
        Email = "";
        Age = 25;
        IsSubscribed = false;
        Notes = "";
        ChangeCount = 0;
    }
}
