using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Element : MonoBehaviour
{
    public string symbol = "";
    [Space(5)]

    public bool isReactive = false;
    public List<GameObject> molecules = new List<GameObject>();
    [Space(5)]

    [HideInInspector] public bool reacted = false;

    [HideInInspector] public GameObject atom = null;
    [HideInInspector] public Trigger[] triggers = null;
    [HideInInspector] public Dictionary<string, GameObject> reactions = new Dictionary<string, GameObject>();

    private void Awake()
    {
        // Setup rigidbody
        Rigidbody rigidbody = GetComponent<Rigidbody>();
        rigidbody.useGravity = false;
        rigidbody.isKinematic = true;

        // Get atom gameobject (always first in tree, so index = 0)
        atom = transform.GetChild(0).gameObject;

        // Get all triggers in children objects
        triggers = GetComponentsInChildren<Trigger>();

        // Build reactions dictionary
        foreach (var molecule in molecules) 
        { 
            reactions.Add(molecule.name, molecule);
            Debug.Log("Added molecule: " + molecule.name);
        }
    }

    public void React()
    {
        if (isReactive)
        {
            reacted = true;

            List<string> symbols = new List<string>();

            foreach (var symbol in triggers)
                symbols.Add(symbol.element.symbol);

            // H2O
            if (symbols[0] == "H" && symbols[1] == "H")
            {
                atom.SetActive(false);
                triggers[0].element.atom.SetActive(false);
                triggers[1].element.atom.SetActive(false);

                reactions["H2O"].SetActive(true);
            }
            //CO2
            if (symbols[0] == "O" && symbols[1] == "O")
            {
                atom.SetActive(false);
                triggers[0].element.atom.SetActive(false);
                triggers[1].element.atom.SetActive(false);

                reactions["CO2"].SetActive(true);
            }
            //NaCl
            if (symbols[0] == "Cl")
            {
                atom.SetActive(false);
                triggers[0].element.atom.SetActive(false);

                reactions["NaCl"].SetActive(true);
            }
        }
    }

    //public void Reset()
    //{
    //    if (reacted)
    //    {
    //        reacted = false;

    //        atom.SetActive(true);
    //        triggers[0].element.atom.SetActive(true);
    //        triggers[1].element.atom.SetActive(true);

    //        reactions["H2O"].SetActive(false);
    //        reactions["CO2"].SetActive(false);
    //        reactions["NaCl"].SetActive(false);
    //    }
    //}
    public void Reset()
    {
            reacted = false;
            // Disable the objects with a delay to ensure previous actions are completed
            StartCoroutine(DisableObjectsWithDelay());
    }

    //private IEnumerator DisableObjectsWithDelay()
    //{
    //    // Wait for a short delay to allow other actions to complete
    //    yield return new WaitForSeconds(0.1f); // Adjust the delay time as needed
    //    if (reactions["NaCl"])
    //    {
    //        atom.SetActive(true);
    //        triggers[0].element.atom.SetActive(true);
    //        reactions["NaCl"].SetActive(false);
    //    }
    //    else if (reactions["CO2"]) 
    //    {
    //        atom.SetActive(true);
    //        triggers[0].element.atom.SetActive(true);
    //        triggers[1].element.atom.SetActive(true);

    //        reactions["CO2"].SetActive(false);
    //    }
    //    else if(reactions["H2O"])
    //    {
    //        atom.SetActive(true);
    //        triggers[0].element.atom.SetActive(true);
    //        triggers[1].element.atom.SetActive(true);

    //        reactions["H2O"].SetActive(false);
    //    }
    //    else 
    //    {
    //        atom.SetActive(true);
    //        reactions["CO2"].SetActive(false);
    //        reactions["H2O"].SetActive(false);
    //        reactions["NaCl"].SetActive(false);
    //        triggers[0].element.atom.SetActive(true);
    //        triggers[1].element.atom.SetActive(true);
    //    }
    //    //// Deactivate the objects
    //    //atom.SetActive(true);
    //    //triggers[0].element.atom.SetActive(true);
    //    //triggers[1].element.atom.SetActive(true);

    //    //reactions["CO2"].SetActive(false);
    //    //reactions["H2O"].SetActive(false);
    //    //reactions["NaCl"].SetActive(false);
    //}
    private IEnumerator DisableObjectsWithDelay()
    {
        yield return new WaitForSeconds(0.1f); // Adjust the delay time as needed

        // Deactivate objects based on the current state
        if (reacted)
        {
            // Deactivate atom and trigger atoms
            atom.SetActive(true);
            triggers[0].element.atom.SetActive(true);
            triggers[1].element.atom.SetActive(true);

            // Deactivate specific reaction objects
            if (reactions.ContainsKey("NaCl"))
                reactions["NaCl"].SetActive(false);
            if (reactions.ContainsKey("CO2"))
                reactions["CO2"].SetActive(false);
            if (reactions.ContainsKey("H2O"))
                reactions["H2O"].SetActive(false);
        }
        else
        {
            // Reset to initial state
            atom.SetActive(true);
            triggers[0].element.atom.SetActive(true);
            triggers[1].element.atom.SetActive(true);

            // Deactivate all reaction objects
            foreach (var reaction in reactions)
                reaction.Value.SetActive(false);
        }
    }

}