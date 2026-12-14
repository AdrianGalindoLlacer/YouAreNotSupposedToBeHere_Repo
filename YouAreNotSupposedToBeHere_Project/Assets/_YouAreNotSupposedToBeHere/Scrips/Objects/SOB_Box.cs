using UnityEngine;

public class SOB_Box : MonoBehaviour
{
    [SerializeField] Transform place;
    [SerializeField] Transform origin;
    public void drop()
    {
        transform.position = origin.position;
    }
    public void pick()
    {
        transform.position = place.position;
    }
}
