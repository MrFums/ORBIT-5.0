using EFT;
using EFT.Interactive;
using HarmonyLib;

namespace Orbit;

// Private in 4.1's game, public in 5.0's: these read them under the same name.
internal static class GameFields
{
    private static readonly AccessTools.FieldRef<Player, IPlayer> Aggressor = AccessTools.FieldRefAccess<Player, IPlayer>("LastAggressor");
    private static readonly AccessTools.FieldRef<MovementContext, Player> MovementPlayer = AccessTools.FieldRefAccess<MovementContext, Player>("_player");
    private static readonly AccessTools.FieldRef<WorldInteractiveObject, WorldInteractiveObject.InteractionState> Interaction
        = AccessTools.FieldRefAccess<WorldInteractiveObject, WorldInteractiveObject.InteractionState>("_interaction");

    extension(Player player)
    {
        internal IPlayer LastAggressor => Aggressor(player);
    }

    extension(MovementContext context)
    {
        internal Player _player => MovementPlayer(context);
    }

    extension(WorldInteractiveObject door)
    {
        internal WorldInteractiveObject.InteractionState _interaction => Interaction(door);
    }

    extension(BotMover mover)
    {
        internal float MoveSpeed => mover.DestMoveSpeed;
    }
}
