using Souls;
using System;

public class Program
{
    public static void Main(string[] args)
    {
        Random id = new Random(10);

        int idplayers = id.Next();

        NLH players1 = new NLH
        {
            MaxHp = 100,
            MaxLevels = 255,
            Hp = 100,
            Level = 1,
            Name = "Nima"
        };
        
        
        void damage(int Hp)
        {
            if (Hp == 100)
            {
                Console.WriteLine($"You are copletely healthy {Hp}");
            }
            
            else if(Hp <= 0)
            {
                Console.WriteLine($"You Dead {Hp}");
            }
        }
        
        damage(0);
    }
}
