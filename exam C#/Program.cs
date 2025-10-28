using System.Text.Json;

namespace exam_C_
{
    public class DictionaryEntry
    {
        public string Word { get; set; }
        public List<string> Translations { get; set; }

        public DictionaryEntry(string word)
        {
            Word = word;
            Translations = new List<string>();
        }

        public void AddTranslation(string translation)
        {
            if (!Translations.Contains(translation, StringComparer.OrdinalIgnoreCase))
                Translations.Add(translation);
        }

        public void RemoveTranslation()
        {
            if (Translations.Count == 0)
            {
                Console.WriteLine("У цього слова немає перекладів.");
                return;
            }

            Console.WriteLine($"\nПереклади слова \"{Word}\":");
            for (int i = 0; i < Translations.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Translations[i]}");
            }

            Console.Write("\nВведіть номер перекладу, який потрібно видалити: ");
            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                if (choice < 1 || choice > Translations.Count)
                {
                    Console.WriteLine("Некоректний номер перекладу.");
                    return;
                }

                if (Translations.Count == 1)
                {
                    Console.WriteLine("Неможливо видалити останній переклад слова!");
                    return;
                }

                string removed = Translations[choice - 1];
                Translations.RemoveAt(choice - 1);
                Console.WriteLine($"Переклад \"{removed}\" успішно видалено.");
            }
            else
            {
                Console.WriteLine("Введено некоректне значення.");
            }
        }

        public override string ToString()
        {
            return $"{Word} — {string.Join(", ", Translations)}";
        }
    }

    public class LanguageDictionary
    {
        public string Type { get; set; }
        public List<DictionaryEntry> Entries { get; set; }
        public string FilePath { get; set; }

        public LanguageDictionary(string type, string filePath)
        {
            Type = type;
            FilePath = filePath;
            Entries = new List<DictionaryEntry>();
        }

        //Додавати слово і його переклад до вже існуючого словника
        public void AddWord(string word, string translation)
        {
            var entry = Entries.FirstOrDefault(e => e.Word.Equals(word, StringComparison.OrdinalIgnoreCase));
            if (entry == null)
            {
                entry = new DictionaryEntry(word);
                entry.AddTranslation(translation);
                Entries.Add(entry);
            }
            else
            {
                entry.AddTranslation(translation);
            }

            Console.WriteLine("Слово успішно додано або оновлено!");
        }

        //Шукати переклад слова.
        public void FindTranslations(string word)
        {
            var entry = Entries.FirstOrDefault(e => e.Word.Equals(word, StringComparison.OrdinalIgnoreCase));
            if (entry != null)
            {
                Console.WriteLine($"Переклади слова '{word}': {string.Join(", ", entry.Translations)}");
            }
            else
            {
                Console.WriteLine("Такого слова немає у словнику.");
            }
        }

        //Замінювати слово
        public void ReplaceWord(string oldWord, string newWord)
        {
            var entry = Entries.FirstOrDefault(e => e.Word.Equals(oldWord, StringComparison.OrdinalIgnoreCase));
            if (entry != null)
            {
                entry.Word = newWord;
                Console.WriteLine("Слово успішно замінено!");
            }
            else
            {
                Console.WriteLine("Слово для заміни не знайдено.");
            }
        }

        //Видаляти слово
        public void RemoveWord(string word)
        {
            var entry = Entries.FirstOrDefault(e => e.Word.Equals(word, StringComparison.OrdinalIgnoreCase));
            if (entry != null)
            {
                Entries.Remove(entry);
                Console.WriteLine("Слово видалено разом з перекладами.");
            }
            else
            {
                Console.WriteLine("Такого слова не знайдено.");
            }
        }

        //Збереження у файл
        public void SaveToFile()
        {
            try
            {
                string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(FilePath, json);
                Console.WriteLine("Словник збережено у файл.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка під час збереження: {ex.Message}");
            }
        }

        // Завантаження з файлу
        public static LanguageDictionary LoadFromFile(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    Console.WriteLine("Файл словника не знайдено.");
                    return null;
                }

                string json = File.ReadAllText(filePath);
                var dict = JsonSerializer.Deserialize<LanguageDictionary>(json);
                dict.FilePath = filePath;
                Console.WriteLine("Словник успішно завантажено.");
                return dict;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка під час завантаження: {ex.Message}");
                return null;
            }
        }

        public void ShowAll()
        {
            if (Entries.Count == 0)
            {
                Console.WriteLine("Словник порожній.");
                return;
            }

            Console.WriteLine($"\n{Type} словник:");
            foreach (var entry in Entries)
            {
                Console.WriteLine(entry);
            }
        }
    }

    public class DictionaryManager
    {
        public string FolderPath { get; private set; }
        public List<LanguageDictionary> Dictionaries { get; private set; }

        public DictionaryManager(string folderPath)
        {
            FolderPath = folderPath;
            Dictionaries = new List<LanguageDictionary>();

            if (!Directory.Exists(FolderPath))
                Directory.CreateDirectory(FolderPath);
        }

        //Створити новий словник
        public LanguageDictionary CreateDictionary()
        {
            Console.Write("Введіть тип словника (наприклад: Англо-український): ");
            string type = Console.ReadLine();

            string fileName = $"{type.Replace(' ', '_')}.json";
            string filePath = Path.Combine(FolderPath, fileName);

            if (File.Exists(filePath))
            {
                Console.WriteLine("Словник з таким типом вже існує.");
                return null;
            }

            var dict = new LanguageDictionary(type, filePath);
            Dictionaries.Add(dict);
            dict.SaveToFile();
            Console.WriteLine("Новий словник створено.");
            return dict;
        }

        //Завантажити словник
        public LanguageDictionary LoadDictionary()
        {
            Console.WriteLine("\nНаявні словники:");
            var files = Directory.GetFiles(FolderPath, "*.json");

            if (files.Length == 0)
            {
                Console.WriteLine("Немає жодного словника.");
                return null;
            }

            for (int i = 0; i < files.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {Path.GetFileNameWithoutExtension(files[i])}");
            }

            Console.Write("Виберіть номер словника для відкриття: ");
            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                if (choice < 1 || choice > files.Length)
                {
                    Console.WriteLine("Некоректний номер.");
                    return null;
                }

                string selectedFile = files[choice - 1];
                var dict = LanguageDictionary.LoadFromFile(selectedFile);
                if (dict != null)
                    Dictionaries.Add(dict);
                return dict;
            }
            else
            {
                Console.WriteLine("Некоректне значення.");
                return null;
            }
        }

        // Видалити словник
        public void DeleteDictionary()
        {
            Console.WriteLine("\nНаявні словники:");
            var files = Directory.GetFiles(FolderPath, "*.json");

            if (files.Length == 0)
            {
                Console.WriteLine("Немає жодного словника.");
                return;
            }

            for (int i = 0; i < files.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {Path.GetFileNameWithoutExtension(files[i])}");
            }

            Console.Write("Виберіть номер словника для видалення: ");
            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                if (choice < 1 || choice > files.Length)
                {
                    Console.WriteLine("Некоректний номер.");
                    return;
                }

                string selectedFile = files[choice - 1];
                File.Delete(selectedFile);
                Console.WriteLine("Словник видалено.");
            }
            else
            {
                Console.WriteLine("Введено некоректне значення.");
            }
        }
    }
    public class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var manager = new DictionaryManager("Dictionaries");

            while (true)
            {
                Console.WriteLine("\n=== ГОЛОВНЕ МЕНЮ ===");
                Console.WriteLine("1. Створити словник");
                Console.WriteLine("2. Відкрити словник");
                Console.WriteLine("3. Видалити словник");
                Console.WriteLine("4. Вихід");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        manager.CreateDictionary();
                        break;
                    case "2":
                        var dict = manager.LoadDictionary();
                        if (dict != null)
                            OpenDictionaryMenu(dict);
                        break;
                    case "3":
                        manager.DeleteDictionary();
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Невідомий вибір.");
                        break;
                }
            }
        }

        static void OpenDictionaryMenu(LanguageDictionary dict)
        {
            while (true)
            {
                Console.WriteLine($"\n=== СЛОВНИК: {dict.Type} ===");
                Console.WriteLine("1. Додати слово або оновити");
                Console.WriteLine("2. Замінити слово");
                Console.WriteLine("3. Видалити слово");
                Console.WriteLine("4. Пошук перекладу");
                Console.WriteLine("5. Показати всі слова");
                Console.WriteLine("6. Зберегти словник");
                Console.WriteLine("7. Назад");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Введіть слово: ");
                        string word = Console.ReadLine();
                        Console.Write("Введіть переклад: ");
                        string translation = Console.ReadLine();
                        dict.AddWord(word, translation);
                        break;

                    case "2":
                        Console.Write("Яке слово замінити: ");
                        string oldWord = Console.ReadLine();
                        Console.Write("Введіть нове слово: ");
                        string newWord = Console.ReadLine();
                        dict.ReplaceWord(oldWord, newWord);
                        break;

                    case "3":
                        Console.Write("Введіть слово для видалення: ");
                        string delWord = Console.ReadLine();
                        dict.RemoveWord(delWord);
                        break;

                    case "4":
                        Console.Write("Введіть слово для пошуку: ");
                        string findWord = Console.ReadLine();
                        dict.FindTranslations(findWord);
                        break;

                    case "5":
                        dict.ShowAll();
                        break;

                    case "6":
                        dict.SaveToFile();
                        break;

                    case "7":
                        return;

                    default:
                        Console.WriteLine("Невідомий вибір.");
                        break;
                }
            }
        }
    }
}
