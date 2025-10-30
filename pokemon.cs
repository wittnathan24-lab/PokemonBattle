namespace Pokemonfiles;

public class Pokemon
{
    public string Name { get; private set; }
    public string Type { get; private set; }
    public int Hp { get; private set; }
    public int Dmg { get; private set; }
    public bool IsFainted => this.Hp <= 0;

    public Pokemon(string name, string type, int hp, int dmg)
    {
        this.Name = name;
        this.Type = type;
        this.Hp = hp;
        this.Dmg = dmg;
    }

    public void Attack(Pokemon target)
    {
        if (this.IsFainted)
        {
            Console.WriteLine($"{this.Name} est K.O. et ne peut pas attaquer !");
            return;
        }

        if (target.IsFainted)
        {
            Console.WriteLine($"{target.Name} est déjà K.O. !");
            return;
        }

        Console.WriteLine($"{this.Name} attaque {target.Name} !");

        target.TakeDamage(this.Dmg);
    }

    public void TakeDamage(int damageAmount)
    {
        this.Hp -= damageAmount;

        if (this.IsFainted)
        {
            this.Hp = 0; // Empêche les HP négatifs
            Console.WriteLine($"{this.Name} est K.O. !");
        }
        else
        {
            Console.WriteLine($"{this.Name} a {this.Hp} HP restants.");
        }
    }

    public void AfficherPokemon()
    {
        Console.WriteLine($"--- Fiche Pokémon ---");
        Console.WriteLine($"Type: {this.Type}");
        Console.WriteLine($"HP: {this.Hp}");
        Console.WriteLine($"Nom: {this.Name}");
        Console.WriteLine($"Dégâts: {this.Dmg}");
        Console.WriteLine($"---------------------");
    }
}