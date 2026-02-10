using System;
using GameMissionSystem;

namespace GameMissionSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            // Vytvoření instance fasády
            GameMissionFacade gameFacade = new GameMissionFacade();

            // ═══════════════════════════════════════════════════════════
            // BĚŽNÉ POUŽITÍ - Jednoduché spuštění mise
            // ═══════════════════════════════════════════════════════════
            Console.WriteLine("═══ BĚŽNÝ UŽIVATEL ═══\n");
            
            // Celá mise se spustí jedním příkazem!
            gameFacade.StartMission("Forest Battle", playerId: 1);

            Console.WriteLine("\n\n");
            System.Threading.Thread.Sleep(1000);

            // ═══════════════════════════════════════════════════════════
            // POKROČILÉ POUŽITÍ - Manuální ovládání subsystémů
            // ═══════════════════════════════════════════════════════════
            Console.WriteLine("═══ POKROČILÝ UŽIVATEL ═══\n");
            Console.WriteLine("Pokročilý uživatel může pracovat s jednotlivými subsystémy:");
            Console.WriteLine();

            // Přímý přístup k subsystémům přes fasádu
            gameFacade.MapLoader.LoadGameMap("Desert Arena");
            Console.WriteLine();

            gameFacade.CharacterInitializer.InitializePlayerCharacter(2, "Mage");
            Console.WriteLine();

            gameFacade.SoundSystem.Initialize();
            gameFacade.SoundSystem.PlayBackgroundMusic("epic_battle");
            Console.WriteLine();

            gameFacade.HUDManager.ActivateHUD(showHealth: true, showMinimap: false, showObjectives: true);
            Console.WriteLine();

            // ═══════════════════════════════════════════════════════════
            // Další ukázka - jiná mise
            // ═══════════════════════════════════════════════════════════
            Console.WriteLine("\n\n");
            System.Threading.Thread.Sleep(1000);
            
            Console.WriteLine("═══ DALŠÍ MISE ═══\n");
            gameFacade.StartMission("Castle Siege", playerId: 3);

            Console.WriteLine("\n\nStiskněte libovolnou klávesu pro ukončení...");
            Console.ReadKey();
        }
    }
}
