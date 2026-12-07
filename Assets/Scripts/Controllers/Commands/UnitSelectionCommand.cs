using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Primitives;
using Tactics.Units;
using Tactics.Controllers;

namespace Tactics.Controllers.Commands {
    public class UnitSelectionCommand : MonoBehaviour, IGameplayCommand
    {
        [Header("Ссылки")]
        [SerializeField] private BattleController _battleController;
        [SerializeField] private PlayerController _playerController;
        [SerializeField] private Battlefield _battlefield;

        private Cell _selectedCell;
        private Cell _pendingTargetCell;
        private Battlefield.MoveInfo _pendingMove;
        private List<Battlefield.MoveInfo> _availableMoves = new List<Battlefield.MoveInfo>();
        private List<Cell> _highlightedCells = new List<Cell>();

        private bool _isMoving;

        private bool _captureChainActive;

        public void Interact(Cell cell)
        {
            if (_playerController.IsInputBlocked || _isMoving)
            {
                return;
            }

            if (_captureChainActive)
            {
                if (_selectedCell != null && TryGetMove(cell, out Battlefield.MoveInfo chainMove))
                {
                    SelectTarget(cell, chainMove);
                }

                return;
            }

            if (_selectedCell != null && TryGetMove(cell, out Battlefield.MoveInfo move))
            {
                SelectTarget(cell, move);
                return;
            }

            if (cell.Unit != null && cell.Unit.Player == _playerController.CurrentPlayer)
            {
                SelectUnit(cell);
            }
            else
            {
                Cancel();
            }
        }

        public void Confirm()
        {
            if (_isMoving || _playerController.IsInputBlocked)
            {
                return;
            }

            if (_selectedCell == null || _pendingTargetCell == null)
            {
                return;
            }

            _isMoving = true;

            StartCoroutine(MoveRoutine(_selectedCell.Unit, _pendingMove));
        }

        public void Cancel()
        {
            if (_isMoving)
            {
                return;
            }

            if (_battlefield.HasAnyCapture(_playerController.CurrentPlayer))
            {
                Debug.Log("Отмена недоступна: активна обязательная атака");
                return;
            }

            ResetSelection();

            _battleController.SetStatus(GameStatus.None);
        }

        private void ResetSelection()
        {
            ClearHighlights();

            if (_selectedCell != null)
            {
                _selectedCell.SetSelected(false);
            }

            if (_pendingTargetCell != null)
            {
                _pendingTargetCell.SetTarget(false);
            }

            _selectedCell = null;
            _pendingTargetCell = null;
            _pendingMove = default;
        }

        private void SelectUnit(Cell cell)
        {
            ResetSelection();

            _selectedCell = cell;

            HighlightMoves();

            if (_availableMoves.Count == 0)
            {
                _selectedCell = null;
                return;
            }

            _selectedCell.SetSelected(true);
            _battleController.SetStatus(GameStatus.Select);
        }

        private void SelectTarget(Cell cell, Battlefield.MoveInfo move)
        {
            if (_pendingTargetCell != null)
            {
                _pendingTargetCell.SetTarget(false);
            }

            _pendingTargetCell = cell;
            _pendingMove = move;
            _pendingTargetCell.SetTarget(true);
        }

        private bool TryGetMove(Cell cell, out Battlefield.MoveInfo move)
        {
            for (int i = 0; i < _availableMoves.Count; i++)
            {
                if (_availableMoves[i].TargetCell == cell)
                {
                    move = _availableMoves[i];
                    return true;
                }
            }

            move = default;
            return false;
        }

        private void HighlightMoves()
        {
            _availableMoves = _battlefield.GetAvailableMoves(_selectedCell.Unit);

            if (_battlefield.HasAnyCapture(_playerController.CurrentPlayer))
            {
                _availableMoves.RemoveAll(move => move.CapturedCell == null);
            }

            for (int i = 0; i < _availableMoves.Count; i++)
            {
                bool isCapture = _availableMoves[i].CapturedCell != null;

                _availableMoves[i].TargetCell.SetForced(isCapture);
                _availableMoves[i].TargetCell.SetHighlighted(isCapture == false);

                _highlightedCells.Add(_availableMoves[i].TargetCell);
            }
        }

        private void ClearHighlights()
        {
            for (int i = 0; i < _highlightedCells.Count; i++)
            {
                _highlightedCells[i].SetHighlighted(false);
                _highlightedCells[i].SetForced(false);
            }

            _highlightedCells.Clear();
            _availableMoves.Clear();
        }

        private IEnumerator MoveRoutine(Unit unit, Battlefield.MoveInfo move)
        {
            _battleController.SetStatus(GameStatus.Move);
            ClearHighlights();

            Cell startCell = unit.Cell;

            if (move.CapturedCell != null)
            {
                Unit capturedUnit = move.CapturedCell.Unit;
                move.CapturedCell.ClearUnit();
                Destroy(capturedUnit.gameObject);
            }

            startCell.ClearUnit();
            move.TargetCell.SetUnit(unit);
            unit.SetCell(move.TargetCell);

            yield return StartCoroutine(_playerController.AnimateMove(unit, move.TargetCell));

            if (unit.Type != UnitType.King)
            {
                bool reachesLastRow =
                    (unit.Player == Player.White && move.TargetCell.Y == _battlefield.Grid.GetLength(1) - 1) ||
                    (unit.Player == Player.Black && move.TargetCell.Y == 0);

                if (reachesLastRow)
                {
                    unit.Promote();
                }
            }

            if (_selectedCell != null)
            {
                _selectedCell.SetSelected(false);
            }

            if (_pendingTargetCell != null)
            {
                _pendingTargetCell.SetTarget(false);
            }

            _selectedCell = null;
            _pendingTargetCell = null;
            _pendingMove = default;

            if (move.CapturedCell != null)
            {
                bool captureAvailable = false;
                List<Battlefield.MoveInfo> nextMoves = _battlefield.GetAvailableMoves(unit);

                for (int i = 0; i < nextMoves.Count; i++)
                {
                    if (nextMoves[i].CapturedCell != null)
                    {
                        captureAvailable = true;
                        break;
                    }
                }

                if (captureAvailable)
                {
                    _captureChainActive = true;

                    _selectedCell = unit.Cell;
                    HighlightMoves();

                    _selectedCell.SetSelected(true);
                    _battleController.SetStatus(GameStatus.Select);

                    _isMoving = false;
                    yield break;
                }
            }

            _captureChainActive = false;

            _playerController.SwitchTurn();
            _battleController.SetStatus(GameStatus.None);

            _isMoving = false;
        }
    }
}

