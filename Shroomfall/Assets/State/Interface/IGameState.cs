using Assets.Service.Enum;
using System;

namespace Assets.State.Interface
{
    public interface IGameState
    {
        GamePhase Phase { get; }
        GamePhase? PendingPhase { get; }
        bool IsLoading { get; }

        event Action<IGameState> OnRequestedNewScene;
        event Action<IGameState> OnChangedPhase;
        event Action<string> OnWorldLoaded;
    }
}
