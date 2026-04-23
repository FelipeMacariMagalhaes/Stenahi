using UnityEngine;

public class ParticleGuide : MonoBehaviour
{
    [Header("Caminho")]
    public Transform[] pontos;
    public float speed = 2f;
    public float waitDistance = 2f;

    [Header("Player")]
    public Transform player;

    [Header("Efeito")]
    public float floatAmplitude = 0.3f;
    public float floatSpeed = 4f;

    int index = 0;
    Vector3 basePosition;
    bool waitingPlayer = false;

    void Start()
    {
        basePosition = transform.position;
    }

    void Update()
    {
        if (pontos.Length == 0 || player == null) return;

        MovePath();
        FloatEffect();
        CheckPlayerDistance();
    }

    void MovePath()
    {
        if (waitingPlayer) return;

        Transform target = pontos[index];

        basePosition = Vector3.MoveTowards(
            basePosition,
            target.position,
            speed * Time.deltaTime
        );

        float dist = Vector3.Distance(basePosition, target.position);

        if (dist < 0.1f)
        {
            waitingPlayer = true;  
        }
    }

    void FloatEffect()
    {
        float offsetY = Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.position = basePosition + new Vector3(0, offsetY, 0);
    }

    void CheckPlayerDistance()
    {
        if (!waitingPlayer) return;

        float distPlayer = Vector3.Distance(player.position, transform.position);

        if (distPlayer < waitDistance)
        {
            index++;

            if (index >= pontos.Length)
                index = pontos.Length - 1;

            waitingPlayer = false;
        }
    }
}
