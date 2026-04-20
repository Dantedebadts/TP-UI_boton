using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UImanager : MonoBehaviour
{
    public TMP_InputField input_texto;
    public TextMeshProUGUI txtNumeros;

    // Start is called before the first frame update
    void Start()
    {
        txtNumeros.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void ShowSquare(){
            txtNumeros.gameObject.SetActive(true);
        }
}
