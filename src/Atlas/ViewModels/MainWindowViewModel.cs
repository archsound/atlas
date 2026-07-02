using Atlas.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows.Input;
using Microsoft.Win32;

namespace Atlas.ViewModels;

public class MainWindowViewModel : INotifyPropertyChanged
{
    private string _searchText = string.Empty;
    private string _currentFolder = string.Empty;
    private readonly ObservableCollection<ImageReference> _images = new();

    public MainWindowViewModel()
    {
        OpenFolderCommand = new RelayCommand(_ => OpenFolder());
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (_searchText != value)
            {
                _searchText = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FilteredImages));
                OnPropertyChanged(nameof(ShowEmptyState));
            }
        }
    }

    public string CurrentFolder
    {
        get => _currentFolder;
        set
        {
            if (_currentFolder != value)
            {
                _currentFolder = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(EmptyStateMessage));
                OnPropertyChanged(nameof(EmptyStateDetail));
                OnPropertyChanged(nameof(ShowEmptyState));
            }
        }
    }

    public ObservableCollection<ImageReference> Images => _images;

    public IReadOnlyList<ImageReference> FilteredImages =>
        _images.Where(image => string.IsNullOrWhiteSpace(SearchText) ||
            image.DisplayName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
            image.RelativePath.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
            image.FolderName.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
        .ToList();

    public bool HasImages => _images.Count > 0;

    public bool ShowEmptyState => !HasImages || FilteredImages.Count == 0;

    public string EmptyStateMessage => string.IsNullOrWhiteSpace(CurrentFolder)
        ? "Open a folder to begin"
        : FilteredImages.Count == 0 && !string.IsNullOrWhiteSpace(SearchText)
            ? "No matches yet"
            : "No images found";

    public string EmptyStateDetail => string.IsNullOrWhiteSpace(CurrentFolder)
        ? "Atlas will show images from this folder and its subfolders."
        : FilteredImages.Count == 0 && !string.IsNullOrWhiteSpace(SearchText)
            ? "Try a different search or open another folder."
            : "This folder does not contain any image files yet.";

    public ICommand OpenFolderCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OpenFolder()
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Choose a folder to browse",
            Multiselect = false
        };

        if (dialog.ShowDialog() == true)
        {
            CurrentFolder = dialog.FolderName;
            SearchText = string.Empty;
            LoadImages(dialog.FolderName);
        }
    }

    private void LoadImages(string rootFolder)
    {
        _images.Clear();

        if (!Directory.Exists(rootFolder))
        {
            return;
        }

        var supportedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tif", ".tiff", ".webp" };
        var files = Directory.EnumerateFiles(rootFolder, "*.*", SearchOption.AllDirectories)
            .Where(file => supportedExtensions.Contains(Path.GetExtension(file).ToLowerInvariant()))
            .OrderBy(file => file, StringComparer.OrdinalIgnoreCase);

        foreach (var file in files)
        {
            _images.Add(new ImageReference(file, rootFolder));
        }

        OnPropertyChanged(nameof(HasImages));
        OnPropertyChanged(nameof(FilteredImages));
        OnPropertyChanged(nameof(ShowEmptyState));
        OnPropertyChanged(nameof(EmptyStateMessage));
        OnPropertyChanged(nameof(EmptyStateDetail));
    }

    private void OnPropertyChanged(string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

public sealed class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;
    private readonly Predicate<object?>? _canExecute;

    public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;

    public void Execute(object? parameter) => _execute(parameter);

    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
