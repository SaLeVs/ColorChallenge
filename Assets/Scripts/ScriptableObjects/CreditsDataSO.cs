using System;
using System.Collections.Generic;
using UnityEngine;

// Content of the credits screen. Edit the CreditsData asset in the Inspector to add or change entries.
[CreateAssetMenu(fileName = "CreditsData", menuName = "ScriptableObjects/UI/CreditsData")]
public class CreditsDataSO : ScriptableObject
{
    [Serializable]
    public class Entry
    {
        public string name;
        public string author;
        [TextArea] public string note;
    }

    [Serializable]
    public class Section
    {
        public string title;
        public List<Entry> entries = new List<Entry>();
    }

    public List<Section> sections = new List<Section>();
}
