using Assets.Utility;
using Contract.DTO.Identity;
using Newtonsoft.Json;
using System.IO;
using UnityEngine;

namespace Assets.LocalStorage
{
    public static class SecureStorage
    {
        #region Attributes
        #endregion

        #region Properties
        #endregion

        #region Methods
        public static void Save(TokenDTO token)
        {
            var json = JsonConvert.SerializeObject(token, Formatting.Indented);
            
            File.WriteAllText(GetPath(), json);

            GameLogger.Info(Channel.Service, $"[SecureStorage] Saved token → {GetPath()}");
        }

        public static TokenDTO Load()
        {
            if (!File.Exists(GetPath()))
                return null;

            var json = File.ReadAllText(GetPath());

            var token = JsonConvert.DeserializeObject<TokenDTO>(json);

            GameLogger.Info(Channel.Service, "[SecureStorage] Token loaded from disk");

            return token;
        }

        public static void Clear()
        {
            if (File.Exists(GetPath()))
                File.Delete(GetPath());

            GameLogger.Info(Channel.Service, "[SecureStorage] Token cleared");
        }

        private static string GetPath()
        {
            return Path.Combine(Application.persistentDataPath, Configuration.SECURE_FILE_NAME);
        }
        #endregion
    }
}