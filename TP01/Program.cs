using System.Diagnostics.Metrics;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.Arm;
using static System.Runtime.InteropServices.JavaScript.JSType;

int age = 25;
string nom = "Alice";
decimal taille = 1.75m;
bool estEtudiant = true;

Console.WriteLine($"{age},{nom},{taille},{estEtudiant}");
// exercice2
string a = "";
if (age > 18)
{
	//alors afficher... 
	a = "Vous avez entrée une valeur strictement supérieure à 18.";
}
else
{
	//sinon afficher 
	a = "Vous avez entrée une valeur inférieure ou égale à 18.";
}
Console.WriteLine(a);
//exercice3
string b = "";
for (int i = 1; i <= 5; i++)
{
	
	b = $"itération {i}";
}
Console.WriteLine(b);
//exercice4
int[] nombres = {10, 25, 30, 45, 50};

// Affichage avec for
for (int i = 0; i < nombres.Length; i++)
{
	// À compléter
	Console.WriteLine($"{nombres[i]}");

}
// Affichage avec foreach
foreach (int nombre in nombres)
{
	// À compléter
	Console.WriteLine($"{nombre}");
}
//exercice5
string[] prénoms = {
			"Alice",
			"Bob",
			"Charlie",
			"Diana",
			"Eve"
		};

foreach (string prénom in prénoms)
{
	Console.WriteLine(prénom);
}
//exercice6
static int Additionner (int a, int b)
{
	return a + b;
}
// Appel de la fonction
int resultat = Ajouter(15, 5);
Console.WriteLine(resultat);
static int Ajouter(int a, int b)
{
	return a + b;
}
// Appel de la fonction
int result = Additionner(10, 20);
Console.WriteLine(result);
//exercice7
static void AfficherMultiples(int nombre, int limite)
{
	// À compléter avec une boucle for
	string c = "";
	for (int i = 1; i < limite+1 ; i++)
	{
		// afficher 
		c = $"{nombre}*{i}";
		Console.WriteLine(c);
	}

}
AfficherMultiples(3, 7);
//exercice8
static double CalculerMoyenne(int[] tableau)

}