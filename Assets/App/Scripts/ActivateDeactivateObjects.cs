using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateDeactivateObjects : MonoBehaviour
{
    public GameObject[] objectsToActivateDeactivate;

    private void OnEnable()
    {
        foreach (GameObject obj in objectsToActivateDeactivate)
        {
            if (obj != null)
                obj.SetActive(false);
        }
    }

    private void OnDisable()
    {
        foreach (GameObject obj in objectsToActivateDeactivate)
        {
            if (obj != null)
                obj.SetActive(true);
        }
    }
}
