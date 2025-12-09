using System;

class kartkowka
{
   



    static void Main(string[] args)
    {
        
        while (true)
        {
            Console.WriteLine("Podaj wage w kg ");
            int Waga = int.Parse(Console.ReadLine());
            Console.WriteLine("Podaj wzorst w metrach");
            double wzrost = double.Parse(Console.ReadLine());
            double BMI = Waga / (wzrost * wzrost);
            double c = (wzrost * 100) - 100; // idealna waga
            

            Console.WriteLine("wartosc bmi wynosi: " + BMI.ToString("F2"));

            if (BMI >= 30)
            {
                Console.WriteLine("Otyłość rozwaz konsultacje z dietetykiem");
                Console.WriteLine("idealna waga to : " + c + "kg");
            }
            else if (BMI < 30 && BMI >= 25)
            {
                Console.WriteLine("Nadwaga rozwaz konsultacje z dietetykiem ");
                Console.WriteLine("idealna waga to : " + c + "kg");
            }
            else if (BMI >= 18.5 && BMI < 25)
            {
                Console.WriteLine("Gratulacjie! Waga prawidlowa tak trzymaj!");
                Console.WriteLine("idealna waga to : " + c + "kg");
            }
            else if (BMI < 18.5)
            {
                Console.WriteLine("Niedowaga");
                Console.WriteLine("idealna waga to : " + c + "kg");
            }

            Console.WriteLine("przerwac program (1) ponow program (2)");

            int zywotProgramu = int.Parse(Console.ReadLine());

            if  (zywotProgramu == 1)
            {
                break;

            }else if(zywotProgramu == 2)
            {
                Console.WriteLine("Zrestartowano!");
            }
        }
    }

    }


