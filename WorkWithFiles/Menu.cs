using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkWithFiles
{
    using System;

    class Menu
    {
        private NoteManager noteManager;

        public Menu(NoteManager manager)
        {
            noteManager = manager;
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== MENU ===");
                Console.WriteLine("1. Create new note");
                Console.WriteLine("2. View all notes");
                Console.WriteLine("3. Open note");
                Console.WriteLine("4. Edit note");
                Console.WriteLine("5. Delete note");
                Console.WriteLine("6. File information");
                Console.WriteLine("7. Exit");

                Console.Write("Select option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        noteManager.CreateNote();
                        break;
                    case "2":
                        noteManager.ViewAllNotes();
                        break;
                    case "3":
                        Console.Write("Enter note name: ");
                        noteManager.ViewNote(Console.ReadLine());
                        break;
                    case "4":
                        Console.Write("Enter note name: ");
                        noteManager.EditNote(Console.ReadLine());
                        break;
                    case "5":
                        Console.Write("Enter note name: ");
                        noteManager.DeleteNote(Console.ReadLine());
                        break;
                    case "6":
                        Console.Write("Enter note name: ");
                        noteManager.ShowFileInfo(Console.ReadLine());
                        break;
                    case "7":
                        return;
                    default:
                        Console.WriteLine("Invalid option. Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}
