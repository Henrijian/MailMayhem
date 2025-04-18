using UnityEngine;
using UnityEngine.AI;

public class MoveTargetAround : MonoBehaviour
{
    NavMeshAgent agent;
    public GameObject[] targets;
    int targetIndx = -1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = this.GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        if (targets.Length == 0)
            return;
        // Debug.Log(agent.remainingDistance);
        Debug.Log(agent.hasPath);
        // Debug.Log(agent.remainingDistance);
        if (agent.remainingDistance > 10)
            return;
        targetIndx = (targetIndx + 1) % targets.Length;
        agent.SetDestination(targets[targetIndx].transform.position);
        Debug.Log(targetIndx);
    }
}
