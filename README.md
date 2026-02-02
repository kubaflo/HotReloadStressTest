# 🔥 MAUI Hot Reload Stress Test

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet" alt=".NET 10" />
  <img src="https://img.shields.io/badge/MAUI-Latest-512BD4?style=for-the-badge&logo=dotnet" alt="MAUI" />
  <img src="https://img.shields.io/badge/Platform-iOS%20%7C%20Android%20%7C%20Mac%20%7C%20Windows-blue?style=for-the-badge" alt="Platforms" />
  <img src="https://img.shields.io/badge/License-MIT-green?style=for-the-badge" alt="License" />
</p>

<p align="center">
  <b>A comprehensive .NET MAUI application designed to stress test and validate Hot Reload functionality across various scenarios</b>
</p>

---

## 📖 Overview

This application provides **14 specialized test pages** that cover common scenarios where MAUI Hot Reload may behave unexpectedly. Use it to:

- ✅ Validate Hot Reload works in your development environment
- 🔍 Identify edge cases that break Hot Reload
- 📚 Learn patterns that are Hot Reload-friendly
- 🧪 Test Hot Reload after SDK updates

## 🎯 Test Scenarios

| Page | Description | Hot Reload Support |
|------|-------------|-------------------|
| 🔥 **Basic Hot Reload** | Simple XAML changes, colors, text | ✅ Full |
| 📚 **Resource Dictionary** | StaticResource, styles, colors | ✅ Full |
| 🔗 **Binding Context** | ViewModel bindings, data persistence | ✅ Full |
| 🏗️ **Complex Layout** | Nested Grid, CollectionView, FlexLayout | ⚠️ Partial |
| 🎨 **Custom Controls** | ContentView with BindableProperties | ✅ Full |
| 🔄 **Lifecycle** | OnAppearing, dynamic content creation | ⚠️ Partial |
| 📱 **Subpage Navigation** | Dynamic page creation, modals | ⚠️ Partial |
| ⚡ **Intensive Rendering** | Running timers, animations | ⚠️ Partial |
| 🎬 **Animations** | Concurrent animations, transforms | ⚠️ Partial |
| 🔗 **Complex Bindings** | Nested objects, computed properties | ✅ Full |
| 🎨 **SkiaSharp** | Native canvas rendering | ❌ C# only |
| 🔍 **Diagnostics** | Environment info, reload simulation | ✅ Full |
| ⚡ **Background Tasks** | DI services, concurrent background operations | ⚠️ Partial |

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) or later
- Visual Studio 2022 17.12+ or VS Code with MAUI extension
- Platform-specific requirements (Xcode for iOS/Mac, Android SDK for Android)

### Installation

```bash
# Clone the repository
git clone https://github.com/kubaflo/HotReloadStressTest.git

# Navigate to project directory
cd HotReloadStressTest

# Restore packages
dotnet restore

# Build and run (iOS Simulator example)
dotnet build -t:Run -f net10.0-ios
```

## 📦 NuGet Packages

| Package | Version | Purpose |
|---------|---------|---------|
| CommunityToolkit.Mvvm | 8.4.0 | MVVM source generators |
| SkiaSharp.Views.Maui.Controls | 3.119.0 | Native 2D graphics |

## 🧪 Testing Hot Reload

### What Works ✅

```xaml
<!-- These changes Hot Reload instantly -->
<Label Text="Change this text!" />
<Button BackgroundColor="#FF5722" />
<Border Padding="20" StrokeShape="RoundRectangle 12" />
```

### What Doesn't Work ❌

```csharp
// C# code changes require rebuild
private void OnButtonClicked(object sender, EventArgs e)
{
    // Changes here won't Hot Reload
}
```

### Common Issues & Solutions

| Issue | Solution |
|-------|----------|
| Hot Reload not working | Ensure `Debug` configuration, not `Release` |
| Changes not applying | Check for XAML syntax errors in Output |
| App crashes on reload | Avoid structural changes to running animations |
| Bindings break | Don't change `x:DataType` during reload |

## 🏗️ Project Structure

```
HotReloadStressTest/
├── 📁 Controls/
│   ├── StatusCard.xaml          # Custom status indicator
│   └── ParameterizedCard.xaml   # Parameterized control
├── 📁 Pages/
│   ├── BasicHotReloadPage.xaml  # Simple XAML tests
│   ├── ComplexBindingsPage.xaml # Advanced binding scenarios
│   ├── AnimationsPage.xaml      # Running animations
│   ├── BackgroundTasksPage.xaml # DI & background operations
│   └── ... (9 more pages)
├── 📁 ViewModels/
│   ├── MainViewModel.cs
│   ├── ComplexBindingsViewModel.cs
│   ├── BackgroundTasksViewModel.cs
│   └── ... (6 more ViewModels)
├── 📁 Services/
│   ├── IDataDownloadService.cs  # Service interfaces
│   └── DataDownloadService.cs   # Service implementations
├── App.xaml                     # Global resources
├── AppShell.xaml                # Flyout navigation
└── MauiProgram.cs               # App configuration & DI
```

## 🎨 Features Demonstrated

### Nested Object Bindings
```xaml
<Label Text="{Binding CurrentUser.Address.CityState}" />
```

### Computed Properties with Chained Updates
```csharp
public double TotalPrice => (BasePrice * Quantity) + TaxAmount - DiscountAmount;
```

### Collection within Collection
```xaml
<CollectionView ItemsSource="{Binding Categories}">
    <CollectionView.ItemTemplate>
        <DataTemplate>
            <FlexLayout BindableLayout.ItemsSource="{Binding Items}" />
        </DataTemplate>
    </CollectionView.ItemTemplate>
</CollectionView>
```

### Validation with Visual Feedback
```xaml
<Entry Text="{Binding EmailInput}" />
<Label Text="{Binding EmailError}" 
       IsVisible="{Binding IsEmailValid, Converter={StaticResource InvertBoolConverter}}" />
```

### Dependency Injection with Background Tasks
```csharp
// 8 injected services for concurrent operations
public BackgroundTasksViewModel(
    IDataDownloadService downloadService,
    IImageProcessingService imageProcessingService,
    ICacheService cacheService,
    IAnalyticsService analyticsService,
    INetworkMonitorService networkMonitorService,
    ICompressionService compressionService,
    IEncryptionService encryptionService,
    ILoggerService loggerService) { ... }
```

## 📱 Screenshots

<p align="center">
  <img src="Screenshots/01_home.png" width="250" alt="Home Page" />
  <img src="Screenshots/02_flyout.png" width="250" alt="Flyout Navigation" />
  <img src="Screenshots/03_background_tasks.png" width="250" alt="Background Tasks" />
</p>

<p align="center">
  <img src="Screenshots/04_animations.png" width="250" alt="Animations" />
  <img src="Screenshots/05_complex_bindings.png" width="250" alt="Complex Bindings" />
  <img src="Screenshots/06_skiasharp.png" width="250" alt="SkiaSharp Canvas" />
</p>

## 🔧 Configuration

The project is configured for optimal Hot Reload support:

```xml
<!-- HotReloadStressTest.csproj -->
<PropertyGroup Condition="'$(Configuration)' == 'Debug'">
    <EnableHotReload>true</EnableHotReload>
</PropertyGroup>
```

## 🤝 Contributing

Contributions are welcome! If you find a scenario that breaks Hot Reload:

1. Fork the repository
2. Create a new test page demonstrating the issue
3. Submit a pull request with a clear description

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- [.NET MAUI Team](https://github.com/dotnet/maui) for the amazing framework
- [CommunityToolkit](https://github.com/CommunityToolkit) for MVVM support
- [SkiaSharp](https://github.com/mono/SkiaSharp) for 2D graphics

---

<p align="center">
  Made with ❤️ for the .NET MAUI community
</p>

<p align="center">
  <a href="https://github.com/kubaflo/HotReloadStressTest/issues">Report Bug</a>
  ·
  <a href="https://github.com/kubaflo/HotReloadStressTest/issues">Request Feature</a>
</p>
