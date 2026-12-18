using Code.Entities;
using Code.FSM;
using GondrLib.Dependencies;
using UnityEngine;

namespace Code.Players
{
    public class Player : Entity, IDependencyProvider
    {
        private const int PlayerLayer = 3;
        private const int WaterLayer = 4;

        [Header("Player Setting")]
        [SerializeField] private string debugCurrentState;
        [field: SerializeField] public PlayerInputSO PlayerInput { get; private set; }
        [SerializeField] private StateDataSO[] states;

        [Header("Equipment")]
        public Equipment Equipment;

        private EntityStateMachine _stateMachine;

        public string CurrentStateName => _stateMachine.CurrentStateName;
        public EntityStateMachine StateMachine => _stateMachine;

        [Provide]
        public Player ProvidePlayer() => this;

        protected override void Awake()
        {
            base.Awake();
            _stateMachine = new EntityStateMachine(this, states);
            ChangeState(States.PlayerStateNames.Idle);
        }

        protected override void Start()
        {
            Physics.IgnoreLayerCollision(PlayerLayer, WaterLayer, true);
        }

        private void Update()
        {
            _stateMachine.UpdateStateMachine();
            debugCurrentState = CurrentStateName;
        }

        public void ChangeState(string newStateName) => _stateMachine.ChangeState(newStateName);
    }
}
