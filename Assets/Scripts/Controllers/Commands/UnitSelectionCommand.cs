using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Primitives;
using Tactics.Units;
using Tactics.Controllers;

namespace Tactics.Controllers.Commands {
    public class UnitSelectionCommand : MonoBehaviour, IGameplayCommand
    {
        [Header("—сылки")]
        [SerializeField] private BattleController _battleController;
        [SerializeField] private PlayerController _playerController;
        [SerializeField] private Battlefield _battlefield;

        private Cell _selectedCell;
        private Cell _pendingTargetCell;
        private Battlefield.MoveInfo _pendingMove;
        private List<Battlefield.MoveInfo> _availableMoves = new List<Battlefield.MoveInfo>();
        private List<Cell> _highlightedCells = new List<Cell>();

        public void Interact(Cell cell)
        {
            if (_playerController.IsInputBlocked)
            {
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
            if (_selectedCell == null || _pendingTargetCell == null)
            {
                return;
            }

            StartCoroutine(MoveRoutine(_selectedCell.Unit, _pendingMove));
        }

        public void Cancel()
        {
            ClearHighlights();

            if (_selectedCell != null)
            {
                _selectedCell.SetSelected(false);
            }

            if (_pendingTargetCell != null)
            {
                _pendingTargetCell.SetSelected(false);
            }

            _selectedCell = null;
            _pendingTargetCell = null;
            _pendingMove = default;

            _battleController.SetStatus(GameStatus.None);
        }

        private void SelectUnit(Cell cell)
        {
            Cancel();

            _selectedCell = cell;

            HighlightMoves();

            bool hasCapture = false;

            for (int i = 0; i < _availableMoves.Count; i++)
            {
                if (_availableMoves[i].CapturedCell != null)
                {
                    hasCapture = true;
                    break;
                }
            }

            if (_battlefield.HasAnyCapture(_playerController.CurrentPlayer) && hasCapture == false)
            {
                ClearHighlights();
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
                _pendingTargetCell.SetSelected(false);
            }

            _pendingTargetCell = cell;
            _pendingMove = move;
            _pendingTargetCell.SetSelected(true);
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

            bool captureRequired = _battlefield.HasAnyCapture(_playerController.CurrentPlayer);

            for (int i = 0; i < _availableMoves.Count; i++)
            {
                bool isCapture = _availableMoves[i].CapturedCell != null;

                if (captureRequired && isCapture == false)
                {
                    continue;
                }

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

            yield return StartCoroutine(_playerController.AnimateMove(unit, move.TargetCell));

            startCell.ClearUnit();
            move.TargetCell.SetUnit(unit);
            unit.SetCell(move.TargetCell);

            bool isLastRowForWhite = unit.Player == Player.White && move.TargetCell.Y == 7;
            bool isLastRowForBlack = unit.Player == Player.Black && move.TargetCell.Y == 0;

            if ((isLastRowForWhite || isLastRowForBlack) && unit.Type == UnitType.Checker)
            {
                unit.Promote();
            }

            _selectedCell.SetSelected(false);
            _pendingTargetCell.SetSelected(false);
            _selectedCell = null;
            _pendingTargetCell = null;
            _pendingMove = default;

            _playerController.SwitchTurn();
            _battleController.SetStatus(GameStatus.None);
        }
    }
}

