using UnityEngine;
using UnityEngine.AI;

public class YBotAI : MonoBehaviour
{
    public GameObject goalPoint;
    public float pickupRange = 5f;

    private GameObject currentPickup;
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        // Check for nearby pickups
        Collider[] hits = Physics.OverlapSphere(transform.position, pickupRange, LayerMask.GetMask("Pickup"));
        if (hits.Length > 0)
        {
            currentPickup = hits[0].gameObject;
            MoveTo(currentPickup.transform.position);
        }
        else
        {
            currentPickup = null;
            MoveTo(goalPoint.transform.position);
        }
    }

    void MoveTo(Vector3 target)
    {
        if (agent != null)
            agent.SetDestination(target);
    }
}
