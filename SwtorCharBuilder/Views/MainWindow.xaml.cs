using System.Windows;
using SwtorCharBuilder.Services;
using SwtorCharBuilder.ViewModels;

namespace SwtorCharBuilder.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel(new DataService());
    }
}
