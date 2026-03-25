const int N_Min = 1;
const int N_Max = 10;

int NombreDePoint = 0;

int NombreDeQuestions = 10;

for (int i = 0; i < NombreDeQuestions; i++)
{
    Console.WriteLine($"Question {i + 1} / {NombreDeQuestions}");
    bool BonneReponse = Poserquestion(N_Min, N_Max);

    if (BonneReponse)
    {
        Console.WriteLine("Bravo !");
        NombreDePoint++;
    }
    else
    {
        Console.WriteLine("Mauvaise réponse, essaie un autre.");

    }
}
int moyenne = NombreDePoint / 2;

Console.WriteLine($"Ton score est de {NombreDePoint} sur {NombreDeQuestions}.");

if (NombreDePoint == NombreDeQuestions)
{
    Console.WriteLine("excellent !");
}
else if (NombreDePoint == 0)
{
    Console.WriteLine("Retourne au primaire !");
}
else
{
    Console.WriteLine("Ne t'inquiète pas, continue à pratiquer et tu t'amélioreras !");
}

if (moyenne >= 5)
{
    Console.WriteLine("Tu as une bonne moyenne, continue comme ça !");
}
else
{
    Console.WriteLine("peut mieux faire!");
}


static bool Poserquestion(int Min, int Max)
{
    Random rand = new Random();

    int reponseInt = 0;

    int a = rand.Next(Min, Max + 1);
    int b = rand.Next(Min, Max + 1);

    Operateur o = (Operateur)rand.Next(1, 4);

    int ResultatAttendu = 0;

    if( o == Operateur.Addition)
    {
        Console.WriteLine($"Combien font {a} + {b} ?");
        ResultatAttendu = a + b;
    }
    else if (o == Operateur.Soustraction)
    {
        Console.WriteLine($"Combien font {a} - {b} ?");
        ResultatAttendu = a - b;
    }
    else if (o == Operateur.Multiplication)
    {
        Console.WriteLine($"Combien font {a} * {b} ?");
        ResultatAttendu = a * b;
    }

    while (true)
    { 
        Console.WriteLine("");
        string? reponse = Console.ReadLine();

        try
        {
            reponseInt = int.Parse(reponse);
            if (reponseInt == ResultatAttendu)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        catch
        {
            Console.WriteLine("Veuillez entrer un nombre entier.");
            
        }
        
    }

}

enum Operateur
{
    Addition = 1,
    Soustraction = 2,
    Multiplication = 3,
}


