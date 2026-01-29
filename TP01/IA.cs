///Exercice 1	
/// <summary>
/// Convertit une température de degrés Celsius en degrés Fahrenheit.
/// </summary>
/// <param name="celsius">La température en degrés Celsius.</param>
/// <returns>La température équivalente en degrés Fahrenheit.</returns>
public double CelsiusToFahrenheit(double celsius)
{
	// La formule de conversion est : (Celsius * 9/5) + 32
	return (celsius * 9 / 5) + 32;
}
//exercice2
public bool IsValidPassword(string password)
{
	return password.Length >= 8 && password.Any(char.IsUpper) && password.Any(char.IsDigit);
}
//exercice3
/// <summary>
/// Calcule le n-ième nombre de la suite de Fibonacci.
/// </summary>
/// <param name="n">La position dans la suite (entre 0 et 50).</param>
/// <returns>Le nombre de Fibonacci à la position n.</returns>
/// <exception cref="ArgumentOutOfRangeException">Levée si n est inférieur à 0 ou supérieur à 50.</exception>
public long GetFibonacci(int n)
{
	// 1. Vérification des paramètres et gestion des erreurs
	if (n < 0 || n > 50)
	{
		throw new ArgumentOutOfRangeException(nameof(n), "Le paramètre N doit être compris entre 0 et 50.");
	}

	// 2. Gestion des cas limites (Fibonacci(0) = 0, Fibonacci(1) = 1)
	if (n <= 1) return n;

	// 3. Implémentation efficace (Itérative)
	long a = 0; // Fibonacci(i-2)
	long b = 1; // Fibonacci(i-1)
	long resultat = 0;

	for (int i = 2; i <= n; i++)
	{
		resultat = a + b;
		a = b;        // On décale pour l'itération suivante
		b = resultat; // On met à jour la dernière valeur connue
	}

	return resultat;
}
//exercice4
using System;

namespace Ecommerce.Logic
{
	/// <summary>
	/// Fournit des outils de calcul pour le module de facturation.
	/// </summary>
	public class CalculateurPrix
	{
		/// <summary>
		/// Applique une remise sur un montant donné.
		/// </summary>
		/// <param name="montantInitial">Le montant brut avant remise.</param>
		/// <param name="pourcentageRemise">Le taux de remise (ex: 20 pour 20%).</param>
		/// <returns>Le montant net après application de la remise.</returns>
		/// <exception cref="ArgumentOutOfRangeException">
		/// Levée si le pourcentage n'est pas compris entre 0 et 100 
		/// ou si le montant initial est négatif.
		/// </exception>
		public decimal CalculerRemise(decimal montantInitial, decimal pourcentageRemise)
		{
			// 1. Validation des règles métier (Guard Clauses)
			if (montantInitial < 0)
			{
				throw new ArgumentOutOfRangeException(nameof(montantInitial),
					"Le montant initial ne peut pas être inférieur à zéro.");
			}

			if (pourcentageRemise < 0m || pourcentageRemise > 100m)
			{
				throw new ArgumentOutOfRangeException(nameof(pourcentageRemise),
					"Le pourcentage de remise doit être compris entre 0 et 100.");
			}

			// 2. Calcul du montant de la réduction
			// Note : 'm' indique au compilateur que le nombre est un decimal
			decimal facteurReduction = pourcentageRemise / 100m;
			decimal montantReduit = montantInitial * (1m - facteurReduction);

			// 3. Arrondi bancaire standard (MidpointRounding.AwayFromZero)
			// Essentiel pour la conformité comptable
			return Math.Round(montantReduit, 2, MidpointRounding.AwayFromZero);
		}
	}
}
//exercice5
//L'impact du point-virgule ;
//En C#, un point-virgule placé immédiatement après la condition d'un if est considéré comme une instruction vide.

//Cela signifie que ton if ne contrôle plus le bloc de code { ... } qui le suit. Au lieu de cela, il exécute cette instruction vide, puis le programme continue naturellement vers l'instruction suivante (ton bloc entre accolades), quel que soit le résultat de la condition.
// Version corrigée et simplifiée
public bool PeutVendre(int stock, int quantiteCommandee) => stock >= quantiteCommandee;
//voila la correction de l'erreur 