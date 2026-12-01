using System.Collections;
using System.Collections.Generic;
using Tactics.Units;
using Primitives;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Tactics.Units
{
    public class Unit : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        public Player Player { get; set; }

        public Cell Cell { get; set; }

        // Куда фишка ходит «вперёд»: у белых это +1 (вверх по Y), у чёрных -1 (вниз)
        public int ForwardDirection { get; set; }

        private MeshRenderer _meshRenderer;
        private Cell _highlightedCell;

        private void Awake()
        {
            _meshRenderer = GetComponent<MeshRenderer>();
        }

        public void SetCell(Cell newCell)
        {
            Cell = newCell;
        }

        public void SetColor()
        {
            if (_meshRenderer == null)
            {
                return;
            }

            _meshRenderer.material.color = Player == Player.White ? Color.white : Color.black;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            // Подсветим клетку, на которой стоим — фишка закрывает клетку от луча
            if (Cell != null && Cell != _highlightedCell)
            {
                Cell.OnPointerEnter(eventData);
                _highlightedCell = Cell;
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (_highlightedCell != null)
            {
                _highlightedCell.OnPointerExit(eventData);
                _highlightedCell = null;
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            // Клик по фишке = клик по её клетке
            if (Cell != null)
            {
                Cell.OnPointerClick(eventData);
            }
        }
    }
}
