#if UNITY_EDITOR
using System.IO;
using System.Linq;
using DevelopmentEssentials.Extensions.CS;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DevelopmentEssentials {

    public static class EditorHelper {

        /// Loads the first asset of type <typeparamref name="T"/> or creates it at <paramref name="dir"/>/<paramref name="name"/>.asset
        public static T InstanceSO<T>(ref T i, string dir = null, string name = null) where T : ScriptableObject {
            if (i)
                return i;

            i = FindSO<T>();
            if (i)
                return i;

            name ??= typeof(T).Name;
            dir  ??= Path.Combine(Application.dataPath, typeof(T).Name);

            string fullDir = Path.IsPathRooted(dir) ? dir : Path.GetFullPath(dir);
            Directory.CreateDirectory(fullDir);

            string assetPath = Path.Combine(fullDir, name + ".asset").RelativePath();
            AssetDatabase.CreateAsset(i = ScriptableObject.CreateInstance<T>(), assetPath);
            AssetDatabase.SaveAssets();

            return i;
        }

        /// The first existing asset of exactly type <typeparamref name="T"/> (no creation)
        public static T FindSO<T>() where T : ScriptableObject =>
            AssetDatabase.FindAssets($"t:{typeof(T).Name}")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => !string.IsNullOrEmpty(p))
                .Select(AssetDatabase.LoadAssetAtPath<T>)
                .FirstOrDefault(a => a && a.GetType() == typeof(T));

        public static void Properties(this Object o) {
            if (o)
                EditorUtility.OpenPropertyEditor(o);
        }

    }

}
#endif
