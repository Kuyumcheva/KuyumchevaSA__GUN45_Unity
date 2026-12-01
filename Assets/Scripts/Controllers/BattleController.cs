using Primitives;
using System.Collections;
using System.Collections.Generic;
using Tactics.Controllers.Commands;
using Tactics.Units;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Tactics.Controllers {
    public class BattleController : MonoBehaviour
    {
        [Header("—сылки")]
        [SerializeField] private InputActionAsset _gameplayInputActions;
        [SerializeField] private PlayerController _playerController;
        [SerializeField] private Battlefield _battlefield;
        [SerializeField] private UnitSelectionCommand _unitSelectionCommand;

        public GameStatus Status { get; private set; }

        private InputActionMap _gameplayMap;
        private InputAction _cancelAction;
        private InputAction _confirmAction;
        private InputAction _restartAction;

        private void Awake()
        {
            _gameplayMap = _gameplayInputActions.FindActionMap("Gameplay");

            _cancelAction = _gameplayMap.FindAction("Cancel");
            _confirmAction = _gameplayMap.FindAction("Confirm");
            _restartAction = _gameplayMap.FindAction("Restart");

            _battlefield.ClickCommand = _unitSelectionCommand;
        }

        private void Start()
        {
            Status = GameStatus.None;
        }

        private void OnEnable()
        {
            _cancelAction.performed += HandleCancel;
            _confirmAction.performed += HandleConfirm;
            _restartAction.performed += HandleRestart;

            _gameplayMap.Enable();
        }

        private void OnDisable()
        {
            _cancelAction.performed -= HandleCancel;
            _confirmAction.performed -= HandleConfirm;
            _restartAction.performed -= HandleRestart;

            _gameplayMap.Disable();
        }

        public void SetStatus(GameStatus newStatus)
        {
            Status = newStatus;
        }

        private void HandleCancel(InputAction.CallbackContext context)
        {
            Debug.Log("ESC: отмена действи€");
            _unitSelectionCommand.Cancel();
        }

        private void HandleConfirm(InputAction.CallbackContext context)
        {
            Debug.Log("Space: подтверждение действи€");
            _unitSelectionCommand.Confirm();
        }

        private void HandleRestart(InputAction.CallbackContext context)
        {
            Debug.Log("TAB: рестарт сцены");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
   

