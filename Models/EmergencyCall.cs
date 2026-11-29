using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace lab14.Models;

public class EmergencyCall : INotifyPropertyChanged
{
    private int _id;
    private string _callerName = string.Empty;
    private string _location = string.Empty;
    private string _description = string.Empty;
    private string _status = string.Empty;
    private DateTime _callTime;

    public int Id { get => _id; set { _id = value; OnPropertyChanged(); } }
    public string CallerName { get => _callerName; set { _callerName = value; OnPropertyChanged(); } }
    public string Location { get => _location; set { _location = value; OnPropertyChanged(); } }
    public string Description { get => _description; set { _description = value; OnPropertyChanged(); } }
    public string Status { get => _status; set { _status = value; OnPropertyChanged(); } }
    public DateTime CallTime { get => _callTime; set { _callTime = value; OnPropertyChanged(); } }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}