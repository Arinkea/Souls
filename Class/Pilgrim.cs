using System.Security.Cryptography.X509Certificates;

namespace Souls.Class;

public class Pilgrim
{
    public int Damage { get; set;}
    
    public int MaxMana { get; set; }
    private int _mana;

    public int Mana
    {
        get { return _mana; }
        set 
        {
            _mana = value;

            if (_mana > MaxMana)
            {
                _mana = MaxMana;
                Console.WriteLine("WTF");
            }

            if (Mana < 0)
            {
                Mana = 0;
                Console.WriteLine("Low mana");
            }
            
        }
    }

    public Pilgrim(int damage, int mana, int maxmana)
    {
        Damage =  damage;
        MaxMana = maxmana;
        Mana = mana;
        
        if (Damage < 0)
        {
            Damage = 0;
            Console.WriteLine("Miss");
        }
    }
}