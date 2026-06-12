namespace Souls;

public class NLH
{
    public int MaxHp { get; set; }
    private int _hp;
    public int Hp
    {
        get {return _hp;}

        set
        {
            _hp = value;
            
            if (_hp > MaxHp)    
            {
                _hp = MaxHp;
                Console.WriteLine("WTF Bro");
            }
            if (Hp <= 0) 
            {
                Console.WriteLine("You Dead");
                Hp = 0;
            }
            
        }
    }
    
    public int MaxLevels { get; set; } 
    private int _lvl;
    public int Level
    {
        get {return _lvl;}
        set
        {
            _lvl = value;

            if (_lvl > MaxLevels) _lvl = MaxLevels;
            if (Level < 0) Level = 0;
        }
        
    }
    
    public string Name { get; set; }
    
    
    
}