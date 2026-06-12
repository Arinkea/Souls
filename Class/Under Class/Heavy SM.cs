namespace Souls.Class.Under_Class;

public class Heavy_SM
{
    public int Damage { get; set; }
    
    public Heavy_SM(int damage)
    {
        Damage = damage;

        if (Damage < 0)
        {
            Damage = 0;
            Console.WriteLine("Miss");
        }
    }
}