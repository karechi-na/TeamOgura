using UnityEngine;

public class ChihiroDemoPlayerController : MonoBehaviour
{
    //[SerializeField] private GameObject player = null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            this.gameObject.transform.Translate(0.01f, 0.0f, 0.0f);
        }

        if (Input.GetKey(KeyCode.A))
        {
            this.gameObject.transform.Translate(0.0f, 0.0f, -0.01f);
        }
    }
}
