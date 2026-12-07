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
        [Header("Ссылки")]
        [SerializeField] private InputActionAsset _gameplayInputActions;
        [SerializeField] private PlayerController _playerController;
        [SerializeField] private Battlefield _battlefield;
        [SerializeField] private UnitSelectionCommand _unitSelectionCommand;
        [SerializeField] private TMP_Text _turnText;

        [Header("Шкала рестарта")]
        [SerializeField] private GameObject _restartBarRoot;
        [SerializeField] private Image _restartBarFill;
        [SerializeField] private float _restartHoldTime = 1.5f;

        public GameStatus Status { get; private set; }

        private InputActionMap _gameplayMap;
        private InputAction _cancelAction;
        private InputAction _confirmAction;
        private InputAction _restartAction;

        private float _holdTimer;

        private void Awake()
        {
            if (_gameplayInputActions == null)
            {
                Debug.LogError("Не назначен InputActionAsset");
                return;
            }

            _gameplayMap = _gameplayInputActions.FindActionMap("Gameplay");

            if (_gameplayMap == null)
            {
                Debug.LogError("В InputActionAsset отсутствует карта Gameplay");
                return;
            }

            _cancelAction = _gameplayMap.FindAction("Cancel");
            _confirmAction = _gameplayMap.FindAction("Confirm");
            _restartAction = _gameplayMap.FindAction("Restart");

            if (_cancelAction == null || _confirmAction == null || _restartAction == null)
            {
                Debug.LogError("В карте Gameplay отсутствуют экшены Cancel, Confirm или Restart");
                return;
            }

            _battlefield.ClickCommand = _unitSelectionCommand;
        }

        private void Start()
        {
            Status = GameStatus.None;

            if (_restartBarRoot != null)
            {
                _restartBarRoot.SetActive(false);
            }

            UpdateTurnPanel();
        }

        private void OnEnable()
        {
            if (_gameplayMap == null || _cancelAction == null || _confirmAction == null)
            {
                return;
            }

            _cancelAction.performed += HandleCancel;
            _confirmAction.performed += HandleConfirm;

            if (_playerController != null)
            {
                _playerController.TurnChanged += HandleTurnChanged;
            }

            _gameplayMap.Enable();
        }

        private void OnDisable()
        {
            if (_gameplayMap == null || _cancelAction == null || _confirmAction == null)
            {
                return;
            }

            _cancelAction.performed -= HandleCancel;
            _confirmAction.performed -= HandleConfirm;

            if (_playerController != null)
            {
                _playerController.TurnChanged -= HandleTurnChanged;
            }

            _gameplayMap.Disable();
        }

        private void Update()
        {
            if (_restartAction != null)
            {
                HandleRestartHold();
            }
        }

        public void SetStatus(GameStatus newStatus)
        {
            Status = newStatus;
        }

        private void HandleTurnChanged(Player newPlayer)
        {
            UpdateTurnPanel();
        }

        private void UpdateTurnPanel()
        {
            if (_turnText == null || _playerController == null)
            {
                return;
            }

            _turnText.text = _playerController.CurrentPlayer == Player.White
                ? "Ход: белые"
                : "Ход: чёрные";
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

        private void HandleCancel(InputAction.CallbackContext context)
        {
            Debug.Log("ESC: отмена действия");
            _unitSelectionCommand.Cancel();
        }

        private void HandleConfirm(InputAction.CallbackContext context)
        {
            Debug.Log("Space: подтверждение действия");
            _unitSelectionCommand.Confirm();
        }
    }
}
   

