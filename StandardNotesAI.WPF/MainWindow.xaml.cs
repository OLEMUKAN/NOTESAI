using StandardNotesAI.WPF.Services;
using StandardNotesAI.WPF.ViewModels;
using StandardNotesAI.WPF.Views;
using System;
using System.Windows;
using System.Windows.Interop;
using Microsoft.Extensions.DependencyInjection;

namespace StandardNotesAI.WPF;

public partial class MainWindow : Window
{
    private readonly GlobalHotkeyService _hotkeyService;
    private readonly IServiceProvider _serviceProvider;

    public MainWindow(MainViewModel viewModel, IServiceProvider serviceProvider)
    {
        InitializeComponent();
        DataContext = viewModel;
        _serviceProvider = serviceProvider;
        _hotkeyService = new GlobalHotkeyService(); // Ideally injected
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var handle = new WindowInteropHelper(this).Handle;
        _hotkeyService.Register(handle, OnHotkeyPressed);
    }

    private void OnHotkeyPressed()
    {
        // Open Quick Capture Window
        var quickCapture = _serviceProvider.GetRequiredService<QuickCaptureWindow>();
        quickCapture.Show();
        quickCapture.Activate();
    }

    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
        // Minimize to tray instead of closing
        e.Cancel = true;
        this.Hide();
    }

    protected override void OnClosed(EventArgs e)
    {
        _hotkeyService.Dispose();
        base.OnClosed(e);
    }
}