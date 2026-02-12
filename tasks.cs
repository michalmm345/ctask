using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data.SqlTypes;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.ExceptionServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    internal class Program
    {
        static void getVotes(int[] votes, string[] names)
        {
            const int EXIT = -1;
            int choice = 0;
            int i = 0;
            bool isContinue = true;
            while (isContinue)
            {
                for (i = 0; i < names.Length; i++)
                    Console.Write(votes[i] + " for" + names[i] + ",");
                Console.Write(EXIT + " for exit  ");
                choice = int.Parse(Console.ReadLine());
                if (choice >= 0 && choice < names.Length)
                    votes[choice]++;
                else if (choice == EXIT)
                    isContinue = false;
                else
                    Console.WriteLine("invalid choice");
            }
        }
        static void findLetters(char[] chars, int[] letters, char[] abc)
        {
            int i = 0;
            int letter = 0;

            for(i = 0; i < chars.Length; i++)
            {
                letter = chars[i] - abc[0];
                letters[letter]++;
            }
            for(i=0; i < abc.Length; i++)
            {
                Console.WriteLine(abc[i] + " appears " + letters[i] + " times");
            }
        }

        static void throwCube()
        {
            int i = 0;
            int[] dice = new int[7];
            int cube = 0;

            Random rand = new Random();
            for (i = 0; i < 100; i++)
            {
                cube = rand.Next(1, 7);
                dice[cube]++;
            }

            for(i = 1; i < 7; i++)
            {
                Console.WriteLine("the cube landed on " + i +" "+ dice[i] + " times");
            }

        }
        static void calcCube()
        {
            int i = 0;
            int cube = 0;
            int[] dice = new int[10];
            Random rand = new Random();
            for(i=0;i<100;i++)
            {
                cube=rand.Next(10);
                dice[cube]++;
            }
            Console.WriteLine("the number 3 appeared " + dice[3] + " times");
        }

        static void changeArr()
        {
            int[] arr = new int[30];
            int i = 0;
            int j = 0;
            int num = 0;
            Random rand=new Random();
            for(i=0;i< arr.Length;i++)
            {
                num = rand.Next(10);
                arr[i] = num;
            }
            for(i=0;i<arr.Length;i++)
            {
                for (j = 1; j < arr.Length&&j!=i; j++)
                {
                    if (arr[i] == arr[j] && arr[j]!=-1)
                        arr[j] = -1;
                }

            }
            for(i=0;i<arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }
        }
        static void commonNum()
        {
            int[] arr = new int[71];
            int i = 0;
            int mostCommon = 0;
            int num = 0;
            Random rand = new Random();
            for(i=0;i<arr.Length;i++)
            {
                num=rand.Next(25,95);
                arr[num - 25]++;
            }
            for(i=0;i<arr.Length;i++)
            {
                if (arr[i] > arr[mostCommon])
                    mostCommon = i;
            }

            Console.WriteLine("the most common number is " + (arr[mostCommon] + 25));
        }
        static void Main(string[] args)
        {
            /*const int LETTERS = 26;
            int maxVotes = 0;
            string chosenTeacher = " ";
            int i = 0;
            string[] names = { "jdksk", "mwk", "ejn", "idkw" };
            int[] votes = new int[names.Length];
            for (i = 0; i < names.Length; i++)
            {
                votes[i] = i;
            }
            getVotes(votes, names);
            for (i = 0; i < names.Length; ++i)
            {
                Console.WriteLine(names[i] + ":" + votes[i] + "votes");
                if (votes[i] > votes[maxVotes])
                    maxVotes = i;

            }

            Console.WriteLine("the chosen teacher is " + names[maxVotes] +  votes[maxVotes] + " votes");*/
            /*char[] abc = { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'z' };
            int[] letters = new int[LETTERS];
            char[] chars = { 'a', 'b', 'c', 'a', 'b', 'c' };
            findLetters(chars, letters, abc);*/

            //throwCube();
            //calcCube();
            //changeArr();
           commonNum();
          
        }
    }
}
