using UnityEngine;

public class DontDestroy : MonoBehaviour
{
    void Awake()
    {
        int numberOfInstaces = FindObjectsByType<DontDestroy>().Length;

        if(numberOfInstaces > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(this);
        }
    }

    public void DestroyGameObject()
    {
        Destroy(gameObject);
    }
}
