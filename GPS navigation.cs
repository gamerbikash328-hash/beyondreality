
public class GPSNavigation : MonoBehaviour
{
    public Transform targetWaypoint;

    void Update()
    {
        if (targetWaypoint != null)
        {
            // दुरी मिटरमा
            float distance = Vector3.Distance(transform.position, targetWaypoint.position);
            Debug.Log("Distance: " + distance.ToString("F1") + "m");

            // दिशा छनौट
            Vector3 targetDir = (targetWaypoint.position - transform.position).normalized;
            float forwardDot = Vector3.Dot(transform.forward, targetDir);
            float rightDot = Vector3.Dot(transform.right, targetDir);

            if (forwardDot > 0.5f)
            {
                Debug.Log("सिधा जानुहोस्");
            }
            else if (rightDot > 0)

            {
                Debug.Log("दाहिने मोडनुहोस्");
            }
            else
            {
                Debug.Log("देब्रे मोडनुहोस्");
            }
        }
    }
}
