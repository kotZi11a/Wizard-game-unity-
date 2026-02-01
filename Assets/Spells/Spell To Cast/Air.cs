using UnityEngine;

public class Air : MonoBehaviour
{
    [SerializeField] private float forcePower;
    private Rigidbody _rigidBody;
    void OnTriggerEnter(Collider collision)
    {
        // Начинаем отсчет при первом контакте
        if (collision.gameObject.tag == "Wood")
        {
            _rigidBody = collision.GetComponent<Rigidbody>();
            Debug.Log("Начало контакта");
        }
    }

    void OnTriggerStay(Collider collision)
    {
        if (collision.GetComponent<Rigidbody>() == _rigidBody && _rigidBody != null)
        {
            _rigidBody.AddForce(this.transform.forward * forcePower);
        }
    }

    void OnTriggerExit(Collider collision)
    {
        if (collision.GetComponent<Rigidbody>() == _rigidBody)
        {
            _rigidBody = null;
        }
    }
}
