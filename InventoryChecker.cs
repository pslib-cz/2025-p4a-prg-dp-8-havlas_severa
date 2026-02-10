using System;

namespace GameMissionSystem.Subsystems
{
    /// <summary>
    /// Subsystém pro kontrolu inventáře
    /// Dummy třída s odlišným způsobem hlášení chyb
    /// </summary>
    public class InventoryChecker
    {
        public int CheckInventoryStatus(int playerId)
        {
            Console.WriteLine($"[InventoryChecker] Kontrola inventáře hráče #{playerId}...");
            System.Threading.Thread.Sleep(100);
            
            // Vrací error kód: 0 = OK, -1 = chyba
            int errorCode = 0;
            
            if (errorCode == 0)
            {
                Console.WriteLine("[InventoryChecker] Inventář je v pořádku.");
            }
            else
            {
                Console.WriteLine("[InventoryChecker] ERROR: Problém s inventářem!");
            }
            
            return errorCode;
        }

        public void LoadDefaultItems()
        {
            Console.WriteLine("[InventoryChecker] Načítám výchozí předměty do inventáře...");
        }
    }
}
