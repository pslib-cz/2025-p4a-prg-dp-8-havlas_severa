using System;

namespace GameMissionSystem.Subsystems
{
    /// <summary>
    /// Subsystém pro inicializaci postav
    /// Dummy třída s jiným názvoslovím metod
    /// </summary>
    public class CharacterInitializer
    {
        public void InitializePlayerCharacter(int playerId, string characterClass)
        {
            Console.WriteLine($"[CharacterInitializer] Inicializuji hráče #{playerId} jako {characterClass}...");
            System.Threading.Thread.Sleep(200);
            Console.WriteLine($"[CharacterInitializer] Hráč připraven.");
        }

        public void SpawnNPCs(int count)
        {
            Console.WriteLine($"[CharacterInitializer] Vytvářím {count} NPC postav...");
            System.Threading.Thread.Sleep(150);
            Console.WriteLine($"[CharacterInitializer] {count} NPC bylo vytvořeno.");
        }

        public void SetupCharacterStats()
        {
            Console.WriteLine("[CharacterInitializer] Nastavuji statistiky postav...");
        }
    }
}
