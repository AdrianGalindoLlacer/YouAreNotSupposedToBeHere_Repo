using UnityEngine;

public class ImpactBurstQuad : MonoBehaviour
{
    public float duration = 0.35f;
    public float towardCamera = 1.5f;

    Material material;
    Camera cam;
    float age;

    void Start()
    {
        material = GetComponent<Renderer>().material;
        material.SetFloat("_Progress", 0f);
        cam = Camera.main;
        if (cam != null) transform.position -= cam.transform.forward * towardCamera;
    }

    void LateUpdate()
    {
        if (cam != null) transform.rotation = cam.transform.rotation;
        age += Time.deltaTime;
        material.SetFloat("_Progress", age / duration);
        if (age >= duration) Destroy(gameObject);
    }

    void OnDestroy() => Destroy(material);
}
