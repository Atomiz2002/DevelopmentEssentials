using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using DevelopmentEssentials.Extensions.CS;
using DevelopmentEssentials.Extensions.Unity;
using DevelopmentEssentials.Extensions.Unity.ExtendedLogger;
using JetBrains.Annotations;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DevelopmentEssentials.Editor.Extensions.Unity {

    public static class AssetDatabaseExtensions {

#if UNITY_EDITOR

        public static string UnitifyPath(ref string path)  => path = path?.Replace("\\", "/");
        public static string UnitifyPath(this string path) => UnitifyPath(ref path);

        #region Assets

        public static string OpenAsset([CanBeNull] this string path, int line = 0, int column = 0, bool logError = true) {
            if (path.IsNullOrWhiteSpace()) {
                if (logError)
                    "Trying to open empty asset path".LogErr();

                return path;
            }

            UnitifyPath(ref path);

            string assetPath = path.Contains("Assets/") ? path.StartAt("Assets/") : path.Contains("Packages/") ? path.StartAt("Packages/") : null;
            Object asset     = assetPath == null ? null : assetPath.LoadAsset();

            if (asset && AssetDatabase.OpenAsset(asset, line, column))
                return path;

            // not an imported asset (or no importer opens it): open the file itself
            string fullPath = assetPath != null ? Path.GetFullPath(assetPath) : path;

            if (File.Exists(fullPath)) {
                InternalEditorUtility.OpenFileAtLineExternal(fullPath, line, column);
                return path;
            }

            if (logError)
                $"Failed to open: {path}".LogErr();

            return path;
        }

        public static GUID OpenAsset(this GUID guid, int line = 0, int column = 0) {
            Object asset = guid.LoadAssetByGUID();
            if (asset)
                AssetDatabase.OpenAsset(asset, line, column);

            return guid;
        }

        public static StackFrame OpenAsset([CanBeNull] this StackFrame frame, string path = null, int line = 0, int column = 0, bool logError = true) {
            if (frame != null) {
                path   = frame.GetFileName();
                line   = frame.GetFileLineNumber();
                column = frame.GetFileColumnNumber();
            }

            path.OpenAsset(line, column, logError);

            return frame;
        }

        [Pure]
        public static GUID PathToGUID(this string path) => AssetDatabase.GUIDFromAssetPath(path);

        [Pure]
        [CanBeNull]
        public static string GUIDToPath(this string guid) => AssetDatabase.GUIDToAssetPath(guid);

        [Pure]
        [CanBeNull]
        public static string GUIDToPath(this GUID guid) => AssetDatabase.GUIDToAssetPath(guid);

        [Pure]
        [CanBeNull]
        public static T LoadAssetByGUID<T>(this string guid) where T : Object => GUID.TryParse(guid, out GUID g) ? AssetDatabase.LoadAssetByGUID<T>(g) : null;

        [Pure]
        [CanBeNull]
        public static T LoadAssetByGUID<T>(this GUID guid) where T : Object => AssetDatabase.LoadAssetByGUID<T>(guid);

        [Pure]
        [CanBeNull]
        public static Object LoadAssetByGUID(this string guid) => guid.LoadAssetByGUID<Object>();

        [Pure]
        [CanBeNull]
        public static Object LoadAssetByGUID(this GUID guid) => AssetDatabase.LoadAssetByGUID<Object>(guid);

        [Pure]
        [CanBeNull]
        public static Object LoadAsset(this string path) => AssetDatabase.LoadMainAssetAtPath(path.UnitifyPath());

        [Pure]
        public static void LoadAsset<T>(this string assetPath, [CanBeNull] out T asset) where T : Object => asset = AssetDatabase.LoadAssetAtPath<T>(assetPath);

        [Pure]
        [CanBeNull]
        public static T LoadAsset<T>(this Object mainAsset) where T : Object => !mainAsset ? null : AssetDatabase.LoadAssetAtPath<T>(mainAsset.GetAssetPath());

        [Pure]
        [CanBeNull]
        public static IEnumerable<T> LoadSubAssets<T>(this Object mainAsset) where T : Object => AssetDatabase.LoadAllAssetRepresentationsAtPath(mainAsset.GetAssetPath()).Cast<T>();

        [Pure]
        [CanBeNull]
        public static IEnumerable<Object> LoadAllAssets(this Object mainAsset) => AssetDatabase.LoadAllAssetsAtPath(mainAsset.GetAssetPath());

        [Pure]
        [CanBeNull]
        public static T LoadAsset<T>(this string path) where T : Object => AssetDatabase.LoadAssetAtPath<T>(path.UnitifyPath());

        [Pure]
        [CanBeNull]
        public static T LoadAssetImporter<T>(this Object asset) where T : AssetImporter => !asset ? null : AssetImporter.GetAtPath(asset.GetAssetPath()) as T;

        [Pure]
        [CanBeNull]
        public static T LoadAssetImporter<T>(this string path) where T : AssetImporter => path.IsNullOrWhiteSpace() ? null : AssetImporter.GetAtPath(path.UnitifyPath()) as T;

        [Pure]
        public static bool TryLoadAsset<T>(this string path, out T asset) where T : Object => asset = path.LoadAsset<T>();

        [Pure]
        public static bool TryLoadAssetImporter<T>(this string path, out T asset) where T : AssetImporter => asset = path.LoadAssetImporter<T>();

        [Pure]
        public static IEnumerable<T> LoadAssets<T>(this string path) where T : Object => AssetDatabase.LoadAllAssetsAtPath(path.UnitifyPath()).OfType<T>();

        [Pure]
        [CanBeNull]
        public static string GetAssetPath(this Object asset) => AssetDatabase.GetAssetPath(asset);

        [Pure]
        public static GUID GetAssetGUID(this Object asset) => asset.GetAssetPath().PathToGUID();

        [Pure]
        [CanBeNull]
        public static T FindAsset<T>(params string[] folders) where T : Object => $"t:{typeof(T).Name}".FindAsset<T>(folders);

        [Pure]
        [CanBeNull]
        public static T FindAsset<T>(this string filter, params string[] folders) where T : Object => filter.FindAssetsGUIDs(folders).FirstOrDefault().LoadAssetByGUID<T>();

        [Pure]
        public static IEnumerable<T> FindAssets<T>(this Type type, params string[] folders) where T : Object =>
            $"t:{type.Name}".FindAssetsGUIDs(folders).Select(guid => guid.LoadAssetByGUID<T>());

        [Pure]
        public static IEnumerable<T> FindAssets<T>(params string[] folders) where T : Object =>
            $"t:{typeof(T).Name}".FindAssetsGUIDs(folders).Select(guid => guid.LoadAssetByGUID<T>());

        [Pure]
        public static IEnumerable<Object> FindAssets(this Type type, params string[] folders) =>
            $"t:{type.Name}".FindAssetsGUIDs(folders).Select(guid => guid.LoadAssetByGUID());

        [Pure]
        public static IEnumerable<T> FindAssets<T>(this string filter, params string[] folders) where T : Object =>
            filter.FindAssetsGUIDs(folders).Select(guid => guid.LoadAssetByGUID<T>());

        [Pure]
        public static string[] FindAssetsGUIDs(this string filter, params string[] folders) =>
            folders is { Length: > 0 } ? AssetDatabase.FindAssets(filter, folders) : AssetDatabase.FindAssets(filter);

        [Pure]
        public static T FindPrefab<T>() where T : Object => FindPrefabs<T>().FirstOrDefault();

        [Pure]
        public static IEnumerable<T> FindPrefabs<T>() where T : Object {
            foreach (string path in AssetDatabase.GetAllAssetPaths().Where(path => path.StartsWith("Assets") && path.EndsWith(".prefab")))
                if (path.TryLoadAsset(out T asset))
                    yield return asset;
        }

        #endregion

#endif

        [Pure]
        public static IEnumerable<TResult> ToNew<TResult>(this IEnumerable collection) where TResult : class =>
            collection.Cast<object>().Select(source => Activator.CreateInstance(typeof(TResult), source) as TResult);

    }

}