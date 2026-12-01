using System.Collections.Generic;
using UnityEngine;

public class SfxManager : MonoBehaviour
{
    private static SfxManager _instance;
    
    [SerializeField]
    private Dictionary<string, SFXClass> _classes;

    [SerializeField] private List<AudioSource> _sources = new(20);
    [SerializeField] private int _sourceIndex; 
    
    void Start()
    {
        if (_instance != null){           // Wenn es bereits ein Singleton gibt  
            Destroy(gameObject);             // Verabschiede dich.
            return;
        }

        _instance = this;                   //Ernenne dich selber zum Singleton.
        DontDestroyOnLoad(gameObject);
        GameObject dummySource = new GameObject();
        dummySource.AddComponent<AudioSource>();
        dummySource.name = "PoolAudioSource";
        for (int i = 0; i < _sources.Capacity; i++){
            GameObject newestSource = new GameObject();
            newestSource.AddComponent<AudioSource>();
            _sources.Add(Instantiate(dummySource, transform).GetComponent<AudioSource>());
        }
        
        var allClasses = Resources.LoadAll<SFXClass>("SFXClasses");
        foreach (var sfxClass in allClasses){
            _instance._classes[sfxClass.name] = sfxClass;
        }
    }

    public static void PlaySound(string key, Vector3 at){
        // Finde SFXClass mit dem Namen "key"
        if (_instance._classes.TryGetValue(key, out var sfxClass)){
            // Key ist das Äquivalent zum Index. Mit TryGetValue prüfen wir ob der key besetzt ist und gleichzeitig holen wir uns den Wert, wenn möglich.
            Debug.Log($"SfxClass\"{key}\" wurde gefunden.");

            AudioClip clip = sfxClass.GetClip();
            float pitch = sfxClass.GetPitch();

            AudioSource activeSource = _instance.GetSource();
            activeSource.pitch = pitch;
            activeSource.clip = clip;
            activeSource.transform.position = at;
            activeSource. Play();
        }
        else{
            Debug.LogWarning($"SFXclass\"{key}\" was not found!");
        }

        //TODO: finish this
    }

    private AudioSource GetSource(){
        AudioSource r = _sources[_sourceIndex];
        _sourceIndex ++;
        _sourceIndex %= _sources.Count;
        return r;
    }
}