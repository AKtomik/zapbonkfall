using UnityEngine;
using Unity.Netcode;

[RequireComponent(typeof(Camera))]
public class PovManager : MonoBehaviour
{
    public static PovManager Instance;

    private GameObject followed;

    Camera cam;

	void Awake()
	{
        Instance = this;
        cam = GetComponent<Camera>();
	}

	void Start()
    {
    }

    void Update()
    {
        if (followed)
        {
            transform.position = new Vector3(followed.transform.position.x, followed.transform.position.y, transform.position.z);
        }
    }

    public void Follow(GameObject followedObject)
    {
        followed = followedObject;
    }
}