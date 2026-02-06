using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public GameObject player;
    private Vector3 offset = new Vector3(0, 1, -10);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnEnable()
    {
        EventManager.AddListener<PickupObjectEvent>(DoSomethoingOnEvent);
    }

    private void OnDisable()
    {
        EventManager.RemoveListener<PickupObjectEvent>(DoSomethoingOnEvent);
    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = player.transform.position + offset;
    }

    void DoSomethoingOnEvent(PickupObjectEvent evt)
    {
        
    }
}
