using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
public class SteeringAgent : MonoBehaviour
{
    [Header("Movement")]
    public float maxSpeed = 5f;
    public float maxForce = 10f; // Limit how "fast" we can change direction(turning radius)
    [Header("Arrive")]
    public float slowingRadius = 4f;
    [Header("Separation")]
    public float separationRadius = 5f;
    public float separationStrength = 5f;
    [Header("Weights")]
    public float arriveWeight = 1f;
    public float separationWeight = 1f;
    [Header("Debug")]
    public bool drawDebug = true;
    private Vector3 velocity = Vector3.zero;
    // Optional target for Seek / Arrive
    public Transform target;
    // Static list so agents can find each other
    public static List<SteeringAgent> allAgents = new
    List<SteeringAgent>();

    private void Start()
    {
        target = GameObject.Find("Target").transform;
    }
    private void OnEnable()
    {
        allAgents.Add(this);
    }
    private void OnDisable()
    {
        allAgents.Remove(this);
    }
    void Update()
    {

        Vector3 steering = Vector3.zero;
        if (target != null)
            steering += Arrive(target.position, slowingRadius) * arriveWeight;
        if (allAgents.Count > 1)
            steering += Separation(separationRadius, separationStrength) * separationWeight;

        steering = Vector3.ClampMagnitude(steering, maxForce);
        velocity += steering * Time.deltaTime;
        velocity = Vector3.ClampMagnitude(velocity, maxSpeed);
        transform.position += velocity * Time.deltaTime;
        if (velocity.sqrMagnitude > 0.0001f)
            transform.forward = velocity.normalized;
        transform.rotation = Quaternion.identity;
        transform.position = new Vector3(transform.position.x, 3f, transform.position.z);

    }
    // -- BEHAVIOUR STUBS --
    public Vector3 Seek(Vector3 targetPos) 
    { 
        Vector3 toTarget = targetPos - transform.position;
        if (Mathf.Approximately(toTarget.sqrMagnitude, 0f))
            return Vector3.zero;
        Vector3 desired = toTarget.normalized * maxSpeed;
        return desired - velocity;
    }
    public Vector3 Arrive(Vector3 targetPos, float slowRadius)
    {
        Vector3 toTarget = targetPos - transform.position;
        float dist = toTarget.magnitude;
        if (Mathf.Approximately(dist, 0f))
            return Vector3.zero;
        float desiredSpeed = maxSpeed;
        if (dist < slowingRadius)
            desiredSpeed = maxSpeed * (dist / slowingRadius);
        Vector3 desired = toTarget.normalized * desiredSpeed;
        return desired - velocity;

    }
    public Vector3 Separation(float radius, float strength)
    {
        if (allAgents.Count <= 1)
            return Vector3.zero;
        Vector3 desired = Vector3.zero;
        float distBetween = 0f;
        int count = 0;
        foreach (SteeringAgent other in allAgents)
            {
                if (other == this) continue;
            Vector3 toOther = other.transform.position - transform.position;
            if (toOther.magnitude < radius)
            {
                desired += -toOther.normalized * maxSpeed;
                distBetween += toOther.magnitude;
                count++;
            }
        }
        if (count == 0)
            return Vector3.zero;
        desired /= count;
        distBetween /= count;
        if (distBetween > radius)
            return Vector3.zero;
        else
            return (desired - velocity) * strength;
    }
    private void OnDrawGizmosSelected()
    {
        if (!drawDebug) return;
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, transform.position +
        velocity);
    }
}
