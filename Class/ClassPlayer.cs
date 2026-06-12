using System;
using Souls.Class;
using Souls.Class.Under_Class;

namespace Souls.Class;

public class ClassPlayer
{
    //class 
    public Robber Robber { get; set; }//read
    public Swordsman Swordman { get; set; }
    public Pilgrim Pilgrim { get; set; } //read
    public Samurai Samurai { get; set; }
    
    //under class 
    public Hunter Hunter { get; set; }//read
    public Heavy_SM  Heavy_SM { get; set; }
    public Priest Priest { get; set; }
    public Mage Mage { get; set; }
}