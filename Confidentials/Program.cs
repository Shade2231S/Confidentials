using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Confidentials
{
    internal class Program
    {
        static int selfhealth = 20;
        static int ophealth = 100;
        static attacktype attack = attacktype.BodySlam;
        enum attacktype
        {
            Slap,
            WallySlap,
            Fisticuffs,
            Bite,
            RoundHouseKick,
            BodySlam
        }
        enum opstatus
        {

        }
        static void Main(string[] args)
        {
            
            switch (attack)
            {
                case attacktype.Slap:
                    DealDamageToOp(10);
                    break;
                case attacktype.WallySlap:
                    DealDamageToOp(20);
                    break;
                case attacktype.Fisticuffs:
                    DealDamageToOp(40);
                    break;
                case attacktype.Bite:
                    DealDamageToOp(45);
                    break;
                case attacktype.RoundHouseKick:
                    DealDamageToOp(75);
                    break;
                case attacktype.BodySlam:
                    DealDamageToOp(150);
                    break;
                default:
                    Console.WriteLine("attack is not posible");
                    break;
            }


        }

        static void DealDamageToOp(int amount)
        {
            Console.WriteLine($"Attack Type: " + attack);
            Console.ReadKey();
            Console.WriteLine($"Opposer heath was {ophealth}, They took {amount} damage");

            ophealth -= amount;

            Console.WriteLine($"Opposer health is now {ophealth}");
        }
    }  
}
