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

        private const int GridWidth = 8;
        private const int GridHeight = 8;

        private static readonly int[,] ForwardOffsets = { { -1, 1 }, { 1, 1 } };

        private static readonly int[,] BackwardOffsets = { { -1, -1 }, { 1, -1 } };

        private static readonly int[,] AllDiagonalOffsets = { { -1, 1 }, { 1, 1 }, { -1, -1 }, { 1, -1 } };

        [Header("Префабы")]
        [SerializeField] private GameObject _cellPrefab;
        [SerializeField] private GameObject _unitPrefab;

        [Header("Настройки поля")]
        [SerializeField] private float _cellSize = 1f;

        public Cell[,] Grid { get; } = new Cell[GridWidth, GridHeight];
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
            bool isInside = x >= 0 && x < GridWidth && y >= 0 && y < GridHeight;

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
                CollectMoves(unit, ForwardOffsets, isForward: true, availableMoves);
                CollectMoves(unit, BackwardOffsets, isForward: false, availableMoves);
            }

            return availableMoves;
        }

        public bool HasAnyCapture(Player player)
        {
            for (int y = 0; y < GridHeight; y++)
            {
                for (int x = 0; x < GridWidth; x++)
                {
                    Cell cell = Grid[x, y];

                    if (cell == null || cell.Unit == null || cell.Unit.Player != player)
                    {
                        continue;
                    }

                    if (UnitHasCapture(cell.Unit))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public bool UnitHasCapture(Unit unit)
        {
            if (unit == null || unit.Cell == null)
            {
                return false;
            }

            if (unit.Type == UnitType.King)
            {
                for (int i = 0; i < AllDiagonalOffsets.GetLength(0); i++)
                {
                    if (HasKingCaptureOnDiagonal(unit, AllDiagonalOffsets[i, 0], AllDiagonalOffsets[i, 1]))
                    {
                        return true;
                    }
                }

                return false;
            }

            for (int i = 0; i < ForwardOffsets.GetLength(0); i++)
            {
                if (HasCheckerCapture(unit, ForwardOffsets[i, 0], ForwardOffsets[i, 1] * unit.ForwardDirection))
                {
                    return true;
                }
            }

            for (int i = 0; i < BackwardOffsets.GetLength(0); i++)
            {
                if (HasCheckerCapture(unit, BackwardOffsets[i, 0], BackwardOffsets[i, 1] * unit.ForwardDirection))
                {
                    return true;
                }
            }

            return false;
        }

        private bool HasCheckerCapture(Unit unit, int dirX, int dirY)
        {
            Cell enemyCell = GetCell(unit.Cell.X + dirX, unit.Cell.Y + dirY);

            if (enemyCell == null || enemyCell.Unit == null || enemyCell.Unit.Player == unit.Player)
            {
                return false;
            }

            Cell landingCell = GetCell(enemyCell.X + dirX, enemyCell.Y + dirY);

            return landingCell != null && landingCell.Unit == null;
        }

        private bool HasKingCaptureOnDiagonal(Unit unit, int dirX, int dirY)
        {
            int stepX = unit.Cell.X + dirX;
            int stepY = unit.Cell.Y + dirY;

            while (true)
            {
                Cell currentCell = GetCell(stepX, stepY);

                if (currentCell == null)
                {
                    return false;
                }

                if (currentCell.Unit == null)
                {
                    stepX += dirX;
                    stepY += dirY;
                    continue;
                }

                if (currentCell.Unit.Player == unit.Player)
                {
                    return false;
                }

                Cell landingCell = GetCell(stepX + dirX, stepY + dirY);

                return landingCell != null && landingCell.Unit == null;
            }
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
            for (int i = 0; i < AllDiagonalOffsets.GetLength(0); i++)
            {
                int dirX = AllDiagonalOffsets[i, 0];
                int dirY = AllDiagonalOffsets[i, 1];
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

                Cell landingCell = GetCell(stepX, stepY);

                if (landingCell != null && landingCell.Unit == null)
                {
                    result.Add(new MoveInfo { TargetCell = landingCell, CapturedCell = enemyCell });
                }
            }
        }

        private void CreateBoard()
        {
            for (int y = 0; y < GridHeight; y++)
            {
                for (int x = 0; x < GridWidth; x++)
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
                for (int x = 0; x < GridWidth; x++)
                {
                    if (Grid[x, y] != null && Grid[x, y].IsBlack)
                    {
                        CreateUnit(x, y, Player.White);
                    }
                }
            }

            for (int y = GridHeight - 3; y < GridHeight; y++)
            {
                for (int x = 0; x < GridWidth; x++)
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


