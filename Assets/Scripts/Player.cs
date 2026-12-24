using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Player : MonoBehaviour
{

    public GameObject nearestkey;
    public bool hasKey = false;
    public GameObject nearestCavekey;
    public bool hasCaveKey = false;
    public GameObject nearestMosskey;
    public bool hasMossKey = false;
    public GameObject nearestIcekey;
    public bool hasIceKey = false;



    [SerializeField] GameObject playerWeapon;

    [SerializeField] private float speed;

    [SerializeField] private float rotationSpeed;

    public GameObject health1Sprite;
    public GameObject health2Sprite;
    public GameObject health3Sprite;

    Image health1SpriteRenderer;
    Image health2SpriteRenderer;
    Image health3SpriteRenderer;
    [SerializeField] public Sprite hashealthsprite;
    [SerializeField] public Sprite DoesntHaveHealthsprite;


    int maxhealth = 3;
    public int currenthealth;

    private void Start()
    {
        currenthealth = maxhealth;
    }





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

        



        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            currenthealth--;
            UpdateHealth();
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            currenthealth++;
            UpdateHealth();
        }

        if(Input.GetKeyDown(KeyCode.E) && nearestkey != null)
        {
            hasKey = true;
            Destroy(nearestkey);
        }



    }

    public void UpdateHealth()
    {
        if (health1Sprite != null)
        {

            health1SpriteRenderer = health1Sprite.gameObject.GetComponent<Image>();
            health2SpriteRenderer = health2Sprite.gameObject.GetComponent<Image>();
            health3SpriteRenderer = health3Sprite.gameObject.GetComponent<Image>();

            if (currenthealth > 0)
            {
                health1SpriteRenderer.sprite = hashealthsprite;
            }
            if (currenthealth > 1)
            {
                health2SpriteRenderer.sprite = hashealthsprite;
            }
            if (currenthealth < 2)
            {
                health2SpriteRenderer.sprite = DoesntHaveHealthsprite;
            }
            if (currenthealth > 2)
            {
                health3SpriteRenderer.sprite = hashealthsprite;
            }
            if (currenthealth < 3)
            {
                health3SpriteRenderer.sprite = DoesntHaveHealthsprite;
            }
        }

    }




    public IEnumerator attack()
    {
        playerWeapon.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        playerWeapon.SetActive(false);
    }

    public void Hit(int damage)
    {
        currenthealth -= damage;

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Key"))
        {
            nearestkey = collision.gameObject;
        }

        if (collision.CompareTag("CaveKey"))
        {
            nearestCavekey = collision.gameObject;
        }
        if (collision.CompareTag("MossKey"))
        {
            nearestMosskey = collision.gameObject;
        }
        if (collision.CompareTag("IceKey"))
        {
            nearestIcekey = collision.gameObject;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Key"))
        {
            nearestkey = null;
        }
        if (collision.CompareTag("CaveKey"))
        {
            nearestCavekey = null;
        }
        if (collision.CompareTag("MossKey"))
        {
            nearestMosskey = null;
        }
        if (collision.CompareTag("IceKey"))
        {
            nearestIcekey = null;
        }
    }
}
