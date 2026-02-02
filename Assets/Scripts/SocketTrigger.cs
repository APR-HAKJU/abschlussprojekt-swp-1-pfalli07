using UnityEngine;
using TMPro;

public class SocketTrigger : MonoBehaviour
{
    public string rightobject = "rightobject";
    public GameObject objectToAppear;
    public Light spotLight;
    public GameObject Zahl;
 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        if (spotLight != null)
            spotLight.enabled = false;

        if (Zahl != null)
        {
            TextMeshProUGUI zahlText = Zahl.GetComponent<TextMeshProUGUI>();
            if (zahlText != null)
            {
                zahlText.text = "";
            }
        }
    }
 
    // Update is called once per frame
    void Update()
    {
       
    }

    void OnTriggerEnter(Collider other)
{
    if (other.name.StartsWith(rightobject))
    {
        if (objectToAppear != null)
        {
            objectToAppear.SetActive(true);
        }

        if (spotLight != null)
        {
            spotLight.enabled = true;
        }

        if (Zahl != null)
        {
            TextMeshProUGUI zahlText = Zahl.GetComponent<TextMeshProUGUI>();
            if (zahlText != null)
            {
                zahlText.text = "8";
            }
        }

        Debug.Log("Richtiges Objekt platziert und UI aktiviert.");
        }
    }
}