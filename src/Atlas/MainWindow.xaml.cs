using Atlas.ViewModels;
using System.Windows;

namespace Atlas;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}