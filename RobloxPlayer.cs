using UnityEngine;

public class RobloxPlayer : MonoBehaviour
{
    void Start()
    {
        // Head
        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Cube);
        head.transform.parent = transform;
        head.transform.localPosition = new Vector3(0, 1.5f, 0);
        head.transform.localScale = new Vector3(1, 1, 1);
        head.GetComponent<Renderer>().material.color = new Color(1f, 0.9f, 0.6f);

        // Body
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.transform.parent = transform;
        body.transform.localPosition = new Vector3(0, 0.5f, 0);
        body.transform.localScale = new Vector3(1.2f, 1.5f, 0.6f);
        body.GetComponent<Renderer>().material.color = Color.blue;

        // Left arm
        GameObject armL = GameObject.CreatePrimitive(PrimitiveType.Cube);
        armL.transform.parent = transform;
        armL.transform.localPosition = new Vector3(-0.9f, 0.7f, 0);
        armL.transform.localScale = new Vector3(0.4f, 1.2f, 0.4f);
        armL.GetComponent<Renderer>().material.color = new Color(1f, 0.9f, 0.6f);

        // Right arm
        GameObject armR = GameObject.CreatePrimitive(PrimitiveType.Cube);
        armR.transform.parent = transform;
        armR.transform.localPosition = new Vector3(0.9f, 0.7f, 0);
        armR.transform.localScale = new Vector3(0.4f, 1.2f, 0.4f);
        armR.GetComponent<Renderer>().material.color = new Color(1f, 0.9f, 0.6f);

        // Left leg
        GameObject legL = GameObject.CreatePrimitive(PrimitiveType.Cube);
        legL.transform.parent = transform;
        legL.transform.localPosition = new Vector3(-0.4f, -0.8f, 0);
        legL.transform.localScale = new Vector3(0.5f, 1.2f, 0.5f);
        legL.GetComponent<Renderer>().material.color = Color.black;

        // Right leg
        GameObject legR = GameObject.CreatePrimitive(PrimitiveType.Cube);
        legR.transform.parent = transform;
        legR.transform.localPosition = new Vector3(0.4f, -0.8f, 0);
        legR.transform.localScale = new Vector3(0.5f, 1.2f, 0.5f);
        legR.GetComponent<Renderer>().material.color = Color.black;
    }
}
