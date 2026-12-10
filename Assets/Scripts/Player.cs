using TMPro;
using UnityEngine;
using System.Collections;

public class Player : MonoBehaviour
{
    [SerializeField] GameObject playerWeapon;

    [SerializeField] private float speed;

    [SerializeField] private float rotationSpeed;

    private void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        Vector2 movementDirection = new Vector2(horizontalInput, verticalInput);
        float inputMagnitude = Mathf.Clamp01(movementDirection.magnitude);
        movementDirection.Normalize();

        transform.Translate(movementDirection * speed * inputMagnitude * Time.deltaTime, Space.World);

        if (movementDirection != Vector2.zero)
        {
            Quaternion toRotation = Quaternion.LookRotation(Vector3.forward, movementDirection);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, rotationSpeed * Time.deltaTime);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(attack());
        }
    }



    public IEnumerator attack()
    {
               playerWeapon.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        playerWeapon.SetActive(false);
    }

}
