using UnityEngine;
[CreateAssetMenu(fileName = "SimpleRandomWWalkParameters_", menuName = "PCG/SimpleRandomWalkData")]
public class RandomWalkSO : ScriptableObject
{
    public int iterations = 10, walkLength = 10;
    public bool startRandomlyEachIteration = true;
}
