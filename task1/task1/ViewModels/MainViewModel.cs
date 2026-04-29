using DictionaryApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;

namespace DictionaryApp.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly CustomDictionary _dictionary;

        // Коллекция для отображения пар в UI
        private ObservableCollection<KeyValueItem> _items;
        public ObservableCollection<KeyValueItem> Items
        {
            get => _items;
            set { _items = value; OnPropertyChanged(); }
        }

        // Свойства для привязки к полям ввода
        private string _keyInput;
        public string KeyInput
        {
            get => _keyInput;
            set { _keyInput = value; OnPropertyChanged(); }
        }

        private string _valueInput;
        public string ValueInput
        {
            get => _valueInput;
            set { _valueInput = value; OnPropertyChanged(); }
        }

        private string _statusMessage;
        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        // Свойства для отображения количества и пустоты
        public int Count => _dictionary.Count;
        public bool IsEmpty => _dictionary.IsEmpty;

        // Команды
        public RelayCommand AddCommand { get; }
        public RelayCommand RemoveCommand { get; }
        public RelayCommand ClearCommand { get; }
        public RelayCommand ContainsKeyCommand { get; }
        public RelayCommand GetValueByIndexerCommand { get; }

        public MainViewModel()
        {
            _dictionary = new CustomDictionary();
            RefreshItems();          // начальное отображение (пусто)
            UpdateStatus("Словарь создан. Добавьте пары.");

            AddCommand = new RelayCommand(_ => AddItem(), _ => !string.IsNullOrWhiteSpace(KeyInput) && !string.IsNullOrWhiteSpace(ValueInput));
            RemoveCommand = new RelayCommand(_ => RemoveItem(), _ => !string.IsNullOrWhiteSpace(KeyInput));
            ClearCommand = new RelayCommand(_ => ClearDictionary());
            ContainsKeyCommand = new RelayCommand(_ => CheckContainsKey(), _ => !string.IsNullOrWhiteSpace(KeyInput));
            GetValueByIndexerCommand = new RelayCommand(_ => GetValueByIndexer(), _ => !string.IsNullOrWhiteSpace(KeyInput));
        }

        private void RefreshItems()
        {
            Items = new ObservableCollection<KeyValueItem>(_dictionary.Pairs);
            OnPropertyChanged(nameof(Count));
            OnPropertyChanged(nameof(IsEmpty));
        }

        private void UpdateStatus(string message, bool isError = false)
        {
            StatusMessage = message;
            if (isError)
                MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void AddItem()
        {
            try
            {
                _dictionary.Add(KeyInput.Trim(), ValueInput.Trim());
                RefreshItems();
                UpdateStatus($"Пара \"{KeyInput}\" : \"{ValueInput}\" добавлена.");
                KeyInput = ValueInput = string.Empty; // очистить поля
            }
            catch (Exception ex)
            {
                UpdateStatus(ex.Message, true);
            }
        }

        private void RemoveItem()
        {
            var key = KeyInput.Trim();
            if (_dictionary.Remove(key))
            {
                RefreshItems();
                UpdateStatus($"Элемент с ключом '{key}' удалён.");
                KeyInput = string.Empty;
            }
            else
            {
                UpdateStatus($"Ключ '{key}' не найден.", true);
            }
        }

        private void ClearDictionary()
        {
            _dictionary.Clear();
            RefreshItems();
            UpdateStatus("Словарь полностью очищен.");
        }

        private void CheckContainsKey()
        {
            var key = KeyInput.Trim();
            bool exists = _dictionary.ContainsKey(key);
            UpdateStatus(exists ? $"Ключ '{key}' присутствует в словаре." : $"Ключ '{key}' не найден.");
        }

        private void GetValueByIndexer()
        {
            var key = KeyInput.Trim();
            try
            {
                string value = _dictionary[key];
                UpdateStatus($"Значение по ключу '{key}': {value}");
            }
            catch (KeyNotFoundException ex)
            {
                UpdateStatus(ex.Message, true);
            }
        }
    }
}