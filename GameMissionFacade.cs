using System;
using GameMissionSystem.Subsystems;

namespace GameMissionSystem
{
    /// <summary>
    /// FACADE PATTERN
    /// Fasáda poskytující zjednodušené rozhraní pro spuštění herní mise.
    /// Zapouzdřuje složitost práce s více subsystémy.
    /// </summary>
    public class GameMissionFacade
    {
        // Reference na všechny subsystémy
        private readonly MapLoader mapLoader;
        private readonly CharacterInitializer characterInitializer;
        private readonly InventoryChecker inventoryChecker;
        private readonly SoundEffectSystem soundSystem;
        private readonly HUDManager hudManager;

        public GameMissionFacade()
        {
            // Inicializace všech subsystémů
            mapLoader = new MapLoader();
            characterInitializer = new CharacterInitializer();
            inventoryChecker = new InventoryChecker();
            soundSystem = new SoundEffectSystem();
            hudManager = new HUDManager();
        }

        /// <summary>
        /// Hlavní metoda fasády - spustí celou misi jedním příkazem
        /// </summary>
        public void StartMission(string missionName, int playerId = 1)
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine($"║  SPOUŠTÍM MISI: {missionName.ToUpper().PadRight(42)}║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
            Console.WriteLine();

            try
            {
                // 1. Načtení mapy
                mapLoader.LoadGameMap(missionName);
                mapLoader.VerifyMapIntegrity(missionName);
                Console.WriteLine();

                // 2. Inicializace postav
                characterInitializer.InitializePlayerCharacter(playerId, "Warrior");
                characterInitializer.SpawnNPCs(5);
                characterInitializer.SetupCharacterStats();
                Console.WriteLine();

                // 3. Kontrola inventáře
                int inventoryStatus = inventoryChecker.CheckInventoryStatus(playerId);
                if (inventoryStatus != 0)
                {
                    Console.WriteLine("Varování: Problém s inventářem, načítám výchozí...");
                    inventoryChecker.LoadDefaultItems();
                }
                Console.WriteLine();

                // 4. Zvukové efekty
                soundSystem.Initialize();
                soundSystem.PlayBackgroundMusic($"{missionName}_theme");
                soundSystem.EnableAmbientSounds();
                Console.WriteLine();

                // 5. Nastavení HUD
                hudManager.SetMissionTitle(missionName);
                hudManager.ActivateHUD(showHealth: true, showMinimap: true, showObjectives: true);
                Console.WriteLine();

                Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║  ✓ MISE ÚSPĚŠNĚ SPUŠTĚNA - HRA MŮŽE ZAČÍT!                ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[CHYBA] Mise se nepodařilo spustit: {ex.Message}");
            }
        }

        // Vlastnosti pro pokročilé uživatele - přímý přístup k subsystémům
        public MapLoader MapLoader => mapLoader;
        public CharacterInitializer CharacterInitializer => characterInitializer;
        public InventoryChecker InventoryChecker => inventoryChecker;
        public SoundEffectSystem SoundSystem => soundSystem;
        public HUDManager HUDManager => hudManager;
    }
}
