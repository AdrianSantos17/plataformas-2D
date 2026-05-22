using UnityEngine;

public class MoverEnPlataforma : MonoBehaviour
{
    public Rigidbody2D rb;
    public float velocidadDeMovimiento;
    public LayerMask capaDePlataforma;
    public LayerMask capaFrontal;
    public float distanciaDeAbajo;
    public float distanciaDeFrente;
    public Transform puntoDeAbajo;
    public Transform puntoDeFrente;
    public bool informacionAbajo;
    public bool informacionFrente;
    private bool mirandoDerecha = true;

    private void Update()
    {
        rb.linearVelocity = new Vector2(velocidadDeMovimiento, rb.linearVelocity.y);
        informacionFrente = Physics2D.Raycast(puntoDeFrente.position, transform.right, distanciaDeFrente, capaFrontal);
        informacionAbajo = Physics2D.Raycast(puntoDeAbajo.position, transform.up * -1, distanciaDeAbajo, capaDePlataforma);
        
        if (informacionFrente || !informacionAbajo)
        {
            Girar();
        }
    }

    private void Girar()
    {
        mirandoDerecha = !mirandoDerecha;
        transform.eulerAngles = new Vector3(0, transform.eulerAngles.y + 180, 0);
        velocidadDeMovimiento *= -1;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(puntoDeFrente.position, puntoDeFrente.position + transform.right * distanciaDeFrente);
        Gizmos.DrawLine(puntoDeAbajo.position, puntoDeAbajo.position + transform.up * -1 * distanciaDeAbajo);
    }
}