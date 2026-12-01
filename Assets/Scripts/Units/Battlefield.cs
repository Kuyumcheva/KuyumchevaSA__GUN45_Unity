using Primitives;
using System.Collections;
using System.Collections.Generic;
using Tactics.Controllers.Commands;
using UnityEngine;

namespace Tactics.Units {
    public class Battlefield : MonoBehaviour
    {
        // Смещения по диагоналям. Y-смещение на направление фишки - «вперёд» для белых и «вниз» для чёрных
        private static readonly int[,] _diagonalOffsets =
        {
            { -1, 1 },
            { 1, 1 }
        };

        [Header("Префабы")]
        [SerializeField] private GameObject _cellPrefab;
        [SerializeField] private GameObject _unitPrefab;

        [Header("Настройки поля")]
        [SerializeField] private float _cellSize = 1f;

        public Cell[,] Grid { get; } = new Cell[8, 8];
        public IGameplayCommand ClickCommand { get; set; }

        private void Start()
        {
            if (_cellPrefab == null || _unitPrefab == null)
            {
                Debug.LogError("Не назначены префабы клетки или фишки");
                return;
            }

            CreateBoard();
            SetupCheckers();
        }

        public Cell GetCell(int x, int y)
        {
            bool isInside = x >= 0 && x < Grid.GetLength(0) && y >= 0 && y < Grid.GetLength(1);

            return isInside ? Grid[x, y] : null;
        }

        public List<Cell> GetAvailableMoveCells(Unit unit)
        {
            List<Cell> availableCells = new List<Cell>();

            if (unit == null || unit.Cell == null)
            {
                return availableCells;
            }

            for (int i = 0; i < _diagonalOffsets.GetLength(0); i++)
            {
                int targetX = unit.Cell.X + _diagonalOffsets[i, 0];
                int targetY = unit.Cell.Y + _diagonalOffsets[i, 1] * unit.ForwardDirection;

                Cell targetCell = GetCell(targetX, targetY);

                if (targetCell != null && targetCell.Unit == null)
                {
                    availableCells.Add(targetCell);
                }
            }

            return availableCells;
        }

        private void CreateBoard()
        {
            for (int y = 0; y < 8; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    Cell cell = Instantiate(_cellPrefab, transform).GetComponent<Cell>();

                    if (cell == null)
                    {
                        continue;
                    }

                    cell.X = x;
                    cell.Y = y;
                    cell.IsBlack = (x + y) % 2 == 1;
                    cell.transform.position = new Vector3(x * _cellSize, 0, y * _cellSize);
                    cell.ClickCommand = ClickCommand;
                    cell.RefreshColor();

                    Grid[x, y] = cell;
                }
            }
        }

        private void SetupCheckers()
        {
            for (int y = 0; y < 3; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    if (Grid[x, y] != null && Grid[x, y].IsBlack)
                    {
                        CreateUnit(x, y, Player.White);
                    }
                }
            }

            for (int y = 5; y < 8; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    if (Grid[x, y] != null && Grid[x, y].IsBlack)
                    {
                        CreateUnit(x, y, Player.Black);
                    }
                }
            }
        }

        private void CreateUnit(int x, int y, Player player)
        {
            if (Grid[x, y] == null || Grid[x, y].IsBlack == false)
            {
                return;
            }

            GameObject unitObject = Instantiate(_unitPrefab, Grid[x, y].transform);
            unitObject.transform.localPosition = Vector3.up * 0.5f;
            unitObject.transform.localRotation = Quaternion.identity;

            Unit unit = unitObject.GetComponent<Unit>();

            if (unit == null)
            {
                Debug.LogError("На префабе фишки нет компонента Unit");
                return;
            }

            unit.Player = player;
            unit.ForwardDirection = player == Player.White ? 1 : -1;
            unit.SetCell(Grid[x, y]);
            unit.SetColor();
            Grid[x, y].SetUnit(unit);
        }
    }
}


