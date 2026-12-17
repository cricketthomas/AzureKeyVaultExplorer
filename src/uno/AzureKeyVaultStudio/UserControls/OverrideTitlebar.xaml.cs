using AzureKeyVaultStudio.Messages;
using System.Diagnostics;
using CommunityToolkit.Mvvm.Messaging;

namespace AzureKeyVaultStudio.UserControls;

public sealed partial class OverrideTitlebar : UserControl
{
    public bool IsBackButtonVisible
    {
        get => (bool)GetValue(IsBackButtonVisibleProperty);
        set => SetValue(IsBackButtonVisibleProperty, value);
    }

    public string SecondaryTitle
    {
        get => (string)GetValue(SecondaryTitleProperty);
        set => SetValue(SecondaryTitleProperty, value);
    }

    public static readonly DependencyProperty IsBackButtonVisibleProperty =
    DependencyProperty.Register(nameof(IsBackButtonVisible), typeof(bool),
        typeof(OverrideTitlebar), new PropertyMetadata(false));

    public static readonly DependencyProperty SecondaryTitleProperty =
        DependencyProperty.Register(nameof(SecondaryTitle), typeof(string),
            typeof(OverrideTitlebar), new PropertyMetadata(string.Empty));

    public OverrideTitlebar()
    {
        this.InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
        SizeChanged += (_, e) =>
        {
#if WINDOWS && !__DESKTOP__
            if (IsLoaded)
            {
                WeakReferenceMessenger.Default.Send(message: new TitleBarChangedMessage(BackButton, DefaultTitleBar));
                Debug.WriteLine("Loaded titlebar size changed");
            }
#endif
        };
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        var window = (Application.Current as App)?.MainWindow;
        if (window is null) return;

        if (!string.IsNullOrWhiteSpace(SecondaryTitle))
            window.Title = SecondaryTitle;

#if WINDOWS
        WeakReferenceMessenger.Default.Send(message: new TitleBarChangedMessage(BackButton, DefaultTitleBar));
        Debug.WriteLine("Loaded titlebar changed");
        //if (!IsLoaded) return;
        //window.SetTitleBar(DefaultTitleBar);
        //TitleBar.SetIsDragRegion(BackButton, false);
#endif
#if DESKTOP
   if (OperatingSystem.IsMacOS()){
        Debug.WriteLine("Loaded titlebar changed");
        if (!IsLoaded) return;
        DefaultTitleBar.Margin = new Thickness(-70,0,0,0);
        window.SetTitleBar(DefaultTitleBar);
        window.ExtendsContentIntoTitleBar = true;
        window.AppWindow.TitleBar.ExtendsContentIntoTitleBar = true;
        }
#endif
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        WeakReferenceMessenger.Default.Unregister<NavigationBackRequestedMessage>(this);
#if DESKTOP
        // if (OperatingSystem.IsMacOS()){
        // var window = (Application.Current as App)?.MainWindow;
        // if (window is null) return;
        // Debug.WriteLine("Loaded titlebar changed");
        // window.ExtendsContentIntoTitleBar = false;
        // window.AppWindow.TitleBar.ExtendsContentIntoTitleBar = false;
        // }
#endif
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        WeakReferenceMessenger.Default.Send(message: new NavigationBackRequestedMessage());
    }

    private void DefaultTitleBar_BackRequested(TitleBar sender, object args)
    {
        WeakReferenceMessenger.Default.Send(new NavigationBackRequestedMessage());
    }
}
