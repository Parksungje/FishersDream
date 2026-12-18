using Code.Players.States;
using UnityEngine;

namespace Code.Players
{
    public class Equipment : MonoBehaviour
    {
        public EquipmentState State { get; private set; } = EquipmentState.OnBack;

        public Transform BackSlot;
        public Transform HandSlot;

        void Start()
        {
            EquipToBack(); 
        }

        public void EquipToHand()
        {
            if (State == EquipmentState.OnBack)
            {
                transform.SetParent(HandSlot);
                transform.localPosition = new Vector3(-0.011f, 0.045f, 0.186f);
                transform.localRotation = Quaternion.Euler(-130f, -120f, 90f);
                State = EquipmentState.InHand;
            }
        }

        public void EquipToBack()
        {
            if (State == EquipmentState.InHand)
            {
                transform.SetParent(BackSlot);
                transform.localPosition = new Vector3(1000f, 1000f, 1000f);
                transform.localRotation = Quaternion.Euler(0,0,0);
                State = EquipmentState.OnBack;
            }
        }

        public void ToggleEquip()
        {
            if (State == EquipmentState.OnBack)
                EquipToHand();
            else if (State == EquipmentState.InHand)
                EquipToBack();
        }

    }
}