using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Bodypart
{
    public string id;
    public string name;
    public string displayName;
    public string discription;
    public bool isCore;
    public bool encased;//If it is inside the parent, instead of attached
    public Bodypart parent;
    public List<Bodypart> children = new List<Bodypart>();

    public float maxHealth;
    public float health;
    public Protection protection;

    //per second
    public Dictionary<Resource, float> gathering = new Dictionary<Resource, float>();
    public Dictionary<Resource, float> excreting = new Dictionary<Resource, float>();

    public Dictionary<Resource, float> consumtion = new Dictionary<Resource, float>();
    public Dictionary<Resource, float> production = new Dictionary<Resource, float>();

    public Dictionary<Resource, float> storage = new Dictionary<Resource, float>();
    public Dictionary<Resource, float> sharedStorage = new Dictionary<Resource, float>();

    public List<Injury> injuries = new List<Injury>();
}
[Serializable]
public class Protection
{
    public float physicalArmor;
    public float physicalProtection;
    //(...)
}
[Serializable]
public class Injury
{
    public string injuryName;
    public string discription;
    public float severity;
}
public class Entity
{
    //Name
    public string fullName;
    public string callName;
    public string formalName;

    //Age
    public int visualAge;
    public int awareAge;
    public int chronologicalAge;
    public List<int> gorthStages = new List<int>();//infant => adult

    //Bodyparts
    public Bodypart core;
}