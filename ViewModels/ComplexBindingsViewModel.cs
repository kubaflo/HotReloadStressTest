using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace HotReloadStressTest.ViewModels;

public partial class ComplexBindingsViewModel : ObservableObject
{
    // Nested object bindings
    [ObservableProperty] private UserProfile _currentUser = new();
    [ObservableProperty] private OrderSummary _orderSummary = new();
    
    // Collection bindings
    public ObservableCollection<Category> Categories { get; } = new();
    public ObservableCollection<NotificationItem> Notifications { get; } = new();
    
    // Computed/derived properties
    [ObservableProperty] private double _basePrice = 100;
    [ObservableProperty] private double _taxRate = 0.08;
    [ObservableProperty] private double _discountPercent = 10;
    [ObservableProperty] private int _quantity = 1;
    
    public double TaxAmount => BasePrice * Quantity * TaxRate;
    public double DiscountAmount => BasePrice * Quantity * (DiscountPercent / 100);
    public double TotalPrice => (BasePrice * Quantity) + TaxAmount - DiscountAmount;
    public string PriceBreakdown => $"${BasePrice:F2} × {Quantity} + ${TaxAmount:F2} tax - ${DiscountAmount:F2} discount";
    
    // Multi-state properties
    [ObservableProperty] private bool _isOnline = true;
    [ObservableProperty] private bool _isVerified = true;
    [ObservableProperty] private bool _isPremium;
    [ObservableProperty] private string _connectionStatus = "Connected";
    
    // Validation state
    [ObservableProperty] private string _emailInput = "";
    [ObservableProperty] private bool _isEmailValid;
    [ObservableProperty] private string _emailError = "";
    
    // Dynamic visibility
    [ObservableProperty] private int _selectedTabIndex;
    [ObservableProperty] private bool _showAdvancedOptions;
    [ObservableProperty] private bool _isExpanded;
    
    // Progress tracking
    [ObservableProperty] private double _downloadProgress;
    [ObservableProperty] private double _uploadProgress;
    [ObservableProperty] private string _transferStatus = "Idle";
    
    public ComplexBindingsViewModel()
    {
        InitializeData();
    }
    
    private void InitializeData()
    {
        CurrentUser = new UserProfile
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            Avatar = "👤",
            Address = new Address
            {
                Street = "123 Main St",
                City = "San Francisco",
                State = "CA",
                ZipCode = "94102",
                Country = "USA"
            },
            Preferences = new UserPreferences
            {
                Theme = "Dark",
                Language = "English",
                NotificationsEnabled = true,
                AutoSaveEnabled = true
            }
        };
        
        OrderSummary = new OrderSummary
        {
            OrderId = "ORD-2024-001",
            Status = "Processing",
            Items = new ObservableCollection<OrderItem>
            {
                new() { Name = "Widget Pro", Price = 29.99, Quantity = 2, Category = "Electronics" },
                new() { Name = "Gadget Plus", Price = 49.99, Quantity = 1, Category = "Electronics" },
                new() { Name = "Tool Kit", Price = 19.99, Quantity = 3, Category = "Tools" }
            }
        };
        
        Categories.Add(new Category
        {
            Name = "Electronics",
            Icon = "📱",
            Items = new ObservableCollection<CategoryItem>
            {
                new() { Name = "Phones", Count = 42, IsPopular = true },
                new() { Name = "Tablets", Count = 18, IsPopular = true },
                new() { Name = "Laptops", Count = 31, IsPopular = false }
            }
        });
        
        Categories.Add(new Category
        {
            Name = "Clothing",
            Icon = "👕",
            Items = new ObservableCollection<CategoryItem>
            {
                new() { Name = "Shirts", Count = 156, IsPopular = true },
                new() { Name = "Pants", Count = 89, IsPopular = false },
                new() { Name = "Shoes", Count = 67, IsPopular = true }
            }
        });
        
        for (int i = 1; i <= 5; i++)
        {
            Notifications.Add(new NotificationItem
            {
                Id = i,
                Title = $"Notification {i}",
                Message = $"This is notification message #{i}",
                Timestamp = DateTime.Now.AddMinutes(-i * 10),
                IsRead = i > 2,
                Priority = i <= 2 ? "High" : "Normal",
                Icon = i <= 2 ? "🔴" : "🔵"
            });
        }
    }
    
    partial void OnBasePriceChanged(double value) => NotifyPriceChanged();
    partial void OnQuantityChanged(int value) => NotifyPriceChanged();
    partial void OnTaxRateChanged(double value) => NotifyPriceChanged();
    partial void OnDiscountPercentChanged(double value) => NotifyPriceChanged();
    
    private void NotifyPriceChanged()
    {
        OnPropertyChanged(nameof(TaxAmount));
        OnPropertyChanged(nameof(DiscountAmount));
        OnPropertyChanged(nameof(TotalPrice));
        OnPropertyChanged(nameof(PriceBreakdown));
    }
    
    partial void OnEmailInputChanged(string value)
    {
        IsEmailValid = !string.IsNullOrEmpty(value) && value.Contains("@") && value.Contains(".");
        EmailError = IsEmailValid ? "" : "Please enter a valid email address";
    }
    
    [RelayCommand]
    private void ToggleOnlineStatus()
    {
        IsOnline = !IsOnline;
        ConnectionStatus = IsOnline ? "Connected" : "Disconnected";
    }
    
    [RelayCommand]
    private void TogglePremium() => IsPremium = !IsPremium;
    
    [RelayCommand]
    private void SelectTab(string index)
    {
        if (int.TryParse(index, out var i))
            SelectedTabIndex = i;
    }
    
    [RelayCommand]
    private async Task SimulateTransfer()
    {
        TransferStatus = "Downloading...";
        for (int i = 0; i <= 100; i += 5)
        {
            DownloadProgress = i;
            await Task.Delay(50);
        }
        
        TransferStatus = "Uploading...";
        for (int i = 0; i <= 100; i += 5)
        {
            UploadProgress = i;
            await Task.Delay(50);
        }
        
        TransferStatus = "Complete!";
    }
    
    [RelayCommand]
    private void AddNotification()
    {
        var id = Notifications.Count + 1;
        Notifications.Insert(0, new NotificationItem
        {
            Id = id,
            Title = $"New Notification {id}",
            Message = $"Created at {DateTime.Now:HH:mm:ss}",
            Timestamp = DateTime.Now,
            IsRead = false,
            Priority = "High",
            Icon = "🔴"
        });
    }
    
    [RelayCommand]
    private void MarkAllRead()
    {
        foreach (var n in Notifications)
            n.IsRead = true;
    }
}

// Nested model classes
public partial class UserProfile : ObservableObject
{
    [ObservableProperty] private string _firstName = "";
    [ObservableProperty] private string _lastName = "";
    [ObservableProperty] private string _email = "";
    [ObservableProperty] private string _avatar = "👤";
    [ObservableProperty] private Address _address = new();
    [ObservableProperty] private UserPreferences _preferences = new();
    
    public string FullName => $"{FirstName} {LastName}";
    public string Initials => $"{FirstName?.FirstOrDefault()}{LastName?.FirstOrDefault()}";
    
    partial void OnFirstNameChanged(string value) => OnPropertyChanged(nameof(FullName));
    partial void OnLastNameChanged(string value) => OnPropertyChanged(nameof(FullName));
}

public partial class Address : ObservableObject
{
    [ObservableProperty] private string _street = "";
    [ObservableProperty] private string _city = "";
    [ObservableProperty] private string _state = "";
    [ObservableProperty] private string _zipCode = "";
    [ObservableProperty] private string _country = "";
    
    public string FullAddress => $"{Street}, {City}, {State} {ZipCode}, {Country}";
    public string CityState => $"{City}, {State}";
}

public partial class UserPreferences : ObservableObject
{
    [ObservableProperty] private string _theme = "Light";
    [ObservableProperty] private string _language = "English";
    [ObservableProperty] private bool _notificationsEnabled = true;
    [ObservableProperty] private bool _autoSaveEnabled = true;
}

public class OrderSummary
{
    public string OrderId { get; set; } = "";
    public string Status { get; set; } = "";
    public ObservableCollection<OrderItem> Items { get; set; } = new();
    public double Total => Items.Sum(i => i.Subtotal);
    public int TotalItems => Items.Sum(i => i.Quantity);
}

public class OrderItem
{
    public string Name { get; set; } = "";
    public double Price { get; set; }
    public int Quantity { get; set; }
    public string Category { get; set; } = "";
    public double Subtotal => Price * Quantity;
}

public class Category
{
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "";
    public ObservableCollection<CategoryItem> Items { get; set; } = new();
    public int TotalCount => Items.Sum(i => i.Count);
}

public class CategoryItem
{
    public string Name { get; set; } = "";
    public int Count { get; set; }
    public bool IsPopular { get; set; }
}

public partial class NotificationItem : ObservableObject
{
    [ObservableProperty] private int _id;
    [ObservableProperty] private string _title = "";
    [ObservableProperty] private string _message = "";
    [ObservableProperty] private DateTime _timestamp;
    [ObservableProperty] private bool _isRead;
    [ObservableProperty] private string _priority = "Normal";
    [ObservableProperty] private string _icon = "🔵";
    
    public string TimeAgo
    {
        get
        {
            var diff = DateTime.Now - Timestamp;
            if (diff.TotalMinutes < 1) return "Just now";
            if (diff.TotalMinutes < 60) return $"{(int)diff.TotalMinutes}m ago";
            if (diff.TotalHours < 24) return $"{(int)diff.TotalHours}h ago";
            return $"{(int)diff.TotalDays}d ago";
        }
    }
}
