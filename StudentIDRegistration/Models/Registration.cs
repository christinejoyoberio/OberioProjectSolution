using System.ComponentModel;
using System.ComponentModel.DataAnnotations;



public class SchoolIDRegistration : INotifyPropertyChanged
{
    [Key]
    public int Id { get; set; }
    
    private string _FullName;
    private string _Program;
    private string _BirthDate;
    private string _Contact;

    public string FullName
    {
        get => _FullName;
        set { _FullName = value; OnPropertyChanged(); }
    }

    public string Program
    {
        get => _Program;
        set { _Program = value; OnPropertyChanged(); }
    }

    public string BirthDate
    {
        get => _BirthDate;
        set { _BirthDate = value; OnPropertyChanged(); }
    }

    public string Contact
    {
        get => _Contact;
        set { _Contact = value; OnPropertyChanged(); }
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
