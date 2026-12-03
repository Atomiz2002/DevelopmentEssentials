using System;
using System.Collections.Generic;
using DevelopmentEssentials.Extensions.Unity;
using UnityEngine;
using UnityEngine.Events;

namespace DevelopmentEssentials {

    [DisallowMultipleComponent]
    public abstract class SingletonBehaviour<T> : GeneralBehaviour where T : SingletonBehaviour<T> {

        /// Dont destroy on load new scene (applies to auto-created instances)
        protected virtual bool Global => true;

        private static T instance;

        /// Finds the scene instance or creates one. Never creates while the application is quitting
        /// (prevents leaked objects when something touches the singleton from OnDestroy/OnDisable during shutdown).
        public static T Instance {
            get {
                if (instance)
                    return instance;

                instance = FindFirstObjectByType<T>();

                if (instance || SingletonState.ApplicationQuitting)
                    return instance;

                instance = GameObjectExtensions.New<T>();

                if (instance.Global && Application.isPlaying)
                    DontDestroyOnLoad(instance.gameObject);

                return instance;
            }
        }

        public static bool HasInstance => instance;

        protected readonly UnityEvent OnInitializedEvent = new();

#if UNITY_EDITOR
        protected override void Reference() {
            base.Reference();
            SingletonUtils.EnsureSingleInstances();
        }
#endif

        protected virtual void OnInitialized() {}

        private void OnDestroy() {
            if (instance != this)
                return; // a destroyed duplicate must not clear the real instance

            instance = null;
            OnInitializedEvent.RemoveAllListeners();
        }

        public static class SingletonUtils {

#if UNITY_EDITOR
            internal static void EnsureSingleInstances() {
                Dictionary<Type, GameObject> existing = new();

                foreach (MonoBehaviour behaviour in FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                    if (behaviour && IsGenericBehaviour(behaviour, typeof(SingletonBehaviour<>), out Type type))
                        if (!existing.TryAdd(type, behaviour.gameObject))
                            Debug.LogError("Found duplicates for component "
                                           + $"<color={Color.cyan.ToHex()}>{type.Name}</color> in "
                                           + $"{existing[type].PathInHierarchy().Colored(Color.red)} and "
                                           + $"{behaviour.gameObject.PathInHierarchy().Colored(Color.red)} game objects");
            }

            private static bool IsGenericBehaviour(MonoBehaviour behaviour, Type genericType, out Type type) {
                Type baseType = behaviour.GetType();

                while (baseType != null && (!baseType.IsGenericType || baseType.GetGenericTypeDefinition() != genericType))
                    baseType = baseType.BaseType;

                type = baseType?.GetGenericArguments()[0];
                return type != null;
            }
#endif

        }

    }

    /// Non-generic: RuntimeInitializeOnLoadMethod isn't supported on generic types.
    internal static class SingletonState {

        public static bool ApplicationQuitting { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() {
            ApplicationQuitting  =  false;
            Application.quitting -= OnQuitting;
            Application.quitting += OnQuitting;
        }

        private static void OnQuitting() => ApplicationQuitting = true;

    }

}
