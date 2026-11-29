using MicrogameCourse.Framework;
using MicrogameCourse.Microgames;
using Unity.VisualScripting;
using UnityEngine;

public class GravityController : MonoBehaviour
{
    [SerializeField] private MG2GameManager gameManager;
    [SerializeField] private ShipController ship;
    [SerializeField] private Vector3 objVector;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<MG2GameManager>();
        ship = GameObject.Find("Ship").GetComponent<ShipController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Pull the physics object in this trigger field towards the center.
    void OnTriggerEnter2D(Collider2D collider)
    {
        //Debug.Log("Pulling on object!");

        //GetObjectVector
        //objVector = transform.position - collider.transform.position;
    }

    void OnTriggerStay2D(Collider2D collider)
    {
        objVector = transform.position - collider.transform.position;
        
        if (ship.hasLaunched) collider.attachedRigidbody.AddForce(objVector.normalized * (gameManager.planetGravityStrength), ForceMode2D.Impulse);
    }
}
