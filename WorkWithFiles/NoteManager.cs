using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkWithFiles
{
    using System;
    using System.IO;
    using System.Text;

    class NoteManager
    {
        private string folderPath;

        public NoteManager(string folderName)
        {
            folderPath = Path.Combine(Directory.GetCurrentDirectory(), folderName);
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
        }

        public void CreateNote()
        {
            Console.Write("Enter note name (without extension): ");
            string name = Console.ReadLine();
            string filePath = Path.Combine(folderPath, name + ".txt");

            if (File.Exists(filePath))
            {
                Console.WriteLine("Note already exists!");
                WaitForUser();
                return;
            }

            Console.WriteLine("Enter note content (press Ctrl+Z and Enter to finish):");
            StringBuilder content = new StringBuilder();
            string line;
            while ((line = Console.ReadLine()) != null)
            {
                content.AppendLine(line);
            }

            File.WriteAllText(filePath, content.ToString());
            Console.WriteLine("Note created successfully!");
            WaitForUser();
        }

        public void ViewAllNotes()
        {
            var files = Directory.GetFiles(folderPath, "*.txt");
            if (files.Length == 0)
            {
                Console.WriteLine("No notes found.");
            }
            else
            {
                Console.WriteLine("Available notes:");
                foreach (var file in files)
                {
                    Console.WriteLine($"- {Path.GetFileName(file)}");
                }
            }
            WaitForUser();
        }

        public void ViewNote(string name)
        {
            string filePath = GetFilePath(name);
            if (!File.Exists(filePath))
            {
                Console.WriteLine("Note not found!");
                WaitForUser();
                return;
            }

            Console.WriteLine($"=== {Path.GetFileName(filePath)} ===");
            string content = File.ReadAllText(filePath);
            Console.WriteLine(content);
            WaitForUser();
        }

        public void DeleteNote(string name)
        {
            string filePath = GetFilePath(name);
            if (!File.Exists(filePath))
            {
                Console.WriteLine("Note not found!");
                WaitForUser();
                return;
            }

            Console.Write($"Are you sure you want to delete '{name}'? (y/n): ");
            if (Console.ReadLine().ToLower() == "y")
            {
                File.Delete(filePath);
                Console.WriteLine("Note deleted!");
            }
            WaitForUser();
        }

        public void EditNote(string name)
        {
            string filePath = GetFilePath(name);
            if (!File.Exists(filePath))
            {
                Console.WriteLine("Note not found!");
                WaitForUser();
                return;
            }

            Console.WriteLine("Current content:");
            Console.WriteLine("---");
            string currentContent = File.ReadAllText(filePath);
            Console.WriteLine(currentContent);
            Console.WriteLine("---");

            Console.WriteLine("Enter new content (press Ctrl+Z and Enter to finish):");
            StringBuilder newContent = new StringBuilder();
            string line;
            while ((line = Console.ReadLine()) != null)
            {
                newContent.AppendLine(line);
            }

            File.WriteAllText(filePath, newContent.ToString());
            Console.WriteLine("Note updated!");
            WaitForUser();
        }

        public void ShowFileInfo(string name)
        {
            string filePath = GetFilePath(name);
            if (!File.Exists(filePath))
            {
                Console.WriteLine("Note not found!");
                WaitForUser();
                return;
            }

            FileInfo fileInfo = new FileInfo(filePath);
            Console.WriteLine($"File: {fileInfo.Name}");
            Console.WriteLine($"Size: {fileInfo.Length} bytes");
            Console.WriteLine($"Created: {fileInfo.CreationTime}");
            Console.WriteLine($"Last modified: {fileInfo.LastWriteTime}");
            Console.WriteLine($"Last accessed: {fileInfo.LastAccessTime}");
            WaitForUser();
        }

        private string GetFilePath(string name)
        {
            if (!name.EndsWith(".txt"))
                name += ".txt";
            return Path.Combine(folderPath, name);
        }

        private void WaitForUser()
        {
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}
