using StandardNotesAI.WPF.ViewModels;
using System.Windows;

namespace StandardNotesAI.WPF.Views;

public partial class QuickCaptureWindow : Window
{
    public QuickCaptureWindow(QuickCaptureViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        
        // Focus text box on show
        this.Loaded += (s, e) => 
        {
            var textBox = this.FindName("NoteBox") as System.Windows.Controls.TextBox; // Need to name it in XAML if checking manual focus, but autofocus via logic is better.
            // Using logic in ViewModel or attached behavior is better, but this is MVP.
        };
       
        // Close action
        viewModel.OnRequestClose += () => this.Hide();
    }
}
