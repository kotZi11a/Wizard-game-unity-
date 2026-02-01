using UnityEngine;

public class Fireball : MonoBehaviour
{
    [SerializeField] private float forcePower;
    private Rigidbody _rigidBody;
    void OnTriggerEnter(Collider collision)
    {
        // Начинаем отсчет при первом контакте
        if (collision.gameObject.tag == "Wood")
        {
            Debug.Log("Начало контакта");
            _rigidBody = collision.GetComponent<Rigidbody>();
            _rigidBody.AddForce(this.transform.forward * forcePower);
            Destroy(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }


}
