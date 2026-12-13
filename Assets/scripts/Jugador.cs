using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Jugador : MonoBehaviour
{
    [SerializeField] public int LimiteX = 24;
    public float velocidadJugador = 30f;
    Vector3 MousePos2D;
    Vector3 MousePos3D;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        MousePos2D = Input.mousePosition;
        MousePos2D.z = -Camera.main.transform.position.z;
        MousePos3D = Camera.main.ScreenToWorldPoint(MousePos2D);

        transform.Translate(Input.GetAxis("Horizontal") * Vector3.down * velocidadJugador * Time.deltaTime);

        Vector3 pos = transform.position;

        //pos.x = MousePos3D.x;
        if (pos.x < -LimiteX)
        {
            pos.x = -LimiteX;
        }
        else if (pos.x > LimiteX)
        {
            pos.x = LimiteX;
        }
        
        this.transform.position = pos;
    }
}
