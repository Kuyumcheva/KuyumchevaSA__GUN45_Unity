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

        private Cell _selectedCell;

        public void Interact(Cell cell)
        {
            if (_playerController.IsInputBlocked)
            {
                return;
            }

            if (cell.Unit == null)
            {
                Deselect();
                return;
            }

            if (cell.Unit.Player != _playerController.CurrentPlayer)
            {
                return;
            }

            Select(cell);
        }

        private void Select(Cell cell)
        {
            if (_selectedCell != null)
            {
                _selectedCell.SetSelected(false);
            }

            _selectedCell = cell;
            _selectedCell.SetSelected(true);

            _battleController.SetStatus(GameStatus.Select);
        }

        private void Deselect()
        {
            if (_selectedCell != null)
            {
                _selectedCell.SetSelected(false);
                _selectedCell = null;
            }

            _battleController.SetStatus(GameStatus.None);
        }
    }
}

