namespace HotReloadStressTest.Controls;

public partial class ParameterizedCard : ContentView
{
    public static readonly BindableProperty TitleProperty = 
        BindableProperty.Create(nameof(Title), typeof(string), typeof(ParameterizedCard), "Card Title");
    
    public static readonly BindableProperty MessageProperty = 
        BindableProperty.Create(nameof(Message), typeof(string), typeof(ParameterizedCard), "Card message");
    
    public static readonly BindableProperty HotReloadNoteProperty = 
        BindableProperty.Create(nameof(HotReloadNote), typeof(string), typeof(ParameterizedCard), "Hot Reload note");
    
    public static readonly BindableProperty CreatedAtProperty = 
        BindableProperty.Create(nameof(CreatedAt), typeof(DateTime), typeof(ParameterizedCard), DateTime.Now);

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Message
    {
        get => (string)GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    public string HotReloadNote
    {
        get => (string)GetValue(HotReloadNoteProperty);
        set => SetValue(HotReloadNoteProperty, value);
    }

    public DateTime CreatedAt
    {
        get => (DateTime)GetValue(CreatedAtProperty);
        set => SetValue(CreatedAtProperty, value);
    }

    public ParameterizedCard()
    {
        InitializeComponent();
        CreatedAt = DateTime.Now;
    }
}
