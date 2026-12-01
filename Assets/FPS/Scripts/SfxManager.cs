using UnityEngine;

public class SfxManager : MonoBehaviour
{
    private static SfxManager _instance;
    
    void Start()
    {
        if (_instance != null){           // Wenn es bereits ein Singleton gibt  
            Destroy(gameObject);             // Verabschiede dich.
            return;
        }

        _instance = this;                   //Ernenne dich selber zum Singleton.
        DontDestroyOnLoad(gameObject);
    }

    public static void PlaySound(string key, Vector3 at){
        //TODO
    }
}