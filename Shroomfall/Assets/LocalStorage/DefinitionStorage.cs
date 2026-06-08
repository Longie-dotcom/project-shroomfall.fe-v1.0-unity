using Assets.Utility;
using Contract.DTO.Design;
using Newtonsoft.Json;
using System.IO;
using UnityEngine;

namespace Assets.LocalStorage
{
    public static class DefinitionStorage
    {
        #region Attributes
        #endregion

        #region Properties
        #endregion

        #region Methods
        public static void Save(DefinitionSnapshotDTO snapshot)
        {
            var json = JsonConvert.SerializeObject(snapshot, Formatting.Indented);

            File.WriteAllText(GetPath(), json);

            GameLogger.Info(Channel.Service, $"[DefinitionStorage] Saved → {GetPath()}");
        }

        public static DefinitionSnapshotDTO Load()
        {
            if (!File.Exists(GetPath()))
                return null;

            var json = File.ReadAllText(GetPath());

            var data = JsonConvert.DeserializeObject<DefinitionSnapshotDTO>(json);

            GameLogger.Info(Channel.Service, "[DefinitionStorage] Loaded snapshot from disk");

            return data;
        }

        public static void Clear()
        {
            if (File.Exists(GetPath()))
                File.Delete(GetPath());

            GameLogger.Info(Channel.Service, "[DefinitionStorage] Cleared");
        }

        private static string GetPath()
        {
            return Path.Combine(Application.persistentDataPath, Configuration.DEFINITION_CACHE_FILE_NAME);
        }
        #endregion
    }
}