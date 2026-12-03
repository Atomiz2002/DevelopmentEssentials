using System;
using System.Reflection;
using UnityEngine;
using static System.Attribute;

namespace DevelopmentEssentials.Attributes {

    public static class GetAttribute {

        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        public static Color Color(object type, string name) => FieldAttribute<ColoredAttribute>(type, name)?.Color ?? UnityEngine.Color.magenta;

        public static T FieldAttribute<T>(object type, string name) where T : Attribute {
            if (type == null || string.IsNullOrEmpty(name))
                return null;

            MemberInfo member = type.GetType().GetField(name, Flags);

            if (member == null || GetCustomAttribute(member, typeof(T)) is not T attribute)
                return null;

            return attribute;
        }

        public static T PropertyAttribute<T>(object type, string name) where T : Attribute {
            if (type == null || string.IsNullOrEmpty(name))
                return null;

            MemberInfo member = type.GetType().GetProperty(name, Flags);

            if (member == null || GetCustomAttribute(member, typeof(T)) is not T attribute)
                return null;

            return attribute;
        }

    }

}