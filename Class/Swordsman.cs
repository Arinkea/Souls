namespace Souls.Class;

public class Swordsman
{
    
    public int Damage { get; set; }

    public Swordsman(int damage) 
    {
        Damage = damage;
        
        if (Damage < 0)
        {
            Damage = 0;
            Console.WriteLine("Miss");
        }
    }

}