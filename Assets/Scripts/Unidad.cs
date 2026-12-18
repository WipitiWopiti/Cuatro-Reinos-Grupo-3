using System.Collections.Generic;
using UnityEngine;

public class Unidad : MonoBehaviour
{
    public UnidadDatos stats;

    public string nombre;
    public int tier;
    public string rol;
    public string rasgo;
    public int vidaActual;
    public int ataque;
    public int armadura;
    public int vel_movimiento;
    public float vel_ataque;
    public float rango_ataque = 0;
    public float tiempoUltimoAtaque = 0;

    public UnityEngine.AI.NavMeshAgent agent; 

    public bool muerto = false;

    public int jugadorAlQuePertenece = -1;

    public List<Unidad> enemigos_lista = new List<Unidad>();

    public Unidad objetivo = null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nombre = stats.nombre;
        tier = stats.tier;
        rol = stats.rol;
        rasgo = stats.rasgo;
        vidaActual = stats.vida;
        ataque = stats.ataque;
        armadura = stats.armadura;
        vel_movimiento = stats.vel_movimiento;
        vel_ataque = stats.vel_ataque;

        Transform barra_vida = transform.Find("BarraVida");

        if (barra_vida != null)
        {
            Color rojo = new Color(0.8f, 0.2f, 0.2f, 1f);
            // REVISAR EQUIPO
            Renderer bv = barra_vida.GetComponent<Renderer>();
            bv.material.color = rojo;
        }

        // Debug.Log("La velocidad de ataque de " + nombre + " es de " + rango_ataque);
    }

    // Update is called once per frame
    void Update()
    {
        if (objetivo == null)
        {
            actualizarLista();
            buscarEnemigo();
        }

        if (objetivo != null && muerto != true){
            combate();
            moverse();
        }
    }

    void actualizarLista()
    {
        enemigos_lista.Clear();

        Unidad[] todas = FindObjectsByType<Unidad>(FindObjectsSortMode.None);
        foreach (Unidad unidad in todas)
        {
            if (unidad.jugadorAlQuePertenece != jugadorAlQuePertenece && !unidad.muerto)
            {
                enemigos_lista.Add(unidad);
            }
        }
    }

    void atacar()
    {
        if (objetivo.jugadorAlQuePertenece != jugadorAlQuePertenece )
        {
            int danio = Mathf.Max(0, ataque - objetivo.armadura);
            objetivo.recibirDanio(danio);
            if (objetivo.vidaActual <= 0)
            {
                Debug.Log("Enemigo " + objetivo.nombre + " MURIÓ!");
                objetivo = null;
            }
        }
    }

    void recibirDanio(int danio)
    {   
        vidaActual -= danio;
        // Debug.Log("Vida actual de " + nombre + ": " + vidaActual);
        if (vidaActual <= 0)
        {
            vidaActual = 0;
            muerto = true;
            Destroy(gameObject);
            Debug.Log("Combate terminado");
        }
    }

    void combate()
    {
        float distancia = Vector3.Distance(transform.position, objetivo.transform.position);
        if (distancia <= rango_ataque)
        {
            tiempoUltimoAtaque += Time.deltaTime;
            if (tiempoUltimoAtaque >= 1)
            {
                atacar();
                tiempoUltimoAtaque = 0;
            }
        }
    }
    void moverse()
    {
        if (objetivo != null)
        {
            float distancia = Vector3.Distance(transform.position, objetivo.transform.position);
            if (distancia > rango_ataque)
            {
                agent.SetDestination(objetivo.transform.position);
            }
        }

        return;
    }

    void buscarEnemigo()
    {
        Unidad enemigo_mas_cercano = null;
        float distancia_unidad_cercana = 0.0f;


        foreach (Unidad enemigo in enemigos_lista)
        {
            float distancia = Vector3.Distance(transform.position, enemigo.transform.position);
            if (enemigo_mas_cercano == null)
            {
                // if (jugadorAlQuePertenece != enemigo.jugadorAlQuePertenece && distancia <= rango_ataque)
                if (jugadorAlQuePertenece != enemigo.jugadorAlQuePertenece)
                {
                    enemigo_mas_cercano = enemigo;
                    distancia_unidad_cercana = distancia;
                }
            }
            else
            {
                if (distancia < distancia_unidad_cercana)
                {
                    enemigo_mas_cercano = enemigo;
                    distancia_unidad_cercana = distancia;
                }
            }
        }
        
        objetivo = enemigo_mas_cercano;

        if (objetivo != null)
        {
            Debug.Log(nombre + " se enfrenta a " + objetivo.nombre);
        }
    }
}