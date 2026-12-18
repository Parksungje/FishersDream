using UnityEngine;

namespace Code.Players
{
    public class Equipment : MonoBehaviour
    {
        private static readonly Vector3 HandPosition = new(-0.011f, 0.045f, 0.186f);
        private static readonly Quaternion HandRotation = Quaternion.Euler(-130f, -120f, 90f);
        private static readonly Vector3 HiddenPosition = new(1000f, 1000f, 1000f);

        public Transform BackSlot;
        public Transform HandSlot;

        public EquipmentState State { get; private set; } = EquipmentState.OnBack;

        private void Start()
        {
            Attach(BackSlot, HiddenPosition, Quaternion.identity);
        }

        public void ToggleEquip()
        {
            if (State == EquipmentState.OnBack)
                EquipToHand();
            else
                EquipToBack();
        }

        public void EquipToHand()
        {
            if (State != EquipmentState.OnBack) return;
            Attach(HandSlot, HandPosition, HandRotation);
            State = EquipmentState.InHand;
        }

        public void EquipToBack()
        {
            if (State != EquipmentState.InHand) return;
            Attach(BackSlot, HiddenPosition, Quaternion.identity);
            State = EquipmentState.OnBack;
        }

        private void Attach(Transform slot, Vector3 localPosition, Quaternion localRotation)
        {
            transform.SetParent(slot);
            transform.localPosition = localPosition;
            transform.localRotation = localRotation;
        }
    }
}
