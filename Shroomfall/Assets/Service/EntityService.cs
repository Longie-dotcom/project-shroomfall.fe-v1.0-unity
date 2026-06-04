using Assets.Core;
using Assets.Network.Interface.Command;
using Assets.Service.Interface;
using Assets.State;
using Assets.State.Interface;
using Contract.DTO.Game;
using Contract.DTO.Runtime;
using System;
using System.Threading.Tasks;

namespace Assets.Service
{
    public class EntityService : IService
    {
        #region Attributes
        private readonly EntityState entityState;
        #endregion

        #region Properties
        public bool IsInitialized { get; private set; } = false;
        public IEntityNetworkCommand EntityNetworkCommand { get; private set; }
        public IEntityState EntityState { get { return entityState; } }
        #endregion

        public EntityService()
        {
            entityState = new EntityState();
        }

        #region Methods
        public Task InitializeAsync()
        {
            IsInitialized = true;
            return Task.CompletedTask;
        }

        public Task ShutdownAsync()
        {
            return Task.CompletedTask;
        }

        public void BindNetworkCommand(IEntityNetworkCommand command)
        {
            EntityNetworkCommand = command;
        }

        public void UnloadEntitiesData()
        {
            entityState.UnloadEntitiesData();
        }

        public void OnEntityAdded(
            EntityRuntimeDTO dto)
        {
            CoroutineRunner.Instance.Schedule(() =>
                entityState.AddEntity(dto)
            );
        }

        public void OnEntityRemoved(
            string id)
        {
            CoroutineRunner.Instance.Schedule(() =>
                entityState.RemoveEntity(id)
            );
        }

        public void OnEntityMoved(
            EntityMovedDTO dto)
        {
            CoroutineRunner.Instance.Schedule(() => { 
                if (entityState.TryGetEntity(dto.EntityInstanceID, out var entity))
                {
                    entity.Position.X = dto.X;
                    entity.Position.Y = dto.Y;
                }
            });
        }

        public void OnPlayerAppearanceUpdated(
            PlayerAppearanceChangedDTO dto)
        {
            CoroutineRunner.Instance.Schedule(() => {
                if (entityState.TryGetEntity(dto.EntityInstanceID, out var entity))
                {
                    entity.Appearance = dto.Appearance;
                }
            });
        }
        #endregion
    }
}
