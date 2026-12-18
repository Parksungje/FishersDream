using Code.Entities;
using Code.FSM;
using GondrLib.Dependencies;
using UnityEngine;

namespace Code.Players
{
    public class Player : Entity, IDependencyProvider
    {
        
        [Header("Player Setting")]
        [SerializeField] private string debugCurrentState;
        [field: SerializeField] public PlayerInputSO PlayerInput { get; private set; }
        [SerializeField] private StateDataSO[] states;
        [SerializeField] private EntityAnimator _entityAnimator;
        [SerializeField] private EntityAnimatorTrigger _animatorTrigger;
        
        public string CurrentStateName => _stateMachine.CurrentStateName;
        public EntityStateMachine StateMachine => _stateMachine;
        
        [Header("Layer Setting")]
        [SerializeField] private LayerMask waterLayerMask;
        
        
        [Header("Equipment")]
        public Equipment Equipment;
        
        private EntityStateMachine _stateMachine;
        
        private UnityEngine.Camera _camera;

        [Provide]
        public Player ProvidePlayer() => this;

        protected override void Awake()
        {
            base.Awake();
            _stateMachine = new EntityStateMachine(this, states);
            ChangeState("IDLE");
        }

        protected override void Start()
        {
            _stateMachine.ChangeState("IDLE");
            Physics.IgnoreLayerCollision(3, 4, true);
        }

        private void Update()
        {
            _stateMachine.UpdateStateMachine();
            debugCurrentState = CurrentStateName;
        }

        public void ChangeState(string newStateName) => _stateMachine.ChangeState(newStateName);
    }
}