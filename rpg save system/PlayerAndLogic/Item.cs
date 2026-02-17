using rpg_save_system.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace rpg_save_system.PlayerAndLogic
{
    public class Item : ISaveable
    {
        private string _Name;
        private string _Description;
        private int _AttackPower;
        private int _Defense;
        private int _Quantity;

        public string Name { get; set; }
        public string Description { get; set; }
        public int AttackPower { get; set; }
        public int Defense {  get; set; }
        public int Quantity { get; set; }

        public Item() { }

        public void DisplayStats()
        {
            Console.WriteLine($"The {Name}." +
                $"\n     Attack: {AttackPower}\n     Defense: {Defense}" +
                $"\n     {Description}");
        }

        public void FindItem()
        {
            Console.WriteLine("Congrats! You have found a new Item.");
            DisplayStats();
        }

         string ToJson() 
        {
            List<Item> inventory = new List<Item>();
            string json = JsonSerializer.Serialize(inventory);
            return json;
        }

    }

    public class TravelersSword : Item
    {
        public TravelersSword() 
        { 
            Name = "Traveler's Sword";
            Description = "A sword used commonly by travelers. It is decent, but medium quality.";
            AttackPower = 5;
            Defense = 1;
            Quantity = 1;
        }

    }
    public class KnightsSword : Item
    {
        public KnightsSword()
        {
            Name = "Knight's Sword";
            Description = "A sword used by valiant knights. It is well made, and high quality.";
            AttackPower = 20;
            Defense = 5;
            Quantity = 5;
        }
    }
    public class TravelersShield : Item
    {
        public TravelersShield()
        {
            Name = "Traveler's Shield";
            Description = "A shield used by travelers. It is light weight, and medium quality.";
            AttackPower = 0;
            Defense = 5;
            Quantity = 1;
        }
    }
    public class KnightsArmor : Item
    {
        public KnightsArmor()
        {
            Name = "Knight's Armor";
            Description = "Armor used by valient knights. It is heavy, but high quality.";
            AttackPower = 0;
            Defense = 20;
            Quantity = 1;
        }
    }

    public class AttackPotion : Item
    {
        public AttackPotion()
        {
            Name = "Potion of Attack";
            Description = "Permanently Strengthens your muscles and increases your attack power.";
            AttackPower = 15;
            Defense = 0;
            Quantity = 1;
        }
    }
    public class SomethingPotion : Item
    {
        public SomethingPotion()
        {
            Name = "Potion of Something";
            Description = "Nobody knows what this potion does. It seems helpful though.";
            AttackPower = 3;
            Defense = 3;
            Quantity = 3;
        }
    }
}
