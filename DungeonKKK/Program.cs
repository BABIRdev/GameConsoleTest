using System;
using System.Security.Policy;
using System.Threading;
//V 0.0.2
namespace DungeonKKK
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // player
            //Transform
            int _player_pos_x = 5;
            int _player_pos_y = 5;
            //int _player_scale_x = 7;
            //int _player_scale_y = 1;
            //
            int _box_pos_y = 10;
            int _box_pos_x = 10;
            //int _box_box_otstup = 3;

            
            // системные переменные    ---------------------------------------
            // !!!не удалять!!!
            bool redraw = false;
            int sceneIndex = 0;
            int FPS = 200;

            // Начальные настройки   ***************************************************************************************
            // !не трогать!

            Awake(); // запускает отрисовку кадров и обработку клавиш

            void Awake()
            {
                while (true)
                {
                    Inputs();

                    if (redraw) // Все что двигается по клавишам. Эти кадры стираются и рисуются заноао
                    {
                        //Dynamic Clear
                        ClearDynamicObject( GetPlayerSprite(), _player_pos_x, _player_pos_y);
                        InputUpdate();
                        redraw = false;

                    }

                    Thread.Sleep(FPS);
                    Update(); // эти кадры обновляются по FPS 
                    
                }
            } // *переделать способ отрисовки. ввести динамичные и статичные объекты

            //Renders ***************************************************************************

            void InputUpdate() 
            {
                switch (sceneIndex)
                {
                    case 0:  // обработка нажатий в меню - сцена 0 

                        break;
                    case 1: // обработка нажатий в игре сцена 1
                        Player(_player_pos_x, _player_pos_y);
                        break;
                }

            }// вызвается тролько когда нажаимаем клавиши  в Awake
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
            } // вызывается каждый FPS в Awake
            // SCENES MANAGER   -----------------------------------------------
            // Наши сцены, на которых мы создаем объекты
            void SceneGame()
            {
                Console.SetCursorPosition(50, 0);
                Console.WriteLine("ESC - выход в меню");

                Box(10, 3);
                Box(10, 15);
                Box(50, 3);
                Box(50, 15);

                

            }
            void sceneMenu()
            {
                string word = "нажми - Enter, чтобы начать";
                printWords(word, 50);
            }

            void Loading(int index)
            {
                Console.Clear();
                string word = "Загрузка............";
                printWords(word, 50);
                Console.SetCursorPosition(0, 10);
                Console.Clear();
                sceneIndex = index;
            } // Вызываем когда хотим перейти к другой сцене

          
            // Наши игровые объекты ***************************************************************************************************************************
            char[,] Box(int x, int y)
            {
                char[,] grid =
                {
                    { '#', '#', '#', '#', '#' },
                    { '#', '#', '#', '#', '#' },
                    { '#', '#', '#', '#', '#' },
                    { '#', '#', '#', '#', '#' },
                    { '#', '#', '#', '#', '#' },
                    { '#', '#', '#', '#', '#' },
                    { '#', '#', '#', '#', '#' }
                };


                for (int i = 0; i < grid.GetLength(0); i++)
                {

                    Console.SetCursorPosition(x, i + y);
                    for (int j = 0; j < grid.GetLength(1); j++)
                    {
                        Console.Write($"{grid[i, j],3}");
                    }
                }
                // Collision
                if (
                    (_player_pos_x + 7 >= x) && (x - 7 < x + grid.GetLength(0) + 3)
                    &&
                    (_player_pos_y >= y && _player_pos_y < y + grid.GetLength(1) + 3)
                   )
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                else
                {
                    Console.ResetColor();
                }
                return grid;
            }
            void Player(int posX,int posY)
            {
                string sprite = "(*)";
                Console.SetCursorPosition(posX, posY);
                Console.WriteLine(sprite);

                Weapon_Sword(posX + sprite.Length, posY); 
            }
            

            void Weapon_Sword(int posX, int posY)
            {
                char[,] sword =
                {
                    { '/' },
                    { '/' }, 
                };

                for (int i = 0; i < sword.GetLength(0); i++)
                {
                    Console.SetCursorPosition(posX, posY);
                    for (int j = 0; j < sword.GetLength(1); j++)
                    {
                        Console.Write($"{sword[i, j]}");
                    }

                    Console.WriteLine();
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

            } // печатает различные слова по центру с задержкой

            // Классы **************************************************************************************************************************************************
            void ClearDynamicObject(string sprite, int posX, int posY)
            {

                //Вокруг объекта и в нем

                string[,] erasier = new string[3, sprite.Length + 2];



                for (int i = 0; i < erasier.GetLength(0); i++)
                {
                    Console.SetCursorPosition(posX - 1, posY - 1 + i);
                    for (int j = 0; j < erasier.GetLength(1); j++)
                    {
                        erasier[i, j] = " ";

                        Console.Write($"{erasier[i, j]}");

                    }

                    Console.WriteLine();
                }



            }
            string GetPlayerSprite()
            {
                string sprite = "(*)";

                return sprite;
            }

            //Все вводы с клавиатуры *********************************************************************************************************************************
            void Inputs() // выбираем какие инпуты запускаем на разных сценах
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
                        Loading(1); // загружаем сцену 1 - игру 
                        break;
                }
            } // нажатия в меню
            void InputsGame()
            {
                ConsoleKey key = Console.ReadKey(true).Key;
                switch (key)
                {

                    case ConsoleKey.W:
                        _player_pos_y -= 1;
                        break;
                    case ConsoleKey.UpArrow:

                        break;
                    case ConsoleKey.S:
                        _player_pos_y += 1;

                        break;
                    case ConsoleKey.DownArrow:
                        break;
                    case ConsoleKey.A:
                        _player_pos_x -= 5;
                        break;
                    case ConsoleKey.LeftArrow:
                        break;
                    case ConsoleKey.D:
                        _player_pos_x += 5;
                        break;
                    case ConsoleKey.RightArrow:
                        break;
                    case ConsoleKey.Escape:
                        Loading(0);
                        break;

                }
            } // нажатия в игре


        }

    }

 
}
