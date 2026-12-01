using Primitives;
using System.Collections;
using System.Collections.Generic;
using Tactics.Controllers.Commands;
using UnityEngine;

namespace Tactics.Units {
    public class Battlefield : MonoBehaviour
    {
        public struct MoveInfo
        {
            public Cell TargetCell;
            public Cell CapturedCell;
        }

        private static readonly int[,] _forwardOffsets = { { -1, 1 }, { 1, 1 } };
        private static readonly int[,] _backwardOffsets = { { -1, -1 }, { 1, -1 } };
        private static readonly int[,] _allDiagonalOffsets = { { -1, 1 }, { 1, 1 }, { -1, -1 }, { 1, -1 } };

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

        public List<MoveInfo> GetAvailableMoves(Unit unit)
        {
            List<MoveInfo> availableMoves = new List<MoveInfo>();

            if (unit == null || unit.Cell == null)
            {
                return availableMoves;
            }

            if (unit.Type == UnitType.King)
            {
                CollectKingMoves(unit, availableMoves);
            }
            else
            {
                CollectMoves(unit, _forwardOffsets, isForward: true, availableMoves);
                CollectMoves(unit, _backwardOffsets, isForward: false, availableMoves);
            }

            return availableMoves;
        }
        public bool HasAnyCapture(Player player)
        {
            for (int y = 0; y < Grid.GetLength(1); y++)
            {
                for (int x = 0; x < Grid.GetLength(0); x++)
                {
                    Cell cell = Grid[x, y];

                    if (cell == null || cell.Unit == null || cell.Unit.Player != player)
                    {
                        continue;
                    }

                    List<MoveInfo> moves = GetAvailableMoves(cell.Unit);

                    for (int i = 0; i < moves.Count; i++)
                    {
                        if (moves[i].CapturedCell != null)
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private void CollectMoves(Unit unit, int[,] offsets, bool isForward, List<MoveInfo> result)
        {
            for (int i = 0; i < offsets.GetLength(0); i++)
            {
                int targetX = unit.Cell.X + offsets[i, 0];
                int targetY = unit.Cell.Y + offsets[i, 1] * unit.ForwardDirection;

                Cell targetCell = GetCell(targetX, targetY);

                if (targetCell == null)
                {
                    continue;
                }

                if (targetCell.Unit == null)
                {
                    if (isForward)
                    {
                        result.Add(new MoveInfo { TargetCell = targetCell });
                    }

                    continue;
                }

                if (targetCell.Unit.Player == unit.Player)
                {
                    continue;
                }

                int behindX = targetX + offsets[i, 0];
                int behindY = targetY + offsets[i, 1] * unit.ForwardDirection;

                Cell behindCell = GetCell(behindX, behindY);

                if (behindCell != null && behindCell.Unit == null)
                {
                    result.Add(new MoveInfo { TargetCell = behindCell, CapturedCell = targetCell });
                }
            }
        }

        private void CollectKingMoves(Unit unit, List<MoveInfo> result)
        {
            for (int i = 0; i < _allDiagonalOffsets.GetLength(0); i++)
            {
                int dirX = _allDiagonalOffsets[i, 0];
                int dirY = _allDiagonalOffsets[i, 1];
                int stepX = unit.Cell.X + dirX;
                int stepY = unit.Cell.Y + dirY;

                while (true)
                {
                    Cell currentCell = GetCell(stepX, stepY);

                    if (currentCell == null || currentCell.Unit != null)
                    {
                        break;
                    }

                    result.Add(new MoveInfo { TargetCell = currentCell });

                    stepX += dirX;
                    stepY += dirY;
                }

                stepX = unit.Cell.X + dirX;
                stepY = unit.Cell.Y + dirY;

                Cell enemyCell = null;

                while (true)
                {
                    Cell currentCell = GetCell(stepX, stepY);

                    if (currentCell == null)
                    {
                        break;
                    }

                    if (currentCell.Unit == null)
                    {
                        stepX += dirX;
                        stepY += dirY;
                        continue;
                    }

                    if (currentCell.Unit.Player == unit.Player)
                    {
                        break;
                    }

                    enemyCell = currentCell;
                    break;
                }

                if (enemyCell == null)
                {
                    continue;
                }

                stepX += dirX;
                stepY += dirY;

                while (true)
                {
                    Cell landingCell = GetCell(stepX, stepY);

                    if (landingCell == null || landingCell.Unit != null)
                    {
                        break;
                    }

                    result.Add(new MoveInfo { TargetCell = landingCell, CapturedCell = enemyCell });

                    stepX += dirX;
                    stepY += dirY;
                }
            }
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
            unit.Type = UnitType.Checker;
            unit.ForwardDirection = player == Player.White ? 1 : -1;
            unit.SetCell(Grid[x, y]);
            unit.SetColor();
            Grid[x, y].SetUnit(unit);
        }
    }
}


