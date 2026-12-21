using System;

class Game
{
    public interface IFlyable{
        void fly();
    }
    class Character
    {
        public virtual void Attack()
        {
            Console.WriteLine("Fight Started");
        }

        protected static bool isFlyable = true;
    }

    class Warrior : Character,IFlyable
    {
        public override void Attack()
        {
            Console.WriteLine("The character has attacked with fist");
        }

        public virtual void HasEnter()
        {
            Console.WriteLine("The warrior is out of the maze");
        }

        public virtual void fly(){
            Console.WriteLine("The warrior started flying");
        }
    }

    class Mage : Warrior
    {
        public override void HasEnter()
        {
            Console.WriteLine("The warrior has entered the maze");
            isFlyable = false;
        }
    }

    public static void Main()
    {
        Character c1 = new Character();
        Warrior w1 = new Warrior();
        Mage m1 = new Mage();

        c1.Attack();
        w1.Attack();
        w1.HasEnter();
        m1.HasEnter();
    }
}