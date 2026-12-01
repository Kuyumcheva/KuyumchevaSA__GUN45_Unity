using Primitives;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tactics.Units {
    public class Battlefield : MonoBehaviour
    {
        [Header("Префабы")]
        [SerializeField] private GameObject _cellPrefab;
        [SerializeField] private GameObject _unitPrefab;  

        [Header("Настройки поля")]
        [SerializeField] private float _cellSize = 1f;

        public Cell[,] Grid { get; } = new Cell[8, 8];

        private void Start()
        {
            if (_cellPrefab == null || _unitPrefab == null)
            {
                return;
            }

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
                    cell.RefreshColor();
                    cell.transform.position = new Vector3(x * _cellSize, 0, y * _cellSize);

                    Grid[x, y] = cell;
                }
            }

            SetupCheckers();
        }

        private void SetupCheckers()
        {
            // White: ряды 0, 1, 2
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

            // Black: ряды 5, 6, 7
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
            unitObject.transform.localPosition = new Vector3(0, 0.6f, 0); 
            unitObject.transform.localRotation = Quaternion.identity;

            Unit unit = unitObject.GetComponent<Unit>();

            if (unit == null)
            {
                Debug.LogError("На префабе фишки нет компонента Unit");
                return;
            }

            unit.Player = player;
            unit.SetCell(Grid[x, y]);
            unit.SetColor();
            Grid[x, y].SetUnit(unit);
        }
    }
}


