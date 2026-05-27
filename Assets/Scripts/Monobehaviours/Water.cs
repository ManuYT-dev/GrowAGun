using UnityEngine;

public class Water: BaseBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        other.GetComponent<CharacterController>().enabled = false;
        other.transform.position = new Vector3(243.6315f, 20.2f, 68.126f);
        other.GetComponent<CharacterController>().enabled = true;
    }
}
