using Assets.Core;
using Assets.Network.Interface.Command;
using Assets.Service.Interface;
using Assets.State;
using Assets.State.Interface;
using Contract.DTO.Feature.Game.Response;
using Contract.DTO.Runtime.EntityDomain;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Service
{
    public class EntityService : IService
    {
        #region Attributes
        private readonly EntityState entityState;

        private IEntityNetworkCommand entityNetworkCommand;

        #endregion

        #region Properties
        public bool IsInitialized { get; private set; } = false;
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

        public void BindNetworkCommand(
            IEntityNetworkCommand command)
        {
            entityNetworkCommand = command;
        }

        public void UnloadEntitiesData()
        {
            entityState.UnloadEntitiesData();
        }

        public void LoadEntitiesData(
            IEnumerable<EntityInstanceDTO> entityList)
        {
            entityState.LoadEntitiesData(entityList);
        }

        #region Senders
        #endregion

        #region Receivers
        public void OnEntityAdded(
            EntitySpawnedDTO dto)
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

        public void OnEntityActed(
            EntityActedDTO dto)
        {
            CoroutineRunner.Instance.Schedule(() => {
                entityState.UpdateEntityPosition(
                    dto.EntityInstanceID,
                    new Vector2(dto.X, dto.Y),
                    dto.Direction,
                    dto.Action,
                    dto.UsedItemDefinitionID);
            });
        }

        public void OnPlayerAppearanceUpdated(
            EntityAppearanceChangedDTO dto)
        {
            CoroutineRunner.Instance.Schedule(() => {
                entityState.UpdateEntityAppearance(
                    dto.EntityInstanceID, 
                    dto.Appearance);
            });
        }
        #endregion
        #endregion
    }
}
