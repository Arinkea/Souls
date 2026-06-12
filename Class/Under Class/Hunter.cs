namespace Souls.Class.Under_Class;

public class Hunter
{
    public int Damage { get; set; }
    public int MaxRange { get; set; }
    private int _range;

    public int Range
    {
        get { return _range;}

        set
        {
            _range = value;
            
            if ( _range > MaxRange)
            {
                _range = MaxRange;
                
                Console.WriteLine("Miss");
                
            }
            if ( Range < 5)
            {
                Range = 10;
                
                Console.WriteLine("Your damage is rweduced");
            }
        }
    }

    public Hunter(int maxrange, int range, int damage)
    {
        MaxRange = maxrange;
        Range = range;
        Damage = damage;
        
        if (Damage < 0)
        {
            Damage = 0;
            Console.WriteLine("Miss");
        }
    }
    
}