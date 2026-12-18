using System.Collections;
using UnityEngine;
namespace Code.Aquarium
{
    public class FishMover : MonoBehaviour
    {
        public Vector3 moveAreaMin = new Vector3(-5, 0, -5);
        public Vector3 moveAreaMax = new Vector3(5, 3, 5);
        public float moveSpeed = 1.5f;
        public float waitTime = 2f;

        private void Start()
        {
            StartCoroutine(MoveToRandomPosition());
        }

        IEnumerator MoveToRandomPosition()
        {
            while (true)
            {
                Vector3 target = new Vector3(
                    Random.Range(moveAreaMin.x, moveAreaMax.x),
                    Random.Range(moveAreaMin.y, moveAreaMax.y),
                    Random.Range(moveAreaMin.z, moveAreaMax.z)
                );

                Vector3 direction = (target - transform.position).normalized;
                if (direction.sqrMagnitude > 0.001f)
                {
                    transform.rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(0, 90, 0);
                }

                while (Vector3.Distance(transform.position, target) > 0.1f)
                {
                    Vector3 moveDir = (target - transform.position).normalized;
                    if (moveDir.sqrMagnitude > 0.001f)
                    {
                        transform.rotation = Quaternion.Slerp(
                            transform.rotation,
                            Quaternion.LookRotation(moveDir) * Quaternion.Euler(0, 90, 0),
                            Time.deltaTime * 2f
                        );
                    }
                    transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
                    yield return null;
                }

                yield return new WaitForSeconds(waitTime);
            }
        }
    }
}