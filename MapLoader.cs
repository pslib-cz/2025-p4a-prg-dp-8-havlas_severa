using System;

namespace GameMissionSystem.Subsystems
{
    /// <summary>
    /// Subsystém pro načítání herní mapy
    /// Dummy třída s vlastním rozhraním
    /// </summary>
    public class MapLoader
    {
        public void LoadGameMap(string mapName)
        {
            Console.WriteLine($"[MapLoader] Načítání mapy: {mapName}...");
            // Simulace načítání
            System.Threading.Thread.Sleep(300);
            Console.WriteLine($"[MapLoader] Mapa '{mapName}' byla úspěšně načtena.");
        }

        public bool VerifyMapIntegrity(string mapName)
        {
            Console.WriteLine($"[MapLoader] Kontrola integrity mapy: {mapName}");
            return true;
        }
    }
}
