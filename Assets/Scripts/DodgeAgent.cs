using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using TMPro;

public class DodgeAgent : Agent
{
    public float moveSpeed = 6f;
    public float arenaHalfWidth = 6f;
    public Transform blockTracker;
    public GameObject cam;

    Rigidbody rb;
    public Animator anim;
    private float timer=0;
    public TextMeshProUGUI txt;
    public override void Initialize()
    {
        rb = GetComponent<Rigidbody>();
    }

    public override void OnEpisodeBegin()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.localPosition = new Vector3(Random.Range(-arenaHalfWidth, arenaHalfWidth), 0.5f, 0f);
        timer = 0f;
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(transform.localPosition.x / arenaHalfWidth);

        if (blockTracker != null)
        {
            Vector3 rel = blockTracker.position - transform.position;
            sensor.AddObservation(rel.x / arenaHalfWidth);
            sensor.AddObservation(rel.y / 10f);
        }
        else
        {
            sensor.AddObservation(0f);
            sensor.AddObservation(0f);
        }
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        int a = actions.DiscreteActions[0]; // 0 left, 1 stay, 2 right
        float dir = (a == 0) ? -1f : (a == 2) ? 1f : 0f;
        if (a != 1)
        {
            anim.SetBool("moving", true);

        }
        else
        {
            anim.SetBool("moving", false);
        }
            Vector3 pos = transform.localPosition;
        pos.x = Mathf.Clamp(pos.x + dir * moveSpeed * Time.fixedDeltaTime, -arenaHalfWidth, arenaHalfWidth);
        transform.localPosition = pos;

        AddReward(0.01f); // survive reward
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var d = actionsOut.DiscreteActions;
        float h = Input.GetAxisRaw("Horizontal");
        if (h < -0.1f) d[0] = 0;      // left
        else if (h > 0.1f) d[0] = 2;  // right
        else d[0] = 1;               // stay
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Block"))
        {
            AddReward(-1f);
            EndEpisode();
        }
    }
    private void Update()
    {
        timer += Time.deltaTime;
        txt.text = "Survived Time: " + timer.ToString("F2");
      //  cam.transform.LookAt(transform.position);
     
    }
}