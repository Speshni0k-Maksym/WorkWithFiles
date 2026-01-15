namespace WorkWithFiles
{
    using System;

    class Program
    {
        static void Main()
        {
            NoteManager noteManager = new NoteManager("Notes");
            Menu menu = new Menu(noteManager);
            menu.Run();
        }
    }
}
