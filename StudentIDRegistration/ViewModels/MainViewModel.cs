using Register;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace SchoolIDRegistrationApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public SchoolIDRegistration SchoolIDRegistration { get; set; }
        public ObservableCollection<SchoolIDRegistration> RegisteredStudents { get; set; }

        private SchoolIDRegistration _editingStudent = null;

        public ICommand RegisterCommand { get; set; }
        public ICommand EditStudentCommand { get; set; }
        public ICommand DeleteStudentCommand { get; set; }

        public MainViewModel()
        {
            SchoolIDRegistration = new SchoolIDRegistration();
            RegisteredStudents = new ObservableCollection<SchoolIDRegistration>();

            RegisterCommand = new RelayCommand(AddOrUpdateStudent);
            EditStudentCommand = new RelayCommand(EditStudent);
            DeleteStudentCommand = new RelayCommand(DeleteStudent);
        }

        private void AddOrUpdateStudent(object obj)
        {
            if (_editingStudent == null)
            {
                var student = new SchoolIDRegistration
                {
                    FullName = SchoolIDRegistration.FullName,
                    Program = SchoolIDRegistration.Program,
                    BirthDate = SchoolIDRegistration.BirthDate,
                    Contact = SchoolIDRegistration.Contact
                };

                RegisteredStudents.Add(student);

               
               
            }
            else
            {
                _editingStudent.FullName = SchoolIDRegistration.FullName;
                _editingStudent.Program = SchoolIDRegistration.Program;
                _editingStudent.BirthDate = SchoolIDRegistration.BirthDate;
                _editingStudent.Contact = SchoolIDRegistration.Contact;

                // Save changes

                _editingStudent = null;
            }

            // Clear form
            SchoolIDRegistration.FullName = "";
            SchoolIDRegistration.Program = "";
            SchoolIDRegistration.BirthDate = "";
            SchoolIDRegistration.Contact = "";
            OnPropertyChanged(nameof(SchoolIDRegistration));
        }


        private void EditStudent(object obj)
        {
            if (obj is SchoolIDRegistration student)
            {
                SchoolIDRegistration.FullName = student.FullName;
                SchoolIDRegistration.Program = student. Program;
                SchoolIDRegistration.BirthDate = student.BirthDate;
                SchoolIDRegistration.Contact = student.Contact;

                _editingStudent = student;
                OnPropertyChanged(nameof(SchoolIDRegistration));
            }
        }

        private void DeleteStudent(object obj)
        {
            if (obj is SchoolIDRegistration student)
            {
                RegisteredStudents.Remove(student);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
