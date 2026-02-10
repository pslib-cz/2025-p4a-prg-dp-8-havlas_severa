using System;

namespace GameMissionSystem.Subsystems
{
    /// <summary>
    /// Subsystém pro zvukové efekty
    /// Dummy třída s vlastním stylem
    /// </summary>
    public class SoundEffectSystem
    {
        private bool isInitialized = false;

        public bool Initialize()
        {
            Console.WriteLine("[SoundEffectSystem] >>> Inicializace zvukového systému...");
            System.Threading.Thread.Sleep(150);
            isInitialized = true;
            Console.WriteLine("[SoundEffectSystem] >>> Zvukový systém připraven.");
            return isInitialized;
        }

        public void PlayBackgroundMusic(string musicTrack)
        {
            if (!isInitialized)
            {
                Console.WriteLine("[SoundEffectSystem] !!! Varování: Systém není inicializován!");
                return;
            }
            Console.WriteLine($"[SoundEffectSystem] Přehrávám hudbu: {musicTrack}");
        }

        public void EnableAmbientSounds()
        {
            Console.WriteLine("[SoundEffectSystem] Zapínám okolní zvuky prostředí...");
        }
    }
}
