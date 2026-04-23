using UnityEngine;
using System.Collections;

public class ParticleGuide  : MonoBehaviour
{
     [Header("Caminho")]
    public Transform[] pontos;
    public float speed = 2f;
    public float waitDistance = 2f; // distância pra esperar o player

    [Header("Player")]
    public Transform player;
    public float followDistance = 2f;
    public float playerFollowSpeed = 3f;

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
        if (pontos.Length == 0) return;

        MovePath();
        GuideWaitCoroutine();
        FloatEffect();
        GuidePlayer();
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

        if (Vector3.Distance(basePosition, target.position) < 0.2f)
        {
            waitingPlayer = true;
        }
    }

    void FloatEffect()
    {
        float offsetY = Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.position = basePosition + new Vector3(0, offsetY, 0);
    }

    void GuidePlayer()
    {
        if (player == null) return;

        Vector3 targetPos = transform.position;
        targetPos.y = player.position.y;

        float dist = Vector3.Distance(player.position, targetPos);

        // guia o player
        if (dist > followDistance)
        {
            player.position = Vector3.MoveTowards(
                player.position,
                targetPos,
                playerFollowSpeed * Time.deltaTime
            );
        }

        // verifica se pode continuar o caminho
        if (waitingPlayer && dist < waitDistance)
        {
            waitingPlayer = false;
            index++;

            if (index >= pontos.Length)
                index = pontos.Length - 1;
        }
    }
    IEnumerator GuideWaitCoroutine()
    {
        yield return new WaitForSeconds(3f);
        
    }
}