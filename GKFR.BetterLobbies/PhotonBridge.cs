using System;
using System.Collections;
using System.Reflection;
using BepInEx.Bootstrap;

namespace GKFR.BetterLobbies
{
    /// <summary>
    /// Talks to Photon (the game's online service) and to the CC mod through reflection, so this mod compiles
    /// and runs without referencing the Photon DLLs or GKFR.CC. Every call is wrapped: a failure returns false / null.
    /// </summary>
    internal static class PhotonBridge
    {
        // Room property that carries the host's forced engine class. Other players that run this mod pick it up.
        public const string CcKey = "gkfr.cc";

        static Type networkType;

        static Type NetworkType
        {
            get
            {
                if (networkType == null)
                {
                    networkType = FindType("Photon.Pun.PhotonNetwork");
                }

                return networkType;
            }
        }

        static Type FindType(string fullName)
        {
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type type = assembly.GetType(fullName, false);
                if (type != null)
                {
                    return type;
                }
            }

            return null;
        }

        public static object CurrentRoom
        {
            get
            {
                try
                {
                    Type net = NetworkType;
                    PropertyInfo property = net != null ? net.GetProperty("CurrentRoom", BindingFlags.Public | BindingFlags.Static) : null;
                    return property != null ? property.GetValue(null, null) : null;
                }
                catch
                {
                    return null;
                }
            }
        }

        public static bool SetRoomMaxPlayers(int value)
        {
            try
            {
                object room = CurrentRoom;
                if (room == null)
                {
                    return false;
                }

                PropertyInfo property = room.GetType().GetProperty("MaxPlayers");
                if (property == null || !property.CanWrite)
                {
                    return false;
                }

                property.SetValue(room, Convert.ChangeType(value, property.PropertyType), null);
                return true;
            }
            catch (Exception ex)
            {
                Plugin.Log.LogWarning("Could not change the room's player limit: " + ex.Message);
                return false;
            }
        }

        public static int RoomMaxPlayers()
        {
            try
            {
                object room = CurrentRoom;
                if (room == null)
                {
                    return -1;
                }

                return Convert.ToInt32(room.GetType().GetProperty("MaxPlayers").GetValue(room, null));
            }
            catch
            {
                return -1;
            }
        }

        public static object GetRoomProperty(string key)
        {
            try
            {
                object room = CurrentRoom;
                if (room == null)
                {
                    return null;
                }

                var table = room.GetType().GetProperty("CustomProperties").GetValue(room, null) as IDictionary;
                return table != null && table.Contains(key) ? table[key] : null;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Sets a custom room property. Only the master client may do this; Photon then tells everyone.</summary>
        public static bool SetRoomProperty(string key, object value)
        {
            try
            {
                object room = CurrentRoom;
                if (room == null)
                {
                    return false;
                }

                Type roomType = room.GetType();
                object current = roomType.GetProperty("CustomProperties").GetValue(room, null);
                Type tableType = current.GetType();
                var table = (IDictionary)Activator.CreateInstance(tableType);
                table[key] = value;

                foreach (MethodInfo method in roomType.GetMethods())
                {
                    if (method.Name != "SetCustomProperties")
                    {
                        continue;
                    }

                    ParameterInfo[] parameters = method.GetParameters();
                    if (parameters.Length == 0 || parameters[0].ParameterType != tableType)
                    {
                        continue;
                    }

                    var args = new object[parameters.Length];
                    args[0] = table;
                    method.Invoke(room, args);
                    return true;
                }
            }
            catch (Exception ex)
            {
                Plugin.Log.LogWarning("Could not set the room property '" + key + "': " + ex.Message);
            }

            return false;
        }
    }

    /// <summary>The optional GKFR.CC mod: the lobby's engine class is applied through its public CubicCentimetres / Enabled properties.</summary>
    internal static class CcBridge
    {
        static bool saved;
        static int savedCc;
        static bool savedEnabled;

        static object Instance
        {
            get
            {
                try
                {
                    BepInEx.PluginInfo info;
                    if (Chainloader.PluginInfos.TryGetValue("gkfr.cc", out info) && info.Instance != null)
                    {
                        return info.Instance;
                    }
                }
                catch
                {
                }

                return null;
            }
        }

        public static bool Available
        {
            get { return Instance != null; }
        }

        /// <summary>Applies a lobby engine class, remembering the player's own settings so they can be restored.</summary>
        public static bool Force(int cc)
        {
            object cap = Instance;
            if (cap == null)
            {
                return false;
            }

            try
            {
                Type type = cap.GetType();
                PropertyInfo ccProperty = type.GetProperty("CubicCentimetres");
                PropertyInfo enabledProperty = type.GetProperty("Enabled");
                if (ccProperty == null || enabledProperty == null)
                {
                    return false;
                }

                if (!saved)
                {
                    savedCc = (int)ccProperty.GetValue(cap, null);
                    savedEnabled = (bool)enabledProperty.GetValue(cap, null);
                    saved = true;
                }

                enabledProperty.SetValue(cap, true, null);
                if ((int)ccProperty.GetValue(cap, null) != cc)
                {
                    ccProperty.SetValue(cap, cc, null);
                }

                return true;
            }
            catch (Exception ex)
            {
                Plugin.Log.LogWarning("Could not apply the lobby CC: " + ex.Message);
                return false;
            }
        }

        public static void Restore()
        {
            if (!saved)
            {
                return;
            }

            saved = false;
            object cap = Instance;
            if (cap == null)
            {
                return;
            }

            try
            {
                Type type = cap.GetType();
                type.GetProperty("CubicCentimetres").SetValue(cap, savedCc, null);
                type.GetProperty("Enabled").SetValue(cap, savedEnabled, null);
            }
            catch (Exception ex)
            {
                Plugin.Log.LogWarning("Could not restore your own CC: " + ex.Message);
            }
        }
    }
}
