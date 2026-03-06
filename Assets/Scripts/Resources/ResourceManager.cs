using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Resource
{
    public string name;
}
public class ResourceManager : Singleton<ResourceManager>
{
    public Dictionary<string, Resource> resources = new Dictionary<string, Resource>();
    public void Instanciate()
    {
        var mfts = MFTManager.Instance.mfts;
        foreach (var mft in mfts)
        {
            if (mft.Key.Contains(".resource."))
            {
                var entries = mft.Value.entries;
                Resource res = new Resource
                {
                    name = entries["Name"][0]
                };
                string key = mft.Key.Replace(".resource.", ".");
                resources.Add(key, res);
                Debug.Log($"[ResourceManager] Added Resource: {res.name} | {key}.");
            }
        }
    }
}