using Assets.Utility;
using Newtonsoft.Json;
using System;
using System.IO;
using UnityEngine;

namespace Assets.LocalStorage
{
    public static class UserProfileStorage
    {
        #region Attributes
        #endregion

        #region Properties
        #endregion

        #region Methods
        public static void Save(UserProfileDTO profile)
        {
            var json = JsonConvert.SerializeObject(profile, Formatting.Indented);

            File.WriteAllText(GetPath(), json);

            GameLogger.Info(Channel.Service,
                $"[UserProfileStorage] Saved → {GetPath()}");
        }

        public static UserProfileDTO Load()
        {
            if (!File.Exists(GetPath()))
                return null;

            var json = File.ReadAllText(GetPath());

            var data = JsonConvert.DeserializeObject<UserProfileDTO>(json);

            GameLogger.Info(Channel.Service,
                "[UserProfileStorage] Loaded profile");

            return data;
        }

        public static void Clear()
        {
            if (File.Exists(GetPath()))
                File.Delete(GetPath());

            GameLogger.Info(Channel.Service,
                "[UserProfileStorage] Cleared");
        }

        private static string GetPath()
        {
            return Path.Combine(Application.persistentDataPath, Configuration.USER_PROFILE_FILE_NAME);
        }
        #endregion
    }

    [Serializable]
    public class UserProfileDTO
    {
        public string PreferredLocale;
    }
}