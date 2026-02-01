using UnityEngine;

public class Fire : MonoBehaviour
{
    private float fireTimer = 0f;
    private GameObject currentTarget;
    void OnTriggerEnter(Collider collision)
    {
        // Начинаем отсчет при первом контакте
        if (collision.gameObject.tag == "Wood")
        {
            currentTarget = collision.gameObject;
            Debug.Log("Начало контакта с горючим");
        }
    }

    void OnTriggerStay(Collider collision)
    {
        if (collision.gameObject == currentTarget && currentTarget != null)
        {
            fireTimer += Time.deltaTime;

            if (fireTimer >= 6f)
            {
                Destroy(currentTarget);
                fireTimer = 0f;
            }
        }
    }

    void OnTriggerExit(Collider collision)
    {
        if (collision.gameObject == currentTarget)
        {
            currentTarget = null;
            fireTimer = 0f;
        }
    }
}
