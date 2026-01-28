using UnityEngine;

public class VectorTestPlayer : MonoBehaviour
{
    public GameObject target;
    void Start()
    {
        
    }



    void Update()
    {
        Debug.DrawLine(transform.position, transform.position + transform.forward * 3, Color.yellow);

        Debug.DrawLine(transform.position, target.transform.position, Color.turquoise);

        Vector3 vecA = transform.forward;
        Vector3 vecB = (target.transform.position - transform.position).normalized;

        float dot = Vector3.Dot(vecA, vecB);

        string dir = dot < 0 ? "Back" : "Front";
        Debug.Log($"Dot: {dot}, Direction: {dir}");

        //float crossY = Vector3.Cross(vecA, vecB).y;
        //float crossX = Vector3.Cross(vecA, vecB).x;
        //Debug.Log($"Dot: {dot}, CrossX: {crossX}, CrossY: {crossY}");


    }

}
