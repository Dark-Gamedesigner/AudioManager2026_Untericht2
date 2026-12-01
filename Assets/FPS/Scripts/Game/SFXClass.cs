using UnityEngine;

[CreateAssetMenu(fileName = "SFXClass", menuName = "Scriptable Objects/SFXClass")]
public class SFXClass : ScriptableObject
{
    public AudioClip[] Clips;
    [Range(0.1f, 3f)]
    public float _minimumPitch = 1;
    [Range(0.1f, 3f)]
    public float _maximumPitch = 1;

    public AudioClip GetClip(){
        if (Clips.Length == 0){
            Debug.Log($"SFXClass\"{this.name}\"has 0 clips!");
            return null;
        }

        int randomIndex = Random.Range(0, Clips.Length);
        return Clips[randomIndex];
    }

    public float GetPitch(){
        return Random.Range(_minimumPitch, _maximumPitch);
    }
}
