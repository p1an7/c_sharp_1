using System;
using System.Collections.Generic;
using System.Linq;

namespace DictionaryApp.Models
{
    /// <summary>
    /// Структура, представляющая пару ключ-значение.
    /// </summary>
    public struct KeyValueItem
    {
        public string Key { get; set; }
        public string Value { get; set; }

        public KeyValueItem(string key, string value)
        {
            Key = key;
            Value = value;
        }
    }

    /// <summary>
    /// Реализация словаря с уникальными строковыми ключами.
    /// Хранение данных — в List<KeyValueItem>.
    /// </summary>
    public class CustomDictionary
    {
        // Внутреннее хранилище пар
        private readonly List<KeyValueItem> _items;

        // Конструктор: только инициализирует пустой список (без предустановленных данных)
        public CustomDictionary()
        {
            _items = new List<KeyValueItem>();
        }

        // ---- Свойства (требования задания) ----

        /// <summary>Количество элементов</summary>
        public int Count => _items.Count;

        /// <summary>Пустой ли словарь</summary>
        public bool IsEmpty => _items.Count == 0;

        /// <summary>Массив всех ключей</summary>
        public string[] Keys => _items.Select(i => i.Key).ToArray();

        /// <summary>Массив всех значений</summary>
        public string[] Values => _items.Select(i => i.Value).ToArray();

        /// <summary>Массив пар (структура KeyValueItem)</summary>
        public KeyValueItem[] Pairs => _items.ToArray();

        // ---- Индексатор (возвращает значение по ключу) ----
        public string this[string key]
        {
            get
            {
                var item = _items.FirstOrDefault(i => i.Key == key);
                if (item.Key != null)
                    return item.Value;
                throw new KeyNotFoundException($"Ключ '{key}' не найден.");
            }
        }

        // ---- Методы ----

        /// <summary>Добавить пару ключ-значение (ключ должен быть уникальным)</summary>
        public void Add(string key, string value)
        {
            if (ContainsKey(key))
                throw new InvalidOperationException($"Элемент с ключом '{key}' уже существует.");
            _items.Add(new KeyValueItem(key, value));
        }

        /// <summary>Удалить элемент по ключу. Возвращает true, если удаление выполнено.</summary>
        public bool Remove(string key)
        {
            var item = _items.FirstOrDefault(i => i.Key == key);
            if (item.Key != null)
                return _items.Remove(item);
            return false;
        }

        /// <summary>Проверить наличие ключа в словаре</summary>
        public bool ContainsKey(string key)
        {
            return _items.Any(i => i.Key == key);
        }

        /// <summary>Очистить словарь</summary>
        public void Clear()
        {
            _items.Clear();
        }
    }
}