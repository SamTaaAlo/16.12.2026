using System.Security.Cryptography;

//Aufgabe1();
//Aufgabe2();
//Aufgabe3();
Aufgabe4();

static void Aufgabe1(){

    int[] favnums = new int[5] {28, 67, 69, 2, 22};
    // int[] favnums = {28, 67, 69, 2, 22};

    Console.WriteLine("1: " + favnums[0] + "\n2: " + favnums[4]);
}

static void Aufgabe2()
{
    double[] werte = new double[7];

    double dschnt = 0;

    Console.WriteLine("\",\" benutzen um kommastellen einzugeben\n");

    for ( int i = 0 ; i < 7 ; i++)
    {
        werte[i] = input_to_double(("gib den " + (i + 1) + ". Wert ein: ")); // unnötig für so eine aufgabe aber naja gut
    
        dschnt += werte[i];
    }

    dschnt /= 7;

    Console.WriteLine("die durchschnittliche temeperatur dieser woche liegt bei " + dschnt + "°C");
    
}

static void Aufgabe3()
{
    int[] num = new int[10];
    int bnum = 0;
    int snum = 100;

    {
        Console.Write("Generierte Zahlen: ");

        Random rng = new Random();

        for ( int i = 0 ; i < 10 ; i++)
        {
            num[i] = rng.Next(0, 101);

            Console.Write(num[i] + " ");
        }

        Console.WriteLine("\n");
    }

    for ( int i = 0 ; i < 10 ; i++)
    {
        bnum = (bnum > num[i]) ? bnum : num[i];
        snum = (snum < num[i]) ? snum : num[i];
    }

    Console.WriteLine("größte nummer: " + bnum);
    Console.WriteLine("kleinste nummer: " + snum);
    
}

static void Aufgabe4()
{
    int[,] nums = new int[10, 10];

    for ( int i = 0 ; i < 10 ; i++)
    {
        for ( int j = 0 ; j < 10 ; j++)
        {
            nums[i, j] = (i + 1) * (j + 1);
        }
    }

    for ( int i = 0 ; i < 10 ; i++)
    {
        for ( int j = 0 ; j < 10 ; j++)
        {
            string numstr = Convert.ToString(nums[i, j]);

            numstr = numstr.PadLeft(3);

            Console.Write(numstr + " ");
        }

        Console.WriteLine();
    }

}

static double input_to_double(string question)
{
    // komme stellen mit ","

    while ( true)
    {
        Console.Write(question);
        string? input = Console.ReadLine();

        if ( double.TryParse(input, out double zaz) ) return double.Parse(input);

        Console.WriteLine("ungültige eingabe.");
    }
}