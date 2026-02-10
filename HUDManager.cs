using System;

namespace GameMissionSystem.Subsystems
{
    /// <summary>
    /// Subsystém pro správu HUD (Heads-Up Display)
    /// Dummy třída s jiným přístupem k parametrům
    /// </summary>
    public class HUDManager
    {
        public void ActivateHUD(bool showHealth = true, bool showMinimap = true, bool showObjectives = true)
        {
            Console.WriteLine("[HUDManager] ---> Aktivuji HUD...");
            
            if (showHealth)
                Console.WriteLine("[HUDManager] ---> Zobrazuji ukazatel zdraví");
            
            if (showMinimap)
                Console.WriteLine("[HUDManager] ---> Zobrazuji minimapu");
            
            if (showObjectives)
                Console.WriteLine("[HUDManager] ---> Zobrazuji cíle mise");
            
            System.Threading.Thread.Sleep(100);
            Console.WriteLine("[HUDManager] ---> HUD je aktivní.");
        }

        public void SetMissionTitle(string title)
        {
            Console.WriteLine($"[HUDManager] Nastavuji název mise: '{title}'");
        }
    }
}
