using Assets.Service;
using Contract.DTO.Runtime;
using System;
using UnityEngine;

namespace Assets.Gameplay.Helper
{
    public class EntityViewFactory
    {
        #region Attributes
        private readonly PlayerService playerService;

        private readonly PlayerView playerPrefab;
        private readonly PlayerLocalView localPlayerPrefab;
        private readonly CreatureView creaturePrefab;
        private readonly EntityView entityPrefab;
        #endregion

        public EntityViewFactory(
            PlayerService playerService,
            PlayerView playerPrefab,
            PlayerLocalView localPlayerPrefab,
            CreatureView creaturePrefab,
            EntityView entityPrefab)
        {
            this.playerService = playerService;

            this.playerPrefab = playerPrefab;
            this.localPlayerPrefab = localPlayerPrefab;
            this.creaturePrefab = creaturePrefab;
            this.entityPrefab = entityPrefab;
        }

        public EntityView Create(
            EntityRuntimeDTO runtime)
        {
            return runtime switch
            {
                PlayerRuntimeDTO player => CreatePlayer(player),
                CreatureRuntimeDTO creature => CreateCreature(creature),
                _ => CreateEntity(runtime)
            };
        }

        private EntityView CreatePlayer(
            PlayerRuntimeDTO runtime)
        {
            bool isLocalPlayer = playerService.PlayerState.PlayerInstanceID == runtime.ID;

            var prefab = isLocalPlayer ? localPlayerPrefab : playerPrefab;

            if (isLocalPlayer) playerService.LoadPlayerData(runtime);

            var view = GameObject.Instantiate(prefab);

            view.Initialize(
                Guid.Parse(runtime.ID),
                new Vector2(
                    runtime.Position.X,
                    runtime.Position.Y));

            return view;
        }

        private EntityView CreateCreature(
            CreatureRuntimeDTO runtime)
        {
            var view = GameObject.Instantiate(creaturePrefab);

            view.Initialize(
                Guid.Parse(runtime.ID),
                new Vector2(
                    runtime.Position.X,
                    runtime.Position.Y));

            return view;
        }

        private EntityView CreateEntity(
            EntityRuntimeDTO runtime)
        {
            var view = GameObject.Instantiate(entityPrefab);

            view.Initialize(
                Guid.Parse(runtime.ID),
                new Vector2(
                    runtime.Position.X,
                    runtime.Position.Y));

            return view;
        }
    }
}