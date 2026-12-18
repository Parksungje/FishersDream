using UnityEngine;

namespace Code.Fishing
{
    public class CastTargetFinder
    {
        private readonly LayerMask _waterMask;
        private readonly float _maxDistance;

        public CastTargetFinder(LayerMask waterMask, float maxDistance)
        {
            _waterMask = waterMask;
            _maxDistance = maxDistance;
        }

        public bool TryFind(Camera camera, Vector3 screenPosition, out Vector3 point)
        {
            point = default;
            if (camera == null) return false;

            Ray ray = camera.ScreenPointToRay(screenPosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, _maxDistance, _waterMask))
                return false;

            point = hit.point;
            return true;
        }
    }
}
