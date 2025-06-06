using UnityEngine;

public class Singleton : MonoBehaviour
{
    public static Singleton instance;

    public bool retun  = false;

    public int nextTalkStart = 0;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
