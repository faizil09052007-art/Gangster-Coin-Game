using UnityEngine;
using UnityEngine.AI;

public class enemyAi : MonoBehaviour
{
    private NavMeshAgent agent;

    public GameObject player;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (player != null)
        {
            agent.SetDestination(player.transform.position);
        }
    }
}