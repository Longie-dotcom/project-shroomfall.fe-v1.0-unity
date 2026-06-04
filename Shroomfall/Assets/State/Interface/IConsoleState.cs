using System;

namespace Assets.State.Interface
{
    public interface IConsoleState
    {
        event Action<string> OnReceivedChat;
    }
}
