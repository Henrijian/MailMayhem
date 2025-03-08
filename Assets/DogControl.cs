using UnityEngine;
using UnityEngine.AI;


public enum DogState
{
    BREATHING = 0,
    WIGGLE_TAIL = 1,
    WALKING = 2,
    WALKING_2 = 3,
    RUNNING = 4,
    ANGRY = 6,
    SITTING = 7

}
public class DogsControl : MonoBehaviour
{
    Animator anim;
    NavMeshAgent agent;
    public DogState currentState;
    public GameObject targetObjectGroup;
    public int threshold = 10;
    Transform[] targets;
    int currTargetIndx = -1;

    public AudioClip barkClip;
    Collider targetPlayer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        targets = targetObjectGroup.GetComponentsInChildren<Transform>();
        setState(DogState.WIGGLE_TAIL);

        // targets = GameObject.FindGameObjectsWithTag("Collectable");
        // Debug.Log("HEREHREHREHRHERHEHRHE");
        Debug.Log(targets);
        ChangeTarget();
    }

    // Update is called once per frame
    void Update()
    {
        // if (agent && agent.remainingDistance < 1)
        // {
        //     // ChangeTarget();
        // }

        // if (Random.Range(0, 100) > 98)
        // {
        //     agent.ResetPath();
        //     currentState = DogState.ANGRY;
        // }

        if (targetPlayer)
        {
            if (agent.remainingDistance > threshold)
            {
                agent.ResetPath();
                ChangeTarget();
            }
            else if (agent.remainingDistance < 1)
            {
                makeBark();
                targetPlayer = null;
                ChangeTarget();

            }
            else
            {
                setState(DogState.RUNNING);
            }
        }

        else if (agent.remainingDistance < 1)
        {
            agent.ResetPath();
            setState(DogState.SITTING);

            if (Random.Range(0, 100) > 98)
            {
                ChangeTarget();
            }
        }

    }

    void setState(DogState newState)
    {
        if (newState == currentState) return;
        currentState = newState;
        anim.SetInteger("AnimationID", (int)newState);
    }

    void ChangeTarget()
    {
        if (targets.Length == 0) return;
        currTargetIndx = (currTargetIndx + 1) % targets.Length;
        agent.SetDestination(targets[currTargetIndx].transform.position);
        setState(DogState.RUNNING);
    }

    void makeBark()
    {
        if (barkClip)
        {
            AudioSource audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.clip = barkClip;
            audioSource.Play();
        }
    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.tag == "Player")
        {
            // give player a point
            agent.SetDestination(other.transform.position);
            targetPlayer = other;
            makeBark();
        }


    }
}
