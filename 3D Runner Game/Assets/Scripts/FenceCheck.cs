using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FenceCheck : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Fence")
        {
            GameManager.instance.gameOver = true;
        }
    }
}
