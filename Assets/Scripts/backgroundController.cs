using UnityEngine;

public class backgroundController : MonoBehaviour
{
    [SerializeField] private float scrollSpeed = 0.5f;
    
    private Transform[] backgrounds;
    private float backgroundWidth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    { ;
        Debug.Log("starting background controller");
        backgrounds = new Transform[transform.childCount];
        for (var i = 0; i < transform.childCount; i++)
        {
            backgrounds[i] = transform.GetChild(i);
        }

        if (backgrounds.Length > 0)
        {
            var sr = backgrounds[0].GetComponent<SpriteRenderer>();
            backgroundWidth = sr.bounds.size.x;
        }
    }

    // Update is called once per frame
    void Update()
    {
        foreach (var background in backgrounds)
        {
            background.position += Vector3.left * scrollSpeed * Time.deltaTime;
            if (background.position.x <= -backgroundWidth)
            {
                Debug.LogWarning($"{backgroundWidth} {background.position.x}");
                background.position += Vector3.right * backgroundWidth * 2;
            }
        }
    }
}
