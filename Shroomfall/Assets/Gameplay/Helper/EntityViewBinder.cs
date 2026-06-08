using Assets.Service;

namespace Assets.Gameplay.Helper
{
    public class EntityViewBinder
    {
        public EntityViewBinder(
            PlayerService playerService,
            EntityService entityService)
        {

        }

        public void Bind(
            EntityView view)
        {
            switch (view)
            {
                case PlayerLocalView local:
                    break;

                case PlayerView player:
                    break;

                case CreatureView creature:
                    break;

            }
        }

        public void Unbind(
            EntityView view)
        {
            switch (view)
            {
                case PlayerLocalView local:
                    break;

                case PlayerView player:
                    break;

                case CreatureView creature:
                    break;
            }
        }
    }
}