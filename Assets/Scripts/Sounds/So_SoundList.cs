using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName ="so_SoundList", menuName = "Scriptable Objects/Sounds/Sound List")]
public class So_SoundList : ScriptableObject
{
    [SerializeField]
    public List<SoundItem> soundDetails;
}
