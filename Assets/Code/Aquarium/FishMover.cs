using System.Collections;
using UnityEngine;

namespace Code.Aquarium
{
    public class FishMover : MonoBehaviour
    {
        private const float ArriveDistance = 0.1f;
        private const float TurnSpeed = 2f;
        private const float MinDirectionSqr = 0.001f;
        private static readonly Quaternion ModelForwardOffset = Quaternion.Euler(0, 90, 0);

        [SerializeField] private Vector3 moveAreaMin = new(-5, 0, -5);
        [SerializeField] private Vector3 moveAreaMax = new(5, 3, 5);
        [SerializeField] private float moveSpeed = 1.5f;
        [SerializeField] private float waitTime = 2f;

        private void Start()
        {
            StartCoroutine(Wander());
        }

        private IEnumerator Wander()
        {
            while (true)
            {
                Vector3 target = RandomPointInArea();
                SnapFacing(target);

                while (Vector3.Distance(transform.position, target) > ArriveDistance)
                {
                    TurnToward(target);
                    transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
                    yield return null;
                }

                yield return new WaitForSeconds(waitTime);
            }
        }

        private Vector3 RandomPointInArea()
        {
            return new Vector3(
                Random.Range(moveAreaMin.x, moveAreaMax.x),
                Random.Range(moveAreaMin.y, moveAreaMax.y),
                Random.Range(moveAreaMin.z, moveAreaMax.z));
        }

        private void SnapFacing(Vector3 target)
        {
            Vector3 direction = (target - transform.position).normalized;
            if (direction.sqrMagnitude > MinDirectionSqr)
                transform.rotation = Quaternion.LookRotation(direction) * ModelForwardOffset;
        }

        private void TurnToward(Vector3 target)
        {
            Vector3 direction = (target - transform.position).normalized;
            if (direction.sqrMagnitude <= MinDirectionSqr) return;

            Quaternion desired = Quaternion.LookRotation(direction) * ModelForwardOffset;
            transform.rotation = Quaternion.Slerp(transform.rotation, desired, Time.deltaTime * TurnSpeed);
        }
    }
}
