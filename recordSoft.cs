using System.ComponentModel.Design;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Net;
using System.Text.Json;
namespace meow
{
    class program
    {
        private static void Main(string[] args)
        {

            bool programRunning = true;

            Console.WriteLine("This is start");
            while (programRunning)
            {
                
                Console.Clear();
                Profile.NewProfile();
                Console.WriteLine("If you want to exit press R");
                ConsoleKeyInfo cki = Console.ReadKey();
                ClearCurrentConsoleLine();
                if (cki.Key == ConsoleKey.R)
                {
                    break;
                }
            }

        }

       public class Profile
        {

          public static List<Profile> profileList = new List<Profile>();
            public string name { get; set; }
            public int age { get; set; }
            public  string surname { get; set; }

            public Profile(string name, string surname, int age)
            {
                this.name = name;
                this.surname = surname;
                this.age = age;
            }
         
            public static void NewProfile()
            {
                string path = "D:\\serialize here\\data.json";
                var options = new JsonSerializerOptions { WriteIndented = true };
                string jsonString = JsonSerializer.Serialize(profileList, options);
                
                int Length = 3;
                string name;
  
                string surname;
                int age;
                
                Console.WriteLine("Insert your Name");
                do {
                    name = Console.ReadLine();
                    if (name.Length < Length)
                    {
                        Console.WriteLine("Minimum 3 letters");
                    }
                   }
                while(name.Length <  Length);
                Console.WriteLine();
                Console.WriteLine("Input surname");
                do
                {
                    surname = Console.ReadLine();
                    if (surname.Length < Length)
                    {
                        Console.WriteLine("Minimum 3 letters");
                    }
                }while(surname.Length < Length);
                while (true)
                {
                    Console.WriteLine("Input your age");
                    if (int.TryParse(Console.ReadLine(), out age))
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Тварь число");
                    }
                }
                Profile profile = new Profile(name, surname, age);
                profileList.Add(profile);
                File.WriteAllText(path, profileList.ToString());

                Profile.DisplayProfile(name, surname, age);

                Console.WriteLine("If you want to see all profiles press P");
                ConsoleKeyInfo cki = Console.ReadKey();

                ClearCurrentConsoleLine();

                if (cki.Key == ConsoleKey.P)
                {
                    Profile.ShowAllProfiles();
                }

            }
            public static void DisplayProfile(string name, string surname, int age)
            {
                Console.WriteLine("If you want to see profile info press Q");

                ConsoleKeyInfo cki = Console.ReadKey();
                ClearCurrentConsoleLine();
                if (cki.Key == ConsoleKey.Q)
                {
                    Console.WriteLine();
                    Console.WriteLine($"{name} {surname}, {age}");
                }

            }
            public static void ShowAllProfiles()
            {
                int index = 1;
                Console.WriteLine("\n === All Profiles ===");
                foreach (Profile i in profileList)
                {
                    Console.WriteLine($"[{index}]{i.name} | {i.surname} | {i.age}");
                    Console.WriteLine("\n =====================");
                    index++;
                }
            }
            
        }
        public static void ClearCurrentConsoleLine()
        {
            int currentLineCursor = Console.CursorTop;
            Console.SetCursorPosition(0, Console.CursorTop);
            Console.Write(new string(' ', Console.WindowWidth));
            Console.SetCursorPosition(0, currentLineCursor);
        }
        
    }
}