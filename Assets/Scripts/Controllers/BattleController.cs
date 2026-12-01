using Primitives;
using System.Collections;
using System.Collections.Generic;
using Tactics.Controllers.Commands;
using Tactics.Units;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Tactics.Controllers {
    public class BattleController : MonoBehaviour
    {
        [Header("—сылки")]
        [SerializeField] private InputActionAsset _gameplayInputActions;
        [SerializeField] private PlayerController _playerController;
        [SerializeField] private Battlefield _battlefield;
        [SerializeField] private UnitSelectionCommand _unitSelectionCommand;
        [SerializeField] private TMP_Text _turnText;

        [Header("Ўкала рестарта")]
        [SerializeField] private GameObject _restartBarRoot;
        [SerializeField] private Image _restartBarFill;
        [SerializeField] private float _restartHoldTime = 1.5f;

        public GameStatus Status { get; private set; }

        private InputActionMap _gameplayMap;
        private InputAction _cancelAction;
        private InputAction _confirmAction;
        private InputAction _restartAction;

        private float _holdTimer;
        private Player _lastShownPlayer;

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

            if (_restartBarRoot != null)
            {
                _restartBarRoot.SetActive(false);
            }

            UpdateTurnPanel(force: true);
        }

        private void OnEnable()
        {
            _cancelAction.performed += HandleCancel;
            _confirmAction.performed += HandleConfirm;

            _gameplayMap.Enable();
        }

        private void OnDisable()
        {
            _cancelAction.performed -= HandleCancel;
            _confirmAction.performed -= HandleConfirm;

            _gameplayMap.Disable();
        }

        private void Update()
        {
            HandleRestartHold();
            UpdateTurnPanel(force: false);
        }

        public void SetStatus(GameStatus newStatus)
        {
            Status = newStatus;
        }

        private void HandleRestartHold()
        {
            if (_restartAction.IsPressed())
            {
                _holdTimer += Time.deltaTime;

                if (_restartBarRoot != null)
                {
                    _restartBarRoot.SetActive(true);
                }

                if (_restartBarFill != null)
                {
                    _restartBarFill.fillAmount = _holdTimer / _restartHoldTime;
                }

                if (_holdTimer >= _restartHoldTime)
                {
                    Debug.Log("TAB удержан: рестарт сцены");
                    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                }
            }
            else
            {
                _holdTimer = 0f;

                if (_restartBarRoot != null)
                {
                    _restartBarRoot.SetActive(false);
                }
            }
        }

        private void UpdateTurnPanel(bool force)
        {
            if (_turnText == null || _playerController == null)
            {
                return;
            }

            if (force == false && _playerController.CurrentPlayer == _lastShownPlayer)
            {
                return;
            }

            _lastShownPlayer = _playerController.CurrentPlayer;

            _turnText.text = _playerController.CurrentPlayer == Player.White
                ? "’од: белые"
                : "’од: чЄрные";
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
    }
}
   

