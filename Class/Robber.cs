namespace Souls.Class;

public class Robber
{
    public int Damage { get; set;}
    
    public Robber(int damage) 
    {
        Damage = damage;

        if (Damage < 0)
        {
            Damage = 0;
            Console.WriteLine("Miss");
        }
    }
}