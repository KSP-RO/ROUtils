using System;
using System.Collections.Generic;
using KSPCommunityFixes.Modding;
using UnityEngine;

namespace ROUtils.DataTypes
{
    public abstract class PersistenceHelper
    {
        protected static readonly Dictionary<string, Type> _TypeCache = new Dictionary<string, Type>();

        protected const int VERSION = 3;

        /// <summary>
        /// Reads the format version of saved data. Nodes without a version value are version 1.
        /// </summary>
        /// <param name="node"></param>
        /// <returns></returns>
        protected static int ReadVersion(ConfigNode node)
        {
            int version = 1;
            node.TryGetValue("version", ref version);

            // Older releases wrote 0 by mistake when saving version 3 data.
            return version == 0 ? 3 : version;
        }

        /// <summary>
        /// Returns a type from a type name (fully qualified name preferred).
        /// If the type can't be found or the baseType isn't assignable from the found type,
        /// the base type is used. Successfully found types are cached.
        /// </summary>
        /// <param name="typeName"></param>
        /// <param name="baseType"></param>
        /// <returns></returns>
        public static Type GetTypeFromString(string typeName, Type baseType)
        {
            if (!_TypeCache.TryGetValue(typeName, out var cachedType))
            {
                cachedType = HarmonyLib.AccessTools.TypeByName(typeName);
                _TypeCache[typeName] = cachedType;
            }

            if (cachedType != null && baseType.IsAssignableFrom(cachedType))
                return cachedType;

            return baseType;
        }
    }

    public abstract class CollectionPersistence<T> : PersistenceHelper, IConfigNode
    {
        protected static readonly Type _Type = typeof(T);

        protected ICollection<T> _coll;

        public CollectionPersistence(ICollection<T> coll) { _coll = coll; }

        public abstract void Load(ConfigNode node);

        public abstract void Save(ConfigNode node);
    }

    public class CollectionPersistenceNode<T> : CollectionPersistence<T> where T : IConfigNode
    {
        protected static readonly string _TypeName = typeof(T).Name;

        public CollectionPersistenceNode(ICollection<T> coll) : base(coll) { }

        public override void Load(ConfigNode node)
        {
            _coll.Clear();
            int version = ReadVersion(node);

            foreach (ConfigNode n in node.nodes)
            {
                T item;
                if (version == 1 || n.name == "ITEM" || n.name == _TypeName)
                {
                    item = Activator.CreateInstance<T>();
                }
                else
                {
                    item = (T)Activator.CreateInstance(GetTypeFromString(n.name, _Type));
                }
                item.Load(n);
                _coll.Add(item);
            }
        }

        public override void Save(ConfigNode node)
        {
            node.AddValue("version", VERSION);
            foreach (var item in _coll)
            {
                var type = item.GetType();
                ConfigNode n = new ConfigNode(type == _Type ? _TypeName : type.FullName);
                item.Save(n);
                node.AddNode(n);
            }
        }
    }

    public class CollectionPersistenceParseable<T> : CollectionPersistence<T> where T : class
    {
        private enum ParseableType
        {
            INVALID,
            ProtoCrewMember,
        }

        private static ParseableType GetParseableType()
        {
            if (_Type == typeof(ProtoCrewMember))
                return ParseableType.ProtoCrewMember;

            return ParseableType.INVALID;
        }

        private static readonly ParseableType _ParseType = GetParseableType();

        public CollectionPersistenceParseable(ICollection<T> coll) : base(coll) { }

        private T FromValue(ConfigNode.Value v)
        {
            switch (_ParseType)
            {
                case ParseableType.ProtoCrewMember:
                    return HighLogic.CurrentGame.CrewRoster[v.value] as T;
            }

            return null;
        }

        private ConfigNode.Value ToValue(T item)
        {
            switch (_ParseType)
            {
                case ParseableType.ProtoCrewMember:
                    return new ConfigNode.Value("item", item.ToString());
            }

            return null;
        }

        public override void Load(ConfigNode node)
        {
            _coll.Clear();
            foreach (ConfigNode.Value v in node.values)
            {
                T item = FromValue(v);
                if (item != null)
                    _coll.Add(item);
            }
        }

        public override void Save(ConfigNode node)
        {
            foreach (var item in _coll)
            {
                var v = ToValue(item);
                if (v != null)
                    node.values.Add(v);
            }
        }
    }

    /// <summary>
    /// NOTE: This does not have constraints because string is supported
    /// but string is not a valuetype
    /// </summary>
    public class CollectionPersistenceValueType<T> : CollectionPersistence<T>
    {
        protected static readonly DataType _DataType = FieldData.ValueDataType(_Type);

        public CollectionPersistenceValueType(ICollection<T> coll) : base(coll) { }

        public override void Load(ConfigNode node)
        {
            _coll.Clear();
            foreach (ConfigNode.Value v in node.values)
            {
                T item = (T)FieldData.ReadValue(v.value, _DataType, _Type);
                _coll.Add(item);
            }
        }

        public override void Save(ConfigNode node)
        {
            foreach (var item in _coll)
            {
                string value = FieldData.WriteValue(item, _DataType);
                node.AddValue("item", value);
            }
        }
    }
}
