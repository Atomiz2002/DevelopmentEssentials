#if UNITY_EDITOR && !SIMULATE_BUILD
using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;
#if DEVELOPMENT_ESSENTIALS_RUNTIME_NEWTONSOFT_JSON
using Newtonsoft.Json;
#endif

namespace DevelopmentEssentials.Extensions.CS {

    public static class CopyPasteExtensions {

        public static T CopyObjToClipboard<T>(this T t) {
            try {
#if UNITY_EDITOR_WIN
                if (t is Texture2D t2d) {
                    t2d.CopyTextureToClipboard();
                    if (t is ICopyable texCopyable)
                        texCopyable.OnCopy(EditorGUIUtility.systemCopyBuffer);

                    return t;
                }
#endif

#if DEVELOPMENT_ESSENTIALS_RUNTIME_NEWTONSOFT_JSON
                EditorGUIUtility.systemCopyBuffer = t is Object obj
                    ? EditorJsonUtility.ToJson(obj, true)
                    : JsonConvert.SerializeObject(t, Formatting.Indented, new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
#else
                EditorGUIUtility.systemCopyBuffer = t is Object obj ? EditorJsonUtility.ToJson(obj, true) : JsonUtility.ToJson(t, true);
#endif

                if (t is ICopyable copyable)
                    copyable.OnCopy(EditorGUIUtility.systemCopyBuffer);
            }
            catch (Exception e) {
                Debug.LogException(e);
            }

            return t;
        }

        /// Value types are returned as a new value: use the result (<c>v = v.PasteObjFromClipboard()</c>).
        public static T PasteObjFromClipboard<T>(this T t) {
            string json = EditorGUIUtility.systemCopyBuffer;

            if (string.IsNullOrWhiteSpace(json))
                return t;

            try {
                if (t is Object obj) {
                    Undo.RecordObject(obj, "Paste From Clipboard");
                    EditorJsonUtility.FromJsonOverwrite(json, obj);
                    EditorUtility.SetDirty(obj);
                }
                else if (t == null || typeof(T).IsValueType) {
#if DEVELOPMENT_ESSENTIALS_RUNTIME_NEWTONSOFT_JSON
                    t = JsonConvert.DeserializeObject<T>(json);
#else
                    t = JsonUtility.FromJson<T>(json);
#endif
                }
                else {
#if DEVELOPMENT_ESSENTIALS_RUNTIME_NEWTONSOFT_JSON
                    JsonConvert.PopulateObject(json, t);
#else
                    JsonUtility.FromJsonOverwrite(json, t);
#endif
                }

                if (t is ICopyable copyable)
                    copyable.OnPaste();
            }
            catch (Exception e) {
                Debug.LogError($"Clipboard doesn't contain a valid {typeof(T).Name}:\n{e.Message}");
            }

            return t;
        }

    }

}
#endif
