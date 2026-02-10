# Facade Pattern - Systém Herních Misí

## Použitý návrhový vzor
FACADE (Fasáda).

## Proč byl použit
Skrývá složitost více subsystémů za jedno jednoduché rozhraní, aby šlo spustit misi jedním voláním, ale zároveň umožňuje přímý přístup k subsystémům pro pokročilé použití.

## Struktura (stručně)
- Facade: GameMissionFacade sjednocuje volání.
- Subsystems: MapLoader, CharacterInitializer, InventoryChecker, SoundEffectSystem, HUDManager.
- Client: používá pouze fasádu nebo přímo subsystémy podle potřeby.
