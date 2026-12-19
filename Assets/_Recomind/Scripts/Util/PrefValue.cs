using UnityEngine;

namespace _Recomind.Scripts.Util
{
    public static class PrefValue<T>
    {
        public static T Get(string key, T defaultValue = default)
        {
            if (!PlayerPrefs.HasKey(key)) return defaultValue;

            if (typeof(T) == typeof(int)) return (T)(object)PlayerPrefs.GetInt(key);
            if (typeof(T) == typeof(float)) return (T)(object)PlayerPrefs.GetFloat(key);
            if (typeof(T) == typeof(string)) return (T)(object)PlayerPrefs.GetString(key);
            if (typeof(T) == typeof(bool)) return (T)(object)(PlayerPrefs.GetInt(key) == 1);

            string json = PlayerPrefs.GetString(key);
            if (string.IsNullOrEmpty(json)) return defaultValue;

            try { return JsonUtility.FromJson<T>(json); }
            catch { return defaultValue; }
        }

        public static void Set(string key, T value)
        {
            if (typeof(T) == typeof(int)) PlayerPrefs.SetInt(key, (int)(object)value);
            else if (typeof(T) == typeof(float)) PlayerPrefs.SetFloat(key, (float)(object)value);
            else if (typeof(T) == typeof(string)) PlayerPrefs.SetString(key, (string)(object)value);
            else if (typeof(T) == typeof(bool)) PlayerPrefs.SetInt(key, (bool)(object)value ? 1 : 0);
            else PlayerPrefs.SetString(key, JsonUtility.ToJson(value));
        }

        public static bool Has(string key) => PlayerPrefs.HasKey(key);
        public static void Delete(string key) => PlayerPrefs.DeleteKey(key);
    }
}