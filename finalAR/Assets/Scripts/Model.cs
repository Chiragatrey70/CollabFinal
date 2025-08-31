using UnityEngine;

// This line allows us to create instances of this object from the Assets menu.
[CreateAssetMenu(fileName = "New Model", menuName = "AR Model")]
public class Model : ScriptableObject
{
    public GameObject modelPrefab;
    public Sprite modelIcon;
}