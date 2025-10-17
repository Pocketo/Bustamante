using UnityEngine;
public class Objetivo : MonoBehaviour
{
    private Manager man;
    [SerializeField] int punto;
    [SerializeField] ParticleSystem Explosion;
    private Rigidbody rb;
    private float minVel = 10;
    private float maxVel = 16;
    private float maxTorque = 10;
    private float rangox = 2;
// Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        man = GameObject.Find("Manager").GetComponent<Manager>();
        rb = GetComponent<Rigidbody>();
        rb.AddForce(FuerzaRandom(), ForceMode.Impulse);
        rb.AddTorque(TorqueRandom(), TorqueRandom(), TorqueRandom(), ForceMode.Impulse);
        transform.position = PosRandom();
    }
    Vector3 FuerzaRandom()
    {
        return Vector3.up * Random.Range(minVel, maxVel);
    }
    float TorqueRandom()
    {
        return Random.Range(-maxTorque, maxTorque);
    }

    Vector3 PosRandom()
    {
        return new Vector3(Random.Range(-rangox, rangox), 1, 2);
    }

// Update is called once per frame
    void Update()
    {

    }
    public void OnMouseDown()
    {
        Destruir(true);
    }
    public void Destruir(bool a)
    {
        if (a)
        {
            Destroy(gameObject);
            Instantiate(Explosion, transform.position, Explosion.transform.rotation);
            man.ActualizarPuntos(punto);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);

    }
}