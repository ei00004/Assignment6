using System;
using System.Collections.Generic;
using System.Text;
using Assignment6.Data;
using Assignment6.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.DirectoryServices.ActiveDirectory;

namespace Assignment6.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly DBContext _db = new();

        public ObservableCollection<Person> People { get; set; } = new();

        public ICollectionView PeopleView { get; }

        private Person? _selectedPerson;

        public Person? SelectedPerson
        {
            get => _selectedPerson;
            set
            {
                _selectedPerson = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private string _searchText = "";

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                PeopleView.Refresh();
            }
        }

        public ICommand AddPersonCommand { get; }
        public ICommand DeletePersonCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand SortByNameCommand { get; }
        public ICommand SortByAgeCommand { get; }

        public MainViewModel()
        {
            _db.Database.EnsureCreated();

            foreach (var person in _db.People.ToList())
            {
                People.Add(person);
            }

            PeopleView = CollectionViewSource.GetDefaultView(People);

            PeopleView.Filter = FilterPeople;

            AddPersonCommand = new RelayCommand(_ => AddPerson());

            DeletePersonCommand = new RelayCommand(_ => DeletePerson(), _ => SelectedPerson != null);

            SaveCommand = new RelayCommand(_ => SaveChanges());

            SortByNameCommand = new RelayCommand(_ => SortByName());

            SortByAgeCommand = new RelayCommand(_ => SortByAge());

            SortByName();
        }

        private bool FilterPeople(object item)
        {
            if (item is not Person person)
                return false;

            if (string.IsNullOrWhiteSpace(SearchText))
                return true;

            return person.FirstName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) || person.LastName.Contains(SearchText, StringComparison.OrdinalIgnoreCase);
        }

        private void AddPerson()
        {
            Person newPerson = new Person
            {
                FirstName = "New", LastName = "Person", Age = 18
            };

            _db.People.Add(newPerson);
            People.Add(newPerson);
        }

        private void DeletePerson()
        {
            if (SelectedPerson == null)
            {
                MessageBox.Show("Select a person to delete.");
                return;
            }

            Person personToDelete = SelectedPerson;

            _db.People.Remove(personToDelete);
            People.Remove(personToDelete);

            SelectedPerson = null;
        }

        private void SaveChanges()
        {
            _db.SaveChanges();

            MessageBox.Show("Changes saved successfully!");
        }

        private void SortByName()
        {
            PeopleView.SortDescriptions.Clear();

            PeopleView.SortDescriptions.Add(new SortDescription(nameof(Person.LastName), ListSortDirection.Ascending));

            PeopleView.SortDescriptions.Add(new SortDescription(nameof(Person.FirstName), ListSortDirection.Ascending));

        }

        private void SortByAge()
        {
            PeopleView.SortDescriptions.Clear();

            PeopleView.SortDescriptions.Add(new SortDescription(nameof(Person.Age), ListSortDirection.Ascending));
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
