using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp38
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
        }
        public static string NewWord()
        {
            Console.WriteLine("Enter a word , if you want to start enter start");
            string word = Console.ReadLine();
            if(word == "start")
            {
                return null;
            }
            return word;
            
        }
        public static Node<string>WorsLst ()
        {
            Node<string> first = new Node<string>("shira");
            Node<string> last = first;
            for(int i = 0;i<3;i++)
            {
                if(i==0)
                {
                    last.SetNext(new Node<string>("noam"));
                    last=last.GetNext();
                }
                if(i==1)
                {
                    last.SetNext(new Node<string>("romi"));
                    last = last.GetNext();
                }
                if(i==2)
                {
                    last.SetNext(new Node<string>("lior"));
                    last = last.GetNext();
                }
            }

          while(last != null) 
          { 
                last.SetNext(new Node<string>(NewWord()));
                last = last.GetNext();
          }
            return first;

        }
        public static int CountWord(Node<string> lst)
        {
            int count = 0;
            while (lst != null)
            {
                count++;
            }
            return count;
        }
        public static int RandomNum(Node<string> lst)
        {
           Random rand= new Random();
            int num= rand.Next(1,CountWord(lst)+1);
            return num;
        }
        public static int CountLetters(Node<string> lst,int num)
        {
            int count= RandomNum(lst);
            for(int i=0;i<=count;i++)
            {
                lst=lst.GetNext();
            }
            return lst.GetValue().Length;
        }
        public static void ShowLines(Node<string> lst)
        {
            int numLines = CountLetters(lst, RandomNum(lst));
            for (int i = 0; i < numLines; i++)
            {
                Console.Write("_");
            }
        }



        
        public static string TheWordinplace(Node<string> lst, int num )
        {
            int count = RandomNum(lst);
            for (int i = 0; i <= count; i++)
            {
                lst = lst.GetNext();
            }
            return lst.GetValue();

        }
        public static void  CheckWord(Node<string> lst,char ch)
        {
            Console.Clear();
            string word = TheWordinplace(lst,RandomNum(lst));
            int letters = CountLetters(lst, RandomNum(lst));

            

        }

    }
}
