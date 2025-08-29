using UnityEngine;

[CreateAssetMenu(fileName = "ObstacleGrid", menuName = "Scriptable Objects/ObstacleGrid")]
public class ObstacleGrid : ScriptableObject
{
    public bool[] togglebool=new bool[100];//Creating a grid with 100 bool values eache representing the block

}
