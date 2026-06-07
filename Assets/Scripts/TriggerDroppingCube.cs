using UnityEngine;

public class TriggerDroppingCube : MonoBehaviour
{

    [SerializeField] GameObject droppingCube;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger entered");
        if (other.gameObject.tag == "Player")
        {
            Dropper dropper = droppingCube.GetComponent<Dropper>();
            dropper.ActivateDropper();
        }
    }
}
