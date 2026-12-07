using UnityEngine.UI;
using UnityEngine;
public class BallProgressBar : MonoBehaviour
{
    [Header("References")]
    public Transform ball;
    public Transform startPoint;
    public Transform finishPoint;
    public Slider progressBar;

    private float totalDistance;

    private void Start()
    {
        totalDistance = finishPoint.position.z - startPoint.position.z;

        if (totalDistance < 0)
            totalDistance = -totalDistance;
    }

    private void Update()
    {
        float currentDistance = ball.position.z - startPoint.position.z;

        float progress = currentDistance / totalDistance;

        progressBar.value = Mathf.Clamp01(progress);
    }
}