using UnityEngine;

public class MovimientoDisparo : MonoBehaviour
{
    public float velocidadDeMovimiento;

    public float sensibilidadRatón;

    public GameObject prefabBala; // Arrastra el prefab aquí desde el inspector

    public GameObject puntoDisparo; // Vacio en el frente del jugador (posición de salida de la bala)

    public float fuerzaBala = 20f;


    void Start()
    {
        //Bloquear y ocultar el cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {


        // movimiento de jugador
        float tecladoEnX = Input.GetAxis("Horizontal");
        float tecladoEnY = Input.GetAxis("Vertical");

        {
            transform.Translate(tecladoEnX * velocidadDeMovimiento * Time.deltaTime, 0
                , tecladoEnY * velocidadDeMovimiento * Time.deltaTime);

            // rotación con el ratón
            float movimientoX = Input.GetAxis("Mouse X");
            transform.Rotate(0, movimientoX * sensibilidadRatón, 0);

            if (Input.GetMouseButtonDown(0))
            {

                GameObject bala = Instantiate(prefabBala, puntoDisparo.transform.position, puntoDisparo.transform.rotation);

                Rigidbody rbBala = bala.GetComponent<Rigidbody>();

                rbBala.AddForce(puntoDisparo.transform.forward * fuerzaBala, ForceMode.Impulse);
                Destroy(bala, 3f);
            }

        }
    }
}
