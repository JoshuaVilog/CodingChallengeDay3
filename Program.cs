using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingChallenge3
{
    class Program
    {
        static int CountVowels(string text)
        {
            int count = 0;
            char[] vowels = { 'a', 'e', 'i', 'o', 'u', 'A', 'E', 'I', 'O', 'U' };

            for(int i = 0; i < text.Length; i++)
            {
                for(int j = 0; j < vowels.Length; j++)
                {
                    if(text[i] == vowels[j])
                    {
                        count++;
                        break;
                    }
                }
            }

            return count;
        }
        static void Main(string[] args)
        {
            string text = "TeEstttttaeUIOo";

            Console.WriteLine(CountVowels(text));
            Console.ReadKey();
        }
        /*
         Hindi ako nag research at hindi rin ako gumamit ng AI sa pagcocode
        Akala ko need pa iconvert ang string into array pero hindi na pala.
        Manual Coding ang ginawa ko dito at wala akong ginamit na string function
        Siguro baka intermediate level na ang isosolve ko pero for now enjoyin ko muna ang pang beginner level at baka mabigla ako.
         */
    }
}
