using rpg_save_system.PlayerAndLogic;
using System;
using System.Collections.Generic;
using System.Text;

namespace rpg_save_system.Interfaces
{
    public interface IGameCharacter
    {
        string Name { get; set; }
        int Health { get; set; }
        int Level { get; set; }

        List<Item> Inventory { get; set; }

        void TakeDamage(int amount);
        void LevelUp();
    }
}
