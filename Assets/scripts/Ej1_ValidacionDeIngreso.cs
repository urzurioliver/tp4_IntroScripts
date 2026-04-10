using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ej1_ValidacionDeIngreso : MonoBehaviour
{
    // Permitir el ingreso por inspector de un número entero
    //Si el número es mayor a 1900 y menor que 2027
    //escribir en consola "gracias", caso contrario
    //escribir "año no válido"
    // Start is called before the first frame update
    public int año;
    void Start()
    {
      if (año > 1900 && año < 2027){
        Debug.Log("Gracias");
      }
      else {
        Debug.Log("año no válido");
      }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
