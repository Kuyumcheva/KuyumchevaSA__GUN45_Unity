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
        private List<Cell> _highlightedCells = new List<Cell>();

        public void Interact(Cell cell)
        {
            if (_playerController.IsInputBlocked)
            {
                return;
            }

            if (_selectedCell != null && _highlightedCells.Contains(cell))
            {
                SelectTarget(cell);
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

            StartCoroutine(MoveRoutine(_selectedCell.Unit, _pendingTargetCell));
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

            _battleController.SetStatus(GameStatus.None);
        }

        private void SelectUnit(Cell cell)
        {
            Cancel();

            _selectedCell = cell;
            _selectedCell.SetSelected(true);

            HighlightMoves();
            _battleController.SetStatus(GameStatus.Select);
        }

        private void SelectTarget(Cell cell)
        {
            if (_pendingTargetCell != null)
            {
                _pendingTargetCell.SetSelected(false);
            }

            _pendingTargetCell = cell;
            _pendingTargetCell.SetSelected(true);
        }

        private void HighlightMoves()
        {
            _highlightedCells = _battlefield.GetAvailableMoveCells(_selectedCell.Unit);

            for (int i = 0; i < _highlightedCells.Count; i++)
            {
                _highlightedCells[i].SetHighlighted(true);
            }
        }

        private void ClearHighlights()
        {
            for (int i = 0; i < _highlightedCells.Count; i++)
            {
                _highlightedCells[i].SetHighlighted(false);
            }

            _highlightedCells.Clear();
        }

        private IEnumerator MoveRoutine(Unit unit, Cell targetCell)
        {
            _battleController.SetStatus(GameStatus.Move);
            ClearHighlights();

            Cell startCell = unit.Cell;

            yield return StartCoroutine(_playerController.AnimateMove(unit, targetCell));

            startCell.ClearUnit();
            targetCell.SetUnit(unit);
            unit.SetCell(targetCell);

            _selectedCell.SetSelected(false);
            _pendingTargetCell.SetSelected(false);
            _selectedCell = null;
            _pendingTargetCell = null;

            _playerController.SwitchTurn();
            _battleController.SetStatus(GameStatus.None);
        }
    }
}

