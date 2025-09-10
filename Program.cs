namespace MyFirstProgram
{
    internal class Program
    {
        static void Main(string[] args)

                //Cajsa Mårtensson SUT25

        {
            Console.WriteLine("Välj ett tal mellan 0-20:"); //Be användaren välja tal

            string number = Console.ReadLine();
            int numberToNumber = int.Parse(number); //Spara numret


            if (numberToNumber > 10)
                {
                Console.WriteLine("Talet är stort!"); //Kod som körs om talet är över 10
                }

            else
                {
                Console.WriteLine("Oj. Lågt tal!"); //Kod som körs om talet är under 10
                }

            Console.WriteLine("Vad heter du?");
            string name = Console.ReadLine(); //Spara namnet

            Console.WriteLine($"Hej {name}!"); //Skriv ut "Hej" och namnet

            for (int i = 0; i <= numberToNumber; i++)
                {
                Console.WriteLine(i); //Loop som räknar från 0 upp till valt tal
                }
        }
    }
}
