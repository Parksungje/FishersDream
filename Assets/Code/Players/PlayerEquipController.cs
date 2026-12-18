using UnityEngine;

namespace Code.Players
{
    public class PlayerEquipmentController : MonoBehaviour
    {
        [SerializeField] private Equipment _equipObject;

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                _equipObject.ToggleEquip();
            }
        }
    }
}