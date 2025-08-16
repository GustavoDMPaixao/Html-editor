using System;

namespace HtmlEditor
{
    public static class Menu
    {
        public static void Show()
        {
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.Cyan;
            Console.ForegroundColor = ConsoleColor.Black;
            
            DrawScreen();
        }

        public static void HorizontalLines()
        {
            Console.Write("+");
            for (int i = 0; i <= 30; i++)
            {
                Console.Write("-");
            }
            Console.Write("+");
            Console.Write("\n");
        }
        public static void DrawScreen()
        {
          
                HorizontalLines();

                for (int line = 0; line <= 10; line++)
                {
                    Console.Write("|");
                    for (int i = 0; i <= 30; i++)
                    {
                        Console.Write(" ");
                    }

                    Console.Write("|");
                    Console.Write("\n");
                }
                
               HorizontalLines();
        }

        public static void WriteOptions()
        {
            
        }
    }
}

