using UnityEngine;

public class playercollision : MonoBehaviour
{
    public playermovement movement;

    void OnCollisionEnter(Collision collisioninfo)
    {
        if (collisioninfo.collider.tag == "Obstacle")
        {
            movement.enabled = false;
            FindObjectOfType<GameManager>().EndGame();
        }
    }

    void Start()
    {
    }

    void Update()
    {
    }
}
