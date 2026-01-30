using StandardNotesAI.WPF.ViewModels;
using System.ComponentModel;
using System.Windows;

namespace StandardNotesAI.WPF.Views;

public partial class QuickCaptureWindow : Window
{
    public QuickCaptureWindow(QuickCaptureViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        
        // Focus text box on show
        this.IsVisibleChanged += (s, e) =>
        {
            if (this.IsVisible)
            {
                NoteBox.Focus();
            }
        };
       
        // Close action
        viewModel.OnRequestClose += () => this.Hide();
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        e.Cancel = true;
        this.Hide();
    }
}
