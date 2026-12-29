using UnityEngine;

[CreateAssetMenu(fileName = "AnimHashes", menuName = "ScriptableObjects/Combat/AnimHashes", order = -1005)]
public class AnimHashesSO : ScriptableObject
{
    [field: SerializeField] public AnimHashes Value { get; private set; }

    private void OnValidate()
    {
        AnimHashes value = Value;
        value.RegenerateAllHashes();
        Value = value;
    }
}