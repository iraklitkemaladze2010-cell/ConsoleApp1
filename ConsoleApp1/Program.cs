using System;

class Program
{
    static void Main()


    {

        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;



        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("ტესტი: გამარჯობა");

          
        }

        while (true)
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("        გამოიცანი რიცხვი");
            Console.WriteLine("==========================================\n");

       
            Console.Write("მიუთითეთ მინიმალური რიცხვი: ");
            int min = ReadNumber();

            Console.Write("მიუთითეთ მაქსიმალური რიცხვი: ");
            int max = ReadNumber();

            if (min >= max)
            {
                Console.WriteLine("მაქსიმუმი უნდა იყოს მინიმუმზე მეტი!");
                Pause();
                continue;
            }


      
            Console.Write(" ");
            int maxAttempts = ReadNumber();

            PlayGame(min, max, maxAttempts);

            Console.Write("\nგსურთ ხელახლა თამაში? (Y/N): ");
            string again = Console.ReadLine().ToLower();

            if (again != "y")
                break;
        }
    }

    

    
    static void PlayGame(int min, int max, int maxAttempts)
    {
        Random random = new Random();
        int secretNumber = random.Next(min, max + 1);

        int attempts = 0;
        int guess = 0;

        Console.WriteLine($"\nდაიწყო თამაში! გამოიცანი რიცხვი ({min}-{max})");

        while (true)
        {
            Console.Write("\nშეიყვანეთ თქვენი ვარაუდი: ");
            guess = ReadNumber();
            attempts++;

            if (maxAttempts > 0 && attempts > maxAttempts)
            {
                Console.WriteLine("\n❌ დამარცხდი! ამოწურულია ყველა მცდელობა.");
                Console.WriteLine($"🔸 საიდუმლო რიცხვი იყო: {secretNumber}");
                return;
            }

            if (guess == secretNumber)
            {
                Console.WriteLine("\n🎉 გილოცავთ! სწორად გამოიცანით!");
                Console.WriteLine($"🔢 საიდუმლო რიცხვი: {secretNumber}");
                Console.WriteLine($"📌 მცდელობები: {attempts}");
                return;
            }
            else if (guess < secretNumber)
            {
                Console.WriteLine("🔼 მეტი უნდა იყო!");
            }
            else
            {
                Console.WriteLine("🔽 ნაკლები უნდა იყო!");
            }
        }
    }






    static int ReadNumber()
    {
        while (true)
        {
            string input = Console.ReadLine();
            if (int.TryParse(input, out int number))
                return number;

            Console.Write("გთხოვთ შეიყვანოთ სწორი რიცხვი: ");
        }
    }





    static void Pause()
    {
        Console.WriteLine("\nგაგრძელებისთვის დააჭირეთ Enter...");
        Console.ReadLine();
    }
}

