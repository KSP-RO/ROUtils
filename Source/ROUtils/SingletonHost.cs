using UnityEngine;
using System.Collections.Generic;
using System;

namespace ROUtils
{
    public abstract class HostedSingleton
    {
        protected MonoBehaviour _host = null;
        public MonoBehaviour Host => _host;

        [Obsolete("Shared by all HostedSingleton subclasses, so it holds whichever was created last. Declare a static Instance in the subclass instead.")]
        protected static HostedSingleton _instance = null;

        [Obsolete("Shared by all HostedSingleton subclasses, so it holds whichever was created last. Declare a static Instance in the subclass instead.")]
        public static HostedSingleton Instance => _instance;

        public HostedSingleton(SingletonHost host)
        {
            _host = host;
#pragma warning disable CS0618 // Still set for mods that use the obsolete Instance
            _instance = this;
#pragma warning restore CS0618
        }
        
        
        public virtual void Awake() { }

        public virtual void Start() { }

        [Obsolete("Will never actually get destroyed. Remove at a later date.")]
        public virtual void OnDestroy() { }
    }

    [KSPAddon(KSPAddon.Startup.MainMenu, true)]
    public class SingletonHost : MonoBehaviour
    {
        private List<HostedSingleton> _singletons = new List<HostedSingleton>();

        public void Awake()
        {
            DontDestroyOnLoad(this);

            Debug.Log("SingletonHost Awake - registering events and running processes");


            List <Type> singletonTypes = KSPUtils.GetAllLoadedTypes<HostedSingleton>();
            foreach (var t in singletonTypes)
            {
                try
                {
                    HostedSingleton s = (HostedSingleton)Activator.CreateInstance(t, new System.Object[] { this });
                    _singletons.Add(s);
                }
                catch (Exception e)
                {
                    Debug.LogError($"Exception creating {t.FullName}: {e}");
                }
            }
            string logstr = $"Found and added {_singletons.Count} singletons:";
            foreach (var s in _singletons)
                logstr += "\n" + s.GetType().FullName;
            Debug.Log(logstr);

            foreach (var s in _singletons)
            {
                try
                {
                    s.Awake();
                }
                catch (Exception e)
                {
                    Debug.LogError($"Exception awaking {s.GetType()}: {e}");
                }
            }
        }

        public void Start()
        {
            foreach (var s in _singletons)
            {
                try
                {
                    s.Start();
                }
                catch (Exception e)
                {
                    Debug.LogError($"Exception starting {s.GetType()}: {e}");
                }
            }
        }
    }
}
