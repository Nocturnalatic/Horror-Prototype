using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FakeWall : MonoBehaviour
{
    private void Start()
    {
        Destroy(this.gameObject, 60f);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerSanity playerSanity = other.transform.GetComponent<PlayerSanity>();
            if (playerSanity != null)
            {
                playerSanity.PlayerCaught(0.1f, 0.5f);
            }
            Destroy(this.gameObject);
        }

    }
}
