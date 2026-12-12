
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class NavigationTest : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform destination;

    [Header("Settings")]
    [SerializeField] private float startDelay = 2f;

    private NavMeshAgent agent;
    private bool navigationStarted;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        Invoke(nameof(StartNavigation), startDelay);
    }

    private void StartNavigation()
    {
        if (destination == null)
        {
            Debug.LogError("Destination not assigned.", this);
            return;
        }

        if (!agent.isOnNavMesh)
        {
            Debug.LogError("Agent is outside the NavMesh.", this);
            return;
        }

        NavMeshPath path = new NavMeshPath();

        bool pathFound = agent.CalculatePath(
            destination.position,
            path
        );

        if (!pathFound ||
            path.status != NavMeshPathStatus.PathComplete)
        {
            Debug.LogWarning(
                "No complete path to destination: " + path.status,
                this
            );

            return;
        }

        if (!agent.SetPath(path))
        {
            Debug.LogError("Unable to assign path.", this);
            return;
        }

        navigationStarted = true;

        Debug.Log("NPC navigation started.", this);
    }

    private void Update()
    {
        if (!navigationStarted || !agent.isOnNavMesh)
            return;

        if (agent.pathPending)
            return;

        if (agent.remainingDistance <= agent.stoppingDistance &&
            Vector3.Distance(transform.position,
                destination.position) <= agent.stoppingDistance + 0.1f &&
            agent.velocity.sqrMagnitude < 0.01f)
        {
            navigationStarted = false;

            Debug.Log("NPC reached the destination.", this);
        }
    }

    private void OnDrawGizmos()
    {
        if (destination != null)
        {
            Gizmos.color = Color.green;

            Gizmos.DrawWireSphere(
                destination.position,
                0.3f
            );
        }

        if (!Application.isPlaying ||
            agent == null ||
            !agent.isOnNavMesh ||
            !agent.hasPath)
            return;

        Vector3[] corners = agent.path.corners;

        Gizmos.color = Color.yellow;

        for (int i = 0; i < corners.Length - 1; i++)
        {
            Gizmos.DrawLine(
                corners[i],
                corners[i + 1]
            );
        }
    }
}

