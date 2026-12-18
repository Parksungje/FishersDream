using UnityEngine;

namespace Code.Players
{
    public class PlayerEquipController : MonoBehaviour
    {
        [SerializeField] private Equipment _equipObject;
        [SerializeField] private KeyCode toggleKey = KeyCode.E;

        private void Update()
        {
            if (Input.GetKeyDown(toggleKey))
                _equipObject.ToggleEquip();
        }
    }
}
