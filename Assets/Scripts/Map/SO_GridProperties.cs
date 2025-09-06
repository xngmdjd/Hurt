using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "so_GridPropertes", menuName = "Scriptable Objects/Grid Properties")]

public class SO_GridProperties : ScriptableObject
{
    public SceneName sceneName;
    public int gridWidth;
    public int gridHeight;
    public int originX;
    public int originY;

    [SerializeField] public List<GridProperty> gridPropertyList;
}
