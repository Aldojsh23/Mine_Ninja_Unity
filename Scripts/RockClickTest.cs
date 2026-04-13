using UnityEngine;

public class RockClickTest : MonoBehaviour
{
    void OnMouseDown()
    {
        Debug.Log("Click directo en roca: " + gameObject.name);
        Rock rock = GetComponent<Rock>();
        if (rock != null) rock.ReceiveHit();
    }
}