using rpg_save_system.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace rpg_save_system.PlayerAndLogic
{
    internal class Player : IGameCharacter, ISaveable
    {
        public string Name { get; set; }
        public int Health { get; set; }
        public int Level { get; set; }

        public Player()
        {
            GetName();
            Health = 15;
            Level = 0;
            List<Item> Inventory = new List<Item>(); 
        }


        public void TakeDamage(int amount) { }
        public void LevelUp() { }
        public string ToJson() 
        {
            string file = null;
            return file;         
        }
        //string path = @"C:\Users\bryelle.kimball\source\repos\rpg save system\rpg save system\SaveFiles\Files.json";

        //string json = null;
        //    // something to put everything in a json

        //    return json;

        public void GetName()
        {
            Console.WriteLine("What is your name?");
            Name = Console.ReadLine() ?? "";
        }

    }
}
