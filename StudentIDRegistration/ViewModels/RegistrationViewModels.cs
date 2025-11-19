using Oberio.Domain.Entities;
using Oberio.Domain.Interfaces;
using Oberio.WPF.Commands;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;

namespace Oberio.WPF.ViewModels
{
    public class RegistrationViewModel : INotifyPropertyChanged
    {
        private readonly IStudentRepository _repo;

        public ObservableCollection<StudentId> Students { get; } = new();
        public StudentId Current { get; set; } = new();

        public StudentId? SelectedStudent { get; set; }

        public RelayCommand RegisterCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand ClearCommand { get; }
        public RelayCommand EditCommand { get; }

        public RegistrationViewModel(IStudentRepository repo)
        {
            _repo = repo;

            RegisterCommand = new RelayCommand(async _ => await Register());
            DeleteCommand = new RelayCommand(async _ => await Delete(), _ => SelectedStudent != null);
            ClearCommand = new RelayCommand(_ => Clear());
            EditCommand = new RelayCommand(_ => Edit(), _ => SelectedStudent != null);

            _ = Load();
        }

        private void Edit()
        {
            if (SelectedStudent == null) return;

            Current = new StudentId
            {
               FullName = SelectedStudent.FullName,
                Program = SelectedStudent.FullName,
                BirthDate = SelectedStudent.BirthDate,
                Contact = SelectedStudent.Contact
            };

            Notify(nameof(Current));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void Notify(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private async Task Load()
        {
            Students.Clear();
            foreach (var s in await _repo.GetAllAsync())
                Students.Add(s);
        }

        private async Task Register()
        {
            await _repo.AddOrUpdateAsync(Current);
            await Load();
            MessageBox.Show("Saved!");
            Clear();
        }

        private async Task Delete()
        {
            if (SelectedStudent == null) return;

            await _repo.DeleteAsync(SelectedStudent.FullName);

            await Load();
            Clear();
        }

        private void Clear()
        {
            Current = new StudentId();
            Notify(nameof(Current));
        }
    }
}
