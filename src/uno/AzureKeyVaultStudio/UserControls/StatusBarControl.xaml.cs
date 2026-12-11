namespace AzureKeyVaultStudio.UserControls;

public sealed partial class StatusBarControl : UserControl
{

    public bool IsItemsCountVisible
    {
        get => (bool)GetValue(IsItemsCountVisibleProperty);
        set => SetValue(IsItemsCountVisibleProperty, value);
    }

    public static readonly DependencyProperty IsItemsCountVisibleProperty =
    DependencyProperty.Register(nameof(IsItemsCountVisible), typeof(bool),
        typeof(StatusBarControl), new PropertyMetadata(false));


    public StatusBarViewModel? ViewModel => DataContext as StatusBarViewModel;
    public StatusBarControl()
    {
        this.InitializeComponent();
        DataContext = new StatusBarViewModel();
    }
}
