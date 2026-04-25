using Core.Inputs;
using Core.Utilities;

namespace Games
{
    public class GameManager : MonoSingleton<GameManager>
    {
        protected override void OnSingletonInitialized()
        {
            base.OnSingletonInitialized();
            InputReader.Initialize();
        }
    }
}