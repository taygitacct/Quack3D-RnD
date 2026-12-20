using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace SinglePlayerModMenu.Core
{
    public class DiscoveredVariable
    {
        public string Name;
        public Type ValueType;
        public FieldInfo Field;
        public PropertyInfo Property;

        public object GetValue(object target)
        {
            try
            {
                if (Field != null) return Field.GetValue(target);
                if (Property != null) return Property.GetValue(target, null);
            }
            catch
            {
                return null;
            }
            return null;
        }

        public void SetValue(object target, object value)
        {
            try
            {
                if (Field != null) Field.SetValue(target, value);
                else if (Property != null) Property.SetValue(target, value, null);
            }
            catch
            {
                // Ignore invalid/read-only mutations
            }
        }
    }

    public class DiscoveredTrigger
    {
        public string Name;
        public MethodInfo Method;
    }

    public static class SceneDiscovery
    {
        private static readonly HashSet<string> ExcludedMethods = new HashSet<string>(StringComparer.Ordinal)
        {
            "Awake", "Start", "Update", "FixedUpdate", "LateUpdate",
            "OnEnable", "OnDisable", "OnDestroy", "OnGUI",
            "Reset", "OnValidate", "OnApplicationQuit", "OnApplicationPause",
            "StopAllCoroutines", "CancelInvoke", "BroadcastMessage", "SendMessage",
            "SendMessageUpwards", "GetHashCode", "GetType", "ToString", "Equals",
        };

        public static List<MonoBehaviour> GetPlayerComponents()
        {
            var list = new List<MonoBehaviour>();
            if (GameRefs.PlayerObject == null)
            {
                return list;
            }

            var comps = GameRefs.PlayerObject.GetComponents<MonoBehaviour>();
            for (int i = 0; i < comps.Length; i++)
            {
                if (comps[i] != null)
                {
                    list.Add(comps[i]);
                }
            }
            return list;
        }

        public static List<DiscoveredVariable> GetEditableVariables(MonoBehaviour target)
        {
            var vars = new List<DiscoveredVariable>();
            if (target == null)
            {
                return vars;
            }

            Type type = target.GetType();
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public;

            var fields = type.GetFields(flags);
            for (int i = 0; i < fields.Length; i++)
            {
                FieldInfo fi = fields[i];
                if (fi.IsInitOnly || fi.IsLiteral) continue;
                if (!IsSupportedEditableType(fi.FieldType)) continue;
                vars.Add(new DiscoveredVariable { Name = fi.Name, ValueType = fi.FieldType, Field = fi });
            }

            var props = type.GetProperties(flags);
            for (int i = 0; i < props.Length; i++)
            {
                PropertyInfo pi = props[i];
                if (!pi.CanRead || !pi.CanWrite) continue;
                if (pi.GetIndexParameters().Length > 0) continue;
                if (!IsSupportedEditableType(pi.PropertyType)) continue;
                if (pi.Name == "enabled" || pi.Name == "name" || pi.Name == "tag" || pi.Name == "useGUILayout") continue;
                vars.Add(new DiscoveredVariable { Name = pi.Name, ValueType = pi.PropertyType, Property = pi });
            }

            return vars;
        }

        public static List<DiscoveredTrigger> GetSafeTriggers(MonoBehaviour target)
        {
            var triggers = new List<DiscoveredTrigger>();
            if (target == null)
            {
                return triggers;
            }

            Type type = target.GetType();
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly;
            var methods = type.GetMethods(flags);
            for (int i = 0; i < methods.Length; i++)
            {
                MethodInfo mi = methods[i];
                if (mi.IsSpecialName || mi.IsGenericMethod) continue;
                if (mi.ReturnType != typeof(void)) continue;
                if (mi.GetParameters().Length != 0) continue;
                if (ExcludedMethods.Contains(mi.Name)) continue;

                triggers.Add(new DiscoveredTrigger { Name = mi.Name, Method = mi });
            }

            return triggers;
        }

        public static ParticleSystem[] FindParticleEffects(int maxCount)
        {
            var all = UnityEngine.Object.FindObjectsOfType<ParticleSystem>();
            if (all.Length <= maxCount) return all;
            var trimmed = new ParticleSystem[maxCount];
            Array.Copy(all, trimmed, maxCount);
            return trimmed;
        }

        public static Animator[] FindAnimators(int maxCount)
        {
            var all = UnityEngine.Object.FindObjectsOfType<Animator>();
            if (all.Length <= maxCount) return all;
            var trimmed = new Animator[maxCount];
            Array.Copy(all, trimmed, maxCount);
            return trimmed;
        }

        public static AudioSource[] FindAudioSources(int maxCount)
        {
            var all = UnityEngine.Object.FindObjectsOfType<AudioSource>();
            if (all.Length <= maxCount) return all;
            var trimmed = new AudioSource[maxCount];
            Array.Copy(all, trimmed, maxCount);
            return trimmed;
        }

        private static bool IsSupportedEditableType(Type t)
        {
            return t == typeof(bool) || t == typeof(int) || t == typeof(float) || t == typeof(string);
        }
    }
}
