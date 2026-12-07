using Primitives;
using System;
using System.Collections;
using System.Collections.Generic;
using Tactics.Units;
using UnityEngine;

namespace Tactics.Controllers {
    public class PlayerController : MonoBehaviour
    {
        [Header("Настройки хода")]
        [SerializeField] private float _moveDuration = 0.3f;

        public event Action<Player> TurnChanged;

        public Player CurrentPlayer { get; private set; }

        public bool IsInputBlocked { get; private set; }

        private void Awake()
        {
            CurrentPlayer = Player.White;
        }

        public void BlockInput()
        {
            IsInputBlocked = true;
        }

        public void UnlockInput()
        {
            IsInputBlocked = false;
        }

        public void SwitchTurn()
        {
            CurrentPlayer = CurrentPlayer == Player.White
                ? Player.Black
                : Player.White;

            TurnChanged?.Invoke(CurrentPlayer);
        }

        public IEnumerator AnimateMove(Unit unit, Cell targetCell)
        {
            BlockInput();

            unit.transform.SetParent(null);

            Vector3 startPosition = unit.transform.position;
            Vector3 endPosition = targetCell.transform.position + Vector3.up * 0.5f;

            float elapsedTime = 0f;

            while (elapsedTime < _moveDuration)
            {
                elapsedTime += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsedTime / _moveDuration);
                unit.transform.position = Vector3.Lerp(startPosition, endPosition, progress);
                yield return null;
            }

            unit.transform.SetParent(targetCell.transform);
            unit.transform.localPosition = Vector3.up * 0.5f;

            UnlockInput();
        }
    }
}
    
