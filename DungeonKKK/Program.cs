using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;

namespace DungeonKKK
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int sceneIndex = 0;
            bool redraw = false;
            int _player_pos_x = 5;
            int _player_pos_y = 5;
            int FPS = 200;
            Awake(); // запускает отрисовку кадров и обработку клавиш

            void Awake()
            {
                while (true)
                {
                    Inputs();

                    if (redraw) // Все что двигается по клавишам. Эти кадры стираются и рисуются заноао
                    {
                        Console.Clear();
                        InputUpdate();
                        redraw = false;
                    }

                    Thread.Sleep(FPS);
                    Update(); // эти кадры обновляются по FPS 
                    
                }
            }

            //*****************************************************************************************************************
            void InputUpdate() // вызвается тролько когда нажаимаем клавиши
            {
                switch (sceneIndex)
                {
                    case 0:  // обработка нажатий в меню - сцена 0 

                        break;
                    case 1: // обработка нажатий в игре сцена 1
                        Player(_player_pos_x, _player_pos_y);
                        break;
                }
                
            }
            void Update()
            {
                switch (sceneIndex)
                {
                    case 0:  // обработка нажатий в меню - сцена 0 
                        sceneMenu();
                        break;
                    case 1: // обработка нажатий в игре сцена 1
                        SceneGame(); 
                        break;
                }
            }
            //*********************************************************************************************************************

           

            void Player(int posX,int posY)
            {
                string sprite = "(>'-')>";
                Console.SetCursorPosition(posX, posY);
                Console.WriteLine(sprite);
                Weapon_Sword(posX+ sprite.Length-1, posY);
                Weapon_Sword(posX+ sprite.Length-1, posY-1);
            }
            void Weapon_Sword(int posX, int posY)
            {
                string sprite = " /";
                Console.SetCursorPosition(posX, posY);
                Console.WriteLine(sprite);
            }

            // SCENES MANAGER на сценах мы создаем объекты
            void SceneGame() 
            {
                Console.SetCursorPosition(Console.BufferWidth / 2, Console.BufferHeight / 2);
                Console.WriteLine("0000000");
                Console.SetCursorPosition(Console.BufferWidth / 2, (Console.BufferHeight / 2)+1);
                Console.WriteLine("0000000");
                Console.SetCursorPosition(Console.BufferWidth / 2, (Console.BufferHeight / 2)+2);
                Console.WriteLine("0000000");
            }
            void sceneMenu()
            {
                string word = "нажми - Enter, чтобы начать";
                printWords(word, 50);
            }

            void Loading()
            {
                Console.Clear();
                string word = "Загрузка............";
                printWords(word, 50);
                Console.SetCursorPosition(0,10);
                Console.WriteLine("Enter - продолжить");
                sceneIndex = 1;
            }
           
            //*********************************************************************************************************************
            void Inputs()
            {
                if (Console.KeyAvailable)
                {
                    
                    switch (sceneIndex )
                    {
                        case 0: // нажатия в меню
                            InputsMenu();
                            break;
                        case 1: // нажатия в игре
                            InputsGame();
                            break;
                    }
                    

                    redraw = true;
                }
            }
            void InputsMenu()
            {
                ConsoleKey key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.E:
                        break;
                    case ConsoleKey.Enter:
                        Loading();
                        break;
                }
            } 
            void InputsGame()
            {
                ConsoleKey key = Console.ReadKey(true).Key;
                switch (key)
                {

                    case ConsoleKey.W:
                        _player_pos_y -= 2;
                        break;
                    case ConsoleKey.UpArrow:

                        break;
                    case ConsoleKey.S:
                        _player_pos_y += 2;

                        break;
                    case ConsoleKey.DownArrow:
                        break;
                    case ConsoleKey.A:
                        _player_pos_x -= 7;
                        break;
                    case ConsoleKey.LeftArrow:
                        break;
                    case ConsoleKey.D:
                        _player_pos_x += 7;
                        break;
                    case ConsoleKey.RightArrow:
                        break;


                }
            }

            void printWords(string word, int time)
            {

                char[] bukvi = new char[word.Length];

                for (int i = 0; i < word.Length; i++)
                {
                    bukvi[i] = word[i];
                }
                Console.SetCursorPosition(Console.WindowWidth / 2, Console.WindowHeight / 2);
                foreach (char c in bukvi)
                {
                    Thread.Sleep(time);
                    Console.Write(c);
                }

            }

           

           

        }

    }
}
