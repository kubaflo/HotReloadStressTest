namespace HotReloadStressTest.Controls;

public partial class StatusCard : ContentView
{
    public static readonly BindableProperty IconTextProperty = 
        BindableProperty.Create(nameof(IconText), typeof(string), typeof(StatusCard), "📌");
    
    public static readonly BindableProperty TitleProperty = 
        BindableProperty.Create(nameof(Title), typeof(string), typeof(StatusCard), "Title");
    
    public static readonly BindableProperty DescriptionProperty = 
        BindableProperty.Create(nameof(Description), typeof(string), typeof(StatusCard), "Description");
    
    public static readonly BindableProperty StatusProperty = 
        BindableProperty.Create(nameof(Status), typeof(string), typeof(StatusCard), "Status");
    
    public static readonly BindableProperty StatusColorProperty = 
        BindableProperty.Create(nameof(StatusColor), typeof(Color), typeof(StatusCard), Colors.Gray);

    public string IconText
    {
        get => (string)GetValue(IconTextProperty);
        set => SetValue(IconTextProperty, value);
    }

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Description
    {
        get => (string)GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    public string Status
    {
        get => (string)GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    public Color StatusColor
    {
        get => (Color)GetValue(StatusColorProperty);
        set => SetValue(StatusColorProperty, value);
    }

    public StatusCard()
    {
        InitializeComponent();
    }
}
