using System;
using System.Globalization;
using Pokemonfiles;

class attack()
{
    
}

class Program
{x
    static void Main(string[] args)
    {
        Pokemon Rayquaza = new Pokemon("Rayquaza", "Air", 250, 34);
        Pokemon Hoho = new Pokemon("Hoho", "feu", 225, 38);
        Rayquaza.AfficherPokemon();
        Console.WriteLine("Versus");
        Hoho.AfficherPokemon();
    }
}