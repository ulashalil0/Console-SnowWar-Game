using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int wall_height_1 = 0;
            int wall_height_2 = 0;
            int wall_1_y = 0;
            int wall_1_x = 0;
            int wall_2_y = 0;
            int wall_2_x = 0;
            int BlueThrower_x = 0;
            int BlueThrower_y = 0;
            int Blue_A_x = 0;
            int Blue_A_y = 0;
            int Blue_B_x = 0;
            int Blue_B_y = 0;
            int RedThrower_x = 0;
            int RedThrower_y = 0;
            int Red_A_x = 0;
            int Red_A_y = 0;
            int Red_B_x = 0;
            int Red_B_y = 0;
            int turn = -1;
            bool Red_A_hit = false;
            bool Red_B_hit = false;
            bool Blue_A_hit = false;
            bool Blue_B_hit = false;
            bool Red_Thrower_hit = false;
            bool Blue_Thrower_hit = false;
            double wind = 0;
            //------RANDOMS-------------------------------------------------------------------------
            while (true)
            {
                if (Red_Thrower_hit == true || Blue_Thrower_hit == true)
                {
                    if (turn % 6 == 5)  //If it suddenly goes from round 5 to round 7,the characters cannot be placed
                    {                   //randomly because the turn is not a multiple of 6.That's why I first increment 
                        turn++;          //the round by 1 and then increment it by 1 again throughout the if statement.
                    }

                    else
                    {
                        turn += 2;
                        Red_Thrower_hit = false;
                        Blue_Thrower_hit = false;
                    }
                }
                else
                {
                    turn++;
                }
                if (turn % 6 == 0)
                {
                    if (Red_Thrower_hit == true || Blue_Thrower_hit == true)
                    {
                        turn++;
                        Red_Thrower_hit = false;
                        Blue_Thrower_hit = false;
                    }
                    wall_height_1 = random.Next(3, 7);
                    wall_height_2 = random.Next(3, 7);
                    wall_1_x = random.Next(1, 36);
                    wall_1_y = random.Next(41, 81);
                    do
                    {
                        wall_2_x = random.Next(1, 36);
                        wall_2_y = random.Next(41, 81);
                    } while (wall_1_y == wall_2_y);
                    BlueThrower_x = random.Next(1, 41);
                    BlueThrower_y = random.Next(1, 41);
                    if (Blue_A_hit == false)
                    {
                        do
                        {
                            Blue_A_x = random.Next(1, 41);
                            Blue_A_y = random.Next(1, 41);
                        } while (BlueThrower_x == Blue_A_x);
                    }
                    if (Blue_B_hit == false)
                    {
                        do
                        {
                            Blue_B_x = random.Next(1, 41);
                            Blue_B_y = random.Next(1, 41);
                        } while (Blue_A_x == Blue_B_x || BlueThrower_x == Blue_B_x);
                    }
                    RedThrower_x = random.Next(81, 121);
                    RedThrower_y = random.Next(1, 41);
                    if (Red_A_hit == false)
                    {
                        do
                        {
                            Red_A_x = random.Next(81, 121);
                            Red_A_y = random.Next(1, 41);
                        } while (Red_A_x == RedThrower_x);
                    }
                    if (Red_B_hit == false)
                    {
                        do
                        {
                            Red_B_x = random.Next(81, 121);
                            Red_B_y = random.Next(1, 41);
                        } while (Red_B_x == Red_A_x || Red_B_x == RedThrower_x);
                    }
                }
                //------------------------------------------------------------------------------------
                Console.Title = "SnowMenGame⚔";
                Console.CursorVisible = false;
                //------CONSOLE TOP LINE-------------------------------------------------------------
                string top_line = new string('-', 60);
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Console.Write("+" + top_line);
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.Write(top_line + "+");
                Console.ResetColor();
                //------CONSOLE SIDE LINES----------------------------------------------------------
                for (int side = 1; side < 41; side++)
                {
                    Console.SetCursorPosition(0, side);
                    Console.ForegroundColor = ConsoleColor.DarkBlue;
                    Console.Write("|");
                    Console.Write(new string(' ', 120));
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.Write("|");
                    Console.ResetColor();
                }
                //------CONSOLE BOTTOM LINE-------------------------------------------------------------
                Console.SetCursorPosition(0, 41);
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Console.Write("+" + new string('-', 60));
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.Write(new string('-', 60) + "+");
                Console.ResetColor();
                //------NEUTRAL ZONE WALLS---------------------------------------------------------
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                for (int i = 0; i < wall_height_1; i++)
                {
                    Console.SetCursorPosition(wall_1_y, wall_1_x + i);
                    Console.Write("#");
                }
                for (int i = 0; i < wall_height_2; i++)
                {
                    Console.SetCursorPosition(wall_2_y, wall_2_x + i);
                    Console.Write("#");
                }
                Console.ResetColor();
                //------BLUE THROWER--------------------------------------------------------------------
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.SetCursorPosition(BlueThrower_x, BlueThrower_y);
                Console.Write(">");
                //------BLUE SNOWMEN-----------------------------------------------------------
                if (Blue_A_hit == false)
                {
                    Console.SetCursorPosition(Blue_A_x, Blue_A_y);
                    Console.Write("A");
                }
                if (Blue_B_hit == false)
                {
                    Console.SetCursorPosition(Blue_B_x, Blue_B_y);
                    Console.Write("B");
                }
                Console.ResetColor();
                //------RED THROWER-----------------------------------------------------------------
                Console.ForegroundColor = ConsoleColor.Red;
                Console.SetCursorPosition(RedThrower_x, RedThrower_y);
                Console.Write("<");
                //------RED SNOWMEN--------------------------------------------------------
                if (Red_A_hit == false)
                {
                    Console.SetCursorPosition(Red_A_x, Red_A_y);
                    Console.Write("A");
                }
                if (Red_B_hit == false)
                {
                    Console.SetCursorPosition(Red_B_x, Red_B_y);
                    Console.Write("B");
                }
                Console.ResetColor();
                //------TO FINISH THE GAME-----------------------------------------------------------
                if (Blue_A_hit == true && Blue_B_hit == true)
                {
                    Thread.Sleep(1000);
                    Console.SetCursorPosition(0, 42);
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("CONGRATULATIONS, THE RED PLAYER WON!!!");
                    break;
                }
                else if (Red_A_hit == true && Red_B_hit == true)
                {
                    Thread.Sleep(1000);
                    Console.SetCursorPosition(0, 42);
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("CONGRATULATIONS, THE BLUE PLAYER WON!!!");
                    break;
                }
                //------THROWS---------------------------------------------------------------------
                Console.CursorVisible = true;

                double speed, angle;
                if (turn % 2 == 0)
                {
                    wind = random.NextDouble() * 4 - 2;
                }
                do
                {
                    if (turn % 2 == 0)
                    {
                        Console.SetCursorPosition(0, 42);
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.Write("The Blue Team's Turn | Turn: " + (turn + 1) + " | Round: " + (turn / 2 + 1) + " | Wind: " + Math.Round(wind, 2) + " m/s");
                        Console.ResetColor();
                    }
                    else if (turn % 2 == 1)
                    {
                        Console.SetCursorPosition(0, 42);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("The Red Team's Turn | Turn: " + (turn + 1) + " | Round: " + (turn / 2 + 1) + " | Wind: " + Math.Round(wind, 2) + " m/s");
                        Console.ResetColor();
                    }
                    Console.SetCursorPosition(0, 43);
                    Console.Write("Please enter a velocity value(5 - 25): ");
                    speed = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Please enter a angle value(-85 - 85): ");

                    angle = Convert.ToDouble(Console.ReadLine());
                    if (speed < 5 || speed > 25 || angle < -85 || angle > 85)
                    {
                        Console.Write("Please re-enter the speed and angle values within the specified ranges");
                        for (int i = 0; i < 3; i++)
                        {
                            Console.Write(".");
                            Thread.Sleep(650);
                        }
                    }
                    for (int cursor = 42; cursor < 46; cursor++)
                    {
                        Console.SetCursorPosition(0, cursor);
                        Console.Write(new string(' ', 100));
                    }
                } while (speed < 5 || speed > 25 || angle < -85 || angle > 85);

                double radyan = angle * Math.PI / 180;
                double g = -1;
                double t = 0;
                double dt = 0.03;

                while (turn % 2 == 0)
                {
                    Console.CursorVisible = false;
                    //------BLUE TEAM THROWS-------------------------------------------------------------------
                    int BlueBall_X, BlueBall_Y;
                    while (true)
                    {
                        BlueBall_X = BlueThrower_x + 1 + (int)(speed * Math.Cos(radyan) * t + 0.5 * wind * t * t);
                        BlueBall_Y = BlueThrower_y - (int)(speed * Math.Sin(radyan) * t) - (int)(0.5 * g * t * t);

                        if (BlueBall_X >= 121 || BlueBall_Y >= 41 || BlueBall_X <= 0)
                        {
                            Thread.Sleep(1000);
                            break;
                        }

                        else if ((BlueBall_X == wall_1_y && BlueBall_Y >= wall_1_x && BlueBall_Y < wall_1_x + wall_height_1) ||
                            (BlueBall_X == wall_2_y && BlueBall_Y >= wall_2_x && BlueBall_Y < wall_2_x + wall_height_2))
                        {
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            Console.SetCursorPosition(BlueBall_X, BlueBall_Y);
                            Console.ResetColor();
                            Thread.Sleep(700);
                            break;
                        }

                        if (BlueBall_Y > 0)
                        {
                            Console.SetCursorPosition(BlueBall_X, BlueBall_Y);
                            Console.Write("o");
                        }

                        else
                        {
                            if (BlueBall_X >= 120 || BlueBall_X <= 1)
                            {
                                Console.SetCursorPosition(2, 43);
                                Console.Write(new string(' ', 50));
                                Console.SetCursorPosition(2, 43);
                                Console.ForegroundColor = ConsoleColor.DarkBlue;
                                Console.Write("MISSED!");
                                Console.ResetColor();
                                Thread.Sleep(1500);
                                break;
                            }

                            if (BlueBall_Y < 0)
                            {
                                Console.SetCursorPosition(2, 43);
                                Console.Write("Ball is moving...");
                            }
                        }


                        if (BlueBall_X == RedThrower_x && BlueBall_Y == RedThrower_y)
                        {
                            if (Red_Thrower_hit != true)
                            {
                                Red_Thrower_hit = true;
                            }
                            break;
                        }
                        else if (BlueBall_X == Red_A_x && BlueBall_Y == Red_A_y)
                        {
                            if (Red_A_hit != true)
                            {
                                Red_A_hit = true;
                                Console.ForegroundColor = ConsoleColor.DarkGreen;
                                Console.SetCursorPosition(Red_A_x, Red_A_y);
                                Console.Write("hit");
                                Thread.Sleep(1000);
                                Console.SetCursorPosition(Red_A_x, Red_A_y);
                                Console.Write("   ");
                                Console.ResetColor();
                                break;
                            }
                        }
                        else if (BlueBall_X == Red_B_x && BlueBall_Y == Red_B_y)
                        {
                            if (Red_B_hit != true)
                            {
                                Red_B_hit = true;
                                Console.ForegroundColor = ConsoleColor.DarkGreen;
                                Console.SetCursorPosition(Red_B_x, Red_B_y);
                                Console.Write("hit");
                                Thread.Sleep(1000);
                                Console.SetCursorPosition(Red_B_x, Red_B_y);
                                Console.Write("   ");
                                Console.ResetColor();
                                break;
                            }
                        }
                        else if (BlueBall_X == Blue_A_x && BlueBall_Y == Blue_A_y)
                        {
                            if (Blue_A_hit != true)
                            {
                                Blue_A_hit = true;
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.SetCursorPosition(Blue_A_x, Blue_A_y);
                                Console.Write("hit");
                                Thread.Sleep(1000);
                                Console.SetCursorPosition(Blue_A_x, Blue_A_y);
                                Console.Write("   ");
                                Console.ResetColor();
                                break;
                            }
                        }
                        else if (BlueBall_X == Blue_B_x && BlueBall_Y == Blue_B_y)
                        {
                            if (Blue_B_hit != true)
                            {
                                Blue_B_hit = true;
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.SetCursorPosition(Blue_B_x, Blue_B_y);
                                Console.Write("hit");
                                Thread.Sleep(1000);
                                Console.SetCursorPosition(Blue_B_x, Blue_B_y);
                                Console.Write("   ");
                                Console.ResetColor();
                                break;
                            }
                        }

                        Thread.Sleep(1);
                        t += dt;
                    }
                    Console.Clear();
                    break;
                }
                //------RED TEAM THROWS----------------------------------------------------------------
                while (turn % 2 == 1)
                {
                    Console.CursorVisible = false;
                    while (true)
                    {
                        int RedBall_X = RedThrower_x - 1 - (int)(speed * Math.Cos(radyan) * t - 0.5 * wind * t * t);
                        int RedBall_Y = RedThrower_y - (int)(speed * Math.Sin(radyan) * t) - (int)(0.5 * g * t * t);
                        Thread.Sleep(2);
                        t += dt;
                        if (RedBall_Y >= 41 || RedBall_X <= 0 || RedBall_X >= 121)
                        {
                            Thread.Sleep(1000);
                            break;
                        }

                        else if ((RedBall_X == wall_1_y && RedBall_Y >= wall_1_x && RedBall_Y < wall_1_x + wall_height_1) ||
                            (RedBall_X == wall_2_y && RedBall_Y >= wall_2_x && RedBall_Y < wall_2_x + wall_height_2))
                        {
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            Console.SetCursorPosition(RedBall_X, RedBall_Y);
                            Console.ResetColor();
                            Thread.Sleep(700);
                            break;
                        }

                        if (RedBall_Y > 0)
                        {
                            Console.SetCursorPosition(RedBall_X, RedBall_Y);
                            Console.Write("o");
                        }

                        else
                        {
                            if (RedBall_X <= 1 || RedBall_X >= 120)
                            {
                                Console.SetCursorPosition(2, 43);
                                Console.Write(new string(' ', 50));
                                Console.SetCursorPosition(2, 43);
                                Console.ForegroundColor = ConsoleColor.DarkRed;
                                Console.Write("MISSED!");
                                Console.ResetColor();
                                Thread.Sleep(1500);
                                break;
                            }

                            if (RedBall_Y < 0)
                            {
                                Console.SetCursorPosition(2, 43);
                                Console.Write("Ball is moving...");
                            }
                        }

                        if (RedBall_X == BlueThrower_x && RedBall_Y == BlueThrower_y)
                        {
                            if (Blue_Thrower_hit != true)
                            {
                                Blue_Thrower_hit = true;
                            }
                            break;
                        }
                        else if (RedBall_X == Red_A_x && RedBall_Y == Red_A_y)
                        {
                            if (Red_A_hit != true)
                            {
                                Red_A_hit = true;
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.SetCursorPosition(Red_A_x, Red_A_y);
                                Console.Write("hit");
                                Thread.Sleep(1000);
                                Console.SetCursorPosition(Red_A_x, Red_A_y);
                                Console.Write("   ");
                                Console.ResetColor();
                                break;
                            }
                        }
                        else if (RedBall_X == Red_B_x && RedBall_Y == Red_B_y)
                        {
                            if (Red_B_hit != true)
                            {
                                Red_B_hit = true;
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.SetCursorPosition(Red_B_x, Red_B_y);
                                Console.Write("hit");
                                Thread.Sleep(1000);
                                Console.SetCursorPosition(Red_B_x, Red_B_y);
                                Console.Write("   ");
                                Console.ResetColor();
                                break;
                            }
                        }
                        else if (RedBall_X == Blue_A_x && RedBall_Y == Blue_A_y)
                        {
                            if (Blue_A_hit != true)
                            {
                                Blue_A_hit = true;
                                Console.ForegroundColor = ConsoleColor.DarkGreen;
                                Console.SetCursorPosition(Blue_A_x, Blue_A_y);
                                Console.Write("hit");
                                Thread.Sleep(1000);
                                Console.SetCursorPosition(Blue_A_x, Blue_A_y);
                                Console.Write("   ");
                                Console.ResetColor();
                                break;
                            }
                        }
                        else if (RedBall_X == Blue_B_x && RedBall_Y == Blue_B_y)
                        {
                            if (Blue_B_hit != true)
                            {
                                Blue_B_hit = true;
                                Console.ForegroundColor = ConsoleColor.DarkGreen;
                                Console.SetCursorPosition(Blue_B_x, Blue_B_y);
                                Console.Write("hit");
                                Thread.Sleep(1000);
                                Console.SetCursorPosition(Blue_B_x, Blue_B_y);
                                Console.Write("   ");
                                Console.ResetColor();
                                break;
                            }
                        }
                    }
                    Console.Clear();
                    break;
                }
            }
            Console.ReadLine();
        }
    }
}


