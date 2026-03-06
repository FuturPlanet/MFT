using System.Collections.Generic;
using UnityEngine;

public class EntityManager : Singleton<EntityManager>
{
    public Dictionary<string, Bodypart> bodyparts = new Dictionary<string, Bodypart>();
    public Dictionary<string, BodyFile> bodies = new Dictionary<string, BodyFile>();
    public void Instanciate()
    {
        var mfts = MFTManager.Instance.mfts;
        foreach (var mft in mfts)
        {
            if (mft.Key.Contains(".bodypart."))
            {
                var entries = mft.Value.entries;
                Bodypart part = new Bodypart
                {
                    name = entries["Name"][0],
                    discription = entries["Discription"][0],
                    maxHealth = float.Parse(entries["Max Health"][0]),

                    gathering = GetResourceDic(entries["Gathering"]),
                    excreting = GetResourceDic(entries["Excreting"]),
                    consumtion = GetResourceDic(entries["Consumtion"]),
                    production = GetResourceDic(entries["Production"]),
                    storage = GetResourceDic(entries["Storage"]),
                    sharedStorage = GetResourceDic(entries["SharedStorage"])
                };

                string key = mft.Key.Replace(".bodypart.", ".");
                bodyparts.Add(key, part);
                Debug.Log($"[EntityManager] Added Bodypart: {part.name} | {key}.");
            }
        }

        bodies = BodyLoader.LoadAllBodies();
    }
    private static Dictionary<Resource, float> GetResourceDic(List<string> list)
    {
        Dictionary<Resource, float> result = new Dictionary<Resource, float>();

        for (int i = 0; i < list.Count; i += 2)
        {
            Resource key = ResourceManager.Instance.resources[list[i]];
            float value = float.Parse(list[i + 1]);
            result.Add(key, value);
        }

        return result;
    }
}