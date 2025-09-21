using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise6._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Ex02: Company Groups

            int[] groupSizes = new int[] { 5, 3, 6 }; // 3 nhóm có 5, 3, 6 thành viên
            int groups = groupSizes.Length;

            int[][] memberId = null;
            string[][] fullName = null;
            int[][] completedTasks = null;

            while (true)
            {
                Console.WriteLine("\n1) Initialize members (pre-assigned or keyboard)");
                Console.WriteLine("2) Print all members");
                Console.WriteLine("3) Print member info by ID");
                Console.WriteLine("4) Print member with highest completed tasks");
                Console.WriteLine("0) Exit");
                Console.Write("Your choice: ");
                string choice = Console.ReadLine();

                if (choice == "0") break;

                if (choice == "1")
                {
                    InitGroups(groupSizes, out memberId, out fullName, out completedTasks);
                }
                else if (choice == "2")
                {
                    PrintAll(groupSizes, memberId, fullName, completedTasks);
                }
                else if (choice == "3")
                {
                    PrintById(groupSizes, memberId, fullName, completedTasks);
                }
                else if (choice == "4")
                {
                    PrintMaxTasks(groupSizes, memberId, fullName, completedTasks);
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                }
            }
        }

        static void InitGroups(int[] groupSizes, out int[][] memberId, out string[][] fullName, out int[][] completedTasks)
        {
            while (true)
            {
                Console.Write("Init (1) pre-assigned or (2) keyboard? Enter 1/2: ");
                string opt = Console.ReadLine();
                if (opt == "1")
                {
                    InitPreAssigned(groupSizes, out memberId, out fullName, out completedTasks);
                    Console.WriteLine("Pre-assigned data initialized.");
                    return;
                }
                else if (opt == "2")
                {
                    InitByKeyboard(groupSizes, out memberId, out fullName, out completedTasks);
                    Console.WriteLine("Keyboard data initialized.");
                    return;
                }
                Console.WriteLine("Invalid choice.");
            }
        }

        static void InitPreAssigned(int[] groupSizes, out int[][] memberId, out string[][] fullName, out int[][] completedTasks)
        {
            int gCount = groupSizes.Length;
            memberId = new int[gCount][];
            fullName = new string[gCount][];
            completedTasks = new int[gCount][];

            // Group 1 (size 5)
            memberId[0] = new int[] { 101, 102, 103, 104, 105 };
            fullName[0] = new string[] { "Alice", "Bob", "Carol", "David", "Eva" };
            completedTasks[0] = new int[] { 12, 8, 15, 7, 10 };

            // Group 2 (size 3)
            memberId[1] = new int[] { 201, 202, 203 };
            fullName[1] = new string[] { "Kaito", "Conan", "Mori" };
            completedTasks[1] = new int[] { 9, 11, 6 };

            // Group 3 (size 6)
            memberId[2] = new int[] { 301, 302, 303, 304, 305, 306 };
            fullName[2] = new string[] { "Thao", "Uyen", "Quyen", "Linh", "Ngoc", "Vy" };
            completedTasks[2] = new int[] { 5, 14, 4, 16, 13, 2 };
        }

        static void InitByKeyboard(int[] groupSizes, out int[][] memberId, out string[][] fullName, out int[][] completedTasks)
        {
            int gCount = groupSizes.Length;
            memberId = new int[gCount][];
            fullName = new string[gCount][];
            completedTasks = new int[gCount][];

            for (int g = 0; g < gCount; g++)
            {
                int size = groupSizes[g];
                memberId[g] = new int[size];
                fullName[g] = new string[size];
                completedTasks[g] = new int[size];

                Console.WriteLine($"\nEnter data for Group {g + 1} (size = {size}):");
                for (int i = 0; i < size; i++)
                {
                    Console.Write($"Member #{i + 1} - ID: ");
                    memberId[g][i] = ReadInt_Ex02();

                    Console.Write("Full name: ");
                    fullName[g][i] = Console.ReadLine();

                    Console.Write("Completed tasks: ");
                    completedTasks[g][i] = ReadInt_Ex02();
                }
            }
        }

        static int ReadInt_Ex02()
        {
            while (true)
            {
                string s = Console.ReadLine();
                int v;
                if (int.TryParse(s, out v)) return v;
                Console.Write("Invalid. Enter integer: ");
            }
        }

        static bool IsReady(int[] groupSizes, int[][] memberId, string[][] fullName, int[][] completedTasks)
        {
            if (memberId == null || fullName == null || completedTasks == null)
            {
                Console.WriteLine("Please initialize data first (menu 1).");
                return false;
            }
            if (memberId.Length != groupSizes.Length || fullName.Length != groupSizes.Length || completedTasks.Length != groupSizes.Length)
            {
                Console.WriteLine("Invalid data shape.");
                return false;
            }
            for (int g = 0; g < groupSizes.Length; g++)
            {
                if (memberId[g] == null || fullName[g] == null || completedTasks[g] == null) return false;
                if (memberId[g].Length != groupSizes[g] || fullName[g].Length != groupSizes[g] || completedTasks[g].Length != groupSizes[g]) return false;
            }
            return true;
        }

        static void PrintAll(int[] groupSizes, int[][] memberId, string[][] fullName, int[][] completedTasks)
        {
            if (!IsReady(groupSizes, memberId, fullName, completedTasks)) return;

            Console.WriteLine("\nAll members:");
            for (int g = 0; g < groupSizes.Length; g++)
            {
                Console.WriteLine($"-- Group {g + 1} --");
                for (int i = 0; i < groupSizes[g]; i++)
                {
                    Console.WriteLine($"ID={memberId[g][i]}, Name={fullName[g][i]}, Tasks={completedTasks[g][i]}");
                }
            }
        }

        static void PrintById(int[] groupSizes, int[][] memberId, string[][] fullName, int[][] completedTasks)
        {
            if (!IsReady(groupSizes, memberId, fullName, completedTasks)) return;

            Console.Write("Enter ID to search: ");
            int targetId = ReadInt_Ex02();

            for (int g = 0; g < groupSizes.Length; g++)
            {
                for (int i = 0; i < groupSizes[g]; i++)
                {
                    if (memberId[g][i] == targetId)
                    {
                        Console.WriteLine($"Found in Group {g + 1}: ID={memberId[g][i]}, Name={fullName[g][i]}, Tasks={completedTasks[g][i]}");
                        return;
                    }
                }
            }
            Console.WriteLine("ID not found.");
        }

        static void PrintMaxTasks(int[] groupSizes, int[][] memberId, string[][] fullName, int[][] completedTasks)
        {
            if (!IsReady(groupSizes, memberId, fullName, completedTasks)) return;

            int bestGroup = -1, bestIndex = -1, bestTasks = -1;
            for (int g = 0; g < groupSizes.Length; g++)
            {
                for (int i = 0; i < groupSizes[g]; i++)
                {
                    int t = completedTasks[g][i];
                    if (t > bestTasks)
                    {
                        bestTasks = t;
                        bestGroup = g;
                        bestIndex = i;
                    }
                }
            }

            if (bestGroup == -1) { Console.WriteLine("No members."); return; }

            Console.WriteLine(
                $"Highest tasks: Group {bestGroup + 1}, ID={memberId[bestGroup][bestIndex]}, " +
                $"Name={fullName[bestGroup][bestIndex]}, Tasks={completedTasks[bestGroup][bestIndex]}");
        }
    }
}
