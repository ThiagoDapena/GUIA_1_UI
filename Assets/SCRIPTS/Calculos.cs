using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Calculos : MonoBehaviour
{
    public TMP_InputField input1;
    public TMP_InputField input2;
    public TextMeshProUGUI txt_Resultado;
    public int resultado;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void CheckLegalAge(){
        int num1 = int.Parse(input1.text);
        int num2 = int.Parse(input2.text);
        if(num1 < 0 || num2 < 0){
            txt_Resultado.text = "no se permiten numeros negativos";
        }
        else{
        string numero;
        numero = (num1 + num2).ToString();
        txt_Resultado.text = numero;}
    }
}
