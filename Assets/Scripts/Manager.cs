using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class Manager : MonoBehaviour
{
    private int puntos = 0;

    [SerializeField] private TextMeshProUGUI puntaje;
    [SerializeField] private List<GameObject> Objetivos;
    [SerializeField] private Image vida;
    [SerializeField] private float max = 10f, actual;
    [SerializeField] private Slider barra;

    private bool cooling = true;
    private float espera = 10f;
    private float tiempo = 1.0f;

    void Start()
    {
        StartCoroutine(Spawn());
        ActualizarPuntos(0);
        actual = max;

        if (barra != null)
        {
            barra.maxValue = max;
            barra.value = max;
        }

        if (actual <= 0)
        {
            Die();

        }
    }

    IEnumerator Spawn()
    {
        while (true)
        {
            yield return new WaitForSeconds(tiempo);
            int index = Random.Range(0, Objetivos.Count);
            Instantiate(Objetivos[index]);
        }
    }

    public void ActualizarPuntos(int p)
    {
        puntos += p;
        if (puntaje != null)
            puntaje.text = "Puntaje: " + puntos;
    }

// Resta vida
    void Life()
    {
        actual -= 1;
        if (barra != null)
        {
            barra.value = actual;
        }
    }

    void Update()
    {
        if (cooling && vida != null)
        {
            vida.fillAmount = actual / max;
        }

// Disminuye vida al presionar M
        if (Input.GetKeyDown(KeyCode.M))
        {
            Life();
        }

        if (actual <= 0)
        {
            Die();
        }
    }

    void OnMouseDown()
    {
        Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);
    }

    void Die()
    {
        Debug.Log("El jugador ha muerto.");
    }
}